using Core.Models;

namespace Core.Algorithms.Smoothing;

public class KNearestNeighborsAlgorithm : SmoothingAlgorithm
{
    private readonly int kNeighbors;

    public KNearestNeighborsAlgorithm(int kNeighbors, int windowSize = 3) : base(windowSize)
    {
        if (kNeighbors < 1 || kNeighbors >= windowSize * windowSize)
        {
            throw new ArgumentOutOfRangeException(nameof(kNeighbors));
        }

        this.kNeighbors = kNeighbors;
    }

    protected override byte CalculatePixel(int x, int y, ImageData image)
    {
        var centerPixel = image.GetPixel(x, y);
        var neighbors = GetNeighbors(x, y, radius, image);

        var avg = neighbors
            .Where(pixelData => pixelData.coord != (x, y))
            .Select(pixelData => pixelData.value)
            .OrderBy(pixel => Math.Abs(centerPixel - pixel))
            .Take(kNeighbors)
            .DefaultIfEmpty(centerPixel)
            .Average(pixel => pixel);
        
        return (byte) Math.Round(avg);
    }
}