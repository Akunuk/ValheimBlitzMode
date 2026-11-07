using HarmonyLib;
using UnityEngine;
using XBlitz.Map;

namespace XBlitz.Patches
{
    [HarmonyPatch]
    internal static class ArenaSpawnPatch
    {
        private static float _spawnWait;

        [HarmonyPatch(typeof(Game), nameof(Game.FindSpawnPoint))]
        [HarmonyPrefix]
        private static bool FindSpawnPoint(
            ref Vector3 point,
            ref bool usedLogoutPoint,
            float dt,
            ref bool __result)
        {
            if (XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value)
            {
                return true;
            }

            Vector3 spawn = BlitzArena.BlueSpawn;
            usedLogoutPoint = false;
            _spawnWait += dt;
            if (ZNet.instance != null)
            {
                ZNet.instance.SetReferencePosition(spawn);
            }

            bool ready = ZNetScene.instance != null && ZNetScene.instance.IsAreaReady(spawn);
            if (!ready && _spawnWait < 6f)
            {
                point = spawn;
                __result = false;
                return false;
            }

            point = new Vector3(spawn.x, BlitzArena.DeckY + 2f, spawn.z);
            __result = true;
            _spawnWait = 0f;
            Jotunn.Logger.LogInfo($"Blitz arena: spawn {point} ready={ready}");
            return false;
        }

        [HarmonyPatch(typeof(ZoneSystem), nameof(ZoneSystem.GenerateLocations))]
        [HarmonyPrefix]
        private static bool SkipVanillaLocations(ZoneSystem __instance)
        {
            if (XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value)
            {
                return true;
            }

            __instance.LocationsGenerated = true;
            Jotunn.Logger.LogInfo("Blitz arena: skipped vanilla location generation");
            return false;
        }

        [HarmonyPatch(typeof(ZoneSystem), nameof(ZoneSystem.PlaceVegetation))]
        [HarmonyPrefix]
        private static bool SkipVegetation()
        {
            return XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value;
        }

        [HarmonyPatch(typeof(SpawnSystem), nameof(SpawnSystem.UpdateSpawning))]
        [HarmonyPrefix]
        private static bool SkipSpawns()
        {
            return XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value;
        }

        [HarmonyPatch(typeof(CreatureSpawner), nameof(CreatureSpawner.UpdateSpawner))]
        [HarmonyPrefix]
        private static bool SkipCreatureSpawners()
        {
            return XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value;
        }

        [HarmonyPatch(typeof(SpawnArea), nameof(SpawnArea.UpdateSpawn))]
        [HarmonyPrefix]
        private static bool SkipSpawnAreas()
        {
            return XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value;
        }

        [HarmonyPatch(typeof(RandEventSystem), nameof(RandEventSystem.UpdateRandomEvent))]
        [HarmonyPrefix]
        private static bool SkipRaids()
        {
            return XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value;
        }
    }
}
