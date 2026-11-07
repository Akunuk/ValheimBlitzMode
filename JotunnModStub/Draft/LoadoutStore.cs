using System;
using System.Collections.Generic;
using Jotunn;
using UnityEngine;

namespace XBlitz.Draft
{
    internal static class LoadoutStore
    {
        public const string ClassKey = "xblitz.class";
        public const string BuildKey = "xblitz.build";
        public const string PathKey = "xblitz.path";
        public const string UpgradesKey = "xblitz.upgrades";
        public const string PowerPicksKey = "xblitz.powerpicks";
        public const string MeteorSizeKey = "xblitz.meteor_size";
        public const string LavaKey = "xblitz.lava";

        public static bool TryGet(Player player, out string classId, out BuildId build)
        {
            classId = null;
            build = BuildId.None;
            if (player == null || player.m_nview == null || !player.m_nview.IsValid())
            {
                return false;
            }

            var zdo = player.m_nview.GetZDO();
            if (zdo == null)
            {
                return false;
            }

            classId = zdo.GetString(ClassKey, string.Empty);
            string buildRaw = zdo.GetString(BuildKey, string.Empty);
            if (string.IsNullOrEmpty(classId) || !TryParseBuild(buildRaw, out build))
            {
                return false;
            }

            return ClassCatalog.Get(classId) != null;
        }

        public static void Save(Player player, string classId, BuildId build)
        {
            if (player == null || player.m_nview == null || !player.m_nview.IsValid())
            {
                Jotunn.Logger.LogWarning("Cannot save Blitz loadout: player ZDO missing");
                return;
            }

            var zdo = player.m_nview.GetZDO();
            zdo.Set(ClassKey, classId);
            zdo.Set(BuildKey, build.ToString());
            Jotunn.Logger.LogInfo($"Blitz loadout saved: {classId} / {build}");
        }

        public static void Clear(Player player)
        {
            if (player == null || player.m_nview == null || !player.m_nview.IsValid())
            {
                return;
            }

            var zdo = player.m_nview.GetZDO();
            zdo.Set(ClassKey, string.Empty);
            zdo.Set(BuildKey, string.Empty);
            zdo.Set(PathKey, string.Empty);
            zdo.Set(UpgradesKey, string.Empty);
            zdo.Set(PowerPicksKey, 0);
            zdo.Set(MeteorSizeKey, 0);
            zdo.Set(LavaKey, 0);
        }

        public static string GetPath(Player player)
        {
            return GetZdo(player)?.GetString(PathKey, string.Empty) ?? string.Empty;
        }

        public static void SetPath(Player player, string pathId)
        {
            GetZdo(player)?.Set(PathKey, pathId ?? string.Empty);
        }

        public static List<string> GetUpgrades(Player player)
        {
            var list = new List<string>();
            string raw = GetZdo(player)?.GetString(UpgradesKey, string.Empty) ?? string.Empty;
            if (string.IsNullOrEmpty(raw))
            {
                return list;
            }

            foreach (var part in raw.Split(','))
            {
                if (!string.IsNullOrEmpty(part))
                {
                    list.Add(part);
                }
            }

            return list;
        }

        public static void AddUpgrade(Player player, string upgradeId)
        {
            var zdo = GetZdo(player);
            if (zdo == null || string.IsNullOrEmpty(upgradeId))
            {
                return;
            }

            var owned = GetUpgrades(player);
            if (owned.Contains(upgradeId))
            {
                return;
            }

            owned.Add(upgradeId);
            zdo.Set(UpgradesKey, string.Join(",", owned.ToArray()));
        }

        public static int GetPowerPicks(Player player)
        {
            return GetZdo(player)?.GetInt(PowerPicksKey, 0) ?? 0;
        }

        public static void AddPowerPick(Player player)
        {
            var zdo = GetZdo(player);
            if (zdo == null)
            {
                return;
            }

            zdo.Set(PowerPicksKey, GetPowerPicks(player) + 1);
        }

        public static bool HasUpgrade(Player player, string upgradeId)
        {
            return GetUpgrades(player).Contains(upgradeId);
        }

        public static bool HasLava(Player player)
        {
            return HasUpgrade(player, "fire_meteor_lava")
                   || (GetZdo(player)?.GetInt(LavaKey, 0) ?? 0) > 0;
        }

        public static void SetLava(Player player, bool enabled)
        {
            GetZdo(player)?.Set(LavaKey, enabled ? 1 : 0);
        }

        public static int GetMeteorSize(Player player)
        {
            return GetZdo(player)?.GetInt(MeteorSizeKey, 0) ?? 0;
        }

        public static void AddMeteorSize(Player player)
        {
            var zdo = GetZdo(player);
            if (zdo == null)
            {
                return;
            }

            zdo.Set(MeteorSizeKey, GetMeteorSize(player) + 1);
        }

        public static float MeteorScale(int rank)
        {
            return 1.15f * Mathf.Pow(1.8f, Mathf.Max(0, rank));
        }

        private static ZDO GetZdo(Player player)
        {
            if (player == null || player.m_nview == null || !player.m_nview.IsValid())
            {
                return null;
            }

            return player.m_nview.GetZDO();
        }

        private static bool TryParseBuild(string raw, out BuildId build)
        {
            if (raw == BuildId.Melee.ToString())
            {
                build = BuildId.Melee;
                return true;
            }

            if (raw == BuildId.Ranged.ToString())
            {
                build = BuildId.Ranged;
                return true;
            }

            build = BuildId.None;
            return false;
        }
    }
}
