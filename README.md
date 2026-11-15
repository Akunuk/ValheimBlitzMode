# Valheim Blitz Mode (XBlitz)

ARAM-style Valheim lane: compact ocean island, two halls, Fuling outposts, swamp strips, mid ruins, infinite buffet.

Plugin: **XBlitz** `0.36.2`  
Config: `Map.FreezeMap = true` — island is a template; hammer-build the rest. `xblitz_rebuild` is the only full wipe.

See [WORLD_GEN.md](WORLD_GEN.md) for the frozen layout.

The island is **not** a vanilla seed. The mod stamps a fixed 300×40 m lane at the origin. Vanilla world seed does not move the halls.

## IMPORTANT — vanilla / other servers

**Safest habit:** Thunderstore **disable XBlitz**, or in-game **F1 → XBlitz → Enabled off**, *before* you connect to anyone else’s server or load a survival save. Keep the Blitz save named **`XBlitzv3`**. Do **not** put `Blitz` in survival world names.

### Why

XBlitz does **not** wipe “any world you join.” Wipe / restamp / height rewrite only run when the plugin is loaded **and** the **world name** contains `Blitz` (`Map.ArenaWorldFilter`, default `Blitz`, case-insensitive **substring**). A friend’s server named `Valheim` / `Dedicated` / `MyFarm` stays vanilla even if the DLL is still in the profile.

The danger is a **name match**, not multiplayer itself:

- `BlitzFarm`, `MyBlitz`, `xblitz-test` all count as an arena.
- First join on a matching world with **no** stamp key still **deletes every building on the origin island** (the 300×40 m lane around 0,0), then stamps halls / outposts / swamp. `Map.FreezeMap = true` does **not** block that first stamp. Freeze only skips later restamps. `xblitz_rebuild` wipes that lane on purpose.
- If you are a client on a host whose world name contains `Blitz`, that first stamp can claim and destroy objects on the host at origin.

Disable the plugin (TMM toggle, or F1 **Enabled** off) when you leave Blitz. That is the switch that makes every other save and server vanilla. Empty world name = no wipe (fail closed). Empty `ArenaWorldFilter` = never an arena.

## Start a Blitz world (clone → play)

**XBlitz is not on Thunderstore.** Searching TMM for “XBlitz” will find nothing. A friend installs two **store** mods, then **builds this GitHub repo** so the DLL drops into that same profile.

### 1. Thunderstore: only BepInEx + Jötunn

1. Install [Thunderstore Mod Manager](https://www.overwolf.com/app/thunderstore-thunderstore_mod_manager) (or r2modman).
2. Create a Valheim profile (any name, e.g. `Blitz`).
3. In that profile’s **Online** tab, install:
   - **BepInExPack Valheim** (`denikson-BepInExPack_Valheim`)
   - **Jötunn** (`ValheimModding-Jotunn`)
4. Do **not** expect XBlitz in that list. It is not published.

Always start the game with **Modded** / **Launch** on that profile. A normal Steam Play will not load these plugins.

Add `-console` to Valheim launch options if F5 does nothing.

### 2. Clone this repo and point it at *your* TMM profile

You need [Git](https://git-scm.com/) and the [.NET SDK](https://dotnet.microsoft.com/download) (the `dotnet` command).

```
git clone https://github.com/Akunuk/ValheimBlitzMode.git
```

`Environment.props` is **not** in git (each PC has different Steam / TMM paths). GitHub only has `Environment.props.example`. **Copy that first** — skipping this is what produces `280 Error(s)` on `dotnet build`.

From the **repo root** (the folder that contains `JotunnModStub.sln`):

```
copy Environment.props.example Environment.props
```

`Environment.props` is this XML (same as `Environment.props.example`). Change the two paths to **your** PC. Do not commit this file.

```xml
<?xml version="1.0" encoding="utf-8"?>
<Project>
  <PropertyGroup>
    <VALHEIM_INSTALL>C:\Program Files (x86)\Steam\steamapps\common\Valheim</VALHEIM_INSTALL>
    <BEPINEX_PATH>$(VALHEIM_INSTALL)\BepInEx</BEPINEX_PATH>
    <MOD_DEPLOYPATH>C:\Users\YOU\AppData\Roaming\Thunderstore Mod Manager\DataFolder\Valheim\profiles\Blitz\BepInEx\plugins</MOD_DEPLOYPATH>
  </PropertyGroup>
</Project>
```

| Property | What to put |
|---|---|
| `VALHEIM_INSTALL` | Steam → Valheim → Manage → **Browse local files**. That folder must contain `valheim_Data\Managed\assembly_valheim.dll`. Common: `D:\Steam\steamapps\common\Valheim` or `D:\SteamLibrary\steamapps\common\Valheim`. |
| `MOD_DEPLOYPATH` | TMM profile → **Settings** → **Browse profile folder**, then append `\BepInEx\plugins`. Example: `C:\Users\ovidi\AppData\Roaming\Thunderstore Mod Manager\DataFolder\Valheim\profiles\ValhiemDev\BepInEx\plugins`. |
| `BEPINEX_PATH` | Leave as `$(VALHEIM_INSTALL)\BepInEx`. |

r2modman uses `%APPDATA%\r2modmanPlus-local\Valheim\profiles\<ProfileName>\BepInEx\plugins` instead. If you already have a working `Environment.props`, keep it after `git pull` — do not overwrite it with the example.

You also need the [.NET SDK](https://dotnet.microsoft.com/download) **and** the [.NET Framework 4.8 Developer Pack](https://dotnet.microsoft.com/download/dotnet-framework/net48) (targeting pack). SDK alone is not enough for `net48`.

### 3. Build — this is how XBlitz appears in TMM

Quit Valheim. From the **repo root**:

```
dotnet build JotunnModStub.sln -c Debug
```

Do **not** run `dotnet build JotunnModStub.csproj` from the root (that file lives in `JotunnModStub\`). Do **not** skip `Environment.props`.

If Valheim is missing or the path is wrong, the build now stops with **one** XBlitz error telling you to fix `VALHEIM_INSTALL`. Hundreds of CS0246 / missing-type errors still mean the same thing: game DLLs were not found.

The build copies `XBlitz.dll` into `MOD_DEPLOYPATH`. That is the only way it shows up: as a **local plugin folder** in that profile (`Akunuk-XBlitz`), not as a Thunderstore download.

Then in TMM:

1. Open the same profile.
2. Confirm **BepInEx** and **Jötunn** are enabled.
3. Confirm a folder `Akunuk-XBlitz` (or `XBlitz.dll`) exists under that profile’s `BepInEx\plugins`.
4. **Launch** from TMM.

In-game, F1 must show **XBlitz 0.36.2**. If F1 has no XBlitz, the DLL did not land in this profile, or you launched vanilla Steam.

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

Same as §3. Copy `Environment.props.example` → `Environment.props` first. Debug build runs `scripts/publish.ps1` and copies the DLL into `MOD_DEPLOYPATH`.

## Console

- `xblitz_redraft` — new match: wipe skills, class and powers, then open draft
- `xblitz_power` — open the next power draft
- `xblitz_unlock` / `xblitz_lock` — editor on/off (tar pits, hoe). Does not wipe.
- `xblitz_rebuild` — wipe and restamp the template (deletes hammer builds)
- `xblitz_wave` — force a minion wave on both halls (locked play only)

Requires BepInEx + [Jötunn](https://github.com/Valheim-Modding/Jotunn).
