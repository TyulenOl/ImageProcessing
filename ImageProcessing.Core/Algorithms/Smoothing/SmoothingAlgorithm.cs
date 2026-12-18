using Core.Models;

namespace Core.Algorithms.Smoothing;

public abstract class SmoothingAlgorithm : IImageProcessingAlgorithm
{
    protected readonly int windowSize;
    protected readonly int radius;

    protected SmoothingAlgorithm(int windowSize)
    {
        if (windowSize < 3 || windowSize % 2 == 0)
        {
            throw new ArgumentException(
                "Window size must be odd and greater than or equal to 3."
            );
        }
        
        this.windowSize = windowSize;
        radius = windowSize / 2;
    }

    protected abstract byte CalculatePixel(int x, int y, ImageData image);

    public ImageData Process(ImageData image)
    {
        var resultImage = new ImageData(image.Height, image.Width);
        
        for (int x = 0; x < image.Width; x++)
        {
            for (int y = 0; y < image.Height; y++)
            {
                var value = CalculatePixel(x, y, image);
                resultImage.SetPixel(x, y, value);
            }
        }

        return resultImage;
    }

    protected List<((int x, int y) coord, byte value)> GetNeighbors(int x, int y, int neighborsRadius, ImageData image)
    {
        var neighbors = new List<((int x, int y) coord, byte value)>();

        for (int dx = -neighborsRadius; dx <= neighborsRadius; dx++)
        {
            for (int dy = -neighborsRadius; dy <= neighborsRadius; dy++)
            {
                var currX = x + dx;
                var currY = y + dy;
                if (currX >= 0 && currX < image.Width &&
                    currY >= 0 && currY < image.Height)
                {
                    neighbors.Add(((currX, currY), image.GetPixel(currX, currY)));
                }
            }
        }

        return neighbors;
    }
}