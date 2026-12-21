using Content.Shared._Coyote.SniffAndSmell;
using Robust.Shared.Prototypes;

namespace Content.Shared._Floof.Traits.Effects;

public sealed partial class AddScentsEffect : BaseTraitEffect
{
    [DataField(required: true)]
    public List<ProtoId<ScentPrototype>> Scents = new();

    public override void Apply(TraitEffectContext ctx)
    {
        var scentSystem = ctx.EntMan.System<ScentSystem>();
        var scent = ctx.EntMan.EnsureComponent<ScentComponent>(ctx.Player);

        foreach (var proto in Scents)
            scentSystem.AddScentPrototype(scent, proto);
    }
}
