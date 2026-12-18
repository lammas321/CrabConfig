using BepInEx.Configuration;
using CrabDevKit.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CrabConfig;

public sealed class ConfigTab
{
    private const string RestartNote = "Some settings may only apply after restarting the game.";


    private readonly ConfigDraft _draft = new();
    private readonly List<(ConfigEntryBase Entry, Action Show)> _controls = [];

    private IReadOnlyList<ConfigEntryBase> _entries = [];
    private Action<ConfigTab> _addControls;
    private bool _isShowingValues;


    internal event Action Changed;

    internal string ModId { get; }

    internal bool HasChanges
        => _draft.HasChanges;

    internal bool HasDefaults
        => _controls.TrueForAll(control => _draft.IsDefault(control.Entry));

    /// <summary>For adding any other control. Connect it to a config entry with Set and Follow.</summary>
    public CrabCategory Category { get; }


    internal ConfigTab(string modId, CrabCategory category)
    {
        ModId = modId;
        Category = category;
    }


    /// <summary>Adds the control an automatic tab would use for this entry.</summary>
    public CrabSetting AddEntry(ConfigEntryBase entry)
        => EntryControls.Add(this, entry);

    public CrabSlider AddSlider(ConfigEntry<int> entry, int minimum, int maximum, int step = 1, string unit = "")
        => EntryControls.AddSlider(this, entry, new(minimum, maximum, 0), step, unit);

    public CrabSlider AddSlider(ConfigEntry<float> entry, float minimum, float maximum, int decimals = 2, float step = 0f, string unit = "")
        => EntryControls.AddSlider(this, entry, new(minimum, maximum, decimals), step, unit);

    /// <summary>Queues a new value, which is only given to the entry once the player saves.</summary>
    public void Set<T>(ConfigEntry<T> entry, T value)
    {
        SetValue(entry, value);
    }

    /// <summary>Runs show with the entry's current or queued value, now and every time it changes, so that your control can show it.</summary>
    public void Follow<T>(ConfigEntry<T> entry, Action<T> show)
    {
        FollowValue(entry, value => show((T)value));
    }


    internal object Read(ConfigEntryBase entry)
        => _draft.Read(entry);

    internal void SetValue(ConfigEntryBase entry, object value)
    {
        if (_isShowingValues)
            return;

        _draft.Change(entry, value);
        ShowValues(_controls.Where(control => control.Entry == entry));
        Changed?.Invoke();
    }

    internal void FollowValue(ConfigEntryBase entry, Action<object> show)
    {
        _controls.Add((entry, () => show(_draft.Read(entry))));
        ShowValues([_controls[^1]]);
    }


    internal void Update(ConfigurableMod mod)
    {
        bool isUpToDate = mod.AddControls == _addControls && (_addControls != null || mod.Entries.SequenceEqual(_entries));
        _addControls = mod.AddControls;
        _entries = mod.Entries;

        if (isUpToDate)
            ShowValues(_controls);
        else
            Fill();
    }

    internal void Save()
    {
        _draft.Save();
        ShowChanges();
    }

    internal void Undo()
    {
        _draft.Undo();
        ShowChanges();
    }

    internal void ResetToDefaults()
    {
        foreach ((ConfigEntryBase entry, _) in _controls)
            _draft.Change(entry, entry.DefaultValue);

        ShowChanges();
    }


    private void ShowChanges()
    {
        ShowValues(_controls);
        Changed?.Invoke();
    }

    private void ShowValues(IEnumerable<(ConfigEntryBase Entry, Action Show)> controls)
    {
        _isShowingValues = true;
        foreach ((ConfigEntryBase entry, Action show) in controls.ToArray())
            Try($"show {entry.Definition}", show);

        _isShowingValues = false;
    }

    private void Fill()
    {
        Clear();
        if (_addControls != null && Try("add its own controls", () => _addControls(this)))
            return;

        Clear();
        Category.AddText(RestartNote);
        foreach (IGrouping<string, ConfigEntryBase> section in _entries.GroupBy(entry => entry.Definition.Section))
        {
            Category.AddHeading(section.Key);
            foreach (ConfigEntryBase entry in section)
                Try($"add a control for {entry.Definition}", () => AddEntry(entry));
        }
    }

    private void Clear()
    {
        _controls.Clear();
        foreach (CrabSetting setting in Category.Settings)
            setting.Remove();
    }

    /// <summary>Keeps one mod's mistakes from breaking the menu for the others.</summary>
    private bool Try(string goal, Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (Exception exception)
        {
            CrabConfig.Instance.Log.LogError($"The tab for {ModId} failed to {goal}: {exception}");
            return false;
        }
    }
}