using Content.Server.Ghost;
using Content.Shared.Buckle.Components;
using Robust.Shared.Physics.Systems;
using Robust.Shared.Random;

namespace Content.Server._Floof.Ghost;

public sealed partial class SpookyMovableSystem : EntitySystem
{
    [Dependency] private IRobustRandom _random = default!;
    [Dependency] private SharedPhysicsSystem _physics = default!;
    [Dependency] private SharedTransformSystem _transform = default!;

    [SubscribeLocalEvent]
    private void OnBoo(Entity<SpookyMovableComponent> ent, ref GhostBooEvent args)
    {
        if (args.Handled || args.AllowedIntensity < ent.Comp.Intensity)
            return;

        var xform = Transform(ent);
        if (xform.Anchored)
            return;

        if (TryComp<StrapComponent>(ent, out var strap) && strap.BuckledEntities.Count > 0)
            return;

        var turn = Angle.FromDegrees(90 * _random.Next(1, 4));
        _transform.SetLocalRotation(ent, xform.LocalRotation + turn, xform);
        _physics.SetLinearVelocity(ent, _random.NextAngle().ToVec() * ent.Comp.PushSpeed);

        args.SetResponseIntensity(ent.Comp.Intensity);
    }
}
