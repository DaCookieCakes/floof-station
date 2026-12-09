using Content.Shared.Maps;
using Content.Shared.Parallax.Biomes.Layers;
using Robust.Shared.Noise;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Floof.Ocean.Terrain;

[Serializable, NetSerializable]
public sealed partial class BiomeCliffLayer : IBiomeWorldLayer
{
    [DataField]
    public List<ProtoId<ContentTileDefinition>> AllowedTiles { get; private set; } = new();

    [DataField]
    public FastNoiseLite Noise { get; private set; } = new(0);

    [DataField]
    public float Threshold { get; private set; } = -1f;

    [DataField]
    public bool Invert { get; private set; }

    [DataField]
    public float CliffHeight = 10f;

    [DataField(required: true)]
    public EntProtoId Side;

    [DataField(required: true)]
    public EntProtoId Corner;

    [DataField(required: true)]
    public EntProtoId SmallCorner;

    public EntProtoId? GetEntity(BiomeCliffShape shape)
    {
        return shape switch
        {
            BiomeCliffShape.Side => Side,
            BiomeCliffShape.Corner => Corner,
            BiomeCliffShape.SmallCorner => SmallCorner,
            _ => (EntProtoId?) null,
        };
    }
}
