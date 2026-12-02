using Content.Shared._Floof.Ocean.Terrain.Surfaces;

namespace Content.Shared._Floof.Ocean.Terrain;

[DataDefinition]
public sealed partial class SeafloorPoiEntry
{
    [DataField]
    public int Min = 1;

    [DataField]
    public int Max = 1;

    [DataField]
    public float MinDistance;

    [DataField(required: true)]
    public float MaxDistance;

    [DataField]
    public float Clearance = 100f;

    [DataField(required: true)]
    public SurfaceModifier Surface = default!;

    [DataField]
    public LocId? Label;
}
