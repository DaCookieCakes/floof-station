using System.Numerics;
using Robust.Shared.Serialization;

namespace Content.Shared._Floof.Ocean.Terrain.Surfaces;

[ImplicitDataDefinitionForInheritors, Serializable, NetSerializable]
public abstract partial class SurfaceModifier
{
    [ViewVariables]
    public Vector2 Position { get; protected set; }

    public abstract SurfaceModifier Place(Vector2 position, SurfaceContext ctx, System.Random random);

    public abstract Box2 GetBounds();

    public virtual float GetOffset(Vector2 position, SurfaceContext ctx)
    {
        return 0f;
    }

    public virtual float GetSeabedOffset(Vector2 position, SurfaceContext ctx)
    {
        return 0f;
    }
}
