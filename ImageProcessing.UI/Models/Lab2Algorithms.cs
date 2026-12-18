using System;
using System.Collections.Generic;
using Core.Algorithms.Noise;
using Core.Algorithms.Smoothing;
using Core.Models;

namespace SIOVI.Models;

public static class Lab2Algorithms
{
    public static IReadOnlyList<AlgorithmDefinition> CreateNoiseOptions() => new[]
    {
        CreateAdditiveNoise(),
        CreateImpulseNoise()
    };

    public static IReadOnlyList<AlgorithmDefinition> CreateFilterOptions() => new[]
    {
        CreateSigmaFilter(),
        CreateKNearestNeighbors(),
        CreateMostHomogeneousRegion()
    };

    private static AlgorithmDefinition CreateAdditiveNoise()
    {
        var level = CreateNoiseLevel();

        return new AlgorithmDefinition(
            "Аддитивный",
            () => new AdditiveNoiseAlgorithm(level.Value),
            level
        );
    }

    private static AlgorithmDefinition CreateImpulseNoise()
    {
        var level = CreateNoiseLevel();
        var type = CreateImpulseNoiseType();
        var mode = CreateImpulseNoiseMode();
        
        var meanImpulse = new NumericParameter("Среднее значение импульса", "128", 1, 255, "От 1 до 255")
        {
            VisibleWhen = () => type.Value == ImpulseNoiseType.SaltAndPepper
        };

        return new AlgorithmDefinition(
            "Импульсный",
            () => new ImpulseNoiseAlgorithm(
                level.Value,
                type: type.Value,
                mode: mode.Value,
                meanImpulse: type.Value == ImpulseNoiseType.SaltAndPepper ? meanImpulse.ReadDouble() : 128
            ),
            level, type, mode, meanImpulse
        );
    }

    private static AlgorithmDefinition CreateSigmaFilter()
    {
        var window = CreateWindowSize();
        var sigma = new NumericParameter("Сигма", "20", 0, 255);

        return new AlgorithmDefinition(
            "Сигма-фильтр",
            () => new SigmaFilterAlgorithm(sigma.ReadByte(), window.Value),
            window, sigma
        );
    }

    private static AlgorithmDefinition CreateKNearestNeighbors()
    {
        var window = CreateWindowSize();
        var neighbors = new NumericParameter("Число соседей (K)", "3", 1);

        return new AlgorithmDefinition(
            "K ближайших соседей",
            () =>
            {
                var size = window.Value;
                var k = neighbors.ReadInt();
                if (k >= size * size)
                {
                    throw new ArgumentException(
                        $"Для окна {size} x {size} допустимо от 1 до {size * size - 1} соседей.");
                }

                return new KNearestNeighborsAlgorithm(k, size);
            },
            window, neighbors
        );
    }

    private static AlgorithmDefinition CreateMostHomogeneousRegion()
    {
        return new AlgorithmDefinition(
            "Наиболее однородная область (5 × 5)",
            () => new MostHomogeneousRegionAlgorithm()
        );
    }

    private static SelectionParameter<double> CreateNoiseLevel() =>
        new("Заданный уровень",
            new SelectionItem<double>("0,25", 0.25),
            new SelectionItem<double>("0,50", 0.5),
            new SelectionItem<double>("0,75", 0.75)
        );

    private static SelectionParameter<int> CreateWindowSize() =>
        new("Размер окна",
            new SelectionItem<int>("3 × 3", 3),
            new SelectionItem<int>("5 × 5", 5),
            new SelectionItem<int>("7 × 7", 7),
            new SelectionItem<int>("9 × 9", 9)
        );

    private static SelectionParameter<ImpulseNoiseType> CreateImpulseNoiseType() =>
        new("Тип импульсов",
            new("Соль", ImpulseNoiseType.Salt),
            new("Перец", ImpulseNoiseType.Pepper),
            new("Соль и перец", ImpulseNoiseType.SaltAndPepper)
        );

    private static SelectionParameter<ImpulseNoiseMode> CreateImpulseNoiseMode() =>
        new(
            "Режим",
            new("Точечный", ImpulseNoiseMode.Point),
            new("Строковый", ImpulseNoiseMode.Line)
        );
}