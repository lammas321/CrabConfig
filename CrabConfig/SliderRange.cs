using BepInEx.Configuration;
using System;
using System.Globalization;
using System.Linq;

namespace CrabConfig;

internal readonly struct SliderRange(float minimum, float maximum, int decimals)
{
    private const double WidestRange = 300;
    private const double HighestValue = 1_000_000;
    private const int FewestSteps = 100;
    private const int MostDecimals = 3;


    public float Minimum { get; } = minimum;
    public float Maximum { get; } = maximum;
    public int Decimals { get; } = decimals;


    /// <summary>Null when a slider couldn't be set precisely enough, or the entry isn't a number with a range.</summary>
    public static SliderRange? Find(ConfigEntryBase entry)
    {
        (object minimum, object maximum) = EntryValues.FindLimits(entry);
        if (minimum == null || !EntryValues.IsNumber(entry.SettingType) || !IsPreciseEnough(ToDouble(minimum), ToDouble(maximum)))
            return null;

        int decimals = 0;
        if (!EntryValues.IsWholeNumber(entry.SettingType))
            decimals = FindDecimals(EntryValues.ToDecimal(minimum), EntryValues.ToDecimal(maximum), EntryValues.ToDecimal(entry.DefaultValue));

        return new(EntryValues.ToSlider(minimum), EntryValues.ToSlider(maximum), decimals);
    }


    private static bool IsPreciseEnough(double minimum, double maximum)
        => maximum - minimum <= WidestRange &&
            Math.Abs(minimum) <= HighestValue &&
            Math.Abs(maximum) <= HighestValue;

    private static int FindDecimals(decimal minimum, decimal maximum, decimal defaultValue)
    {
        int decimals = 0;
        while (decimals < MostDecimals && !HasEnoughDecimals(decimals, minimum, maximum, defaultValue))
            decimals++;

        return decimals;
    }

    private static bool HasEnoughDecimals(int decimals, params decimal[] values)
    {
        double steps = (double)(values.Max() - values.Min()) * Math.Pow(10, decimals);
        return steps >= FewestSteps && values.All(value => Math.Round(value, decimals) == value);
    }

    private static double ToDouble(object value)
        => Convert.ToDouble(value, CultureInfo.InvariantCulture);}