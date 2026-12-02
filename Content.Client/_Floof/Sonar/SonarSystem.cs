using System.Numerics;
using Content.Shared._Floof.MapLayer;
using Content.Shared._Floof.MapLayer.Transit;
using Content.Shared._Floof.Ocean.Terrain;
using Content.Shared._Floof.Ocean.Depth;
using Content.Shared.GameTicking;
using Content.Client._Floof.MapLayer;
using Content.Client._Floof.Ocean.Depth;
using Content.Shared._Floof.Sonar;
using Robust.Client.Graphics;
using Robust.Shared.Map.Components;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Client._Floof.Sonar;

public sealed partial class SonarSystem : SharedSonarSystem
{
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private IClyde _clyde = default!;
    [Dependency] private DepthSystem _depth = default!;
    [Dependency] private MapLayerSystem _layers = default!;
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private SharedTransformSystem _xform = default!;

    private static readonly Vector2i[] Neighbors = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

    public const float RingAlpha = 0.3f;

    private const float PassiveBrightness = 0.3f;
    private const float MinContourCell = 4f;
    private const float ContourCellShrink = 0.75f;

    private List<Entity<MapGridComponent>> _grids = new();
    private readonly List<(EntityUid Map, float Gap)> _gaps = new();
    private readonly List<SonarTarget> _found = new();
    private readonly List<(EntityUid Map, float Z)> _floorLayers = new();
    private EntityUid _contourFloor;
    private SonarDepthMap? _depthMap;

    public SonarDepthMap? DepthMap => _depthMap;

    public EntityUid ContourFloor => _contourFloor;

    public float ContourParallax { get; private set; } = 1f;

    public override void Shutdown()
    {
        base.Shutdown();
        _depthMap?.Dispose();
        _depthMap = null;
    }

    [SubscribeNetworkEvent]
    private void OnRoundRestart(RoundRestartCleanupEvent args)
    {
        _depthMap?.Invalidate();
    }

    [SubscribeLocalEvent]
    private void OnSurfacesChanged(ref SurfacesChangedEvent ev)
    {
        if (ev.Map == _contourFloor)
            _depthMap?.Invalidate();
    }

