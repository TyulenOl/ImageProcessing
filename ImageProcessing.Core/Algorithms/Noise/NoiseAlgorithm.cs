using Core.Metrics;
using Core.Models;

namespace Core.Algorithms.Noise;

/// <summary>
/// Noise level is relative to the original image energy. Quantization, saturation
/// and whole impulses can limit the attainable level. A seed reproduces the same field on each call.
/// </summary>
public abstract class NoiseAlgorithm : IImageProcessingAlgorithm
{
    private readonly double noiseLevel;
    private readonly int? seed;

    protected NoiseAlgorithm(double noiseLevel, int? seed)
    {
        if (!double.IsFinite(noiseLevel) || noiseLevel < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(noiseLevel), "Noise level must be finite and non-negative.");
        }

        this.noiseLevel = noiseLevel;
        this.seed = seed;
    }

    public ImageData Process(ImageData image)
    {
        ArgumentNullException.ThrowIfNull(image);
        var pixels = image.Pixels.ToArray();
        var result = new ImageData(image.Height, image.Width, pixels);
        if (noiseLevel == 0)
        {
            return result;
        }

        var energy = ImageQualityMetrics.CalculateEnergy(image);
        if (energy == 0)
        {
            throw new ArgumentException("The noise level is undefined for an all-black image.", nameof(image));
        }

        var random = seed.HasValue ? new Random(seed.Value) : Random.Shared;
        AddNoise(result, energy, noiseLevel, random);
        return result;
    }

    protected abstract void AddNoise(ImageData result, double imageEnergy, double noiseLevel, Random random);
}
