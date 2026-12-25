using Content.Shared._Starlight.StationRadio.Components;
using Content.Shared.DeviceLinking.Systems;
using Content.Shared.DeviceLinking.Events;
using Content.Shared.Radio;

namespace Content.Server._Floof.StationRadio;

public sealed partial class StationRadioServerLampSystem : EntitySystem
{
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private DeviceLinkSystem _deviceLink = default!;

    private const string ServerPort = "StationRadioServerPort";

    [SubscribeLocalEvent]
    private void OnMapInit(Entity<StationRadioServerComponent> ent, ref MapInitEvent args)
    {
        SetLamp(ent, LinkCount(ent) > 0);
    }

    [SubscribeLocalEvent]
    private void OnNewLink(Entity<StationRadioServerComponent> ent, ref NewLinkEvent args)
    {
        if (args.Source == ent.Owner && args.SourcePort == ServerPort)
            SetLamp(ent, true);
    }

    [SubscribeLocalEvent]
    private void OnPortDisconnected(Entity<StationRadioServerComponent> ent, ref SourcePortDisconnectedEvent args)
    {
        if (args.Port == ServerPort)
            SetLamp(ent, LinkCount(ent) > 1);
    }

    private int LinkCount(EntityUid uid)
    {
        return _deviceLink.GetLinkedSinks(uid, ServerPort).Count;
    }

    private void SetLamp(EntityUid uid, bool linked)
    {
        _appearance.SetData(uid, RadioDeviceVisuals.Broadcasting, linked);
    }
}
