using System.Diagnostics;
using Core.Algorithms;
using Core.Models;

namespace Core.Metrics;

public class PerformanceMetrics
{
    public static double CalculateProcessingTime(
        IImageProcessingAlgorithm algorithm,
        ImageData image,
        int iterations = 5)
    {
        if (iterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(iterations));
        }

        algorithm.Process(image);

        var timer = Stopwatch.StartNew();

        for (int i = 0; i < iterations; i++)
        {
            algorithm.Process(image);
        }

        timer.Stop();
        var avgTimeInMicroseconds = timer.Elapsed.TotalMilliseconds * 1000 / iterations;
        return avgTimeInMicroseconds / (image.Height * image.Width);
    }
}