using Core.Models;

namespace Core.Algorithms.Noise;

public sealed class ImpulseNoiseAlgorithm : NoiseAlgorithm
{
    private readonly double meanImpulse;
    private readonly ImpulseNoiseType type;
    private readonly ImpulseNoiseMode mode;

    public ImpulseNoiseAlgorithm(
        double noiseLevel,
        double meanImpulse = 128,
        ImpulseNoiseType type = ImpulseNoiseType.Pepper,
        ImpulseNoiseMode mode = ImpulseNoiseMode.Point,
        int? seed = null
    )
        : base(noiseLevel, seed)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type));
        }

        if (!Enum.IsDefined(mode))
        {
            throw new ArgumentOutOfRangeException(nameof(mode));
        }

        this.type = type;
        this.mode = mode;
        this.meanImpulse = meanImpulse;
    }

    protected override void AddNoise(ImageData image, double imageEnergy, double noiseLevel, Random random)
    {
        var pixels = image.Pixels;
        var occupied = new bool[pixels.Length];

        var targetEnergy = imageEnergy * noiseLevel;
        double currentEnergy = 0;

        var failedAttempts = 0;
        var maxAttempts = pixels.Length;

        while (currentEnergy < targetEnergy && failedAttempts < maxAttempts)
        {
            failedAttempts++;
            
            var noiseLength = mode == ImpulseNoiseMode.Point 
                ? 1 
                : random.Next(2, 6);

            var randX = random.Next(image.Width - noiseLength + 1);
            var randY = random.Next(image.Height);

            var start = randY * image.Width + randX;
            if (IsOccupied(occupied, start, noiseLength))
            {
                continue;
            }

            var value = GetImpulseValue(image.GetPixel(randX, randY));
            var segment = pixels.AsSpan(start, noiseLength);
            var change = GetImpulseEnergy(segment, value);

            if (change == 0 || currentEnergy + change > targetEnergy)
            {
                continue;
            }
            
            segment.Fill(value);
            occupied.AsSpan(start, noiseLength).Fill(true);

            currentEnergy += change;
            failedAttempts = 0;
        }
    }

    private bool IsOccupied(bool[] occupied, int start, int length)
    {
        for (var i = start; i < start + length; i++)
        {
            if (occupied[i])
            {
                return true;
            }
        }

        return false;
    }
    
    private byte GetImpulseValue(byte firstPixel) => type switch
    {
        ImpulseNoiseType.Salt => byte.MaxValue,
        ImpulseNoiseType.Pepper => byte.MinValue,
        ImpulseNoiseType.SaltAndPepper => firstPixel < meanImpulse ? byte.MaxValue : byte.MinValue,
        _ => throw new InvalidOperationException()
    };

    private double GetImpulseEnergy(ReadOnlySpan<byte> segment, byte value)
    {
        if (type == ImpulseNoiseType.SaltAndPepper)
        {
            return segment.Length * meanImpulse * meanImpulse;
        }

        var energy = 0;
        foreach (var pixel in segment)
        {
            var difference = value - pixel;
            energy += difference * difference;
        }

        return energy;
    }
}