    [SubscribeLocalEvent]
    private void OnPrototypesReloaded(PrototypesReloadedEventArgs args)
    {
        if (args.WasModified<SeafloorTerrainPrototype>())
            _depthMap?.Invalidate();
    }

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        var now = _timing.CurTime;
        var query = EntityQueryEnumerator<SonarViewComponent, SonarComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var view, out var sonar, out var xform))
        {
            if (xform.GridUid is not { } subUid ||
                !TryComp(subUid, out MapGridComponent? grid) ||
                !TryComp(subUid, out TransformComponent? subXform) ||
                subXform.MapUid == null)
            {
                Reset(view, null);
                continue;
            }

            if (view.Sub != subUid)
                Reset(view, subUid);

            Entity<MapGridComponent, TransformComponent> sub = (subUid, grid, subXform);
            view.Blips.RemoveAll(b => now - b.Time > b.Lifetime);

            TryComp(uid, out PassiveSonarComponent? passive);
            var range = MathF.Max(sonar.Range, passive?.Range ?? 0f);
            var origin = _xform.GetWorldPosition(xform);

            UpdateDepthMap(sub, origin, range);
            UpdateRange(view, sonar, sonar.Active ? sonar.Range : passive?.Range ?? 0f, now);

            if (passive != null && now >= view.NextPassive)
            {
                view.NextPassive = now + passive.Interval;
                Passive(view, passive, sub, origin, now);
            }

            if (sonar.Active && view.Ping == null && now >= view.NextPing)
                StartPing(view, sonar, sub, origin, now);

            if (view.Ping != null)
                UpdatePing(view, sonar, now);
        }
    }

    public float GetParallax(float? z, EntityUid own)
    {
        if (z is not { } blipZ || !_layers.TryGetZ(own, out var ownZ))
            return 1f;

        return 1f / MapLayerSystem.GetZoom(ownZ - blipZ);
    }

    private EntityUid GetFloor(EntityUid own, out float? z)
    {
        z = GetZ(own);
        if (!_layers.TryGetStack(own, out var stack))
            return own;

        _layers.GetLayers(stack, _floorLayers);
        foreach (var (map, layerZ) in _floorLayers)
        {
            if (!HasComp<MapLayerSeabedComponent>(map))
                continue;

            z = layerZ;
            return map;
        }

        return own;
    }

    private float? GetZ(EntityUid map)
    {
        return _layers.TryGetZ(map, out var z) ? z : null;
    }

    public float GetPingRadius(SonarPing ping, SonarComponent sonar, TimeSpan now)
    {
        return MathF.Min((float) (now - ping.Start).TotalSeconds / GetSweep(sonar), 1f) * sonar.Range;
    }

    private static void UpdateRange(SonarViewComponent view, SonarComponent sonar, float target, TimeSpan now)
    {
        if (view.RangeTarget is not { } current)
        {
            view.Range = view.RangeFrom = target;
            view.RangeTarget = target;
            return;
        }

        if (!MathHelper.CloseTo(current, target))
        {
            view.RangeFrom = view.Range;
            view.RangeTarget = target;
            view.RangeStart = now;
        }

        var duration = MathF.Abs(target - view.RangeFrom) / MathF.Max(sonar.Range, 0.01f) * GetSweep(sonar);
        var t = duration <= 0f ? 1f : Math.Clamp((float) (now - view.RangeStart).TotalSeconds / duration, 0f, 1f);
        if (target < view.RangeFrom)
            t = 1f - (1f - t) * (1f - t);

        view.Range = view.RangeFrom + (target - view.RangeFrom) * t;
    }

    private static float GetSweep(SonarComponent sonar)
    {
        return MathF.Max((float) sonar.Interval.TotalSeconds / 2f, 0.01f);
    }

    public static float GetBrightness(float distance, float range)
    {
        var left = Math.Clamp(1f - distance / range, 0f, 1f);
        return left * left;
    }

    private void Reset(SonarViewComponent view, EntityUid? sub)
    {
        view.Sub = sub;
        view.Blips.Clear();
        view.Ping = null;
        view.RangeTarget = null;
        view.NextPassive = TimeSpan.Zero;
        view.NextPing = TimeSpan.Zero;
    }

    private void Passive(SonarViewComponent view,
        PassiveSonarComponent passive,
        Entity<MapGridComponent, TransformComponent> sub,
        Vector2 origin,
        TimeSpan now)
    {
        var lifetime = passive.FadeTime ?? passive.Interval;
        Find(sub, origin, passive.Range, _found);
        foreach (var target in _found)
        {
            var strength = PassiveBrightness * GetBrightness(target.Distance, passive.Range);
            view.Blips.Add(new SonarBlip(target.Position, GetZ(target.Map), now, lifetime, strength));
        }
    }

    private void StartPing(SonarViewComponent view,
        SonarComponent sonar,
        Entity<MapGridComponent, TransformComponent> sub,
        Vector2 origin,
        TimeSpan now)
    {
        var ping = new SonarPing
        {
            Start = now,
            Center = origin,
        };

        Find(sub, origin, sonar.Range, ping.Targets);
        ping.Targets.Sort((a, b) => a.Distance.CompareTo(b.Distance));

        view.Ping = ping;
        view.NextPing = now + sonar.Interval;
    }

    private void UpdatePing(SonarViewComponent view, SonarComponent sonar, TimeSpan now)
    {
        var ping = view.Ping!;
        var swept = GetPingRadius(ping, sonar, now);
        for (; ping.Next < ping.Targets.Count && ping.Targets[ping.Next].Distance <= swept; ping.Next++)
        {
            var target = ping.Targets[ping.Next];
            if (!TryComp(target.Grid, out MapGridComponent? grid) ||
                Transform(target.Grid).MapUid is not { } map)
                continue;

            var position = _map.GridTileToWorldPos(target.Grid, grid, target.Tile);
            var strength = GetBrightness(target.Distance, sonar.Range);
            view.Blips.Add(new SonarBlip(position, GetZ(map), now, sonar.FadeTime ?? sonar.Interval, strength));
        }

        if (swept >= sonar.Range)
            view.Ping = null;
    }

    private void Find(Entity<MapGridComponent, TransformComponent> sub,
        Vector2 origin,
        float range,
        List<SonarTarget> found)
    {
        found.Clear();
        var box = Box2.CenteredAround(origin, new Vector2(range * 2f));
        var own = sub.Comp2.MapUid!.Value;

        if (!_layers.TryGetGaps(own, _gaps))
            _gaps.Add((own, 0f));

        foreach (var (map, gap) in _gaps)
        {
            if (MathF.Abs(gap) >= range || !TryComp(map, out MapComponent? mapComp))
                continue;

            var parallax = 1f / MapLayerSystem.GetZoom(gap);
            var area = new Box2(
                origin + (box.BottomLeft - origin) / parallax,
                origin + (box.TopRight - origin) / parallax);

            _grids.Clear();
            _map.FindGridsIntersecting(mapComp.MapId, area, ref _grids, includeMap: false);
            foreach (var other in _grids)
            {
                if (other.Owner == sub.Owner || HasComp<PhantomGridComponent>(other))
                    continue;

                foreach (var tile in _map.GetTilesIntersecting(other, other.Comp, area))
                {
                    if (!IsOutline(other, tile.GridIndices))
                        continue;

                    var world = _map.GridTileToWorldPos(other, other.Comp, tile.GridIndices);
                    var distance = (world - origin).Length() * parallax;
                    if (distance <= range)
                        found.Add(new SonarTarget(other, tile.GridIndices, world, map, distance));
                }
            }
        }
    }

    private void UpdateDepthMap(Entity<MapGridComponent, TransformComponent> sub, Vector2 origin, float range)
    {
        _depthMap ??= new SonarDepthMap(_clyde, MinContourCell);

        var own = sub.Comp2.MapUid!.Value;
        var floor = GetFloor(own, out var z);
        if (floor != _contourFloor)
        {
            _contourFloor = floor;
            _depthMap.Invalidate();
        }

        ContourParallax = GetParallax(z, own);
        var width = range * 2f / ContourParallax;
        _depthMap.SetCell(GetCell(width, _depthMap.Cell));

        var area = Box2.CenteredAround(origin, new Vector2(width));
        _depthMap.Update(area, SampleFloor);
    }

    private static float GetCell(float width, float current)
    {
        var cell = MinContourCell;
        while (width > GetCapacity(cell))
            cell *= 2f;

        while (cell < current && width > GetCapacity(cell) * ContourCellShrink)
            cell *= 2f;

        return cell;
    }

    private static float GetCapacity(float cell)
    {
        return (SonarDepthMap.Chunks - 1) * SonarDepthMap.ChunkSize * cell;
    }

    public float? SampleFloor(Vector2 position)
    {
        return _depth.GetSeabedDepth(_contourFloor, position);
    }

    private bool IsOutline(Entity<MapGridComponent> grid, Vector2i indices)
    {
        foreach (var offset in Neighbors)
        {
            if (!_map.TryGetTileRef(grid, grid.Comp, indices + offset, out var neighbor) || neighbor.Tile.IsEmpty)
                return true;
        }

        return false;
    }
}
