using BepInEx.Configuration;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CrabConfig;

internal static class EntryValues
{
    private const int MostDecimals = 6;


    public static string ToText(ConfigEntryBase entry, object value)
    {
        if (value is string text)
            return text;

        return TomlTypeConverter.ConvertToString(value, entry.SettingType);
    }

    public static object FromText(ConfigEntryBase entry, string text)
    {
        if (entry.SettingType == typeof(string))
            return text;

        return TomlTypeConverter.ConvertToValue(text, entry.SettingType);
    }

    public static bool HasSeveralLines(ConfigEntryBase entry)
        => ToText(entry, entry.DefaultValue).Contains('\n') || ToText(entry, entry.BoxedValue).Contains('\n');

    public static string Describe(ConfigEntryBase entry)
    {
        List<string> details = [$"Config entry: {entry.Definition.Key}"];
        string defaultText = ToText(entry, entry.DefaultValue);
        if (defaultText.Length > 0)
            details.Add($"Default: {defaultText}");

        (object minimum, object maximum) = FindLimits(entry);
        if (minimum != null)
            details.Add($"Between {ToText(entry, minimum)} and {ToText(entry, maximum)}");

        string[] parts = [entry.Description.Description.Trim(), string.Join("\n", details)];
        return EscapeRichText(string.Join("\n\n", parts.Where(part => part.Length > 0)));
    }


    public static bool IsNumber(Type type)
        => !type.IsEnum && Type.GetTypeCode(type) is >= TypeCode.SByte and <= TypeCode.Decimal;

    public static bool IsWholeNumber(Type type)
        => IsNumber(type) && Type.GetTypeCode(type) < TypeCode.Single;

    public static float ToSlider(object value)
        => Convert.ToSingle(value, CultureInfo.InvariantCulture);

    public static object FromSlider(ConfigEntryBase entry, float value)
        => Convert.ChangeType(ToDecimal(value), entry.SettingType, CultureInfo.InvariantCulture);

    /// <summary>Rounds away what floats can't hold exactly, so that 0.1 doesn't become 0.10000000149011612.</summary>
    public static decimal ToDecimal(object value)
        => Math.Round(Convert.ToDecimal(value, CultureInfo.InvariantCulture), MostDecimals);


    /// <summary>Both are null for entries without a range.</summary>
    public static (object Minimum, object Maximum) FindLimits(ConfigEntryBase entry)
        => (ReadLimit(entry, nameof(AcceptableValueRange<int>.MinValue)), ReadLimit(entry, nameof(AcceptableValueRange<int>.MaxValue)));

    public static IReadOnlyList<object> FindAcceptedValues(ConfigEntryBase entry)
    {
        if (ReadLimit(entry, nameof(AcceptableValueList<int>.AcceptableValues)) is Array values)
            return [.. values.Cast<object>().Distinct()];

        return [];
    }

    private static object ReadLimit(ConfigEntryBase entry, string property)
    {
        AcceptableValueBase acceptableValues = entry.Description.AcceptableValues;
        return acceptableValues?.GetType().GetProperty(property)?.GetValue(acceptableValues);
    }


    public static IReadOnlyList<object> FindFlags(Type type)
    {
        if (!type.IsEnum || !type.IsDefined(typeof(FlagsAttribute), false))
            return [];

        return [.. Enum.GetValues(type).Cast<object>().Distinct().Where(value => IsSingleBit(ToBits(value)))];
    }

    public static int[] FindSelectedFlags(object value, IReadOnlyList<object> flags)
        => [.. Enumerable.Range(0, flags.Count).Where(index => (ToBits(value) & ToBits(flags[index])) != 0)];

    /// <summary>Keeps any bits that aren't offered as a flag.</summary>
    public static object SelectFlags(object value, IReadOnlyList<object> flags, IReadOnlyCollection<int> selected)
    {
        ulong bits = ToBits(value);
        foreach (object flag in flags)
            bits &= ~ToBits(flag);

        foreach (int index in selected)
            bits |= ToBits(flags[index]);

        return Enum.ToObject(value.GetType(), bits);
    }

    private static bool IsSingleBit(ulong bits)
        => bits != 0 && (bits & (bits - 1)) == 0;

    private static ulong ToBits(object value)
    {
        if (Enum.GetUnderlyingType(value.GetType()) == typeof(ulong))
            return Convert.ToUInt64(value);

        return unchecked((ulong)Convert.ToInt64(value));
    }


    private static string EscapeRichText(string text)
        => text.Replace("<", "<noparse><</noparse>");
}