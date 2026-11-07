using HarmonyLib;
using UnityEngine;
using XBlitz.Map;

namespace XBlitz.Patches
{
    internal static class HeightmapGetHeightPatch
    {
        internal static void Apply(Harmony harmony)
        {
            var method = AccessTools.DeclaredMethod(
                typeof(Heightmap),
                "GetHeight",
                new[] { typeof(Vector3), typeof(float).MakeByRefType() });
            if (method == null)
            {
                Jotunn.Logger.LogError("XBlitz: Heightmap.GetHeight(Vector3, out float) missing");
                return;
            }

            harmony.Patch(method, prefix: new HarmonyMethod(typeof(HeightmapGetHeightPatch), nameof(Prefix)));
            Jotunn.Logger.LogInfo("XBlitz: patched Heightmap.GetHeight(out float)");
        }

        private static bool Prefix(Vector3 worldPos, ref float height, ref bool __result)
        {
            if (XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value)
            {
                return true;
            }

            if (!BlitzArena.IsLaneBiome(worldPos.x, worldPos.z))
            {
                return true;
            }

            height = BlitzArena.Height(worldPos.x, worldPos.z);
            __result = true;
            return false;
        }
    }
}
