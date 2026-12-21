using System.Numerics;

namespace Content.Shared._Floof.Occlusion;

[RegisterComponent]
public sealed partial class DirectionalOccluderComponent : Component
{
    [DataField(required: true)]
    public Dictionary<Direction, List<Vector2>> Polygons = new();

    [ViewVariables]
    public Direction? AppliedDirection;
}
