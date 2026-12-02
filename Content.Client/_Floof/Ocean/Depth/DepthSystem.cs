using Content.Shared._Floof.Ocean.Depth;
using Content.Shared.GameTicking;

namespace Content.Client._Floof.Ocean.Depth;

public sealed partial class DepthSystem : SharedDepthSystem
{
    [SubscribeNetworkEvent]
    private void OnRoundRestart(RoundRestartCleanupEvent args)
    {
        ClearTerrains();
    }
}
