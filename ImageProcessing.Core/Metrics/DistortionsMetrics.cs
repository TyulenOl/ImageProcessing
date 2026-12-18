using Core.Models;

namespace Core.Metrics;

public static class DistortionsMetrics
{
    public static double CalculateRelativeSquaredError(ImageData original, ImageData processed)
    {
        if (original.Width != processed.Width ||
            original.Height != processed.Height)
        {
            throw new ArgumentException("Image dimensions must match.");
        }
        
        var energy = ImageQualityMetrics.CalculateEnergy(original);
        if (energy == 0)
        {
            throw new ArgumentException("Image energy must be greater than zero.");
        }

        var sum = 0d;
        for (int x = 0; x < original.Width; x++)
        {
            for (int y = 0; y < original.Height; y++)
            {
                var originPixel = original.GetPixel(x, y);
                var processedPixel = processed.GetPixel(x, y);
                var diff = processedPixel - originPixel;

                sum += diff * diff;
            }
        }

        return sum / energy;
    }
}