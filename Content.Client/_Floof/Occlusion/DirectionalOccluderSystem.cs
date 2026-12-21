using System.Numerics;
using Content.Shared._Floof.Occlusion;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Client.Utility;
using Robust.Shared.Graphics.RSI;

namespace Content.Client._Floof.Occlusion;

public sealed partial class DirectionalOccluderSystem : EntitySystem
{
    [Dependency] private IEyeManager _eye = default!;
    [Dependency] private OccluderSystem _occluder = default!;
    [Dependency] private SharedTransformSystem _transform = default!;

    public override void FrameUpdate(float frameTime)
    {
        var eyeRotation = _eye.CurrentEye.Rotation;
        var query = EntityQueryEnumerator<DirectionalOccluderComponent, OccluderComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var comp, out var occluder, out var xform))
        {
            var angle = (_transform.GetWorldRotation(xform) + eyeRotation).Reduced().FlipPositive();
            var dir = SpriteComponent.Layer.GetDirection(RsiDirectionType.Dir4, angle).Convert();
            if (comp.AppliedDirection == dir)
                continue;

            comp.AppliedDirection = dir;
            if (!comp.Polygons.TryGetValue(dir, out var polygon))
                continue;

            var inverse = -dir.ToAngle();
            var local = new Vector2[polygon.Count];
            for (var i = 0; i < polygon.Count; i++)
            {
                local[i] = inverse.RotateVec(polygon[i]);
            }

            _occluder.SetPolygon(uid, local, occluder);
        }
    }
}
