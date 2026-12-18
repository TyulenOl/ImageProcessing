using System;
using System.Collections.Generic;

namespace SIOVI.Models;

public sealed record SelectionItem<T>(string Name, T Value);

public abstract class SelectionParameter : AlgorithmParameter
{
    protected SelectionParameter(string name) : base(name) { }
}

public sealed class SelectionParameter<T> : SelectionParameter
{
    public IReadOnlyList<SelectionItem<T>> Items { get; }
    public SelectionItem<T> SelectedItem { get; set; }
    public T Value => SelectedItem.Value;

    public SelectionParameter(string name, params SelectionItem<T>[] items) : base(name)
    {
        if (items.Length == 0)
        {
            throw new ArgumentException("Список вариантов не может быть пустым.", nameof(items));
        }

        Items = items;
        SelectedItem = items[0];
    }

    public override void Reset() => SelectedItem = Items[0];
}
