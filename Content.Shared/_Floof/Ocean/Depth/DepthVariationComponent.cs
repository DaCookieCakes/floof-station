using Content.Shared._Floof.Ocean.Terrain;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;

namespace Content.Shared._Floof.Ocean.Depth;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState(true)]
[Access(typeof(SharedDepthSystem))]
public sealed partial class DepthVariationComponent : Component
{
    [ViewVariables(VVAccess.ReadOnly), AutoNetworkedField]
    public int Seed;

    [DataField(required: true), AutoNetworkedField]
    public ProtoId<SeafloorTerrainPrototype> Terrain;

    [ViewVariables(VVAccess.ReadOnly), AutoNetworkedField]
    public List<SurfaceRecord> Surfaces = new();
}
