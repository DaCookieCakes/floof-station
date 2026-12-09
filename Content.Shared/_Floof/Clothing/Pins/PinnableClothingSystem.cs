using Content.Shared.Examine;
using Content.Shared.Hands.EntitySystems;
using Content.Shared.Inventory.Events;
using Content.Shared.Item;
using Content.Shared.Verbs;
using Robust.Shared.Containers;

namespace Content.Shared._Floof.Clothing.Pins;

public sealed partial class PinnableClothingSystem : EntitySystem
{
    [Dependency] private SharedContainerSystem _container = default!;
    [Dependency] private SharedHandsSystem _hands = default!;
    [Dependency] private SharedItemSystem _item = default!;
    [Dependency] private SharedTransformSystem _transform = default!;

    [SubscribeLocalEvent]
    private void OnInit(Entity<PinnableClothingComponent> ent, ref ComponentInit args)
    {
        ent.Comp.Slot = _container.EnsureContainer<ContainerSlot>(ent, PinnableClothingComponent.ContainerId);
    }

    [SubscribeLocalEvent]
    private void OnGetAttachVerb(Entity<PinComponent> ent, ref GetVerbsEvent<UtilityVerb> args)
    {
        if (!args.CanAccess || !args.CanInteract
            || !TryComp<PinnableClothingComponent>(args.Target, out var pinnable)
            || pinnable.Slot.ContainedEntity != null)
            return;

        var user = args.User;
        args.Verbs.Add(new UtilityVerb
        {
            Text = Loc.GetString("pinnable-clothing-attach-verb"),
            IconEntity = GetNetEntity(ent),
            Act = () => _hands.TryDropIntoContainer(user, ent, pinnable.Slot),
        });
    }

    [SubscribeLocalEvent]
    private void OnGetRemoveVerb(Entity<PinnableClothingComponent> ent, ref GetVerbsEvent<InteractionVerb> args)
    {
        if (!args.CanAccess || !args.CanInteract || args.Hands == null
            || ent.Comp.Slot.ContainedEntity is not { } pin)
            return;

        var user = args.User;
        args.Verbs.Add(new InteractionVerb
        {
            Text = Loc.GetString("pinnable-clothing-remove-verb"),
            IconEntity = GetNetEntity(pin),
            Act = () =>
            {
                if (_container.Remove(pin, ent.Comp.Slot))
                    _hands.PickupOrDrop(user, pin);
            },
        });
    }

    [SubscribeLocalEvent]
    private void OnUnequipped(Entity<PinnableClothingComponent> ent, ref GotUnequippedEvent args)
    {
        if (ent.Comp.Slot.ContainedEntity is not { } pin
            || TerminatingOrDeleted(ent) || TerminatingOrDeleted(args.EquipTarget))
            return;

        if (_container.Remove(pin, ent.Comp.Slot))
            _transform.DropNextTo(pin, args.EquipTarget);
    }

    [SubscribeLocalEvent]
    private void OnExamined(Entity<PinnableClothingComponent> ent, ref ExaminedEvent args)
    {
        if (ent.Comp.Slot.ContainedEntity is { } pin)
            args.PushMarkup(Loc.GetString("pinnable-clothing-examine", ("pin", pin)));
    }

    [SubscribeLocalEvent]
    private void OnInserted(Entity<PinnableClothingComponent> ent, ref EntInsertedIntoContainerMessage args)
    {
        if (args.Container == ent.Comp.Slot)
            _item.VisualsChanged(ent);
    }

    [SubscribeLocalEvent]
    private void OnRemoved(Entity<PinnableClothingComponent> ent, ref EntRemovedFromContainerMessage args)
    {
        if (args.Container == ent.Comp.Slot)
            _item.VisualsChanged(ent);
    }
}
