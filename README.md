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

## Install from ZIP (friends — do this in order)

You need the file **`Akunuk-XBlitz-0.36.2.zip`** (sent to you).  
Do **not** clone GitHub. Do **not** use the green GitHub **Code → Download ZIP** (that is source code, not the mod). Do **not** run `dotnet build`. Do **not** unzip into the Steam Valheim folder.

**Safety:** use this mod only with a new world named `XBlitzv3` and a new character. Disable XBlitz in TMM (or F1 → XBlitz → Enabled off) before you join anyone else’s server or open a survival save.

### 1. Steam

Install Valheim. Add launch option `-console` (Steam → Valheim → Properties → Launch options) so F5 works later.

### 2. Thunderstore Mod Manager

1. Install [Thunderstore Mod Manager](https://www.overwolf.com/app/thunderstore-thunderstore_mod_manager) (or r2modman).
2. Select game **Valheim**.
3. **Create profile**. Name it `Blitz` (any name is fine).
4. Open that profile. **Online** tab → install these two (search, Install):
   - **BepInExPack Valheim** (`denikson-BepInExPack_Valheim`)
   - **Jötunn** (`ValheimModding-Jotunn`)
5. Leave both **enabled**.

The XBlitz zip does **not** install those two for you. Skip them and the plugin will not load.

### 3. Import `Akunuk-XBlitz-0.36.2.zip`

1. **Quit Valheim** if it is running.
2. Stay in the **Blitz** TMM profile.
3. Open **Settings** (cog) → **Import local mod** → select `Akunuk-XBlitz-0.36.2.zip`.
   - r2modman: **Settings** → **Import local mod**.
   - No Import button: **drag the zip onto the mod list**.
4. Confirm **XBlitz**, **BepInExPack Valheim**, and **Jötunn** are all **on**.
5. Press **Modded** / **Launch** in TMM. Do **not** press Steam Play.

If TMM refuses the zip: unzip it. You must see `manifest.json` and `plugins\XBlitz.dll`. Copy that whole folder to:

`%APPDATA%\Thunderstore Mod Manager\DataFolder\Valheim\profiles\Blitz\BepInEx\plugins\Akunuk-XBlitz\`

(Use your profile name if it is not `Blitz`.)

### 4. New character (do not reuse survival)

On the Valheim start screen:

1. **Start** → **New** character (not Select on an old viking).
2. Name it something like `BlitzHero`.
3. Create. This character is Blitz-only: each join resets class / skills / powers. Inventory and hammer stay.

### 5. New world (name + seed)

Still on the start screen:

1. **Start** → **New** world (do not load a survival world).
2. Fill in **exactly**:

| Field | Type this |
|---|---|
| **Name** | `XBlitzv3` |
| **Seed** | `XBlitz` |

3. Create.

The **name** is what turns the island on. It must contain `Blitz`. Seed `XBlitz` is only a label; vanilla seed does not move the halls. A world named `Meadows` or `MyFarm` stays normal Valheim.

First join wipes the origin ocean patch and stamps the 300×40 m lane (halls, outposts, swamp, ruins). That is expected on an empty `XBlitzv3` world.

### 6. Enter the game

1. Select character **BlitzHero** and world **XBlitzv3**.
2. **Start**.
3. Press **F1**. You must see **XBlitz 0.36.2**. Turn **Enabled** on, `Map.FreezeMap` **true**, `Map.Editor` **false**.
4. You spawn at the **blue hall**. Class draft should open. Eat at the buffet tables (`[E]`).

If F1 has no XBlitz: you launched from Steam, or the zip is in the wrong profile. Quit and **Launch** from TMM again.

If the map is a normal Valheim world: the world name does not contain `Blitz`. Make a new world named `XBlitzv3`.

### 7. After you finish a Blitz session

In TMM, **disable XBlitz** (or F1 → Enabled off) before survival or other servers. Keep this save named `XBlitzv3`. Never put `Blitz` in a survival world name.

Config file after first launch: `BepInEx/config/com.xblitz.aram.cfg` inside the same TMM profile.

## Build from source (developers only)

Skip this if you already imported the zip. This is what produces the 280 errors when `Environment.props` is missing.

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

Debug copies `XBlitz.dll` into `MOD_DEPLOYPATH` (`Akunuk-XBlitz` in that profile). Then create the world as in **Install from ZIP** §3–§5.

Release builds the zip friends import:

```
dotnet build JotunnModStub.sln -c Release
```

That writes `Akunuk-XBlitz-<version>.zip` next to the built DLL (`JotunnModStub\bin\Release\net48\`). Send that zip. Do not send the GitHub clone.

## Build (short)

Copy `Environment.props.example` → `Environment.props` first. Debug → TMM plugins. Release → zip.

## Console

- `xblitz_redraft` — new match: wipe skills, class and powers, then open draft
- `xblitz_power` — open the next power draft
- `xblitz_unlock` / `xblitz_lock` — editor on/off (tar pits, hoe). Does not wipe.
- `xblitz_rebuild` — wipe and restamp the template (deletes hammer builds)
- `xblitz_wave` — force a minion wave on both halls (locked play only)

Requires BepInEx + [Jötunn](https://github.com/Valheim-Modding/Jotunn).
