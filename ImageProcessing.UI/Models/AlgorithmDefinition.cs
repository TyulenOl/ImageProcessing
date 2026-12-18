using System;
using System.Collections.Generic;
using Core.Algorithms;

namespace SIOVI.Models;

public sealed class AlgorithmDefinition
{
    private readonly Func<IImageProcessingAlgorithm> create;

    public string Name { get; }
    public IReadOnlyList<AlgorithmParameter> Parameters { get; }

    public AlgorithmDefinition(string name, Func<IImageProcessingAlgorithm> create, params AlgorithmParameter[] parameters)
    {
        Name = name;
        this.create = create;
        Parameters = parameters;
    }

    public IImageProcessingAlgorithm CreateAlgorithm() => create();

    public void Reset()
    {
        foreach (var parameter in Parameters)
        {
            parameter.Reset();
        }
    }
}
