using System;
using UnityEngine;

namespace XBlitz.Draft
{
    internal sealed class StarterKit
    {
        public string Weapon { get; }
        public (string Prefab, int Stack)[] Extras { get; }

        public StarterKit(string weapon, params (string Prefab, int Stack)[] extras)
        {
            Weapon = weapon;
            Extras = extras ?? Array.Empty<(string, int)>();
        }

        public static void Give(Player player, ClassDef def)
        {
            if (player == null || def?.Kit == null)
            {
                return;
            }

            var kit = def.Kit;
            GiveItem(player, kit.Weapon, 1, equip: true);
            foreach (var extra in kit.Extras)
            {
                GiveItem(player, extra.Prefab, extra.Stack, equip: false);
            }

            Jotunn.Logger.LogInfo($"Blitz starter given: {kit.Weapon}");
        }

        private static ItemDrop.ItemData GiveItem(Player player, string prefab, int stack, bool equip)
        {
            if (string.IsNullOrEmpty(prefab) || stack <= 0 || ObjectDB.instance == null)
            {
                return null;
            }

            var go = ObjectDB.instance.GetItemPrefab(prefab);
            if (go == null)
            {
                Jotunn.Logger.LogWarning($"Blitz starter prefab missing: {prefab}");
                return null;
            }

            var template = go.GetComponent<ItemDrop>();
            if (template == null)
            {
                return null;
            }

            var data = template.m_itemData.Clone();
            int max = Math.Max(1, data.m_shared.m_maxStackSize);
            data.m_stack = Math.Min(stack, max);
            data.m_durability = data.GetMaxDurability();

            var inventory = player.GetInventory();
            if (!inventory.AddItem(data))
            {
                ItemDrop.DropItem(
                    data,
                    0,
                    player.transform.position + player.transform.forward + Vector3.up,
                    Quaternion.identity);
                return data;
            }

            if (equip)
            {
                player.EquipItem(data);
            }

            return data;
        }
    }
}
