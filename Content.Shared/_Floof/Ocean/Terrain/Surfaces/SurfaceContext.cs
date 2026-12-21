using Robust.Shared.Prototypes;

namespace Content.Shared._Floof.Ocean.Terrain.Surfaces;

public sealed class SurfaceContext(IPrototypeManager proto, SeafloorTerrain terrain)
{
    public readonly IPrototypeManager Proto = proto;
    public readonly SeafloorTerrain Terrain = terrain;
}
