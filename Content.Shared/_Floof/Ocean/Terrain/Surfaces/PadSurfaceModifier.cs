using System.Numerics;
using Robust.Shared.Serialization;

namespace Content.Shared._Floof.Ocean.Terrain.Surfaces;

[Serializable, NetSerializable]
public sealed partial class PadSurfaceModifier : SurfaceModifier
{
    [DataField(required: true)]
    public float Radius { get; private set; }

    [DataField]
    public float Blend { get; private set; } = 32f;

    [ViewVariables]
    public float Depth { get; private set; }

    public override SurfaceModifier Place(Vector2 position, SurfaceContext ctx, System.Random random)
    {
        return new PadSurfaceModifier
        {
            Radius = Radius,
            Blend = Blend,
            Position = position,
            Depth = ctx.Terrain.GetOffset(position),
        };
    }

    public override Box2 GetBounds()
    {
        var extent = Radius + Blend;
        return Box2.CenteredAround(Position, new Vector2(extent * 2f));
    }

    public override float GetOffset(Vector2 position, SurfaceContext ctx)
    {
        var distance = (position - Position).Length();
        if (distance >= Radius + Blend)
            return 0f;

        var t = 1f;
        if (distance > Radius)
        {
            var x = 1f - (distance - Radius) / Blend;
            t = x * x * (3f - 2f * x);
        }

        return (Depth - ctx.Terrain.GetOffset(position)) * t;
    }
}
