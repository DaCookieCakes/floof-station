using System.Numerics;
using Content.Server._Floof.Ocean.Depth;
using Content.Shared._Floof.Ocean.Depth;
using Content.Shared._Floof.Ocean.Terrain;
using Content.Shared.Maps;
using Robust.Shared.Map;
using Robust.Shared.Prototypes;

namespace Content.Server._Floof.Ocean.Terrain;

public sealed partial class SeafloorPoiSystem : EntitySystem
{
    [Dependency] private DepthSystem _depth = default!;
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private SharedTransformSystem _transform = default!;

    private const int Attempts = 100;

    private static readonly ProtoId<ContentTileDefinition> Plating = "Plating";

    [SubscribeLocalEvent]
    private void OnMapInit(Entity<DepthVariationComponent> ent, ref MapInitEvent args)
    {
        var terrain = _proto.Index(ent.Comp.Terrain);
        var ctx = _depth.GetContext(ent.Comp);
        var random = new System.Random(ent.Comp.Seed);
        var placed = new List<(Vector2 Position, float Clearance)>();

        for (var i = 0; i < terrain.Pois.Count; i++)
        {
            var entry = terrain.Pois[i];
            var count = random.Next(entry.Min, entry.Max + 1);
            var done = 0;

            for (; done < count; done++)
            {
                if (!TryFindSpot(entry, placed, random, out var position))
                    break;

                placed.Add((position, entry.Clearance));
                _depth.AddSurface(ent, entry.Surface.Place(position, ctx, random), entry.Label);
                SpawnPlaceholder(ent, position);
            }

            if (done < count)
                Log.Warning($"Terrain {terrain.ID}: POI {i} ({entry.Surface.GetType().Name}) placed {done} of {count}");
        }
    }

    private void SpawnPlaceholder(EntityUid map, Vector2 position)
    {
        var grid = _map.CreateGridEntity(map);
        _map.SetTile(grid, Vector2i.Zero, new Tile(_proto.Index(Plating).TileId));
        _transform.SetWorldPosition(grid, position - new Vector2(0.5f));
    }

    private static bool TryFindSpot(SeafloorPoiEntry entry,
        List<(Vector2 Position, float Clearance)> placed,
        System.Random random,
        out Vector2 position)
    {
        var min = entry.MinDistance * entry.MinDistance;
        var max = entry.MaxDistance * entry.MaxDistance;

        for (var attempt = 0; attempt < Attempts; attempt++)
        {
            var angle = random.NextSingle() * MathF.Tau;
            var distance = MathF.Sqrt(min + (max - min) * random.NextSingle());
            position = new Vector2(MathF.Cos(angle), MathF.Sin(angle)) * distance;

            var fits = true;
            foreach (var other in placed)
            {
                if (Vector2.Distance(position, other.Position) < entry.Clearance + other.Clearance)
                {
                    fits = false;
                    break;
                }
            }

            if (fits)
                return true;
        }

        position = default;
        return false;
    }
}
