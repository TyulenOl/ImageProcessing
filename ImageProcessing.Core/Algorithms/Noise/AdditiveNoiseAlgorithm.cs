using Core.Metrics;
using Core.Models;

namespace Core.Algorithms.Noise;

public sealed class AdditiveNoiseAlgorithm : NoiseAlgorithm
{
    public AdditiveNoiseAlgorithm(double noiseLevel, int? seed = null) : base(noiseLevel, seed)
    {
    }

    protected override void AddNoise(ImageData result, double imageEnergy, double noiseLevel, Random random)
    {
        var pixels = result.Pixels;
        var randomField = new byte[pixels.Length];
        random.NextBytes(randomField);

        var randomFieldEnergy = ImageQualityMetrics.CalculateEnergy(randomField);
        if (randomFieldEnergy == 0)
        {
            return;
        }

        var scale = noiseLevel * imageEnergy / randomFieldEnergy;

        for (int i = 0; i < pixels.Length; i++)
        {
            var value = pixels[i] + scale * randomField[i];
            pixels[i] = (byte) Math.Min(byte.MaxValue, Math.Round(value));
        }
    }
}
