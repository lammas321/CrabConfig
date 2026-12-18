using BepInEx;
using BepInEx.Configuration;
using BepInEx.IL2CPP;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CrabConfig;

internal sealed class ConfigurableMod
{
    private const string HiddenTag = "Hidden";


    private static readonly Dictionary<string, Action<ConfigTab>> _customTabs = [];


    public string Id { get; }
    public string Name { get; }
    public IReadOnlyList<ConfigEntryBase> Entries { get; }

    /// <summary>Null for mods that use the automatic tab.</summary>
    public Action<ConfigTab> AddControls { get; }


    private ConfigurableMod(PluginInfo info, BasePlugin plugin)
    {
        Id = info.Metadata.GUID;
        Name = info.Metadata.Name;
        if (string.IsNullOrWhiteSpace(Name))
            Name = Id;

        Entries = [.. plugin.Config.Select(option => option.Value).Where(entry => !IsHidden(entry))];
        AddControls = _customTabs.GetValueOrDefault(Id);
    }


    public static void Customize(string id, Action<ConfigTab> addControls)
    {
        _customTabs[id] = addControls;
    }

    public static IReadOnlyList<ConfigurableMod> FindAll()
    {
        List<ConfigurableMod> mods = [];
        foreach (PluginInfo info in IL2CPPChainloader.Instance.Plugins.Values)
            if (info.Instance is BasePlugin plugin)
                mods.Add(new(info, plugin));

        return [.. mods.Where(mod => mod.Entries.Count > 0 || mod.AddControls != null).OrderBy(mod => mod.Name, StringComparer.OrdinalIgnoreCase)];
    }

    private static bool IsHidden(ConfigEntryBase entry)
        => entry.Description.Tags?.Contains(HiddenTag) == true;
}