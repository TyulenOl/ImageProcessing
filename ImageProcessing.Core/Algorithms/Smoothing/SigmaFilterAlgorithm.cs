using Core.Models;

namespace Core.Algorithms.Smoothing;

public class SigmaFilterAlgorithm : SmoothingAlgorithm
{
    private readonly byte sigma;

    public SigmaFilterAlgorithm(byte sigma, int windowSize = 3) : base(windowSize)
    {
        this.sigma = sigma;
    }

    protected override byte CalculatePixel(int x, int y, ImageData image)
    {
        var pixel = image.GetPixel(x, y);
        var sum = 0;
        var count = 0;

        for (int i = -radius; i <= radius; i++)
        {
            for (int j = -radius; j <= radius; j++)
            {
                if (x + i < 0 || x + i >= image.Width || y + j < 0 || y + j >= image.Height)
                {
                    continue;
                }

                var neighborPixel = image.GetPixel(x + i, y + j);

                var diff = neighborPixel - pixel;
                if (Math.Abs(diff) <= sigma)
                {
                    sum += neighborPixel;
                    count++;
                }
            }
        }

        return (byte) Math.Round((double) sum / count);
    }
}