using Robust.Shared.Prototypes;

namespace Content.Shared._Floof.Ocean.Terrain;

[Prototype]
public sealed partial class SeafloorStencilPrototype : IPrototype
{
    [IdDataField]
    public string ID { get; private set; } = default!;

    [DataField]
    public float CellSize = 8f;

    [DataField(required: true)]
    public int Width;

    [DataField(required: true)]
    public string Data = string.Empty;

    private SeafloorStencil? _decoded;
    private bool _decodeTried;

    public SeafloorStencil? Decoded
    {
        get
        {
            if (_decodeTried)
                return _decoded;

            _decodeTried = true;
            if (!SeafloorStencil.TryDecode(this, out _decoded, out var error))
                Logger.GetSawmill("seafloor").Error($"Stencil {ID} can't be decoded: {error}");

            return _decoded;
        }
    }
}
