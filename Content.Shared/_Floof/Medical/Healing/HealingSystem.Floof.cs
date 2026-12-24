namespace Content.Shared.Medical.Healing;

/// <summary>
/// Server-side code handling <see cref="HealingSolutionDrainComponent"/>.
/// </summary>
public sealed partial class HealingSystem
{
    private bool HasEnoughDrainReagents(EntityUid healing, HealingSolutionDrainComponent? drain = null)
    {
        if (!Resolve(healing, ref drain, false))
            return true;

        if (!_solutionContainerSystem.TryGetSolution(healing, drain.Solution, out _, out var solution))
            return false;

        foreach (var reagent in drain.Reagents)
        {
            if (solution.GetReagentQuantity(reagent.Reagent) < reagent.Quantity)
                return false;
        }

        return true;
    }

    private bool CanUseDrainHealing(EntityUid healing, EntityUid user)
    {
        if (HasEnoughDrainReagents(healing))
            return true;

        _popupSystem.PopupEntity(Loc.GetString("medical-item-solution-empty", ("item", healing)), healing, user);
        return false;
    }

    private bool TryDrainHealingSolution(EntityUid healing, ref bool dontRepeat)
    {
        if (!TryComp<HealingSolutionDrainComponent>(healing, out var drain))
            return false;

        if (_solutionContainerSystem.TryGetSolution(healing, drain.Solution, out var solutionEnt, out _))
        {
            foreach (var reagent in drain.Reagents)
                _solutionContainerSystem.RemoveReagent(solutionEnt.Value, reagent);
        }

        if (!HasEnoughDrainReagents(healing, drain))
            dontRepeat = true;

        return true;
    }
}
