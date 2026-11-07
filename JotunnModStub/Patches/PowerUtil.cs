using System;
using XBlitz.Draft;

namespace XBlitz.Patches
{
    internal static class PowerUtil
    {
        public static bool IsFireStaff(ItemDrop.ItemData item)
        {
            if (item?.m_shared == null)
            {
                return false;
            }

            string name = item.m_shared.m_name ?? string.Empty;
            return name.IndexOf("stafffireball", StringComparison.OrdinalIgnoreCase) >= 0
                   || name.IndexOf("fireball", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool IsSplitMage(Player player, ItemDrop.ItemData weapon)
        {
            return player != null
                   && player.IsOwner()
                   && IsFireStaff(weapon)
                   && LoadoutStore.GetPath(player) == "fire_split";
        }

        public static int SplitCount(Player player)
        {
            if (LoadoutStore.HasUpgrade(player, "fire_split_8"))
            {
                return 8;
            }

            if (LoadoutStore.HasUpgrade(player, "fire_split_4"))
            {
                return 4;
            }

            return 2;
        }

        public static bool SuppressMeteorRedirect;

        public static bool HasIgnite(Player player)
        {
            string path = LoadoutStore.GetPath(player);
            return !string.IsNullOrEmpty(path) && LoadoutStore.HasUpgrade(player, path + "_ignite");
        }
    }
}
