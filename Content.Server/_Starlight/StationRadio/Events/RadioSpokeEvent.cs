using Content.Shared._Starlight.Language;
using Content.Shared.Radio;

namespace Content.Server._Starlight.StationRadio.Events;

public sealed class RadioSpokeEvent : EntityEventArgs
{
    public RadioChannelPrototype Channel { get; set; } = null!;
    public EntityUid Source { get; set; }
    public string Message { get; set; } = null!;

    public LanguagePrototype Language = null!;
}
