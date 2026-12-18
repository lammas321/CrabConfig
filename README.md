Depends on [CrabDevKit](https://thunderstore.io/c/crab-game/p/lammas123/CrabDevKit/). Mod managers install it for you, but if you install mods by hand, get its latest version too.

## How do I use it?
Press Mods in the main menu or pause menu. Every mod that has a config gets its own tab, with a fitting control for each option. Hover over an option to see what it does, its default value and what it's called in the config file.

- Nothing changes until you press Save config, which applies your changes and writes them to the mod's config file. It only saves the tab you're looking at.
- Undo changes goes back to what's saved.
- Reset to defaults sets every option in the tab to its default. Like any other change, it isn't applied until you save.
- You can close the menu and come back to your changes later, but they're gone once you close the game.

Some mods only read their config when the game starts, so their changes won't apply until you restart the game.

## For mod makers
Your mod's `Config` gets a tab without you having to do anything. You can also hide options, or fill the tab yourself with your own controls. [How it works, with examples](https://github.com/lammas321/CrabConfig/blob/main/docs/ForModMakers.md)

## Found a problem?
Let me know by opening an issue on [GitHub](https://github.com/lammas321/CrabConfig/issues), or by reaching out to me (`@lammas123`) in the [CrabGame+ Discord](https://discord.gg/jBGMZqndT3), with:
- What happened, and what you were doing at the time.
- `BepInEx/LogOutput.log` from that session. It's overwritten the next time you start the game, so grab it first.
- Which other mods you have installed.
- If the game crashed, the newest folder in `%TEMP%\Dani\Crab Game\Crashes`.

These files can contain your Windows username and players' Steam names, so send them to me privately on Discord if you'd rather not post them.

Parts of CrabConfig's code were written with the help of AI (Claude). I decide what it does and how it should work, review the code myself, and test it thoroughly in game before releasing it.