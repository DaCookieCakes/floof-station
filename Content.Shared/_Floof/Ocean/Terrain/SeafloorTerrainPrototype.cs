using Robust.Shared.Prototypes;

namespace Content.Shared._Floof.Ocean.Terrain;

[Prototype]
public sealed partial class SeafloorTerrainPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField]
    public float Slope = 0.2f;

    [DataField]
    public float FadeRadius = 150f;

    [DataField]
    public float Amplitude = 40f;

    [DataField]
    public float Period = 400f;

    [DataField]
    public int Octaves = 3;

    [DataField]
    public List<SeafloorPoiEntry> Pois = new();
}
