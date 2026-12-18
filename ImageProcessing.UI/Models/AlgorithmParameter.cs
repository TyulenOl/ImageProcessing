using System;

namespace SIOVI.Models;

public abstract class AlgorithmParameter
{
    public string Name { get; }
    public string Hint { get; }
    public Func<bool>? VisibleWhen { get; init; }

    protected AlgorithmParameter(string name, string hint = "")
    {
        Name = name;
        Hint = hint;
    }

    public abstract void Reset();
}
