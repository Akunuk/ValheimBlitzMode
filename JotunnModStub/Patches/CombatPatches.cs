using HarmonyLib;
using UnityEngine;
using XBlitz.Draft;
using XBlitz.Map;

namespace XBlitz.Patches
{
    [HarmonyPatch]
    internal static class CombatPatches
    {
        private const float FavoredBonus = 1.25f;
        private const float OffClassPenalty = 0.50f;

        [HarmonyPatch(typeof(Character), nameof(Character.Damage))]
        [HarmonyPrefix]
        [HarmonyPriority(Priority.First)]
        private static bool SafeBase(Character __instance)
        {
            if (XBlitzPlugin.EnableArenaMap == null || !XBlitzPlugin.EnableArenaMap.Value)
            {
                return true;
            }

            var player = __instance as Player;
            if (player == null)
            {
                return true;
            }

            Vector3 p = player.transform.position;
            return !BlitzArena.InBase(p.x, p.z);
        }

        [HarmonyPatch(typeof(Character), nameof(Character.Damage))]
        [HarmonyPrefix]
        private static void DamagePrefix(Character __instance, HitData hit)
        {
            if (hit == null || BlitzIgnite.IsTicking)
            {
                return;
            }

            var attacker = hit.GetAttacker() as Player;
            if (attacker == null || !LoadoutStore.TryGet(attacker, out string classId, out _))
            {
                return;
            }

            var def = ClassCatalog.Get(classId);
            if (def == null)
            {
                return;
            }

            float mult = MatchesClassWeapon(attacker, def, hit.m_skill) ? FavoredBonus : OffClassPenalty;
            ApplyPowerMods(attacker, def, __instance, hit, ref mult);
            hit.m_damage.Modify(mult);
        }

        private static void ApplyPowerMods(
            Player attacker,
            ClassDef def,
            Character victim,
            HitData hit,
            ref float mult)
        {
            if (def.Id != "mage_elemental")
            {
                return;
            }

            string path = LoadoutStore.GetPath(attacker);
            if (path == "fire_meteor")
            {
                mult *= 1.5f;
            }
            else if (path == "fire_fracture")
            {
                hit.m_damage.m_fire += 15f;
            }

            if (PowerUtil.HasIgnite(attacker) && MatchesClassWeapon(attacker, def, hit.m_skill))
            {
                BlitzIgnite.Apply(victim, attacker);
            }

            bool crit = LoadoutStore.HasUpgrade(attacker, "fire_split_crit")
                        || LoadoutStore.HasUpgrade(attacker, "fire_fracture_crit")
                        || LoadoutStore.HasUpgrade(attacker, "fire_meteor_crit");
            if (crit && UnityEngine.Random.value < 0.25f)
            {
                mult *= 2f;
            }
        }

        [HarmonyPatch(typeof(Player), nameof(Player.GetSkillFactor))]
        [HarmonyPostfix]
        private static void SneakBonus(Player __instance, Skills.SkillType skill, ref float __result)
        {
            if (skill != Skills.SkillType.Sneak
                || !LoadoutStore.TryGet(__instance, out string classId, out _))
            {
                return;
            }

            var def = ClassCatalog.Get(classId);
            if (def != null && def.SneakBonus > 0f)
            {
                __result += def.SneakBonus;
            }
        }

        [HarmonyPatch(typeof(Player), nameof(Player.OnSpawned))]
        [HarmonyPostfix]
        private static void OnSpawnedPostfix(Player __instance)
        {
            if (__instance != null && __instance.IsOwner())
            {
                XBlitzPlugin.Instance?.QueueDraft(__instance);
            }
        }

        internal static bool TryGetScoutSpeed(Player player, out float bonus)
        {
            bonus = 0f;
            if (player == null || !LoadoutStore.TryGet(player, out string classId, out _))
            {
                return false;
            }

            var def = ClassCatalog.Get(classId);
            if (def == null || def.MoveSpeedBonus <= 0f)
            {
                return false;
            }

            bonus = def.MoveSpeedBonus;
            return true;
        }

        private static bool MatchesClassWeapon(Player player, ClassDef def, Skills.SkillType skill)
        {
            bool favored = false;
            foreach (var type in def.FavoredSkills)
            {
                if (type == skill)
                {
                    favored = true;
                    break;
                }
            }

            if (!favored)
            {
                return false;
            }

            var weapon = player.GetCurrentWeapon();
            if (weapon == null)
            {
                return def.Grip == WeaponGrip.Any;
            }

            var itemType = weapon.m_shared.m_itemType;
            switch (def.Grip)
            {
                case WeaponGrip.OneHand:
                    return itemType == ItemDrop.ItemData.ItemType.OneHandedWeapon;
                case WeaponGrip.TwoHand:
                    return itemType == ItemDrop.ItemData.ItemType.TwoHandedWeapon
                           || itemType == ItemDrop.ItemData.ItemType.Attach_Atgeir;
                case WeaponGrip.Axe:
                    return skill == Skills.SkillType.Axes;
                case WeaponGrip.Light:
                    return skill == Skills.SkillType.Knives
                           || skill == Skills.SkillType.Bows
                           || skill == Skills.SkillType.Crossbows;
                default:
                    return true;
            }
        }
    }
}
