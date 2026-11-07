using System.Collections;
using HarmonyLib;
using Jotunn.Managers;
using UnityEngine;

namespace XBlitz.Map
{
    internal static class BlitzMapStamp
    {
        public const string MapKey = "BlitzMap_v33";

        private static GameObject _wall;
        private static GameObject _floor;
        private static GameObject _door;
        private static GameObject _table;
        private static GameObject _ward;
        private static GameObject _core;
        private static GameObject _turretPiece;
        private static GameObject _goblinTurret;
        private static GameObject _shrine;
        private static GameObject _rock;
        private static GameObject _bush;
        private static GameObject _swampTree;
        private static GameObject _water;
        private static GameObject _fire;
        private static GameObject _pole;
        private static GameObject _stair;
        private static GameObject _arch;

        public static IEnumerator StampWhenReady()
        {
            for (int i = 0; i < 40; i++)
            {
                if (ZNetScene.instance != null && ZoneSystem.instance != null && Player.m_localPlayer != null)
                {
                    break;
                }

                yield return new WaitForSecondsRealtime(0.25f);
            }

            if (ZNetScene.instance == null || ZoneSystem.instance == null || Player.m_localPlayer == null)
            {
                yield break;
            }

            BindPrefabs();
            EnsureSafetyFloor();
            if (HasStampKey())
            {
                EnsureBuffet();
                PurgeSkyDebris();
                if (IsFrozen())
                {
                    Jotunn.Logger.LogInfo("Blitz map frozen as template — no wipe, no restamp");
                    yield break;
                }

                StripNature();
                KillWildlife();
                ClearLaneTerrain();
                RepairHeightmaps();
                PurgeDungeonLeftovers();
                EnsureSwamp();
                Jotunn.Logger.LogInfo("Blitz map already stamped");
                yield break;
            }

            PurgeDungeonLeftovers();
            WipeLane();
            ClearLaneTerrain();
            RepairHeightmaps();
            yield return new WaitForSecondsRealtime(0.4f);
            yield return StampSpawnHall(-1f);
            yield return StampSpawnHall(1f);
            StampPlainsProps(-1f);
            StampPlainsProps(1f);
            yield return StampFulingOutpost(-1f);
            yield return StampFulingOutpost(1f);
            StampSwamp(-1f);
            StampSwamp(1f);
            yield return StampFulingRuins();
            yield return StampLane();
            EnsureBuffet();
            EnsureSafetyFloor();
            ClearLaneTerrain();
            RepairHeightmaps();
            ZoneSystem.instance.SetGlobalKey(MapKey);
            ZoneSystem.instance.SetGlobalKey("BlitzMap_frozen");
            StripNature();
            Jotunn.Logger.LogInfo("Blitz map stamped " + MapKey);
        }

        public static IEnumerator ForceRebuild()
        {
            Jotunn.Logger.LogInfo("Blitz force rebuild");
            BindPrefabs();
            PurgeDungeonLeftovers();
            WipeLane();
            ClearLaneTerrain();
            RepairHeightmaps();
            yield return new WaitForSecondsRealtime(0.4f);
            yield return StampSpawnHall(-1f);
            yield return StampSpawnHall(1f);
            StampPlainsProps(-1f);
            StampPlainsProps(1f);
            yield return StampFulingOutpost(-1f);
            yield return StampFulingOutpost(1f);
            StampSwamp(-1f);
            StampSwamp(1f);
            yield return StampFulingRuins();
            yield return StampLane();
            EnsureBuffet();
            EnsureSafetyFloor();
            ClearLaneTerrain();
            RepairHeightmaps();
            ZoneSystem.instance.SetGlobalKey(MapKey);
            ZoneSystem.instance.SetGlobalKey("BlitzMap_frozen");
            StripNature();
            Jotunn.Logger.LogInfo("Blitz map rebuilt " + MapKey);
        }

        private static bool IsFrozen()
        {
            return XBlitzPlugin.FreezeMap != null && XBlitzPlugin.FreezeMap.Value;
        }

