using HarmonyLib;

namespace XBlitz.Patches
{
    internal static class ScoutSpeedPatch
    {
        [HarmonyPatch(typeof(Player), nameof(Player.GetJogSpeedFactor))]
        [HarmonyPostfix]
        private static void Jog(Player __instance, ref float __result)
        {
            if (CombatPatches.TryGetScoutSpeed(__instance, out float bonus))
            {
                __result += bonus;
            }
        }

        [HarmonyPatch(typeof(Player), nameof(Player.GetRunSpeedFactor))]
        [HarmonyPostfix]
        private static void Run(Player __instance, ref float __result)
        {
            if (CombatPatches.TryGetScoutSpeed(__instance, out float bonus))
            {
                __result += bonus;
            }
        }
    }
}
