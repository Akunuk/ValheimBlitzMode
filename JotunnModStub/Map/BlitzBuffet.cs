using UnityEngine;

namespace XBlitz.Map
{
    public class BlitzBuffet : MonoBehaviour, Interactable, Hoverable
    {
        public string FoodPrefab;
        public string DisplayName;
        public bool IsPuke;

        public string GetHoverName()
        {
            return string.IsNullOrEmpty(DisplayName) ? "Food" : DisplayName;
        }

        public float GetHoverOffset()
        {
            return 0f;
        }

        public string GetHoverText()
        {
            if (IsPuke)
            {
                return "[<color=yellow><b>E</b></color>] Eat Pukeberries\n<size=12>Infinite. Clears all food so you can eat again.</size>";
            }

            return "[<color=yellow><b>E</b></color>] Eat " + GetHoverName() + "\n<size=12>Infinite platter. Same food again after it wears off.</size>";
        }

        public bool Interact(Humanoid user, bool hold, bool alt)
        {
            if (hold || alt)
            {
                return false;
            }

            var player = user as Player;
            if (player == null || string.IsNullOrEmpty(FoodPrefab))
            {
                return false;
            }

            return IsPuke ? TryPuke(player) : TryEat(player, FoodPrefab);
        }

        public bool UseItem(Humanoid user, ItemDrop.ItemData item)
        {
            return false;
        }

        public static bool TryEat(Player player, string prefabName)
        {
            var prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab(prefabName) : null;
            if (prefab == null && ZNetScene.instance != null)
            {
                prefab = ZNetScene.instance.GetPrefab(prefabName);
            }

            if (prefab == null)
            {
                Jotunn.Logger.LogWarning("Blitz buffet missing " + prefabName);
                return false;
            }

            var drop = prefab.GetComponent<ItemDrop>();
            if (drop == null)
            {
                return false;
            }

            var item = drop.m_itemData.Clone();
            item.m_stack = 1;
            item.m_durability = item.GetMaxDurability();
            if (!player.CanEat(item, true))
            {
                return false;
            }

            player.EatFood(item);
            return true;
        }

        public static bool TryPuke(Player player)
        {
            if (player.m_foods == null || player.m_foods.Count == 0)
            {
                player.Message(MessageHud.MessageType.Center, "Nothing to puke");
                return false;
            }

            var prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab("Pukeberries") : null;
            if (prefab == null && ZNetScene.instance != null)
            {
                prefab = ZNetScene.instance.GetPrefab("Pukeberries");
            }

            if (prefab == null)
            {
                prefab = ObjectDB.instance != null ? ObjectDB.instance.GetItemPrefab("Pukeberry") : null;
            }

            var drop = prefab != null ? prefab.GetComponent<ItemDrop>() : null;
            if (drop != null)
            {
                var item = drop.m_itemData.Clone();
                item.m_stack = 1;
                player.EatFood(item);
                if (player.m_foods.Count == 0)
                {
                    return true;
                }
            }

            player.m_foods.Clear();
            player.Message(MessageHud.MessageType.Center, "Bleurgh");
            return true;
        }
    }
}
