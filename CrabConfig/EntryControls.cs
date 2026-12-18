using BepInEx.Configuration;
using CrabDevKit.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace CrabConfig;

internal static class EntryControls
{
    private const int LinesForLongText = 4;


    public static CrabSetting Add(ConfigTab tab, ConfigEntryBase entry)
    {
        CrabSetting setting = AddControl(tab, entry);
        setting.Tooltip = EntryValues.Describe(entry);
        return setting;
    }

    public static CrabSlider AddSlider(ConfigTab tab, ConfigEntryBase entry, SliderRange range, float step = 0f, string unit = "")
    {
        CrabSlider slider = tab.Category.AddSlider(EntryNames.ToLabel(entry), range.Minimum, range.Minimum, range.Maximum, range.Decimals, step, unit);
        slider.Setting.Tooltip = EntryValues.Describe(entry);
        slider.Changed += value => tab.SetValue(entry, EntryValues.FromSlider(entry, value));
        tab.FollowValue(entry, value => slider.Value = EntryValues.ToSlider(value));
        return slider;
    }


    private static CrabSetting AddControl(ConfigTab tab, ConfigEntryBase entry)
    {
        Type type = entry.SettingType;
        IReadOnlyList<object> acceptedValues = EntryValues.FindAcceptedValues(entry);
        if (acceptedValues.Count > 0)
            return AddDropdown(tab, entry, acceptedValues);

        if (type == typeof(bool))
            return AddToggle(tab, entry);

        if (type == typeof(KeyCode))
            return AddKeybind(tab, entry);

        IReadOnlyList<object> flags = EntryValues.FindFlags(type);
        if (flags.Count > 0)
            return AddCheckboxes(tab, entry, flags);

        if (type.IsEnum && Enum.GetValues(type).Length > 0)
            return AddDropdown(tab, entry, [.. Enum.GetValues(type).Cast<object>().Distinct()]);

        SliderRange? range = SliderRange.Find(entry);
        if (range.HasValue)
            return AddSlider(tab, entry, range.Value).Setting;

        return AddTextbox(tab, entry);
    }

    private static CrabSetting AddToggle(ConfigTab tab, ConfigEntryBase entry)
    {
        CrabToggle toggle = tab.Category.AddToggle(EntryNames.ToLabel(entry), false);
        toggle.Changed += value => tab.SetValue(entry, value);
        tab.FollowValue(entry, value => toggle.Value = (bool)value);
        return toggle.Setting;
    }

    private static CrabSetting AddKeybind(ConfigTab tab, ConfigEntryBase entry)
    {
        CrabKeybind keybind = tab.Category.AddKeybind(EntryNames.ToLabel(entry), KeyCode.None);
        keybind.Changed += value => tab.SetValue(entry, value);
        tab.FollowValue(entry, value => keybind.Value = (KeyCode)value);
        return keybind.Setting;
    }

    private static CrabSetting AddDropdown(ConfigTab tab, ConfigEntryBase entry, IReadOnlyList<object> choices)
    {
        List<object> options = [.. choices];
        CrabDropdown dropdown = tab.Category.AddDropdown(EntryNames.ToLabel(entry), ListNames(entry, options), 0);
        dropdown.Changed += index => tab.SetValue(entry, options[index]);
        tab.FollowValue(entry, value =>
        {
            if (!options.Contains(value))
            {
                options.Add(value);
                dropdown.SetOptions(ListNames(entry, options), 0);
            }

            dropdown.Value = options.IndexOf(value);
        });
        return dropdown.Setting;
    }

    private static CrabSetting AddCheckboxes(ConfigTab tab, ConfigEntryBase entry, IReadOnlyList<object> flags)
    {
        CrabSetting label = tab.Category.CreateSetting(EntryNames.ToLabel(entry));
        CrabGrid grid = tab.Category.AddCheckboxes(ListNames(entry, flags), []);
        grid.Changed += () => tab.SetValue(entry, EntryValues.SelectFlags(tab.Read(entry), flags, grid.Selected));
        tab.FollowValue(entry, value => grid.Selected = EntryValues.FindSelectedFlags(value, flags));
        return label;
    }

    private static CrabSetting AddTextbox(ConfigTab tab, ConfigEntryBase entry)
    {
        int lines = 1;
        if (EntryValues.HasSeveralLines(entry))
            lines = LinesForLongText;

        CrabTextbox textbox = tab.Category.AddTextbox(EntryNames.ToLabel(entry), string.Empty, lines: lines);
        if (EntryValues.IsWholeNumber(entry.SettingType))
            textbox.ContentType = TMP_InputField.ContentType.IntegerNumber;
        else if (EntryValues.IsNumber(entry.SettingType))
            textbox.ContentType = TMP_InputField.ContentType.DecimalNumber;

        textbox.Changed += text => tab.SetValue(entry, ReadText(tab, entry, text));
        tab.FollowValue(entry, value => textbox.Value = EntryValues.ToText(entry, value));
        return textbox.Setting;
    }


    private static object ReadText(ConfigTab tab, ConfigEntryBase entry, string text)
    {
        try
        {
            return EntryValues.FromText(entry, text);
        }
        catch (Exception exception)
        {
            CrabConfig.Instance.Log.LogWarning($"\"{text}\" can't be used for {entry.Definition}: {exception.Message}");
            return tab.Read(entry);
        }
    }

    private static string[] ListNames(ConfigEntryBase entry, IEnumerable<object> values)
        => [.. values.Select(value => EntryValues.ToText(entry, value))];
}