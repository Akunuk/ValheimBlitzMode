using HarmonyLib;
using UnityEngine;
using XBlitz.Map;

namespace XBlitz.Patches
{
    [HarmonyPatch]
    internal static class LaneProtectPatch
    {
        [HarmonyPatch(typeof(WearNTear), nameof(WearNTear.UpdateSupport))]
        [HarmonyPrefix]
        private static bool KeepArenaPieces(WearNTear __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(WearNTear), nameof(WearNTear.Damage))]
        [HarmonyPrefix]
        private static bool InvincibleArena(WearNTear __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(WearNTear), nameof(WearNTear.ApplyDamage))]
        [HarmonyPrefix]
        private static bool NoWearApply(WearNTear __instance, ref bool __result)
        {
            if (!ArenaPatchUtil.BlockLane(__instance))
            {
                return true;
            }

            __result = false;
            return false;
        }

        [HarmonyPatch(typeof(WearNTear), "RPC_Damage")]
        [HarmonyPrefix]
        private static bool NoWearRpcDamage(WearNTear __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(WearNTear), nameof(WearNTear.Remove))]
        [HarmonyPrefix]
        private static bool KeepArenaRemove(WearNTear __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(WearNTear), "RPC_Remove")]
        [HarmonyPrefix]
        private static bool NoWearRpcRemove(WearNTear __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(WearNTear), "Destroy")]
        [HarmonyPrefix]
        private static bool NoWearDestroy(WearNTear __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(WearNTear), "CanBeRemoved")]
        [HarmonyPrefix]
        private static bool NoWearHammer(WearNTear __instance, ref bool __result)
        {
            if (!ArenaPatchUtil.BlockLane(__instance))
            {
                return true;
            }

            __result = false;
            return false;
        }

        [HarmonyPatch(typeof(Piece), nameof(Piece.CanBeRemoved))]
        [HarmonyPrefix]
        private static bool NoPieceHammer(Piece __instance, ref bool __result)
        {
            if (!ArenaPatchUtil.BlockLane(__instance))
            {
                return true;
            }

            __result = false;
            return false;
        }

        [HarmonyPatch(typeof(Destructible), nameof(Destructible.Damage))]
        [HarmonyPrefix]
        private static bool NoDestructibleDamage(Destructible __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(Destructible), "RPC_Damage")]
        [HarmonyPrefix]
        private static bool NoDestructibleRpc(Destructible __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(Destructible), nameof(Destructible.DestroyNow))]
        [HarmonyPrefix]
        private static bool NoDestructibleNow(Destructible __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(Destructible), nameof(Destructible.Destroy))]
        [HarmonyPrefix]
        private static bool NoDestructibleDestroy(Destructible __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(MineRock), nameof(MineRock.Damage))]
        [HarmonyPrefix]
        private static bool NoMineRock(MineRock __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(MineRock), "RPC_Hit")]
        [HarmonyPrefix]
        private static bool NoMineRockHit(MineRock __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(MineRock5), nameof(MineRock5.Damage))]
        [HarmonyPrefix]
        private static bool NoMineRock5(MineRock5 __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(MineRock5), "RPC_Damage")]
        [HarmonyPrefix]
        private static bool NoMineRock5Rpc(MineRock5 __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance);
        }

        [HarmonyPatch(typeof(MineRock5), "DamageArea")]
        [HarmonyPrefix]
        private static bool NoMineRock5Area(MineRock5 __instance, ref bool __result)
        {
            if (!ArenaPatchUtil.BlockLane(__instance))
            {
                return true;
            }

            __result = false;
            return false;
        }

        [HarmonyPatch(typeof(Character), nameof(Character.Damage))]
        [HarmonyPrefix]
        private static bool NoDefenseDamage(Character __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance) || !BlitzMapStamp.IsDefense(__instance);
        }

        [HarmonyPatch(typeof(Character), "RPC_Damage")]
        [HarmonyPrefix]
        private static bool NoDefenseRpc(Character __instance)
        {
            return !ArenaPatchUtil.BlockLane(__instance) || !BlitzMapStamp.IsDefense(__instance);
        }

        [HarmonyPatch(typeof(TerrainComp), "ApplyToHeightmap")]
        [HarmonyPrefix]
        private static bool NoLaneTerrainComp(TerrainComp __instance)
        {
            return !ArenaPatchUtil.LaneTerrain(__instance);
        }
    }
}
