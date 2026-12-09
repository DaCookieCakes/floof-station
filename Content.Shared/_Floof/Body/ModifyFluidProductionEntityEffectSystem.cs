using Content.Shared.Body;
using Content.Shared.EntityEffects;
using Robust.Shared.Prototypes;

namespace Content.Shared._Floof.Body;

/// <summary>
/// Temporarily multiplies the production rate of a body's fluid-producing organs.
/// (<see cref="BodyFluidProducerComponent"/>).
/// </summary>
/// <inheritdoc cref="EntityEffectSystem{T,TEffect}"/>
public sealed partial class ModifyFluidProductionEntityEffectSystem : EntityEffectSystem<BodyComponent, ModifyFluidProduction>
{
    [Dependency] private BodySystem _body = default!;
    [Dependency] private BodyFluidProducerSystem _producer = default!;

    protected override void Effect(Entity<BodyComponent> entity, ref EntityEffectEvent<ModifyFluidProduction> args)
    {
        var categories = args.Effect.Categories;
        var duration = args.Effect.Duration * args.Scale;

        foreach (var organ in _body.EnumerateOrgans<BodyFluidProducerComponent>(entity.AsNullable()))
        {
            if (categories != null
                && (organ.Comp1.Category is not { } category || !categories.Contains(category)))
                continue;

            _producer.SetRateModifier((organ.Owner, organ.Comp2), args.Effect.Modifier, duration);
        }
    }
}

/// <inheritdoc cref="EntityEffect"/>
public sealed partial class ModifyFluidProduction : EntityEffectBase<ModifyFluidProduction>
{
    /// <summary>
    ///     The modifier on the organ's production.
    /// </summary>
    [DataField]
    public float Modifier = 1f;

    /// <summary>
    ///     The organ categories affected.
    ///      Null affects every fluid-producing organ.
    /// </summary>
    [DataField]
    public HashSet<ProtoId<OrganCategoryPrototype>>? Categories;

    /// <summary>
    /// How long the modifier lasts after each application, multiplied by scale.
    /// NOTE: Keep this a bit above the metabolism interval, 
    ///     just so it doesn't flicker off between ticks.
    /// </summary>
    [DataField]
    public TimeSpan Duration = TimeSpan.FromSeconds(5);

    public override string? EntityEffectGuidebookText(IPrototypeManager prototype, IEntitySystemManager entSys)
        => Loc.GetString("entity-effect-guidebook-modify-fluid-production",
            ("chance", Probability),
            ("deltasign", MathF.Sign(Modifier - 1f)),
            ("modifier", Modifier));
}
