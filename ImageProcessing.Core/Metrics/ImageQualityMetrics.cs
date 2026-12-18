using Core.Models;

namespace Core.Metrics;

public static class ImageQualityMetrics
{
    public static long CalculateEnergy(ImageData image)
    {
        ArgumentNullException.ThrowIfNull(image);
        return CalculateEnergy(image.Pixels.AsSpan(0, checked(image.Width * image.Height)));
    }

    internal static long CalculateEnergy(ReadOnlySpan<byte> pixels)
    {
        long energy = 0;
        foreach (var pixel in pixels)
        {
            energy += pixel * pixel;
        }

        return energy;
    }
}
