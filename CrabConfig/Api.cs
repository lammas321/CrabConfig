using BepInEx;
using BepInEx.IL2CPP;
using System;

namespace CrabConfig;

public static class Api
{
    /// <summary>Runs addControls on your mod's empty tab, instead of filling it automatically. Your mod gets a tab even if its own config has no entries.</summary>
    public static void CustomizeTab(BasePlugin plugin, Action<ConfigTab> addControls)
    {
        ConfigurableMod.Customize(MetadataHelper.GetMetadata(plugin).GUID, addControls);
    }
}