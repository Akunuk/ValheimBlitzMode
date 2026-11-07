using HarmonyLib;
using UnityEngine;
using XBlitz.Draft;

namespace XBlitz.Patches
{
    [HarmonyPatch]
    internal static class PowerMeteorPatch
    {
        private const float AimRange = 80f;

        [HarmonyPatch(typeof(Attack), nameof(Attack.GetProjectileSpawnPoint))]
        [HarmonyPostfix]
        private static void SpawnFromSky(Attack __instance, ref Vector3 spawnPoint, ref Vector3 aimDir)
        {
            if (!TryGetMeteorScale(__instance.m_character as Player, __instance.m_weapon, out float height, out _))
            {
                return;
            }

            Vector3 target = AimPoint(spawnPoint, aimDir);
            spawnPoint = target + Vector3.up * height;
            aimDir = Vector3.down;
        }

        [HarmonyPatch(typeof(Projectile), nameof(Projectile.Setup))]
        [HarmonyPostfix]
        private static void ScaleMeteor(
            Projectile __instance,
            Character owner,
            ItemDrop.ItemData item)
        {
            if (__instance.GetComponent<BlitzMeteorShard>() != null)
            {
                __instance.m_aoe = 0.7f;
                __instance.m_rayRadius = 0.12f;
                __instance.transform.localScale = Vector3.one;
                return;
            }

            if (!TryGetMeteorScale(owner as Player, item, out _, out float scale))
            {
                return;
            }

            __instance.transform.localScale = Vector3.one * scale;
            __instance.m_aoe = Mathf.Min(5f, Mathf.Max(0.6f, __instance.m_aoe) * Mathf.Min(scale, 2.5f));
            __instance.m_rayRadius *= Mathf.Max(1f, Mathf.Min(scale, 2.5f));
            __instance.m_gravity = Mathf.Max(__instance.m_gravity, 25f);
            __instance.m_ttl = Mathf.Max(__instance.m_ttl, 8f);
            __instance.m_vel = Vector3.down * Mathf.Max(__instance.m_vel.magnitude, 55f);

            if (__instance.m_visual != null)
            {
                __instance.m_visual.transform.localScale = Vector3.one * scale;
            }

            foreach (var ps in __instance.GetComponentsInChildren<ParticleSystem>(true))
            {
                var main = ps.main;
                main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            }

            Jotunn.Logger.LogInfo($"Blitz meteor: scale {scale:0.00} aoe {__instance.m_aoe:0.00}");
        }

        [HarmonyPatch(typeof(Projectile), nameof(Projectile.OnHit))]
        [HarmonyPostfix]
        private static void OnMeteorHit(
            Projectile __instance,
            Collider collider,
            Vector3 hitPoint,
            bool water)
        {
            bool shard = __instance.GetComponent<BlitzMeteorShard>() != null;
            var player = __instance.m_owner as Player;
            if (player == null || LoadoutStore.GetPath(player) != "fire_meteor")
            {
                return;
            }

            if (!PowerUtil.IsFireStaff(__instance.m_weapon) || PowerUtil.SuppressMeteorRedirect)
            {
                return;
            }

            if (LoadoutStore.HasLava(player)
                && !water
                && __instance.GetComponent<BlitzLavaDropped>() == null)
            {
                Vector3 lavaAt = hitPoint;
                if (BlitzLavaZone.TrySnapToGround(ref lavaAt))
                {
                    __instance.gameObject.AddComponent<BlitzLavaDropped>();
                    Jotunn.Logger.LogInfo($"Blitz lava on {(shard ? "shard" : "meteor")} hit {lavaAt}");
                    BlitzLavaZone.Spawn(lavaAt, player);
                }
            }

            if (!shard && LoadoutStore.HasUpgrade(player, "fire_meteor_split"))
            {
                SplitOnLanding(__instance, player, hitPoint);
            }
        }

        private static void SplitOnLanding(Projectile source, Player player, Vector3 hitPoint)
        {
            var prefab = source.m_weapon?.m_shared?.m_attack?.m_attackProjectile;
            if (prefab == null)
            {
                return;
            }

            Vector3 side = Vector3.right;
            if (GameCamera.instance != null)
            {
                side = Vector3.Cross(Vector3.up, GameCamera.instance.transform.forward);
            }

            if (side.sqrMagnitude < 0.01f)
            {
                side = player.transform.right;
            }

            side.y = 0f;
            side.Normalize();

            const float Height = 2.6f;
            const float Offset = 1.4f;
            Vector3 velLeft = side * 3.2f + Vector3.up * 5.5f;
            Vector3 velRight = -side * 3.2f + Vector3.up * 5.5f;
            Vector3 leftPos = hitPoint + side * Offset + Vector3.up * Height;
            Vector3 rightPos = hitPoint - side * Offset + Vector3.up * Height;

            PowerUtil.SuppressMeteorRedirect = true;
            try
            {
                SpawnChild(prefab, player, source, leftPos, velLeft);
                SpawnChild(prefab, player, source, rightPos, velRight);
            }
            finally
            {
                PowerUtil.SuppressMeteorRedirect = false;
            }

            Jotunn.Logger.LogInfo("Blitz meteor split 2 close hops");
        }

        private static void SpawnChild(
            GameObject prefab,
            Player player,
            Projectile source,
            Vector3 pos,
            Vector3 vel)
        {
            var go = Object.Instantiate(prefab, pos, Quaternion.LookRotation(vel.sqrMagnitude > 0.01f ? vel : Vector3.up));
            var proj = go.GetComponent<Projectile>();
            if (proj == null)
            {
                Object.Destroy(go);
                return;
            }

            go.AddComponent<BlitzMeteorShard>();
            proj.Setup(player, vel, source.m_hitNoise, source.m_originalHitData, source.m_weapon, source.m_ammo);
            proj.m_aoe = 0.7f;
            proj.m_rayRadius = 0.12f;
            proj.m_gravity = 20f;
            proj.m_ttl = 3f;
            proj.transform.localScale = Vector3.one;
        }

        private static bool TryGetMeteorScale(
            Player player,
            ItemDrop.ItemData weapon,
            out float height,
            out float scale)
        {
            height = 24f;
            scale = 1.15f;
            if (PowerUtil.SuppressMeteorRedirect
                || player == null
                || !player.IsOwner()
                || !PowerUtil.IsFireStaff(weapon)
                || LoadoutStore.GetPath(player) != "fire_meteor")
            {
                return false;
            }

            int rank = LoadoutStore.GetMeteorSize(player);
            scale = LoadoutStore.MeteorScale(rank);
            height = 24f + rank * 8f;
            return true;
        }

        private static Vector3 AimPoint(Vector3 fallbackOrigin, Vector3 fallbackDir)
        {
            Vector3 origin = fallbackOrigin;
            Vector3 dir = fallbackDir.sqrMagnitude > 0.01f ? fallbackDir.normalized : Vector3.forward;
            if (GameCamera.instance != null)
            {
                origin = GameCamera.instance.transform.position;
                dir = GameCamera.instance.transform.forward;
            }

            int mask = Projectile.s_rayMaskSolids != 0
                ? Projectile.s_rayMaskSolids
                : LayerMask.GetMask("Default", "static_solid", "Default_small", "piece", "terrain", "character");

            if (Physics.Raycast(origin, dir, out RaycastHit hit, AimRange, mask))
            {
                return hit.point;
            }

            return origin + dir * 40f;
        }
    }

    internal class BlitzMeteorShard : MonoBehaviour
    {
    }
}
