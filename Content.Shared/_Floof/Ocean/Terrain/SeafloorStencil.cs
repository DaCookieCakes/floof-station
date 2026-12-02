using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;

namespace Content.Shared._Floof.Ocean.Terrain;

public sealed class SeafloorStencil
{
    public const float Hole = -1000f;
    public const float HoleDepth = 100f;

    public readonly int Width;
    public readonly int Height;
    public readonly float CellSize;
    public readonly float[] Heights;

    private SeafloorStencil(int width, int height, float cellSize, float[] heights)
    {
        Width = width;
        Height = height;
        CellSize = cellSize;
        Heights = heights;
    }

    public static bool TryDecode(SeafloorStencilPrototype proto,
        [NotNullWhen(true)] out SeafloorStencil? stencil,
        [NotNullWhen(false)] out string? error)
    {
        stencil = null;

        if (proto.Width <= 0 || proto.CellSize <= 0f)
        {
            error = $"width {proto.Width} and cellSize {proto.CellSize} must be positive";
            return false;
        }

        var bytes = new byte[proto.Data.Length * 3 / 4];
        if (!Convert.TryFromBase64String(proto.Data, bytes, out var length))
        {
            error = "data is not valid base64";
            return false;
        }

        var row = proto.Width * 2;
        if (length == 0 || length % row != 0)
        {
            error = $"data is {length} bytes, not a multiple of width × 2 ({row})";
            return false;
        }

        var heights = new float[length / 2];
        for (var i = 0; i < heights.Length; i++)
        {
            var value = HalfToSingle(BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(i * 2)));
            if (!float.IsFinite(value))
            {
                error = $"cell {i} is not a finite number";
                return false;
            }

            heights[i] = value;
        }

        stencil = new SeafloorStencil(proto.Width, heights.Length / proto.Width, proto.CellSize, heights);
        error = null;
        return true;
    }

    private static float HalfToSingle(ushort bits)
    {
        var sign = (bits & 0x8000) << 16;
        var exponent = (bits >> 10) & 0x1F;
        var mantissa = bits & 0x3FF;

        if (exponent == 0x1F)
            return mantissa == 0 ? (sign != 0 ? float.NegativeInfinity : float.PositiveInfinity) : float.NaN;

        if (exponent == 0)
        {
            var subnormal = mantissa * (1f / 16777216f);
            return sign != 0 ? -subnormal : subnormal;
        }

        return BitConverter.Int32BitsToSingle(sign | ((exponent + 112) << 23) | (mantissa << 13));
    }
}
