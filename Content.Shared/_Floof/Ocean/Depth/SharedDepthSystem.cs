using System.Numerics;
using Content.Shared._Floof.MapLayer;
using Content.Shared._Floof.Ocean.Terrain;
using Content.Shared._Floof.Ocean.Terrain.Surfaces;
using Robust.Shared.Map;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;

namespace Content.Shared._Floof.Ocean.Depth;

public abstract partial class SharedDepthSystem : EntitySystem
{
    [Dependency] private INetManager _net = default!;
    [Dependency] private SharedMapLayerSystem _layers = default!;
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private SharedTransformSystem _transform = default!;
    [Dependency] private IPrototypeManager _proto = default!;

    [Dependency] private EntityQuery<DepthComponent> _depthQuery;
    [Dependency] private EntityQuery<DepthLinkComponent> _linkQuery;
    [Dependency] private EntityQuery<DepthTransitionComponent> _transitionQuery;
    [Dependency] private EntityQuery<DepthVariationComponent> _variationQuery;

    private readonly Dictionary<(int, ProtoId<SeafloorTerrainPrototype>), SurfaceContext> _terrains = new();

    public float? GetDepth(EntityUid map, Vector2 position)
    {
        if (_transitionQuery.TryComp(map, out var transition))
        {
            var t = _layers.TryGetTransitionProgress(map, out var progress) ? progress : 1f;
            return transition.StartDepth + (transition.EndDepth - transition.StartDepth) * t;
        }

        if (_linkQuery.TryComp(map, out var link))
            return link.Layer is { } target ? GetDepth(target, position) + link.Offset : null;

        if (!_depthQuery.TryComp(map, out var depthComp))
            return null;

        if (!_variationQuery.TryComp(map, out var variation))
            return depthComp.Depth;

        var ctx = GetContext(variation);
        var depth = depthComp.Depth + ctx.Terrain.GetOffset(position);
        foreach (var record in variation.Surfaces)
        {
            if (record.Bounds.Contains(position))
                depth += record.Modifier.GetOffset(position, ctx);
        }

        return depth;
    }

    public float? GetSeabedDepth(EntityUid map, Vector2 position)
    {
        if (!_transitionQuery.HasComp(map) && _linkQuery.TryComp(map, out var link))
            return link.Layer is { } target ? GetSeabedDepth(target, position) + link.Offset : null;

        if (GetDepth(map, position) is not { } depth)
            return null;

        if (_transitionQuery.HasComp(map) || !_variationQuery.TryComp(map, out var variation))
            return depth;

        var ctx = GetContext(variation);
        foreach (var record in variation.Surfaces)
        {
            if (record.Bounds.Contains(position))
                depth += record.Modifier.GetSeabedOffset(position, ctx);
        }

        return depth;
    }

    public SurfaceContext GetContext(DepthVariationComponent variation)
    {
        var key = (variation.Seed, variation.Terrain);
        if (_terrains.TryGetValue(key, out var ctx))
            return ctx;

        ctx = new SurfaceContext(_proto, new SeafloorTerrain(variation.Seed, _proto.Index(variation.Terrain)));
        _terrains[key] = ctx;
        return ctx;
    }

    public void AddSurface(Entity<DepthVariationComponent> ent, SurfaceModifier modifier, LocId? label = null)
    {
        var record = new SurfaceRecord(modifier.GetBounds(), modifier, label);
        ent.Comp.Surfaces.Add(record);
        Dirty(ent);

        var ev = new SurfacesChangedEvent(ent, record.Bounds);
        RaiseLocalEvent(ref ev);
    }

    public bool RemoveSurface(Entity<DepthVariationComponent> ent, SurfaceModifier modifier)
    {
        var index = ent.Comp.Surfaces.FindIndex(r => r.Modifier == modifier);
        if (index < 0)
            return false;

        var bounds = ent.Comp.Surfaces[index].Bounds;
        ent.Comp.Surfaces.RemoveAt(index);
        Dirty(ent);

        var ev = new SurfacesChangedEvent(ent, bounds);
        RaiseLocalEvent(ref ev);
        return true;
    }

    protected void ClearTerrains()
    {
        _terrains.Clear();
    }

    [SubscribeLocalEvent]
    private void OnPrototypesReloaded(PrototypesReloadedEventArgs args)
    {
        if (args.WasModified<SeafloorTerrainPrototype>())
            ClearTerrains();
    }

    public float? GetDepth(MapCoordinates coords)
    {
        if (!_map.TryGetMap(coords.MapId, out var map))
            return null;

        return GetDepth(map.Value, coords.Position);
    }

    public float? GetDepth(EntityUid uid)
    {
        return GetDepth(_transform.GetMapCoordinates(uid));
    }

    public void SetDepth(EntityUid map, float depth)
    {
        var comp = EnsureComp<DepthComponent>(map);
        comp.Depth = depth;
        Dirty(map, comp);
    }

    protected void SetLinkLayer(Entity<DepthLinkComponent> ent, EntityUid? layer)
    {
        ent.Comp.Layer = layer;
        Dirty(ent);
    }

    protected void SetSeed(Entity<DepthVariationComponent> ent, int seed)
    {
        ent.Comp.Seed = seed;
        Dirty(ent);
    }

    [SubscribeLocalEvent]
    private void OnTransitionStarted(ref MapLayerTransitionStartedEvent ev)
    {
        if (GetDepth(ev.From, ev.Position) is not { } start || GetDepth(ev.To, ev.Position) is not { } end)
        {
            RemComp<DepthTransitionComponent>(ev.Layer);
            return;
        }

        var transition = EnsureComp<DepthTransitionComponent>(ev.Layer);
        transition.StartDepth = start;
        transition.EndDepth = end;
        Dirty(ev.Layer, transition);
    }

    [SubscribeLocalEvent]
    private void OnLayerTransitionRemoved(Entity<MapLayerTransitionComponent> ent, ref ComponentRemove args)
    {
        if (_net.IsServer && !TerminatingOrDeleted(ent))
            RemComp<DepthTransitionComponent>(ent);
    }
}
