using System;
using System.Globalization;

namespace SIOVI.Models;

public sealed class NumericParameter : AlgorithmParameter
{
    public string DefaultValue { get; }
    public string Value { get; set; }
    public double? MinValue { get; }
    public double? MaxValue { get; }

    public NumericParameter(string name, string value, double? minValue = null, double? maxValue = null,
        string hint = "") : base(name, hint)
    {
        DefaultValue = value;
        Value = value;
        MinValue = minValue;
        MaxValue = maxValue;
    }

    public override void Reset()
    {
        Value = DefaultValue;
    }

    public byte ReadByte()
    {
        if (!byte.TryParse(Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
        {
            throw new ArgumentException($"«{Name}» должно быть целым числом от 0 до 255.");
        }

        ValidateRange(value);
        return value;
    }

    public int ReadInt()
    {
        if (!int.TryParse(Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
        {
            throw new ArgumentException($"«{Name}» должно быть целым числом.");
        }

        ValidateRange(value);
        return value;
    }

    public double ReadDouble()
    {
        if (!double.TryParse(Value.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture,
                out var value)
            || !double.IsFinite(value))
        {
            throw new ArgumentException($"«{Name}» должно быть вещественным числом.");
        }

        ValidateRange(value);
        return value;
    }

    private void ValidateRange(double value)
    {
        if (value < MinValue)
        {
            throw new ArgumentException(
                $"«{Name}» не может быть меньше {MinValue}.");
        }

        if (value > MaxValue)
        {
            throw new ArgumentException(
                $"«{Name}» не может быть больше {MaxValue}.");
        }
    }
}