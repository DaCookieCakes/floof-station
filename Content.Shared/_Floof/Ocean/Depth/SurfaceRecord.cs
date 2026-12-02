using Content.Shared._Floof.Ocean.Terrain.Surfaces;
using Robust.Shared.Serialization;

namespace Content.Shared._Floof.Ocean.Depth;

[Serializable, NetSerializable]
public sealed class SurfaceRecord(Box2 bounds, SurfaceModifier modifier)
{
    public readonly Box2 Bounds = bounds;
    public readonly SurfaceModifier Modifier = modifier;
}
