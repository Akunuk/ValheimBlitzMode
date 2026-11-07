# Valheim Blitz Mode (XBlitz)

ARAM-style Valheim lane: compact ocean island, two halls, Fuling outposts, swamp strips, mid ruins, infinite buffet.

Plugin: **XBlitz** `0.32.2`  
Config: `Map.FreezeMap = true` — island is a template; hammer-build the rest. `xblitz_rebuild` is the only full wipe.

See [WORLD_GEN.md](WORLD_GEN.md) for the frozen layout.

## Build

Set `VALHEIM_INSTALL` in `Environment.props` (not committed). Then:

```
dotnet build JotunnModStub.csproj -c Debug -p:SolutionDir="<this repo>\"
```

Debug copy goes to your TMM / BepInEx plugins folder via `scripts/publish.ps1`.

## Console

- `xblitz_redraft` — reset class and open draft
- `xblitz_power` — open the next power draft
- `xblitz_rebuild` — wipe and restamp the template (deletes hammer builds)

Requires BepInEx + [Jötunn](https://github.com/Valheim-Modding/Jotunn).
