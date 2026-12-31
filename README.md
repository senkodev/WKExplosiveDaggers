# Explosive Daggers

A White Knuckle mod that adds a new mode called **Explosive Daggers** for the CiCi's mod.

All this mod does is add an explosive version of Nebulaetrix's Mutators  **Devil Daggers** mode from Cici's Mod.

Needs [CiCi's Trinket & Binding Framework](https://thunderstore.io/c/white-knuckle/p/CiCisMods/CiCisTrinketAndBindingFramework/)!

## Installing

With a Mod Manager like r2modman:

1. Pick White Knuckle and your prefered mod profile
2. Search for "**Explosive Daggers**" and install the mod. BepInEx and CiCi's framework should be automatically installed.
3. Start the game modded

If you have the zip instead, use `Settings > Profile > Import local mod` in r2modman.

Manual install:

1. Install [BepInEx 5](https://thunderstore.io/c/white-knuckle/p/BepInEx/BepInExPack/) into the game folder and start the game once
2. Install [CiCi's Trinket & Binding Framework](https://thunderstore.io/c/white-knuckle/p/CiCisMods/CiCisTrinketAndBindingFramework/)!
3. Unzip this mod into its own folder (!) inside `BepInEx/plugins`

## Building

You will need the .NET SDK and the game with [BepInEx](https://old.thunderstore.io/c/white-knuckle/p/BepInEx/BepInExPack/) and [CiCi's Trinket & Binding Framework](https://thunderstore.io/c/white-knuckle/p/CiCisMods/CiCisTrinketAndBindingFramework/) **already installed**.

```
dotnet build src/ExplosiveDaggers.csproj -c Release
```

This also copies the mod into your r2modman profile. If your game and/or profile are somewhere else, copy `LocalPaths.props.example` to `LocalPaths.props` and put your paths in there. Add `-p:Deploy=false` if you only want to build the mod.

`tools/package.ps1` makes the zip package for the Thunderstore listing.

## Requested by

This mod was requested by **Sckurge**, who you can find on [Twitch](https://www.twitch.tv/sckurge) and [YouTube](https://www.youtube.com/@SckurgeWK).

## Credits

- **Dark Machine Games** for White Knuckle
- **CiCi** for the [Trinket & Binding Framework](https://thunderstore.io/c/white-knuckle/p/CiCisMods/CiCisTrinketAndBindingFramework/)
- **Nebulaetrix's Mutators** for the original Devil Daggers mode, which this mod's code was based on
- The [BepInEx](https://github.com/BepInEx/BepInEx) and [HarmonyX](https://github.com/BepInEx/HarmonyX) teams for the mod loader and patching
- The idea for the mod is by **Sckurge**
- Code, icon and testing are by [senkodev](https://senko.dev)

[Please contact me](https://senko.dev/#links-contacts) if you can design a much better icon for the mod! I had to rush out this mod as fast as possible to get it ready for Sckurge `:~)`

## License

MIT.
