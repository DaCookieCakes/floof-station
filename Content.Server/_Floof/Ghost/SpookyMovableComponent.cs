using Content.Shared.Ghost.Components;

namespace Content.Server._Floof.Ghost;

[RegisterComponent, Access(typeof(SpookyMovableSystem))]
public sealed partial class SpookyMovableComponent : Component
{
    [DataField]
    public float PushSpeed = 2f;

    [DataField]
    public GhostBooIntensity Intensity = GhostBooIntensity.Subtle;
}
