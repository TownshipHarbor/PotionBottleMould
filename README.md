# PotionBottleMould for Quest

CGNik's PotionBottleMould v2, built for the Quest client: a mould for the potion bottle, and potion bottles made of any annealed glass.

Original: https://github.com/CG-Nik/PotionBottleMould

## Install

Headset: put these in the headset's Mods folder, or take them from the Download board:

- `PotionBottleMould.dll` (this build)
- `CGNiksCustomResources.dll`, the Quest build of CGNik's CGNiksCustomResources
- `CustomRecipesAPI.dll`, the Quest build of CGNik's CustomRecipesAPI, 1.2.0 or newer
- `SyncLib.dll`, the Quest build of MrDuckTheFifth's SyncLib
- `MateriaLib-Quest.dll`, Circl's own Quest build of MateriaLib, from the v1.4.1 release of https://github.com/Circl-NoE/ATTMateriaLib

```
/sdcard/Android/data/com.Alta.ATownshipTale/files/MelonLoader/com.Alta.ATownshipTale/Mods/
```

Server: CGNik's own PC `PotionBottleMould.dll` v2 with `CGNiksCustomResources.dll` v2, `CustomRecipesAPI.dll` v14, `CustomDistributionAPI.dll` v4, `MateriaLib.dll` and `SyncLib.dll`. A Quest is never a server, so this build is the player side only.

You can leave it in when you join a server without it: the bottles there show and handle as normal, in plain glass.

## What the player's side does

Press a potion bottle into a blank mould in the mould press, then pour annealed glass into the mould to cast new bottles. Each bottle is made of the glass it was cast from, so the eleven glasses make eleven kinds of bottle.

The server does the pressing and the casting, and picks each bottle's glass. The headset needs the bottle's glass part in the same place as the server's, the Potion Bottle Mould (60710) with its flask face, and the bottle in the mould press filter, so it can draw the bottles and let a hand dock one into the press.

## Differences from the PC DLL

| PC v2 | Quest build |
|---|---|
| Loads its asset bundle from the DLL for Windows with `LoadFromStream` | The same bundle marked for Android, loaded through SyncLib: Quest has no `LoadFromStream` |
| Gets the potion bottle with `Resources.Load` | Gets it with `PrefabManager.GetPrefab(23644)`: Quest loads prefabs on demand |
| Gives the bottle the glass mix the server picks from | Left unset: only the server picks |
| Runs its setup each time CGNiksCustomResources asks | Once per session |

## Building

`build.ps1` builds `quest\PotionBottleMould.Quest.csproj` into `build\`. Put LemonLoader's `net8` folder and its generated `Il2CppAssemblies` in `lemon\`, and the Quest builds of `SyncLib.dll`, `MateriaLib-Quest.dll`, `CustomRecipesAPI.dll` and `CGNiksCustomResources.dll` in `lib\`.

`res\android\!potionbottlemould` is CGNik's bundle with only its platform changed to Android.

## Credits

PotionBottleMould and its asset bundle are by CGNik, under the MIT licence. SyncLib is by MrDuckTheFifth, MateriaLib by Circl. Quest port by Shadow.

This is an unofficial, fan made mod for A Township Tale. It is not affiliated with or endorsed by the owners or developers of A Township Tale.
