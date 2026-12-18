using Core.Models;

namespace Core.Algorithms.Smoothing;

public class MostHomogeneousRegionAlgorithm : SmoothingAlgorithm
{
    public MostHomogeneousRegionAlgorithm() : base(5)
    {
    }

    protected override byte CalculatePixel(int x, int y, ImageData image)
    {
        var centralPixel = image.GetPixel(x, y);
        double minAvg = centralPixel;
        var minSum = int.MaxValue;

        var centerNeighbours = GetNeighbors(x, y, 1, image);

        foreach (var ((nx, ny), _) in centerNeighbours)
        {
            var neighbours = GetNeighbors(nx, ny, 1, image);

            if (neighbours.Count < 9)
            {
                continue;
            }
            
            var sum = neighbours.Sum(pixelData => Math.Abs(centralPixel - pixelData.value));

            if (sum < minSum)
            {
                minSum = sum;
                minAvg = neighbours.Average(pixelData => pixelData.value);
            }
        }

        return (byte) Math.Round(minAvg);
    }
}