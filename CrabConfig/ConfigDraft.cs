using BepInEx.Configuration;
using System.Collections.Generic;
using System.Linq;

namespace CrabConfig;

/// <summary>Holds edits back from the mod until they're saved.</summary>
internal sealed class ConfigDraft
{
    private readonly Dictionary<ConfigEntryBase, object> _changes = [];


    public bool HasChanges
        => _changes.Count > 0;


    public object Read(ConfigEntryBase entry)
        => _changes.GetValueOrDefault(entry, entry.BoxedValue);

    public bool IsDefault(ConfigEntryBase entry)
        => IsSame(entry, Read(entry), Limit(entry, entry.DefaultValue));

    public void Change(ConfigEntryBase entry, object value)
    {
        object limitedValue = Limit(entry, value);
        if (IsSame(entry, limitedValue, entry.BoxedValue))
            _changes.Remove(entry);
        else
            _changes[entry] = limitedValue;
    }

    public void Undo()
    {
        _changes.Clear();
    }

    public void Save()
    {
        foreach (IGrouping<ConfigFile, KeyValuePair<ConfigEntryBase, object>> changes in _changes.GroupBy(change => change.Key.ConfigFile).ToArray())
            Save(changes.Key, changes);

        _changes.Clear();
    }


    private static void Save(ConfigFile file, IEnumerable<KeyValuePair<ConfigEntryBase, object>> changes)
    {
        bool savesOnChange = file.SaveOnConfigSet;
        file.SaveOnConfigSet = false;
        try
        {
            foreach (var (entry, value) in changes)
                entry.BoxedValue = value;

            file.Save();
        }
        finally
        {
            file.SaveOnConfigSet = savesOnChange;
        }
    }

    private static object Limit(ConfigEntryBase entry, object value)
    {
        if (entry.Description.AcceptableValues == null)
            return value;

        return entry.Description.AcceptableValues.Clamp(value);
    }

    /// <summary>Compares most types as text, since different arrays with the same items aren't equal. Not strings, as BepInEx writes a backslash followed by an n the same as a new line.</summary>
    private static bool IsSame(ConfigEntryBase entry, object value, object otherValue)
    {
        if (Equals(value, otherValue))
            return true;

        return entry.SettingType != typeof(string) &&
            TomlTypeConverter.ConvertToString(value, entry.SettingType) == TomlTypeConverter.ConvertToString(otherValue, entry.SettingType);
    }
}