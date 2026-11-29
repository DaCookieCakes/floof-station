using Robust.Shared.Prototypes;
using Robust.Shared.Random;

namespace Content.Shared._Coyote.SniffAndSmell;

/// <summary>
/// This defines a discrete scent that can be detected.
/// </summary>
public sealed class Scent(ProtoId<ScentPrototype> scentProto, string scentGuid)
{
    /// <summary>
    /// The proto for this scent
    /// </summary>
    public ProtoId<ScentPrototype> ScentProto = scentProto;

    /// <summary>
    /// The unique-ish ID for this scent instance
    /// </summary>
    public string ScentInstanceId = scentGuid;
}