        public static bool HasStampKey()
        {
            var zones = ZoneSystem.instance;
            if (zones == null)
            {
                return false;
            }

            if (zones.GetGlobalKey(MapKey) || zones.GetGlobalKey("BlitzMap_frozen"))
            {
                return true;
            }

            for (int v = 20; v <= 40; v++)
            {
                if (zones.GetGlobalKey("BlitzMap_v" + v))
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsDefense(Character character)
        {
            if (character == null)
            {
                return false;
            }

            return character.name.IndexOf("Turret", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static void StripNature()
        {
            if (ZNetScene.instance == null)
            {
                return;
            }

            foreach (var view in Object.FindObjectsOfType<ZNetView>())
            {
                if (view == null)
                {
                    continue;
                }

                var go = view.gameObject;
                if (go.GetComponent<Player>() != null
                    || go.GetComponent<Piece>() != null
                    || IsBlitzOwned(go)
                    || IsLaneKeep(go.name))
                {
                    continue;
                }

                Vector3 p = go.transform.position;
                if (!BlitzArena.InCleanup(p.x, p.z))
                {
                    continue;
                }

                if (IsSwampKeep(go, p))
                {
                    continue;
                }

                if (go.GetComponent<TreeBase>() != null
                    || go.GetComponent<TreeLog>() != null
                    || go.GetComponent<MineRock>() != null
                    || go.GetComponent<MineRock5>() != null
                    || IsNatureName(go.name))
                {
                    ZNetScene.instance.Destroy(go);
                }
            }
        }

        public static void KillWildlife()
        {
            foreach (var character in Character.GetAllCharacters())
            {
                if (character == null || character is Player || character.IsDead() || IsDefense(character))
                {
                    continue;
                }

                Vector3 p = character.transform.position;
                if (!BlitzArena.InCleanup(p.x, p.z))
                {
                    continue;
                }

                if (character.m_nview != null && ZNetScene.instance != null)
                {
                    ZNetScene.instance.Destroy(character.gameObject);
                }
                else
                {
                    Object.Destroy(character.gameObject);
                }
            }
        }

        private static readonly string[] NatureNames =
        {
            "Beech", "Birch", "Oak", "Fir", "Pine", "Raspberry", "Blueberry",
            "Dandelion", "Thistle", "Mushroom", "Flint", "stubbe", "Pinetree",
            "Pickable", "Greydwarf", "Neck", "Boar", "Deer", "Gull", "Seagull",
            "Body", "BonePile", "sapling", "Ygga", "Abomination", "Shoot",
            "cliff", "Hang", "root", "Ancient", "Mist", "Bush"
        };

        private static bool IsNatureName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            for (int i = 0; i < NatureNames.Length; i++)
            {
                if (name.IndexOf(NatureNames[i], System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsBlitzOwned(GameObject go)
        {
            for (var t = go.transform; t != null; t = t.parent)
            {
                if (t.name.IndexOf("Blitz", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsLaneKeep(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            return name.IndexOf("BlitzLoc", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("BlitzRock", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("BlitzRuin", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("BlitzSwamp", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("StoneTower", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("Ruin3", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("StoneHouse", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("Dolmen", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("GoblinTurret", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("SwampTree", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsSwampKeep(GameObject go, Vector3 p)
        {
            if (!BlitzArena.InSwamp(p.x, p.z))
            {
                return false;
            }

            string n = go.name;
            return go.GetComponent<TreeBase>() != null
                   || n.IndexOf("SwampTree", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || n.IndexOf("BlitzSwamp", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || n.IndexOf("WaterLiquid", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void BindPrefabs()
        {
            _wall = Resolve("ashwood_wall_2x2", "darkwood_wall", "wood_wall");
            _floor = Resolve("ashwood_floor_2x2", "wood_floor", "ashwood_floor_1x1");
            _door = Resolve("ashwood_door", "wood_door", "darkwood_gate");
            _table = Resolve("piece_table", "piece_bench");
            _ward = Resolve("guard_stone");
            _core = Resolve("piece_workbench", "piece_stonecutter", "forge");
            _turretPiece = Resolve("piece_turret");
            _goblinTurret = Resolve("GoblinTurret", "goblin_turret", "GoblinCannon");
            _shrine = Resolve("piece_maypole", "StatueDeer", "sign", "guard_stone");
            _fire = Resolve("fire_pit", "hearth");
            _pole = Resolve("ashwood_pole_2m", "wood_pole2", "ashwood_pole_1m");
            _stair = Resolve("ashwood_stair", "wood_stair", "wood_stepladder");
            _arch = Resolve("ashwood_arch_big", "ashwood_arch_top", "ashwood_wall_arch");
            _rock = Resolve("Rock_4", "Rock_3", "rock2_heath", "Rock_destructible");
            _bush = Resolve("shrub_2", "Bush01", "shrub_2_heath", "Bush01_heath", "CloudberryBush");
            _swampTree = Resolve("SwampTree1", "SwampTree2", "SwampTree2_darkland");
            _water = Resolve("WaterLiquid");
        }

        private static void WipeLane()
        {
            if (ZNetScene.instance == null)
            {
                return;
            }

            int n = 0;
            foreach (var view in Object.FindObjectsOfType<ZNetView>())
            {
                if (view == null)
                {
                    continue;
                }

                var go = view.gameObject;
                if (go.GetComponent<Player>() != null
                    || go.name.IndexOf("BlitzSafetyFloor", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    continue;
                }

                Vector3 p = go.transform.position;
                if (Mathf.Abs(p.x) > 1000f || Mathf.Abs(p.z) > 1000f)
                {
                    continue;
                }

                DestroyNet(view);
                n++;
            }

            Jotunn.Logger.LogInfo("Blitz wiped " + n + " old map objects");
        }

        private static void DestroyNet(ZNetView view)
        {
            if (view == null)
            {
                return;
            }

            GameObject go = view.gameObject;
            if (go == null)
            {
                return;
            }

            try
            {
                if (view.IsValid())
                {
                    if (!view.IsOwner())
                    {
                        view.ClaimOwnership();
                    }

                    var zdo = view.GetZDO();
                    if (zdo != null)
                    {
                        zdo.SetOwner(ZDOMan.GetSessionID());
                    }
                }
            }
            catch (System.Exception)
            {
            }

            if (ZNetScene.instance != null)
            {
                try
                {
                    ZNetScene.instance.Destroy(go);
                    return;
                }
                catch (System.Exception)
                {
                }
            }

            Object.Destroy(go);
        }

        private static void DestroyNet(GameObject go)
        {
            if (go == null)
            {
                return;
            }

            var views = go.GetComponentsInChildren<ZNetView>(true);
            if (views == null || views.Length == 0)
            {
                Object.Destroy(go);
                return;
            }

            for (int i = views.Length - 1; i >= 0; i--)
            {
                DestroyNet(views[i]);
            }
        }

        public static void PurgeDungeonLeftovers()
        {
            if (ZNetScene.instance == null)
            {
                return;
            }

            int n = 0;
            foreach (var dungeon in Object.FindObjectsOfType<DungeonGenerator>())
            {
                if (dungeon == null || dungeon.GetComponentInParent<Player>() != null)
                {
                    continue;
                }

                try
                {
                    dungeon.Clear();
                }
                catch (System.Exception)
                {
                }

                if (IsBlitzOwned(dungeon.gameObject))
                {
                    dungeon.enabled = false;
                    Object.Destroy(dungeon);
                    n++;
                    continue;
                }

                DestroyNet(dungeon.gameObject);
                n++;
            }

            foreach (var proxy in Object.FindObjectsOfType<LocationProxy>())
            {
                if (proxy == null || proxy.GetComponentInParent<Player>() != null)
                {
                    continue;
                }

                if (IsBlitzOwned(proxy.gameObject))
                {
                    Object.Destroy(proxy);
                    n++;
                    continue;
                }

                DestroyNet(proxy.gameObject);
                n++;
            }

            foreach (var view in Object.FindObjectsOfType<ZNetView>())
            {
                if (view == null)
                {
                    continue;
                }

                var go = view.gameObject;
                if (ShouldKeepPurged(go, go.transform.position, go.name))
                {
                    continue;
                }

                Vector3 p = go.transform.position;
                string name = go.name;
                bool proxy = go.GetComponent<LocationProxy>() != null
                             || go.GetComponent<Location>() != null;
                bool dungeonName = IsDungeonLeftoverName(name);
                bool offDeck = !BlitzArena.OnIsland(p.x, p.z)
                               || p.y > BlitzArena.DeckY + 8f
                               || p.y < BlitzArena.DeckY - 2f;
                if (proxy || dungeonName || offDeck || go.GetComponent<DungeonGenerator>() != null)
                {
                    if (n < 5)
                    {
                        Jotunn.Logger.LogInfo("Blitz leftover " + name);
                    }

                    DestroyNet(view);
                    n++;
                }
            }

            foreach (var piece in Object.FindObjectsOfType<Piece>())
            {
                if (piece == null)
                {
                    continue;
                }

                var go = piece.gameObject;
                Vector3 p = go.transform.position;
                if (ShouldKeepPurged(go, p, go.name))
                {
                    continue;
                }

                if (!BlitzArena.OnIsland(p.x, p.z) || p.y > BlitzArena.DeckY + 8f || p.y < BlitzArena.DeckY - 2f)
                {
                    DestroyNet(go);
                    n++;
                }
            }

            if (n > 0)
            {
                Jotunn.Logger.LogInfo("Blitz purged dungeon leftovers " + n);
            }
        }

        private static bool ShouldKeepPurged(GameObject go, Vector3 p, string name)
        {
            if (go == null || go.GetComponent<Player>() != null)
            {
                return true;
            }

            if (!string.IsNullOrEmpty(name) && (name.IndexOf("BlitzBush", System.StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("shrub", System.StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Bush01", System.StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return false;
            }

            if (!string.IsNullOrEmpty(name) && name.IndexOf("BlitzSafetyFloor", System.StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            if (p.y > BlitzArena.DeckY + 8f)
            {
                return IsSkyKeep(name);
            }

            if (IsBlitzOwned(go) || IsLaneKeep(name))
            {
                return true;
            }

            return BlitzArena.InBase(p.x, p.z) && p.y >= BlitzArena.DeckY - 1f && p.y <= BlitzArena.DeckY + 12f;
        }

        private static bool IsSkyKeep(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            return name.IndexOf("StoneTower", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("GoblinTurret", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("piece_turret", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool IsDungeonLeftoverName(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            return name.IndexOf("Hildir", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("plainsfortress", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("dungeon", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("_room", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("room_", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("fortress", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("crypt", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("grate", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("cage", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("ladder", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("Ygga", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("Yggdrasil", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("wood_wall", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("wood_floor", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("woodwall", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("palisade", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("stake", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("darkwood", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("LocationProxy", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("chest", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("coffin", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("loot", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("ashwood_pole", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("wood_pole", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("sharpstake", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("stake_wall", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("BlitzBush", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("shrub", System.StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("Bush01", System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static void ClearLaneTerrain()
        {
            var modifiedHeight = AccessTools.Field(typeof(TerrainComp), "m_modifiedHeight");
            var levelDelta = AccessTools.Field(typeof(TerrainComp), "m_levelDelta");
            var smoothDelta = AccessTools.Field(typeof(TerrainComp), "m_smoothDelta");
            var modifiedPaint = AccessTools.Field(typeof(TerrainComp), "m_modifiedPaint");
            int n = 0;
            foreach (var tc in Object.FindObjectsOfType<TerrainComp>())
            {
                if (tc == null)
                {
                    continue;
                }

                Vector3 p = tc.transform.position;
                if (Mathf.Abs(p.x) > 220f || Mathf.Abs(p.z) > 90f)
                {
                    continue;
                }

                ClearArray(modifiedHeight.GetValue(tc) as System.Array);
                ClearArray(levelDelta.GetValue(tc) as System.Array);
                ClearArray(smoothDelta.GetValue(tc) as System.Array);
                ClearArray(modifiedPaint.GetValue(tc) as System.Array);
                tc.Save(true);
                n++;
            }

            Jotunn.Logger.LogInfo("Blitz cleared " + n + " terrain compilers");
        }

        private static void ClearArray(System.Array array)
        {
            if (array != null)
            {
                System.Array.Clear(array, 0, array.Length);
            }
        }

        private static IEnumerator StampSpawnHall(float sign)
        {
            float xBack = BlitzArena.BackX(sign);
            float xDoor = BlitzArena.DoorX(sign);
            float zWall = BlitzArena.HallHalfZ;
            float step = BlitzArena.WallStep;
            Quaternion alongX = Quaternion.identity;
            Quaternion alongZ = Quaternion.Euler(0f, 90f, 0f);
            Quaternion outTowardLane = Quaternion.LookRotation(new Vector3(-sign, 0f, 0f));

            for (int story = 0; story < BlitzArena.HallStories; story++)
            {
                float y = BlitzArena.DeckY + 0.05f + story * BlitzArena.WallHeight;
                for (float z = -zWall; z <= zWall + 0.01f; z += step)
                {
                    Place(_wall, At(xBack, z, y), alongZ);
                    if (Mathf.Abs(z) >= 1.1f)
                    {
                        Place(_wall, At(xDoor, z, y), alongZ);
                    }
                }

                float xMin = Mathf.Min(xBack, xDoor);
                float xMax = Mathf.Max(xBack, xDoor);
                for (float x = xMin; x <= xMax + 0.01f; x += step)
                {
                    Place(_wall, At(x, zWall, y), alongX);
                    Place(_wall, At(x, -zWall, y), alongX);
                }

                yield return null;
            }

            float roofY = BlitzArena.DeckY + BlitzArena.HallStories * BlitzArena.WallHeight + 0.05f;
            float xMinRoof = Mathf.Min(xBack, xDoor);
            float xMaxRoof = Mathf.Max(xBack, xDoor);
            for (float x = xMinRoof; x <= xMaxRoof + 0.01f; x += step)
            {
                for (float z = -zWall; z <= zWall + 0.01f; z += step)
                {
                    Place(_floor, At(x, z, roofY), Quaternion.identity);
                }

                yield return null;
            }

            Place(_door, At(xDoor, 0f, BlitzArena.DeckY + 0.05f), outTowardLane);
            Place(_pole, At(xDoor, 3f, BlitzArena.DeckY + 0.05f), alongZ);
            Place(_pole, At(xDoor, -3f, BlitzArena.DeckY + 0.05f), alongZ);
            Place(_fire, At(xDoor - sign * 3f, 4f), Quaternion.identity);
            Place(_fire, At(xDoor - sign * 3f, -4f), Quaternion.identity);

            float xInside = (xBack + xDoor) * 0.5f;
            Place(_table, At(xInside, -8f), Quaternion.identity);
            Place(_table, At(xInside, 0f), Quaternion.identity);
            Place(_table, At(xInside, 8f), Quaternion.identity);
            Place(_ward, At(xInside + sign * 6f, 10f), Quaternion.identity);
            Place(_fire, At(xBack - sign * 4f, 8f), Quaternion.identity);
            Place(_fire, At(xBack - sign * 4f, -8f), Quaternion.identity);
            StampCoreKeep(sign, xBack);
            yield return null;
        }

        private static void StampCoreKeep(float sign, float xBack)
        {
            float x = xBack - sign * 6f;
            Quaternion alongX = Quaternion.identity;
            Quaternion alongZ = Quaternion.Euler(0f, 90f, 0f);
            for (int story = 0; story < 3; story++)
            {
                float y = BlitzArena.DeckY + 0.05f + story * BlitzArena.WallHeight;
                Place(_wall, At(x + 2f, 2f, y), alongX);
                Place(_wall, At(x + 2f, -2f, y), alongX);
                Place(_wall, At(x - 2f, 2f, y), alongX);
                Place(_wall, At(x - 2f, -2f, y), alongX);
                Place(_wall, At(x, 2f, y), alongZ);
                Place(_wall, At(x, -2f, y), alongZ);
            }

            float top = BlitzArena.DeckY + 3f * BlitzArena.WallHeight + 0.05f;
            Place(_floor, At(x, 0f, top), Quaternion.identity);
            Place(_core, At(x, 0f), Quaternion.identity);
            Place(_fire, At(x, 0f, top + 0.2f), Quaternion.identity);
        }

        private static IEnumerator StampFulingOutpost(float sign)
        {
            float x = sign * BlitzArena.TowerCenter;
            Quaternion faceMid = Quaternion.LookRotation(new Vector3(-sign, 0f, 0f));
            Vector3 pos = new Vector3(x, BlitzArena.DeckY, 0f);
            var go = PlaceLocation(
                pos,
                faceMid,
                "StoneTower1",
                "StoneTower3");
            if (go != null)
            {
                HardenLocation(go);
            }

            Place(_goblinTurret, new Vector3(x, BlitzArena.DeckY + 8.2f, 0f), faceMid);
            Place(_turretPiece, new Vector3(x, BlitzArena.DeckY + 8.6f, 0f), faceMid);
            Place(_shrine, At(x + sign * 10f, 8f), Quaternion.identity);
            Place(_fire, At(x + sign * 10f, -6f), Quaternion.identity);
            Jotunn.Logger.LogInfo("Blitz Fuling outpost sign=" + sign);
            yield return null;
        }

        private static IEnumerator StampFulingRuins()
        {
            var slots = new[]
            {
                new Vector3(0f, BlitzArena.DeckY, 8f),
                new Vector3(-16f, BlitzArena.DeckY, -7f),
                new Vector3(16f, BlitzArena.DeckY, -7f)
            };
            var names = new[]
            {
                new[] { "Ruin3", "StoneHouse5_heath", "StoneHouse1_heath" },
                new[] { "StoneHouse1_heath", "Ruin3", "StoneHouse2_heath" },
                new[] { "StoneHouse5_heath", "StoneHouse2_heath", "Ruin3" }
            };
            int placed = 0;
            for (int i = 0; i < slots.Length; i++)
            {
                Quaternion rot = Quaternion.Euler(0f, i * 90f, 0f);
                var go = PlaceLocation(slots[i], rot, names[i]);
                if (go != null)
                {
                    go.name = "BlitzRuin_" + names[i][0];
                    HardenLocation(go);
                    StripSkyChildren(go);
                    placed++;
                }

                yield return null;
            }

            Jotunn.Logger.LogInfo("Blitz Fuling ruins at mid count=" + placed);
        }

        private static void StripSkyChildren(GameObject root)
        {
            if (root == null)
            {
                return;
            }

            var views = root.GetComponentsInChildren<ZNetView>(true);
            for (int i = views.Length - 1; i >= 0; i--)
            {
                var view = views[i];
                if (view == null || view.gameObject == root)
                {
                    continue;
                }

                if (view.transform.position.y > BlitzArena.DeckY + 7f)
                {
                    DestroyNet(view);
                }
            }
        }

        public static void PurgeSkyDebris()
        {
            if (ZNetScene.instance == null)
            {
                return;
            }

            int n = 0;
            foreach (var view in Object.FindObjectsOfType<ZNetView>())
            {
                if (view == null)
                {
                    continue;
                }

                var go = view.gameObject;
                if (go.GetComponent<Player>() != null)
                {
                    continue;
                }

                Vector3 p = go.transform.position;
                if (p.y <= BlitzArena.DeckY + 7f)
                {
                    continue;
                }

                string name = go.name;
                if (IsSkyKeep(name)
                    || name.IndexOf("SwampTree", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || name.IndexOf("BlitzSafetyFloor", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || go.GetComponent<TreeBase>() != null)
                {
                    continue;
                }

                DestroyNet(view);
                n++;
            }

            if (n > 0)
            {
                Jotunn.Logger.LogInfo("Blitz purged sky debris " + n);
            }
        }

        public static void EnsureSwamp()
        {
            if (ZNetScene.instance == null)
            {
                return;
            }

            if (_swampTree == null && _water == null)
            {
                BindPrefabs();
            }

            if (_swampTree == null && _water == null)
            {
                return;
            }

            int trees = 0;
            foreach (var view in Object.FindObjectsOfType<ZNetView>())
            {
                if (view == null)
                {
                    continue;
                }

                Vector3 p = view.transform.position;
                if (!BlitzArena.InSwamp(p.x, p.z))
                {
                    continue;
                }

                string n = view.gameObject.name;
                if (n.IndexOf("SwampTree", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("BlitzSwampTree", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || view.GetComponent<TreeBase>() != null)
                {
                    trees++;
                }
            }

            if (trees >= 20)
            {
                return;
            }

            StampSwamp(-1f);
            StampSwamp(1f);
            Jotunn.Logger.LogInfo("Blitz swamp restamped trees=" + trees);
        }

        private static void StampSwamp(float sign)
        {
            float x0 = sign > 0f ? BlitzArena.SwampInner : -BlitzArena.SwampOuter;
            float x1 = sign > 0f ? BlitzArena.SwampOuter : -BlitzArena.SwampInner;
            float xMin = Mathf.Min(x0, x1);
            float xMax = Mathf.Max(x0, x1);
            var existing = Object.FindObjectsOfType<ZNetView>();
            int n = 0;
            for (float x = xMin + 3f; x <= xMax - 2f; x += 7f)
            {
                for (float z = -16f; z <= 16.01f; z += 8f)
                {
                    if (Mathf.Abs(z) < 2.5f)
                    {
                        continue;
                    }

                    var treePos = new Vector3(x, BlitzArena.DeckY, z);
                    if (_swampTree != null && !HasNearby(existing, treePos, 3.2f, "SwampTree", "BlitzSwampTree"))
                    {
                        var tree = Place(_swampTree, treePos, Quaternion.Euler(0f, n * 41f, 0f));
                        if (tree != null)
                        {
                            tree.name = "BlitzSwampTree";
                        }
                    }

                    n++;
                }
            }

            if (_water != null)
            {
                float mid = (xMin + xMax) * 0.5f;
                var puddles = new[]
                {
                    new Vector3(mid, BlitzArena.DeckY + 0.05f, 10f),
                    new Vector3(mid - sign * 8f, BlitzArena.DeckY + 0.05f, -11f),
                    new Vector3(mid + sign * 8f, BlitzArena.DeckY + 0.05f, 6f)
                };
                for (int i = 0; i < puddles.Length; i++)
                {
                    if (HasNearby(existing, puddles[i], 4f, "BlitzSwampWater", "WaterLiquid"))
                    {
                        continue;
                    }

                    var water = Place(_water, puddles[i], Quaternion.identity);
                    if (water != null)
                    {
                        water.name = "BlitzSwampWater";
                    }
                }
            }

            Jotunn.Logger.LogInfo("Blitz swamp sign=" + sign);
        }

        private static bool HasNearby(ZNetView[] views, Vector3 pos, float radius, params string[] tokens)
        {
            if (views == null)
            {
                return false;
            }

            float r2 = radius * radius;
            for (int v = 0; v < views.Length; v++)
            {
                var view = views[v];
                if (view == null)
                {
                    continue;
                }

                if ((view.transform.position - pos).sqrMagnitude > r2)
                {
                    continue;
                }

                string n = view.gameObject.name;
                for (int i = 0; i < tokens.Length; i++)
                {
                    if (n.IndexOf(tokens[i], System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static void StampPlainsProps(float sign)
        {
            PlaceRock(new Vector3(sign * BlitzArena.RockAbsX, BlitzArena.DeckY, -8f));
            PlaceRock(new Vector3(sign * (BlitzArena.RockAbsX + 4f), BlitzArena.DeckY, -12f));
        }

        private static void PlaceRock(Vector3 pos)
        {
            var go = Place(_rock, pos, Quaternion.identity);
            if (go == null)
            {
                return;
            }

            go.name = "BlitzRock";
            foreach (var mine in go.GetComponentsInChildren<MineRock>(true))
            {
                mine.enabled = false;
            }

            foreach (var mine in go.GetComponentsInChildren<MineRock5>(true))
            {
                mine.enabled = false;
            }
        }

        public static void StripMazeLeftovers()
        {
            if (ZNetScene.instance == null)
            {
                return;
            }

            foreach (var view in Object.FindObjectsOfType<ZNetView>())
            {
                if (view == null)
                {
                    continue;
                }

                var go = view.gameObject;
                if (go.GetComponent<Player>() != null)
                {
                    continue;
                }

                Vector3 p = go.transform.position;
                if (!BlitzArena.IsLaneBiome(p.x, p.z))
                {
                    continue;
                }

                foreach (var tm in go.GetComponentsInChildren<TerrainModifier>(true))
                {
                    tm.enabled = false;
                    Object.Destroy(tm);
                }

                string n = go.name;
                if (n.IndexOf("BlitzSafetyFloor", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    continue;
                }

                if (n.IndexOf("BlitzBush", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("shrub", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Bush01", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    DestroyNet(view);
                    continue;
                }

                bool tarLeftover = n.IndexOf("TarLiquid", System.StringComparison.OrdinalIgnoreCase) >= 0
                                   || n.IndexOf("tarlump", System.StringComparison.OrdinalIgnoreCase) >= 0
                                   || n.IndexOf("BlitzTar", System.StringComparison.OrdinalIgnoreCase) >= 0
                                   || n.IndexOf("Pickable_Tar", System.StringComparison.OrdinalIgnoreCase) >= 0
                                   || n.IndexOf("TarPit", System.StringComparison.OrdinalIgnoreCase) >= 0;
                bool sealedLeftover = n.IndexOf("Hildir", System.StringComparison.OrdinalIgnoreCase) >= 0
                                      || n.IndexOf("plainsfortress", System.StringComparison.OrdinalIgnoreCase) >= 0;
                bool innerOutpost = (n.IndexOf("StoneTower", System.StringComparison.OrdinalIgnoreCase) >= 0
                                     || n.IndexOf("GoblinTurret", System.StringComparison.OrdinalIgnoreCase) >= 0)
                                    && Mathf.Abs(p.x) < BlitzArena.SwampInner + 2f;
                if (tarLeftover || sealedLeftover || innerOutpost)
                {
                    ZNetScene.instance.Destroy(go);
                    continue;
                }

                if (p.y < BlitzArena.DeckY - 8f)
                {
                    ZNetScene.instance.Destroy(go);
                    continue;
                }

                if (IsBlitzOwned(go) || IsLaneKeep(n))
                {
                    continue;
                }

                if (go.GetComponent<Location>() != null || go.GetComponent<LocationProxy>() != null)
                {
                    ZNetScene.instance.Destroy(go);
                    continue;
                }

                if (BlitzArena.InBase(p.x, p.z))
                {
                    continue;
                }

                bool junk = n.IndexOf("ashwood_wall", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("ashwood_stair", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("ashwood_pole", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("wood_pole", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("sharpstake", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("darkwood_wall", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("rock4_coast", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("Ygga", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("TarPit", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("TarLiquid", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("tarlump", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("GoblinCamp", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("StoneHenge", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("Hildir", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("plainsfortress", System.StringComparison.OrdinalIgnoreCase) >= 0
                            || n.IndexOf("BlitzTarCarve", System.StringComparison.OrdinalIgnoreCase) >= 0;
                if (junk)
                {
                    ZNetScene.instance.Destroy(go);
                }
            }
        }

        private static string _forcedEnv;

        public static void EnsureSwampWeather()
        {
            if (EnvMan.instance == null || Player.m_localPlayer == null)
            {
                return;
            }

            Vector3 p = Player.m_localPlayer.transform.position;
            string env = BlitzArena.InSwamp(p.x, p.z) ? "Rain" : "";
            if (env == _forcedEnv)
            {
                return;
            }

            _forcedEnv = env;
            EnvMan.instance.SetForceEnvironment(env);
        }

        public static void EnsureSafetyFloor()
        {
            if (GameObject.Find("BlitzSafetyFloor") != null)
            {
                return;
            }

            var go = new GameObject("BlitzSafetyFloor");
            go.transform.position = new Vector3(0f, BlitzArena.DeckY - 2f, 0f);
            var box = go.AddComponent<BoxCollider>();
            box.size = new Vector3(BlitzArena.HalfLength * 2f + 10f, 0.9f, BlitzArena.HalfWidth * 2f + 8f);
            Jotunn.Logger.LogInfo("Blitz safety floor ready");
        }

        public static void RepairHeightmaps()
        {
            foreach (var hmap in Object.FindObjectsOfType<Heightmap>())
            {
                if (hmap == null)
                {
                    continue;
                }

                Vector3 c = hmap.transform.position;
                if (Mathf.Abs(c.x) > 220f || Mathf.Abs(c.z) > 90f)
                {
                    continue;
                }

                hmap.Regenerate();
            }
        }

        private static GameObject PlaceLocation(Vector3 pos, Quaternion rot, params string[] names)
        {
            return PlaceLocation(pos, rot, false, names);
        }

        private static GameObject PlaceLocation(Vector3 pos, Quaternion rot, bool generateDungeon, params string[] names)
        {
            if (ZoneManager.Instance == null)
            {
                return null;
            }

            foreach (var name in names)
            {
                var location = ZoneManager.Instance.GetZoneLocation(name);
                if (location == null)
                {
                    continue;
                }

                location.m_prefab.Load();
                var prefab = location.m_prefab.Asset;
                if (prefab == null)
                {
                    continue;
                }

                ZNetView.StartGhostInit();
                GameObject go;
                try
                {
                    go = Object.Instantiate(prefab, pos, rot);
                }
                finally
                {
                    ZNetView.FinishGhostInit();
                }

                if (go == null)
                {
                    continue;
                }

                go.name = "BlitzLoc_" + name;
                if (!generateDungeon)
                {
                    SanitizeLocation(go, true);
                    HardenLocation(go);
                }

                Jotunn.Logger.LogInfo("Blitz location " + name + " at " + pos);
                return go;
            }

            Jotunn.Logger.LogWarning("Blitz missing location " + names[0]);
            return null;
        }

        private static void SanitizeLocation(GameObject root, bool disableLocation)
        {
            foreach (var spawner in root.GetComponentsInChildren<CreatureSpawner>(true))
            {
                Object.Destroy(spawner.gameObject);
            }

            foreach (var area in root.GetComponentsInChildren<SpawnArea>(true))
            {
                Object.Destroy(area.gameObject);
            }

            foreach (var terrain in root.GetComponentsInChildren<TerrainModifier>(true))
            {
                terrain.enabled = false;
                Object.Destroy(terrain);
            }

            foreach (var character in root.GetComponentsInChildren<Character>(true))
            {
                if (!IsDefense(character))
                {
                    Object.Destroy(character.gameObject);
                }
            }

            var location = root.GetComponent<Location>();
            if (disableLocation && location != null)
            {
                location.enabled = false;
                Object.Destroy(location);
            }

            foreach (var proxy in root.GetComponentsInChildren<LocationProxy>(true))
            {
                Object.Destroy(proxy);
            }

            foreach (var dungeon in root.GetComponentsInChildren<DungeonGenerator>(true))
            {
                try
                {
                    dungeon.Clear();
                }
                catch (System.Exception)
                {
                }

                dungeon.enabled = false;
                Object.Destroy(dungeon);
            }
        }

        private static void HardenLocation(GameObject root)
        {
            if (root == null)
            {
                return;
            }

            foreach (var piece in root.GetComponentsInChildren<Piece>(true))
            {
                piece.m_canBeRemoved = false;
            }

            foreach (var wear in root.GetComponentsInChildren<WearNTear>(true))
            {
                wear.m_noSupportWear = true;
                wear.m_support = 10000f;
                wear.m_health = 1e8f;
                wear.enabled = false;
            }

            foreach (var mine in root.GetComponentsInChildren<MineRock>(true))
            {
                mine.enabled = false;
            }

            foreach (var mine in root.GetComponentsInChildren<MineRock5>(true))
            {
                mine.enabled = false;
            }

            foreach (var destructible in root.GetComponentsInChildren<Destructible>(true))
            {
                destructible.enabled = false;
            }
        }

        private static IEnumerator StampLane()
        {
            yield break;
        }

        private static Vector3 At(float x, float z)
        {
            return At(x, z, BlitzArena.DeckY + 0.05f);
        }

        private static Vector3 At(float x, float z, float y)
        {
            return new Vector3(x, y, z);
        }

        private static GameObject Resolve(params string[] names)
        {
            var scene = ZNetScene.instance;
            if (scene == null)
            {
                return null;
            }

            foreach (var name in names)
            {
                var prefab = scene.GetPrefab(name);
                if (prefab != null)
                {
                    return prefab;
                }
            }

            Jotunn.Logger.LogWarning("Blitz missing prefab " + names[0]);
            return null;
        }

        private static readonly string[][] BuffetMenus =
        {
            new[] { "CookedLoxMeat", "MeatPlatter", "HoneyGlazedChicken" },
            new[] { "MushroomOmelette", "OnionSoup", "FishWraps" },
            new[] { "SeekerAspic", "YggdrasilPorridge", "MisthareSupreme" }
        };

        private static readonly string[][] BuffetLabels =
        {
            new[] { "Cooked Lox Meat", "Meat Platter", "Honey Glazed Chicken" },
            new[] { "Mushroom Omelette", "Onion Soup", "Fish Wraps" },
            new[] { "Seeker Aspic", "Yggdrasil Porridge", "Misthare Supreme" }
        };

        private static readonly string[][] BuffetFallbacks =
        {
            new[] { "CookedMeat", "CookedDeerMeat", "CookedWolfMeat" },
            new[] { "CookedDeerMeat", "Bread", "Honey" },
            new[] { "Honey", "Cloudberry", "BarleyWine" }
        };

        public static void EnsureBuffet()
        {
            PurgeLooseFoodInBases();
            foreach (var piece in Object.FindObjectsOfType<Piece>())
            {
                if (piece == null)
                {
                    continue;
                }

                Vector3 p = piece.transform.position;
                if (!BlitzArena.InBase(p.x, p.z))
                {
                    continue;
                }

                if (piece.name.IndexOf("piece_table", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    int menu = p.z < -4f ? 0 : p.z > 4f ? 2 : 1;
                    int hosts = CountBuffetHosts(piece.transform);
                    if (hosts == 3)
                    {
                        continue;
                    }

                    if (hosts != 0)
                    {
                        ClearBuffetHosts(piece.transform);
                    }

                    AttachMenu(piece, menu);
                }

                if (piece.name.IndexOf("guard_stone", System.StringComparison.OrdinalIgnoreCase) >= 0
                    && CountPukeHosts(piece.transform) == 0)
                {
                    AttachPuke(piece);
                }
            }
        }

        public static void PurgeLooseFoodInBases()
        {
            if (ZNetScene.instance == null)
            {
                return;
            }

            foreach (var drop in Object.FindObjectsOfType<ItemDrop>())
            {
                if (drop == null)
                {
                    continue;
                }

                Vector3 p = drop.transform.position;
                if (!BlitzArena.OnIsland(p.x, p.z) && !BlitzArena.InBase(p.x, p.z))
                {
                    continue;
                }

                if (drop.GetComponentInParent<Player>() != null
                    || drop.GetComponentInParent<BlitzBuffet>() != null)
                {
                    continue;
                }

                var view = drop.GetComponent<ZNetView>();
                if (view == null)
                {
                    drop.enabled = false;
                    foreach (var col in drop.GetComponentsInChildren<Collider>(true))
                    {
                        col.enabled = false;
                    }

                    continue;
                }

                DestroyNet(view);
            }
        }

        private static int CountBuffetHosts(Transform parent)
        {
            int n = 0;
            var hosts = parent.GetComponentsInChildren<BlitzBuffet>(true);
            for (int i = 0; i < hosts.Length; i++)
            {
                if (hosts[i] != null && !hosts[i].IsPuke)
                {
                    n++;
                }
            }

            return n;
        }

        private static int CountPukeHosts(Transform parent)
        {
            int n = 0;
            var hosts = parent.GetComponentsInChildren<BlitzBuffet>(true);
            for (int i = 0; i < hosts.Length; i++)
            {
                if (hosts[i] != null && hosts[i].IsPuke)
                {
                    n++;
                }
            }

            return n;
        }

        private static void ClearBuffetHosts(Transform parent)
        {
            var hosts = parent.GetComponentsInChildren<BlitzBuffet>(true);
            for (int i = hosts.Length - 1; i >= 0; i--)
            {
                if (hosts[i] != null)
                {
                    Object.DestroyImmediate(hosts[i].gameObject);
                }
            }
        }

        private static void AttachMenu(Piece table, int menu)
        {
            var names = BuffetMenus[menu];
            var labels = BuffetLabels[menu];
            var fallbacks = BuffetFallbacks[menu];
            for (int i = 0; i < names.Length; i++)
            {
                string prefabName = ResolveItemName(names[i], fallbacks[i]);
                if (prefabName == null)
                {
                    Jotunn.Logger.LogWarning("Blitz buffet missing " + names[i]);
                    continue;
                }

                var host = new GameObject("BlitzBuffet_" + prefabName);
                host.layer = table.gameObject.layer;
                host.transform.SetParent(table.transform, false);
                host.transform.localPosition = new Vector3((i - 1) * 1.15f, 0.95f, 0f);
                var col = host.AddComponent<SphereCollider>();
                col.radius = 1.05f;
                col.isTrigger = false;
                var buffet = host.AddComponent<BlitzBuffet>();
                buffet.FoodPrefab = prefabName;
                buffet.DisplayName = labels[i];
                AttachFoodVisual(host.transform, prefabName);
            }

            Jotunn.Logger.LogInfo("Blitz buffet table " + (menu + 1) + " at " + table.transform.position);
        }

        private static void AttachFoodVisual(Transform host, string prefabName)
        {
            GameObject prefab = null;
            if (ObjectDB.instance != null)
            {
                prefab = ObjectDB.instance.GetItemPrefab(prefabName);
            }

            if (prefab == null && ZNetScene.instance != null)
            {
                prefab = ZNetScene.instance.GetPrefab(prefabName);
            }

            if (prefab == null)
            {
                return;
            }

            ZNetView.StartGhostInit();
            GameObject vis;
            try
            {
                vis = Object.Instantiate(prefab, host);
                StripVisualNet(vis);
            }
            finally
            {
                ZNetView.FinishGhostInit();
            }

            vis.name = "BlitzFoodVis";
            vis.transform.localPosition = Vector3.zero;
            vis.transform.localRotation = Quaternion.identity;
            vis.transform.localScale = Vector3.one;
        }

        private static void StripVisualNet(GameObject vis)
        {
            foreach (var nv in vis.GetComponentsInChildren<ZNetView>(true))
            {
                nv.enabled = false;
                Object.DestroyImmediate(nv);
            }

            foreach (var drop in vis.GetComponentsInChildren<ItemDrop>(true))
            {
                drop.enabled = false;
                Object.DestroyImmediate(drop);
            }

            foreach (var body in vis.GetComponentsInChildren<Rigidbody>(true))
            {
                Object.DestroyImmediate(body);
            }

            foreach (var col in vis.GetComponentsInChildren<Collider>(true))
            {
                Object.DestroyImmediate(col);
            }

            foreach (var sync in vis.GetComponentsInChildren<ZSyncTransform>(true))
            {
                Object.DestroyImmediate(sync);
            }
        }

        private static void AttachPuke(Piece ward)
        {
            foreach (var existing in ward.GetComponentsInChildren<BlitzBuffet>(true))
            {
                if (existing.IsPuke)
                {
                    return;
                }
            }

            string prefabName = ResolveItemName("Pukeberries", "Pukeberry");
            if (prefabName == null)
            {
                Jotunn.Logger.LogWarning("Blitz missing Pukeberries");
                return;
            }

            var host = new GameObject("BlitzBuffet_Pukeberries");
            host.layer = ward.gameObject.layer;
            host.transform.SetParent(ward.transform, false);
            host.transform.localPosition = new Vector3(0f, 0.4f, 1.6f);
            var col = host.AddComponent<SphereCollider>();
            col.radius = 0.85f;
            col.isTrigger = false;
            var buffet = host.AddComponent<BlitzBuffet>();
            buffet.FoodPrefab = prefabName;
            buffet.DisplayName = "Pukeberries";
            buffet.IsPuke = true;

            AttachFoodVisual(host.transform, prefabName);
            Jotunn.Logger.LogInfo("Blitz pukeberries at " + ward.transform.position);
        }

        private static string ResolveItemName(string primary, string fallback)
        {
            if (HasItem(primary))
            {
                return primary;
            }

            if (HasItem(fallback))
            {
                return fallback;
            }

            return HasItem("CookedMeat") ? "CookedMeat" : null;
        }

        private static bool HasItem(string name)
        {
            if (ObjectDB.instance != null && ObjectDB.instance.GetItemPrefab(name) != null)
            {
                return true;
            }

            return ZNetScene.instance != null && ZNetScene.instance.GetPrefab(name) != null;
        }

        private static GameObject Place(GameObject prefab, Vector3 pos, Quaternion rot)
        {
            if (prefab == null || ZNetScene.instance == null)
            {
                return null;
            }

            ZNetView.StartGhostInit();
            GameObject go;
            try
            {
                go = Object.Instantiate(prefab, pos, rot);
            }
            finally
            {
                ZNetView.FinishGhostInit();
            }

            if (go == null)
            {
                return null;
            }

            HardenLocation(go);

            foreach (var tm in go.GetComponentsInChildren<TerrainModifier>(true))
            {
                tm.enabled = false;
                Object.Destroy(tm);
            }

            return go;
        }
    }
}
