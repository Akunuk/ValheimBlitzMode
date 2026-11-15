# Valheim Blitz Mode (XBlitz)

ARAM-style Valheim lane: compact ocean island, two halls, Fuling outposts, swamp strips, mid ruins, infinite buffet.

Plugin: **XBlitz** `0.36.2`  
Config: `Map.FreezeMap = true` — island is a template; hammer-build the rest. `xblitz_rebuild` is the only full wipe.

See [WORLD_GEN.md](WORLD_GEN.md) for the frozen layout.

The island is **not** a vanilla seed. The mod stamps a fixed 300×40 m lane at the origin. Vanilla world seed does not move the halls.

## Start a Blitz world (clone → play)

### 1. Thunderstore profile

Use [Thunderstore Mod Manager](https://www.overwolf.com/app/thunderstore-thunderstore_mod_manager) (or r2modman) with a Valheim profile that has:

- `denikson-BepInExPack_Valheim`
- `ValheimModding-Jotunn`
- **XBlitz enabled** after you build (TMM `mods.yml` `enabled: true`)

Launch Valheim **from that profile**, not from a vanilla Steam shortcut.

Add `-console` to Valheim launch options if F5 does nothing.

### 2. Point the repo at your game

`Environment.props` is gitignored. Create it in the **repo root** (next to `JotunnModStub.sln`):

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <VALHEIM_INSTALL>C:\Program Files (x86)\Steam\steamapps\common\Valheim</VALHEIM_INSTALL>
    <BEPINEX_PATH>$(VALHEIM_INSTALL)\BepInEx</BEPINEX_PATH>
    <MOD_DEPLOYPATH>C:\Users\YOU\AppData\Roaming\Thunderstore Mod Manager\DataFolder\Valheim\profiles\YOURPROFILE\BepInEx\plugins</MOD_DEPLOYPATH>
  </PropertyGroup>
</Project>
```

- `VALHEIM_INSTALL` — Steam Valheim folder.
- `MOD_DEPLOYPATH` — that profile’s `BepInEx\plugins` folder (TMM copies the DLL here on Debug build).

### 3. Build

```
dotnet build JotunnModStub.csproj -c Debug -p:SolutionDir="<this repo>\"
```

`scripts/publish.ps1` copies the plugin into the TMM profile. Quit Valheim first if the DLL is locked.

F1 in-game must show **XBlitz 0.36.2**. Thunderstore toggle or F1 **Enabled** off = vanilla.

### 4. Create the world (name + seed)

Start → **New** world. The gate is the **world name**, not the numeric seed.

| Field | What to type | Why |
|---|---|---|
| **Name** | `XBlitzv3` | Must contain `Blitz` (see `Map.ArenaWorldFilter`, default `Blitz`). Any other name stays vanilla. |
| **Seed** | `XBlitz` | Optional. Vanilla seed does **not** change the island. Use the same string so the world is obvious in the list. |

Do **not** load a normal survival world with this mod enabled if you care about that save. Use a dedicated Blitz world.

First join with no stamp key: the mod wipes the origin ocean patch and stamps halls / outposts / swamp / ruins, then sets `BlitzMap_v33` + `BlitzMap_frozen`. After that, `FreezeMap = true` keeps hammer builds; only `xblitz_rebuild` restamps.

### 5. Dedicated character

Make a **Blitz-only** character. Each join is a new match (`FreshMatchOnJoin`): skills, class and powers wipe and save into that `.fch`. Inventory / hammer is left alone.

### 6. Load in

1. Quit Valheim fully, then launch from the TMM profile.
2. Select world **XBlitzv3**, character Blitz-only.
3. F1 → XBlitz **Enabled** on, `Map.FreezeMap` true, `Map.Editor` false (play / locked).
4. You spawn at the blue hall. Class draft should open. `[E] Eat` on the buffet tables.
5. Log line: `Blitz map stamped` (first time) or `Blitz map frozen as template — no wipe, no restamp`.

If you spawn in a normal Valheim map: the world name does not contain `Blitz`, or the plugin is disabled.

Config after first launch: `BepInEx/config/com.xblitz.aram.cfg` in the same TMM profile.

## Build (short)

Set `VALHEIM_INSTALL` in `Environment.props` (not committed). Then:

```
dotnet build JotunnModStub.csproj -c Debug -p:SolutionDir="<this repo>\"
```

Debug copy goes to your TMM / BepInEx plugins folder via `scripts/publish.ps1`.

## Console

- `xblitz_redraft` — new match: wipe skills, class and powers, then open draft
- `xblitz_power` — open the next power draft
- `xblitz_unlock` / `xblitz_lock` — editor on/off (tar pits, hoe). Does not wipe.
- `xblitz_rebuild` — wipe and restamp the template (deletes hammer builds)
- `xblitz_wave` — force a minion wave on both halls (locked play only)

Requires BepInEx + [Jötunn](https://github.com/Valheim-Modding/Jotunn).
