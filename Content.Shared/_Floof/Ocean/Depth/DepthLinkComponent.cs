using Robust.Shared.GameStates;

namespace Content.Shared._Floof.Ocean.Depth;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(SharedDepthSystem))]
public sealed partial class DepthLinkComponent : Component
{
    [DataField(required: true)]
    public float Z;

    [DataField, AutoNetworkedField]
    public float Offset;

    [ViewVariables(VVAccess.ReadOnly), AutoNetworkedField]
    public EntityUid? Layer;
}
