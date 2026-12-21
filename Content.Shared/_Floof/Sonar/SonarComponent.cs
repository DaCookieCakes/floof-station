using Robust.Shared.GameStates;
using Robust.Shared.Serialization;

namespace Content.Shared._Floof.Sonar;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class SonarComponent : Component
{
    [DataField, AutoNetworkedField]
    public bool Active;

    [DataField, AutoNetworkedField]
    public float Range = 150f;

    [DataField, AutoNetworkedField]
    public TimeSpan Interval = TimeSpan.FromSeconds(4);

    [DataField, AutoNetworkedField]
    public TimeSpan? FadeTime;

    [DataField, AutoNetworkedField]
    public Color Color = Color.FromHex("#9fe8c8");

    [DataField, AutoNetworkedField]
    public float ContourInterval = 25f;

    [DataField, AutoNetworkedField]
    public int ContourMajor = 2;

    [DataField, AutoNetworkedField]
    public Color ContourHighColor = Color.FromHex("#ff3333");

    [DataField, AutoNetworkedField]
    public Color ContourMidColor = Color.FromHex("#33ccff");

    [DataField, AutoNetworkedField]
    public Color ContourDeepColor = Color.FromHex("#5566ff");

    [DataField, AutoNetworkedField]
    public float ContourColorSpan = 100f;

    [DataField, AutoNetworkedField]
    public float PoiDetectRange = 1000f;

    [DataField, AutoNetworkedField]
    public float PoiLabelRange = 250f;
}

[Serializable, NetSerializable]
public sealed class SonarToggleMessage : BoundUserInterfaceMessage;
