using System.Numerics;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Floof.Ocean.Terrain.Surfaces;

[Serializable, NetSerializable]
public sealed partial class StencilSurfaceModifier : SurfaceModifier
{
    [DataField(required: true)]
    public ProtoId<SeafloorStencilPrototype> Stencil { get; private set; }

    [ViewVariables]
    public Vector2 Size { get; private set; }

    public StencilSurfaceModifier()
    {
    }

    public StencilSurfaceModifier(ProtoId<SeafloorStencilPrototype> stencil)
    {
        Stencil = stencil;
    }

    public override SurfaceModifier Place(Vector2 position, SurfaceContext ctx, System.Random random)
    {
        var size = Vector2.Zero;
        if (ctx.Proto.Index(Stencil).Decoded is { } decoded)
            size = new Vector2(decoded.Width, decoded.Height) * decoded.CellSize;

        return new StencilSurfaceModifier
        {
            Stencil = Stencil,
            Position = position,
            Size = size,
        };
    }

    public override Box2 GetBounds()
    {
        return Box2.CenteredAround(Position, Size);
    }

    public override float GetSeabedOffset(Vector2 position, SurfaceContext ctx)
    {
        if (!ctx.Proto.TryIndex(Stencil, out var proto) || proto.Decoded is not { } stencil)
            return 0f;

        var local = (position - Position) / stencil.CellSize;
        var x = local.X + stencil.Width / 2f - 0.5f;
        var y = stencil.Height / 2f - 0.5f - local.Y;

        var x0 = (int) MathF.Floor(x);
        var y0 = (int) MathF.Floor(y);
        var fx = x - x0;
        var fy = y - y0;

        var height = 0f;
        var weight = 0f;
        var holeWeight = 0f;

        for (var dy = 0; dy <= 1; dy++)
        {
            for (var dx = 0; dx <= 1; dx++)
            {
                var w = (dx == 0 ? 1f - fx : fx) * (dy == 0 ? 1f - fy : fy);
                var cell = GetCell(stencil, x0 + dx, y0 + dy);

                if (cell <= SeafloorStencil.Hole)
                {
                    holeWeight += w;
                    continue;
                }

                height += cell * w;
                weight += w;
            }
        }

        if (holeWeight > 0.5f)
            return SeafloorStencil.HoleDepth;

        return weight > 0f ? -height / weight : 0f;
    }

    private static float GetCell(SeafloorStencil stencil, int x, int y)
    {
        if (x < 0 || y < 0 || x >= stencil.Width || y >= stencil.Height)
            return 0f;

        return stencil.Heights[y * stencil.Width + x];
    }
}
