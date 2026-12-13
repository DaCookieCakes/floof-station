using System.Numerics;
using Robust.Shared.Noise;

namespace Content.Shared._Floof.Ocean.Terrain;

public sealed class SeafloorTerrain
{
    private readonly SeafloorTerrainPrototype _proto;
    private readonly FastNoiseLite _noise;
    private readonly float _fadeRadius;

    public SeafloorTerrain(int seed, SeafloorTerrainPrototype proto)
    {
        _proto = proto;
        _fadeRadius = MathF.Max(proto.FadeRadius, 0.01f);

        _noise = new FastNoiseLite(seed);
        _noise.SetNoiseType(FastNoiseLite.NoiseType.OpenSimplex2);
        _noise.SetFractalType(FastNoiseLite.FractalType.FBm);
        _noise.SetFractalOctaves(Math.Max(proto.Octaves, 1));
        _noise.SetFrequency(1f / MathF.Max(proto.Period, 0.01f));
    }

    public float GetOffset(Vector2 position)
    {
        var distance = position.Length();
        var fade = SmoothStep(distance / _fadeRadius);
        var noise = _noise.GetNoise(position.X, position.Y) * _proto.Amplitude;

        return (distance * _proto.Slope + noise) * fade;
    }

    private static float SmoothStep(float x)
    {
        x = Math.Clamp(x, 0f, 1f);
        return x * x * (3f - 2f * x);
    }
}
