using Content.Server._Starlight.StationRadio.Systems;
using Content.Shared._Floof.StationRadio;
using Content.Shared._Starlight.StationRadio.Components;
using Content.Shared.Radio;

namespace Content.Server._Floof.StationRadio;

public sealed partial class BroadcastMicrophoneSystem : EntitySystem
{
    [Dependency] private StationRadioReceiverSystem _stationRadio = default!;
    [Dependency] private StationRadioServerSystem _server = default!;

    [SubscribeLocalEvent]
    private void OnRadioSendAttempt(Entity<BroadcastMicrophoneComponent> ent, ref RadioSendAttemptEvent args)
    {
        if (!_stationRadio.TryGetLinkedPoweredServer(ent, out var server)
            || !TryComp<StationRadioServerComponent>(server, out var comp)
            || _server.IsMicrophoneMuted(comp)
            || comp.VoiceGain <= 0f)
        {
            args.Cancelled = true;
        }
    }
}
