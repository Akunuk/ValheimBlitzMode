using HarmonyLib;
using UnityEngine;
using XBlitz.Draft;

namespace XBlitz.Patches
{
    [HarmonyPatch]
    internal static class PowerSplitPatch
    {
        private static Projectile _live;
        private static bool _splitUsed;
        private static bool _splitting;

        [HarmonyPatch(typeof(Projectile), nameof(Projectile.Setup))]
        [HarmonyPostfix]
        private static void TrackFireball(Projectile __instance, Character owner, ItemDrop.ItemData item)
        {
            if (_splitting)
            {
                return;
            }

            var player = owner as Player;
            if (!PowerUtil.IsSplitMage(player, item))
            {
                return;
            }

            _live = __instance;
            _splitUsed = false;
        }

        [HarmonyPatch(typeof(Projectile), nameof(Projectile.OnHit))]
        [HarmonyPostfix]
        private static void ClearOnHit(Projectile __instance)
        {
            if (__instance == _live)
            {
                _live = null;
            }
        }

        [HarmonyPatch(typeof(Attack), nameof(Attack.Start))]
        [HarmonyPrefix]
        private static bool RecastSplit(
            Attack __instance,
            Humanoid character,
            ItemDrop.ItemData weapon)
        {
            var player = character as Player;
            if (!PowerUtil.IsSplitMage(player, weapon))
            {
                return true;
            }

            if (_splitUsed || !IsLive(_live))
            {
                return true;
            }

            Split(_live, player, weapon);
            _splitUsed = true;
            _live = null;
            return false;
        }

        private static bool IsLive(Projectile projectile)
        {
            return projectile != null && projectile && !projectile.m_didHit;
        }

        private static void Split(Projectile source, Player player, ItemDrop.ItemData weapon)
        {
            var prefab = weapon?.m_shared?.m_attack?.m_attackProjectile;
            if (prefab == null)
            {
                prefab = source.gameObject;
            }

            int count = PowerUtil.SplitCount(player);
            Vector3 pos = source.transform.position;
            Vector3 vel = source.m_vel;
            float speed = vel.magnitude;
            if (speed < 8f)
            {
                speed = 25f;
            }

            Vector3 fwd = vel.sqrMagnitude > 0.05f ? vel.normalized : source.transform.forward;
            Vector3 up = Vector3.up;
            if (Mathf.Abs(Vector3.Dot(fwd, up)) > 0.92f)
            {
                up = Vector3.right;
            }

            Vector3 right = Vector3.Cross(up, fwd).normalized;
            float cone = count <= 2 ? 9f : count <= 4 ? 15f : 20f;
            float noise = source.m_hitNoise;
            var hitData = source.m_originalHitData;
            var ammo = source.m_ammo;

            _splitting = true;
            try
            {
                for (int i = 0; i < count; i++)
                {
                    float yaw = 360f * i / count;
                    Vector3 dir = Quaternion.AngleAxis(yaw, fwd) * (Quaternion.AngleAxis(cone, right) * fwd);
                    var go = Object.Instantiate(prefab, pos, Quaternion.LookRotation(dir));
                    var proj = go.GetComponent<Projectile>();
                    if (proj == null)
                    {
                        Object.Destroy(go);
                        continue;
                    }

                    proj.Setup(player, dir * speed, noise, hitData, weapon, ammo);
                }
            }
            finally
            {
                _splitting = false;
            }

            Object.Destroy(source.gameObject);
            Jotunn.Logger.LogInfo($"Blitz split into {count}");
        }
    }
}
