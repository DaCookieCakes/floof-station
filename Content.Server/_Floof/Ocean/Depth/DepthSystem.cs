using Content.Server._Floof.MapLayer.Setup;
using Content.Shared.GameTicking;
using Content.Shared._Floof.MapLayer;
using Content.Shared._Floof.Ocean.Depth;

namespace Content.Server._Floof.Ocean.Depth;

public sealed partial class DepthSystem : SharedDepthSystem
{
    [Dependency] private GameTicker _ticker = default!;
    [Dependency] private SharedMapLayerSystem _layers = default!;

    private readonly List<(EntityUid Map, float Z)> _stackLayers = new();

    [SubscribeLocalEvent]
    private void OnVariationStartup(Entity<DepthVariationComponent> ent, ref ComponentStartup args)
    {
        SetSeed(ent, _ticker.RoundId);
    }

    [SubscribeLocalEvent]
    private void OnLinkStackSetup(Entity<DepthLinkComponent> ent, ref MapLayerStackSetupEvent args)
    {
        _layers.GetLayers(args.Stack, _stackLayers, true);
        foreach (var (map, z) in _stackLayers)
        {
            if (map == ent.Owner || !MathHelper.CloseTo(z, ent.Comp.Z))
                continue;

            SetLinkLayer(ent, map);
            return;
        }

        Log.Error($"{ToPrettyString(ent)} links to Z {ent.Comp.Z}, but its stack has no layer there");
    }

    [SubscribeLocalEvent]
    private void OnRoundRestart(RoundRestartCleanupEvent args)
    {
        ClearTerrains();
    }
}
