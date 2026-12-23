using Content.Shared.Chemistry.Reagent;
using Robust.Shared.GameStates;

namespace Content.Shared.Medical.Healing;

/// <summary>
/// Makes a <see cref="HealingComponent"/> consume reagents instead of being deleted.
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class HealingSolutionDrainComponent : Component
{
    /// <summary>
    /// The name of the solution to drain from.
    /// </summary>
    [DataField, AutoNetworkedField]
    public string Solution = "injector";

    /// <summary>
    /// The reagents removed from the solution.
    /// </summary>
    [DataField(required: true), AutoNetworkedField]
    public List<ReagentQuantity> Reagents = new();
}
