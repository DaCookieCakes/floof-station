using Content.Shared._Floof.Spawners;
using Robust.Shared.Map;

namespace Content.Server._Floof.Spawners;

public sealed partial class EntityLayoutSpawnerSystem : EntitySystem
{
    [SubscribeLocalEvent]
    private void OnMapInit(Entity<EntityLayoutSpawnerComponent> ent, ref MapInitEvent args)
    {
        var xform = Transform(ent);
        if (xform.GridUid is not { } grid)
        {
            QueueDel(ent);
            return;
        }

        var rotation = xform.LocalRotation.GetCardinalDir().ToAngle();
        var center = xform.Coordinates.Position;

        foreach (var entry in ent.Comp.Entities)
        {
            var position = center + rotation.RotateVec(entry.Offset);
            var spawned = Spawn(entry.Id, new EntityCoordinates(grid, position));
            Transform(spawned).LocalRotation = rotation + entry.Rotation;
        }

        QueueDel(ent);
    }
}
