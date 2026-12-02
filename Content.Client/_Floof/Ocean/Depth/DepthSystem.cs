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

    [SubscribeLocalEvent]
    private void OnVariationState(Entity<DepthVariationComponent> ent, ref AfterAutoHandleStateEvent args)
    {
        var area = new Box2();
        foreach (var record in ent.Comp.Surfaces)
        {
            area = area.IsEmpty() ? record.Bounds : area.Union(record.Bounds);
        }

        var ev = new SurfacesChangedEvent(ent, area);
        RaiseLocalEvent(ref ev);
    }
}
