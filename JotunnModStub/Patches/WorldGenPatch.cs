using System.Collections;
using HarmonyLib;
using UnityEngine;
using XBlitz.Map;

namespace XBlitz.Patches
{
    [HarmonyPatch]
    internal static class WorldGenPatch
    {
        [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.GetBiome), typeof(float), typeof(float), typeof(float), typeof(bool))]
        [HarmonyPrefix]
        private static bool GetBiome(
            WorldGenerator __instance,
            float wx,
            float wy,
            ref Heightmap.Biome __result)
        {
            if (!ArenaPatchUtil.ArenaOn(__instance))
            {
                return true;
            }

            __result = BlitzArena.LaneBiome(wx, wy);
            return false;
        }

        [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.GetBiomeHeight))]
        [HarmonyPrefix]
        private static bool GetBiomeHeight(
            WorldGenerator __instance,
            Heightmap.Biome biome,
            float wx,
            float wy,
            ref Color mask,
            bool preGeneration,
            bool riverPreDN,
            ref float __result)
        {
            if (!ArenaPatchUtil.ArenaOn(__instance))
            {
                return true;
            }

            mask = new Color(0f, 0f, 0f, 0f);
            __result = BlitzArena.Height(wx, wy);
            return false;
        }

        [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.GetHeight), typeof(float), typeof(float))]
        [HarmonyPrefix]
        private static bool GetHeight(WorldGenerator __instance, float wx, float wy, ref float __result)
        {
            if (!ArenaPatchUtil.ArenaOn(__instance))
            {
                return true;
            }

            __result = BlitzArena.Height(wx, wy);
            return false;
        }

        [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.GetForestFactor))]
        [HarmonyPrefix]
        private static bool NoForest(Vector3 pos, ref float __result)
        {
            if (XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value)
            {
                return true;
            }

            __result = 0f;
            return false;
        }

        [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.Pregenerate))]
        [HarmonyPrefix]
        private static bool SkipRivers(WorldGenerator __instance)
        {
            if (!ArenaPatchUtil.ArenaOn(__instance))
            {
                return true;
            }

            ArenaPatchUtil.ClearList(__instance, "m_lakes");
            ArenaPatchUtil.ClearList(__instance, "m_rivers");
            ArenaPatchUtil.ClearList(__instance, "m_streams");
            Jotunn.Logger.LogInfo("Blitz arena: skipped lakes/rivers");
            return false;
        }
    }

    [HarmonyPatch(typeof(WorldGenerator), nameof(WorldGenerator.GetHeight), typeof(Vector3))]
    internal static class WorldGetHeightVecPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(WorldGenerator __instance, Vector3 p, ref float __result)
        {
            if (!ArenaPatchUtil.ArenaOn(__instance))
            {
                return true;
            }

            __result = BlitzArena.Height(p.x, p.z);
            return false;
        }
    }

    [HarmonyPatch(typeof(Heightmap), nameof(Heightmap.GetBiome), typeof(Vector3), typeof(float), typeof(bool))]
    internal static class HeightmapBiomePatch
    {
        [HarmonyPrefix]
        private static bool Prefix(
            Vector3 point,
            float oceanLevel,
            bool waterAlwaysOcean,
            ref Heightmap.Biome __result)
        {
            if (XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value)
            {
                return true;
            }

            if (!BlitzArena.IsLaneBiome(point.x, point.z))
            {
                return true;
            }

            __result = BlitzArena.LaneBiome(point.x, point.z);
            return false;
        }
    }

    internal static class ArenaPatchUtil
    {
        internal static bool ArenaOn(WorldGenerator generator)
        {
            if (XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value)
            {
                return false;
            }

            return generator != null && generator.m_world != null && !generator.m_world.m_menu;
        }

        internal static bool BlockLane(Component component)
        {
            if (component == null
                || XBlitzPlugin.EnableArenaMap == null
                || !XBlitzPlugin.EnableArenaMap.Value)
            {
                return false;
            }

            Vector3 p = component.transform.position;
            return BlitzArena.IsLaneBiome(p.x, p.z);
        }

        internal static bool LaneTerrain(Behaviour component)
        {
            if (!BlockLane(component))
            {
                return false;
            }

            component.enabled = false;
            return true;
        }

        internal static void ClearList(object instance, string fieldName)
        {
            var field = AccessTools.Field(instance.GetType(), fieldName);
            if (field == null)
            {
                return;
            }

            var list = field.GetValue(instance) as IList;
            if (list != null)
            {
                list.Clear();
                return;
            }

            field.SetValue(instance, System.Activator.CreateInstance(field.FieldType));
        }
    }
}
