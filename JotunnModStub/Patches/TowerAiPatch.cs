using HarmonyLib;
using UnityEngine;
using XBlitz.Map;

namespace XBlitz.Patches
{
    [HarmonyPatch]
    internal static class TowerAiPatch
    {
        [HarmonyPatch(typeof(BaseAI), nameof(BaseAI.IsEnemy), typeof(Character))]
        [HarmonyPrefix]
        private static bool TowerTarget(BaseAI __instance, Character other, ref bool __result)
        {
            if (XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value)
            {
                return true;
            }

            var self = __instance != null ? __instance.m_character : null;
            if (self == null || other == null)
            {
                return true;
            }

            bool selfTurret = BlitzMapStamp.IsDefense(self);
            bool otherTurret = BlitzMapStamp.IsDefense(other);
            if (!selfTurret && !otherTurret)
            {
                return true;
            }

            if (selfTurret && otherTurret)
            {
                __result = false;
                return false;
            }

            var turret = selfTurret ? self : other;
            var target = selfTurret ? other : self;
            float tx = turret.transform.position.x;
            float ox = target.transform.position.x;
            if (target is Player && BlitzArena.InBase(ox, target.transform.position.z))
            {
                __result = false;
                return false;
            }

            __result = tx * ox < 0f;
            return false;
        }
    }
}
