using HarmonyLib;
using UnityEngine;

namespace XBlitz.Patches
{
    internal static class DungeonSkipPatch
    {
        internal static void Apply(Harmony harmony)
        {
            foreach (var method in AccessTools.GetDeclaredMethods(typeof(DungeonGenerator)))
            {
                if (method.IsSpecialName)
                {
                    continue;
                }

                string n = method.Name;
                if (n != "Generate" && n != "Load" && n != "Spawn")
                {
                    continue;
                }

                try
                {
                    harmony.Patch(method, prefix: new HarmonyMethod(typeof(DungeonSkipPatch), nameof(SkipDungeon)));
                    Jotunn.Logger.LogInfo("XBlitz: skip DungeonGenerator." + n);
                }
                catch (System.Exception e)
                {
                    Jotunn.Logger.LogWarning("XBlitz: DungeonGenerator." + n + " " + e.Message);
                }
            }

            PatchProxy(harmony, "SpawnLocation");
            PatchProxy(harmony, "Update");
        }

        private static void PatchProxy(Harmony harmony, string name)
        {
            var method = AccessTools.DeclaredMethod(typeof(LocationProxy), name);
            if (method == null)
            {
                Jotunn.Logger.LogWarning("XBlitz: LocationProxy." + name + " missing");
                return;
            }

            try
            {
                harmony.Patch(method, prefix: new HarmonyMethod(typeof(DungeonSkipPatch), nameof(SkipProxy)));
                Jotunn.Logger.LogInfo("XBlitz: skip LocationProxy." + name);
            }
            catch (System.Exception e)
            {
                Jotunn.Logger.LogWarning("XBlitz: LocationProxy." + name + " " + e.Message);
            }
        }

        private static bool SkipDungeon()
        {
            return XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value;
        }

        private static bool SkipProxy(LocationProxy __instance)
        {
            return XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value;
        }
    }
}
