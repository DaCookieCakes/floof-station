using System.Numerics;
using Robust.Client.Graphics;
using Robust.Shared.Graphics;
using SixLabors.ImageSharp.PixelFormats;

namespace Content.Client._Floof.Sonar;

public sealed class SonarDepthMap : IDisposable
{
    public const int ChunkSize = 16;
    public const int Chunks = 16;
    public const float Scale = 64f;

    private const int Size = ChunkSize * Chunks;

    private readonly OwnedTexture _texture;
    private readonly Vector2i?[] _slots = new Vector2i?[Chunks * Chunks];
    private readonly Rgba32[] _buffer = new Rgba32[ChunkSize * ChunkSize];

    public Texture Texture => _texture;

    public float Cell { get; private set; }

    public SonarDepthMap(IClyde clyde, float cell)
    {
        Cell = cell;
        _texture = clyde.CreateBlankTexture<Rgba32>(new Vector2i(Size, Size), "sonar-depth", new TextureLoadParameters
        {
            SampleParameters = new TextureSampleParameters
            {
                Filter = false,
                WrapMode = TextureWrapMode.Repeat,
            },
            Srgb = false,
        });
    }

    public void SetCell(float cell)
    {
        if (Cell == cell)
            return;

        Cell = cell;
        Invalidate();
    }

    public void Invalidate()
    {
        Array.Clear(_slots);
    }

    public void Update(Box2 area, Func<Vector2, float?> sample)
    {
        var chunk = Cell * ChunkSize;
        var bottomLeft = (area.BottomLeft / chunk).Floored();
        var topRight = (area.TopRight / chunk).Floored();

        for (var y = bottomLeft.Y; y <= topRight.Y; y++)
        {
            for (var x = bottomLeft.X; x <= topRight.X; x++)
            {
                var index = new Vector2i(x, y);
                var slot = Wrap(x) + Wrap(y) * Chunks;
                if (_slots[slot] == index)
                    continue;

                _slots[slot] = index;
                Fill(index, sample);
            }
        }
    }

    private void Fill(Vector2i chunk, Func<Vector2, float?> sample)
    {
        for (var j = 0; j < ChunkSize; j++)
        {
            for (var i = 0; i < ChunkSize; i++)
            {
                var position = new Vector2(chunk.X * ChunkSize + i, chunk.Y * ChunkSize + j) * Cell;
                _buffer[(ChunkSize - 1 - j) * ChunkSize + i] = Encode(sample(position));
            }
        }

        var topLeft = new Vector2i(Wrap(chunk.X) * ChunkSize, (Chunks - 1 - Wrap(chunk.Y)) * ChunkSize);
        _texture.SetSubImage<Rgba32>(topLeft, new Vector2i(ChunkSize, ChunkSize), _buffer);
    }

    private static Rgba32 Encode(float? depth)
    {
        if (depth is not { } value)
            return default;

        var encoded = (uint) Math.Clamp(value * Scale, 0f, 16777215f);
        return new Rgba32((byte) (encoded >> 16), (byte) (encoded >> 8), (byte) encoded, 255);
    }

    private static int Wrap(int value)
    {
        return (value % Chunks + Chunks) % Chunks;
    }

    public void Dispose()
    {
        _texture.Dispose();
    }
}
