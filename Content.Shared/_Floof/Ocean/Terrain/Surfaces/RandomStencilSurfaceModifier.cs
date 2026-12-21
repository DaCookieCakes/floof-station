using System.Numerics;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Floof.Ocean.Terrain.Surfaces;

[Serializable, NetSerializable]
public sealed partial class RandomStencilSurfaceModifier : SurfaceModifier
{
    [DataField(required: true)]
    public List<ProtoId<SeafloorStencilPrototype>> Stencils { get; private set; } = new();

    public override SurfaceModifier Place(Vector2 position, SurfaceContext ctx, System.Random random)
    {
        var stencil = Stencils[random.Next(Stencils.Count)];
        return new StencilSurfaceModifier(stencil).Place(position, ctx, random);
    }

    public override Box2 GetBounds()
    {
        return default;
    }
}
