using System.Numerics;
using Robust.Shared.Prototypes;

namespace Content.Shared._Floof.Spawners;

[RegisterComponent]
public sealed partial class EntityLayoutSpawnerComponent : Component
{
    [DataField(required: true)]
    public List<EntityLayoutEntry> Entities = new();
}

[DataDefinition]
public sealed partial class EntityLayoutEntry
{
    [DataField(required: true)]
    public EntProtoId Id;

    [DataField]
    public Vector2 Offset;

    [DataField]
    public Angle Rotation;
}
