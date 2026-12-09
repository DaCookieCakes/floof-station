using System.Numerics;
using Content.Shared._Floof.Ocean.Depth;

namespace Content.Shared._Floof.Ocean.Terrain;

public enum BiomeCliffShape : byte
{
    None,
    Side,
    Corner,
    SmallCorner,
}

public sealed partial class BiomeCliffSystem : EntitySystem
{
    [Dependency] private SharedDepthSystem _depth = default!;

    private static readonly Direction[] Cardinals = [Direction.South, Direction.East, Direction.North, Direction.West];

    public BiomeCliffShape GetCliff(EntityUid map, Vector2i tile, float cliffHeight, out Direction direction)
    {
        direction = Direction.South;

        if (cliffHeight <= 0f
            || GetBand(map, tile, cliffHeight) is not { } band)
        {
            return BiomeCliffShape.None;
        }

        var higher = 0;
        for (var i = 0; i < 8; i++)
        {
            var neighbor = tile + ((Direction) i).ToIntVec();
            if (GetBand(map, neighbor, cliffHeight) < band)
                higher |= 1 << i;
        }

        foreach (var dir in Cardinals)
        {
            if (IsSet(higher, (int) dir) && IsSet(higher, (int) dir + 2))
            {
                direction = dir;
                return BiomeCliffShape.Corner;
            }
        }

        foreach (var dir in Cardinals)
        {
            if (IsSet(higher, (int) dir))
            {
                direction = dir;
                return BiomeCliffShape.Side;
            }
        }

        foreach (var dir in Cardinals)
        {
            if (IsSet(higher, (int) dir + 5))
            {
                direction = dir;
                return BiomeCliffShape.SmallCorner;
            }
        }

        return BiomeCliffShape.None;
    }

    private static bool IsSet(int mask, int index)
    {
        return (mask & (1 << (index % 8))) != 0;
    }

    private int? GetBand(EntityUid map, Vector2i tile, float terrace)
    {
        if (_depth.GetSeabedDepth(map, tile + new Vector2(0.5f, 0.5f)) is not { } depth)
            return null;

        return (int) MathF.Floor(depth / terrace);
    }
}
