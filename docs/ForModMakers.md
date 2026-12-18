# For mod makers
Your mod's `Config` gets a tab without you having to do anything:

| Option | Control |
| --- | --- |
| `bool` | Toggle |
| `KeyCode` | Keybind |
| Enum, or anything with an `AcceptableValueList` | Dropdown |
| `[Flags]` enum | Checkboxes |
| Number with an `AcceptableValueRange` | Slider, or a textbox if the range is wider than 300 |
| Anything else | Textbox |

Names without spaces are split into words, so `MaxPlayers` shows as Max Players. The tooltip still has the original name.

Use `SettingChanged`, or read `Value` whenever you need it, for changes to apply without a restart.

To leave an option out, give it the `"Hidden"` tag. This doesn't need a dependency:
```cs
Config.Bind("General", "TimesLaunched", 0, new ConfigDescription("How many times the game was launched.", null, "Hidden"));
```

## Making your own tab
Your mod can fill its tab itself, with anything [CrabDevKit's CrabUi](https://thunderstore.io/c/crab-game/p/lammas123/CrabDevKit/) can make. Add CrabConfig as a soft dependency so your mod still works without it:
```cs
[BepInDependency("lammas123.CrabConfig", BepInDependency.DependencyFlags.SoftDependency)]
public sealed class MyMod : BasePlugin
{
    public override void Load()
    {
        ConfigEntry<string> team = Config.Bind("General", "Team", "Red", "The team you start in.");
        ConfigEntry<int> volume = Config.Bind("General", "Volume", 50, "How loud everything is.");
        ConfigEntry<bool> music = Config.Bind("General", "Music", true, "Whether to play music.");

        if (IL2CPPChainloader.Instance.Plugins.ContainsKey("lammas123.CrabConfig"))
            CrabConfigCompatibility.AddTab(this, team, volume, music);
    }
}
```
Only use CrabConfig's types in a separate class, which isn't loaded unless CrabConfig is installed:
```cs
internal static class CrabConfigCompatibility
{
    private static readonly string[] Teams = ["Red", "Green", "Blue"];

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static void AddTab(BasePlugin plugin, ConfigEntry<string> team, ConfigEntry<int> volume, ConfigEntry<bool> music)
    {
        CrabConfig.Api.CustomizeTab(plugin, tab =>
        {
            // The same control the automatic tab would use
            tab.AddEntry(music);

            // A slider with your own range
            tab.AddSlider(volume, 0, 100, step: 5, unit: "%");

            // Any control from CrabUi
            CrabScroll scroll = tab.Category.AddScroll("Team", Teams, 0);
            scroll.Changed += index => tab.Set(team, Teams[index]);
            tab.Follow(team, value => scroll.Value = Array.IndexOf(Teams, value));
        });
    }
}
```
- `Set` queues a value until the player saves. Don't set the entry's `Value` yourself, or it'll apply right away.
- `Follow` runs with the current value right away, and again whenever it changes, such as when the player presses Undo changes. Reset to defaults only includes options that were added with `AddEntry`, `AddSlider` or `Follow`.
- Options from other config files work too, and are saved to the file they came from.
- If your tab throws an exception, it's logged and the player gets the automatic tab instead.