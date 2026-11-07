using HarmonyLib;
using UnityEngine;
using XBlitz.Map;

namespace XBlitz.Patches
{
    [HarmonyPatch]
    internal static class ItemPickupPatch
    {
        private static bool Arena()
        {
            return XBlitzPlugin.EnableArenaMap != null && XBlitzPlugin.EnableArenaMap.Value;
        }

        [HarmonyPatch(typeof(ItemDrop), nameof(ItemDrop.Interact))]
        [HarmonyPrefix]
        private static bool BlockInteract(ItemDrop __instance, Humanoid character, bool repeat, bool alt, ref bool __result)
        {
            if (!Arena())
            {
                return true;
            }

            var buffet = NearestBuffet(__instance != null ? __instance.transform.position : Vector3.zero);
            if (buffet != null)
            {
                __result = buffet.Interact(character, repeat, alt);
                return false;
            }

            __result = false;
            return false;
        }

        [HarmonyPatch(typeof(ItemDrop), nameof(ItemDrop.GetHoverText))]
        [HarmonyPrefix]
        private static bool RedirectHoverText(ItemDrop __instance, ref string __result)
        {
            if (!Arena())
            {
                return true;
            }

            var buffet = __instance != null
                ? NearestBuffet(__instance.transform.position)
                : null;
            __result = buffet != null ? buffet.GetHoverText() : "";
            return false;
        }

        [HarmonyPatch(typeof(ItemDrop), nameof(ItemDrop.GetHoverName))]
        [HarmonyPrefix]
        private static bool RedirectHoverName(ItemDrop __instance, ref string __result)
        {
            if (!Arena())
            {
                return true;
            }

            var buffet = __instance != null
                ? NearestBuffet(__instance.transform.position)
                : null;
            __result = buffet != null ? buffet.GetHoverName() : "";
            return false;
        }

        [HarmonyPatch(typeof(Player), "FindHoverObject")]
        [HarmonyPostfix]
        private static void PreferBuffet(ref GameObject hover, ref Character hoverCreature)
        {
            if (!Arena() || hover == null)
            {
                return;
            }

            var buffet = hover.GetComponentInParent<BlitzBuffet>();
            if (buffet != null)
            {
                hover = buffet.gameObject;
                return;
            }

            if (hover.GetComponent<ItemDrop>() == null
                && hover.GetComponentInParent<ItemDrop>() == null)
            {
                return;
            }

            buffet = NearestBuffet(hover.transform.position);
            hover = buffet != null ? buffet.gameObject : null;
        }

        [HarmonyPatch(typeof(ItemDrop), "Awake")]
        [HarmonyPostfix]
        private static void NeutralizeDrop(ItemDrop __instance)
        {
            if (!Arena() || __instance == null)
            {
                return;
            }

            Vector3 p = __instance.transform.position;
            if (!BlitzArena.OnIsland(p.x, p.z) && !BlitzArena.InBase(p.x, p.z))
            {
                return;
            }

            foreach (var col in __instance.GetComponentsInChildren<Collider>(true))
            {
                col.enabled = false;
            }

            var body = __instance.GetComponent<Rigidbody>();
            if (body != null)
            {
                body.detectCollisions = false;
                body.isKinematic = true;
            }
        }

        [HarmonyPatch(typeof(Player), nameof(Player.AutoPickup))]
        [HarmonyPrefix]
        private static bool BlockAutoPickup()
        {
            return !Arena();
        }

        [HarmonyPatch(typeof(Player), nameof(Player.Update))]
        [HarmonyPostfix]
        private static void PurgeCarriedFood(Player __instance)
        {
            if (!Arena() || __instance == null || !__instance.IsOwner())
            {
                return;
            }

            var inv = __instance.GetInventory();
            if (inv == null)
            {
                return;
            }

            var items = inv.GetAllItems();
            for (int i = items.Count - 1; i >= 0; i--)
            {
                var item = items[i];
                if (item != null && item.m_shared != null && item.m_shared.m_food > 0f)
                {
                    inv.RemoveItem(item);
                }
            }
        }

        private static BlitzBuffet[] _buffets;
        private static float _buffetsAt;

        private static BlitzBuffet NearestBuffet(Vector3 pos)
        {
            if (_buffets == null || Time.unscaledTime - _buffetsAt > 3f)
            {
                _buffets = Object.FindObjectsOfType<BlitzBuffet>();
                _buffetsAt = Time.unscaledTime;
            }

            BlitzBuffet best = null;
            float bestDist = 2.4f * 2.4f;
            for (int i = 0; i < _buffets.Length; i++)
            {
                var buffet = _buffets[i];
                if (buffet == null)
                {
                    continue;
                }

                float d = (buffet.transform.position - pos).sqrMagnitude;
                if (d < bestDist)
                {
                    bestDist = d;
                    best = buffet;
                }
            }

            return best;
        }
    }
}
