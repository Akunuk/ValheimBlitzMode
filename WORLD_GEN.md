# XBlitz world-gen — freeze spec (2026-11-07)

Any **new world / any seed**. Same island at origin. F1 must show **XBlitz 0.32.2**.

The island is now a **frozen template**. The mod will not wipe or restamp it. Build the rest with the hammer. Console `xblitz_rebuild` is the only full reset.

Config: `Map.FreezeMap = true` (default).

```text
[BLUE BASE] ── plains grass + rocks ── Fuling outpost ── 40m SWAMP (water, trees, rain) ── [2–3 FULING RUINS] ── 40m SWAMP ── Fuling outpost ── grass + rocks ── [RED BASE]
```

## Island

- Compact rectangle in the ocean, origin-centered. Seed does not change the layout.
- **300 m long × 40 m wide.** Walkable deck **Y = 50**, **solid** (no pits, no holes, no see-through water).
- Halls = Meadows. Lane = Plains except a 40 m Swamp strip after each outpost.
- No tar pits. No Sealed Tower / Hildir fortress. No animals, no vanilla world locations.
- Land stops at the hall backs. Walking off the island teleports back to spawn.
- Stamped pieces from the first pass are **invincible**. Hammer pieces you place after freeze are yours.
- Swamp rain still applies in the swamp strip. Buffet still infinite `[E] Eat`.

## Blue / red bases

| | Blue | Red |
|---|---|---|
| Hall | X −150 to −120 | X +120 to +150 |
| Door | X = −120, Z = 0, faces mid | X = +120, Z = 0, faces mid |

Inside each hall: safe zone, 3 buffet tables (infinite `[E] Eat`, vanilla timer, no pickup), pukeberries at the ward, core keep at the back wall, one door out.

## Lane (door → mid, mirrored)

1. **Plains grass** — ~6 m pad after the door, then rocks (`Rock_4` ×2). Vanilla plains flowers only.
2. **Fuling outposts, 2×** — `StoneTower1` at **X ±88**.
3. **Swamp, 40 m each side** — **X ±34 to ±74**. Swamp biome, trees, puddles, rain. No tar.
4. **Fuling ruins at mid** — `Ruin3`, `StoneHouse1_heath`, `StoneHouse5_heath`.

## What stays on while frozen

- Arena confine / height / biomes
- Buffet + no world-food pickup
- Swamp rain
- Wildlife kill
- Skip Sealed Tower dungeon spawn

## What does **not** run while frozen

- Wipe / restamp / MapKey repair
- Leftover cleaner (wood posts, walls, chests, sky rooms)
- Terrain flatten
- Swamp tree restamp

## World backup

Seed / world name: **XBlitzv3**.

- `D:\xMayhem\worlds-backup\2026-11-07-1912`
- `D:\xMayhem\worlds-backup\2026-11-07-1955`
- `D:\xMayhem\worlds-backup\2026-11-07-2006` — template freeze

Live: `D:\Steam\userdata\289627944\892970\remote\worlds\XBlitzv3`

## Load

1. Quit Valheim. F1 = **XBlitz 0.32.2**.
2. Log: `Blitz map frozen as template — no wipe, no restamp`.
3. Hammer-build on the island. Do not run `xblitz_rebuild` unless you want a wipe.
4. Frozen mode has no 2s scene scan — weather only changes when you enter/leave swamp.
