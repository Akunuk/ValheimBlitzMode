using HarmonyLib;
using UnityEngine;
using XBlitz.Draft;

namespace XBlitz.Patches
{
    [HarmonyPatch(typeof(Skills), nameof(Skills.RaiseSkill))]
    internal static class SkillProgressPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Skills __instance, Skills.SkillType skillType, out int __state)
        {
            __state = 0;
            var player = __instance.GetComponent<Player>();
            if (player != null)
            {
                __state = Mathf.FloorToInt(player.GetSkillLevel(skillType));
            }
        }

        [HarmonyPostfix]
        private static void Postfix(Skills __instance, Skills.SkillType skillType, int __state)
        {
            var player = __instance.GetComponent<Player>();
            if (player == null || player != Player.m_localPlayer)
            {
                return;
            }

            int after = Mathf.FloorToInt(player.GetSkillLevel(skillType));
            if (after <= __state)
            {
                return;
            }

            Jotunn.Logger.LogInfo($"Blitz skill {skillType} {__state}->{after}");
            ProgressionController.OnSkillRaised(player, skillType);
        }
    }
}
