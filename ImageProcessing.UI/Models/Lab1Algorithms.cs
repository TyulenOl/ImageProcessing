using System;
using System.Collections.Generic;
using Core.Algorithms.Contrast;
using Core.Algorithms.Histogram;

namespace SIOVI.Models;

public static class Lab1Algorithms
{
    public static IReadOnlyList<AlgorithmDefinition> CreateAll() => new[]
    {
        CreateLinearContrast(),
        CreateInvertedContrast(),
        CreateBrightnessSlicing(),
        CreateUniformHistogram(),
        CreateExponentialHistogram(),
        CreateRayleighHistogram(),
        CreatePowerHistogram(),
        CreateHyperbolicHistogram()
    };

    private static AlgorithmDefinition CreateLinearContrast()
    {
        var min = new NumericParameter("Минимальная яркость", "0", 0, 255);
        var max = new NumericParameter("Максимальная яркость", "255", 0, 255);

        return new AlgorithmDefinition(
            "Линейное контрастное масштабирование",
            () =>
            {
                var (low, high) = ReadRange(min, max);
                return new LinearContrastAlgorithm(low, high);
            },
            min, max
        );
    }

    private static AlgorithmDefinition CreateInvertedContrast()
    {
        return new AlgorithmDefinition(
            "Инвертированное контрастное масштабирование",
            () => new InvertedContrastAlgorithm()
        );
    }

    private static AlgorithmDefinition CreateBrightnessSlicing()
    {
        var min = new NumericParameter("Минимальная яркость", "0", 0, 255);
        var max = new NumericParameter("Максимальная яркость", "255", 0, 255);
        var outside = new NumericParameter("Яркость вне диапазона", "0", 0, 255);

        return new AlgorithmDefinition(
            "Яркостной срез",
            () =>
            {
                var (low, high) = ReadRange(min, max);
                return new BrightnessSlicingAlgorithm(low, high, outside.ReadByte());
            },
            min, max, outside
        );
    }

    private static AlgorithmDefinition CreateUniformHistogram()
    {
        var min = new NumericParameter("Минимальная интенсивность", "0", 0, 255);
        var max = new NumericParameter("Максимальная интенсивность", "255", 0, 255);

        return new AlgorithmDefinition(
            "Равномерная гистограмма",
            () =>
            {
                var (low, high) = ReadRange(min, max);
                return new UniformHistogramAlgorithm(low, high);
            },
            min, max
        );
    }

    private static AlgorithmDefinition CreateExponentialHistogram()
    {
        var min = new NumericParameter("Минимальная интенсивность", "0", 0, 255);
        var alpha = new NumericParameter("Коэффициент «альфа»", "0.05", hint : "Число больше 0");

        return new AlgorithmDefinition(
            "Экспоненциальная гистограмма",
            () =>
            {
                var value = ReadAlpha(alpha);
                if (!double.IsFinite(1 / value))
                {
                    throw new ArgumentException("Коэффициент «альфа» слишком мал для вычисления.");
                }

                return new ExponentialHistogramAlgorithm(min.ReadByte(), value);
            },
            min, alpha
        );
    }

    private static AlgorithmDefinition CreateRayleighHistogram()
    {
        var min = new NumericParameter("Минимальная интенсивность", "0", 0, 255);
        var alpha = new NumericParameter("Коэффициент «альфа»", "50", hint : "Число больше 0");

        return new AlgorithmDefinition(
            "Гистограмма Релея",
            () =>
            {
                var value = ReadAlpha(alpha);
                if (value * value == 0 || !double.IsFinite(2 * value * value))
                {
                    throw new ArgumentException("Коэффициент «альфа» слишком мал или велик для вычисления.");
                }

                return new RayleighHistogramAlgorithm(min.ReadByte(), value);
            },
            min, alpha
        );
    }

    private static AlgorithmDefinition CreatePowerHistogram()
    {
        var min = new NumericParameter("Минимальная интенсивность", "0", 0, 255);
        var max = new NumericParameter("Максимальная интенсивность", "255", 0, 255);

        return new AlgorithmDefinition(
            "Гистограмма степени 2/3",
            () =>
            {
                var (low, high) = ReadRange(min, max);
                return new PowerHistogramAlgorithm(low, high);
            },
            min, max
        );
    }

    private static AlgorithmDefinition CreateHyperbolicHistogram()
    {
        var min = new NumericParameter("Минимальная яркость", "1", 1, 254, "Целое число от 1 до 254");
        var max = new NumericParameter("Максимальная интенсивность", "255", 0, 255);

        return new AlgorithmDefinition(
            "Гиперболическая гистограмма",
            () =>
            {
                var (low, high) = ReadRange(min, max);
                return new HyperbolicHistogramAlgorithm(low, high);
            },
            min, max
        );
    }

    private static (byte Low, byte High) ReadRange(NumericParameter min, NumericParameter max)
    {
        var low = min.ReadByte();
        var high = max.ReadByte();
        if (low >= high)
        {
            throw new ArgumentException("Минимальная яркость должна быть меньше максимальной.");
        }

        return (low, high);
    }

    private static double ReadAlpha(NumericParameter alpha)
    {
        var value = alpha.ReadDouble();
        if (value <= 0)
        {
            throw new ArgumentException("Коэффициент «альфа» должен быть больше 0.");
        }

        return value;
    }
}
