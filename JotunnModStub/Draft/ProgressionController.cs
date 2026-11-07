using System.Collections.Generic;
using Jotunn.Managers;
using UnityEngine;
using XBlitz.UI;

namespace XBlitz.Draft
{
    internal static class ProgressionController
    {
        private static List<PowerDef> _offer;
        private static bool _pending;

        public static void TryOffer(Player player)
        {
            if (GUIManager.IsHeadless() || player == null || !player.IsOwner())
            {
                return;
            }

            if (DraftGui.IsOpen || _pending || DraftController.IsBusy)
            {
                return;
            }

            if (!LoadoutStore.TryGet(player, out string classId, out _))
            {
                return;
            }

            var def = ClassCatalog.Get(classId);
            if (def == null)
            {
                return;
            }

            int due = DraftsDue(player, def);
            int taken = LoadoutStore.GetPowerPicks(player);
            Jotunn.Logger.LogInfo($"Blitz offer check skill={ClassSkillLevel(player, def)} due={due} taken={taken}");
            if (taken >= due)
            {
                return;
            }

            string path = LoadoutStore.GetPath(player);
            if (string.IsNullOrEmpty(path))
            {
                var paths = PowerCatalog.PathsForClass(classId);
                if (paths.Count == 0)
                {
                    return;
                }

                _offer = paths;
                _pending = true;
                DraftGui.ShowPowerOffer("Choose your power", _offer, OnPicked);
                return;
            }

            _offer = path == "fire_meteor"
                ? PowerCatalog.RollMeteorOffer(player)
                : PowerCatalog.RollUpgrades(path, LoadoutStore.GetUpgrades(player), 3);
            if (_offer.Count == 0)
            {
                return;
            }

            _pending = true;
            DraftGui.ShowPowerOffer("Upgrade your power", _offer, OnPicked);
        }

        public static void OnSkillRaised(Player player, Skills.SkillType skill)
        {
            if (player == null || !LoadoutStore.TryGet(player, out string classId, out _))
            {
                return;
            }

            var def = ClassCatalog.Get(classId);
            if (def?.FavoredSkills == null)
            {
                return;
            }

            bool ours = false;
            foreach (var type in def.FavoredSkills)
            {
                if (type == skill)
                {
                    ours = true;
                    break;
                }
            }

            if (ours)
            {
                XBlitzPlugin.Instance?.QueuePowerOffer();
            }
        }

        public static void ResetBusy()
        {
            _pending = false;
            _offer = null;
        }

        internal static int DraftsDue(Player player, ClassDef def)
        {
            int skill = ClassSkillLevel(player, def);
            if (XBlitzPlugin.DemoEveryLevel != null && XBlitzPlugin.DemoEveryLevel.Value)
            {
                return skill;
            }

            return skill / 2;
        }

        internal static int ClassSkillLevel(Player player, ClassDef def)
        {
            if (player == null || def?.FavoredSkills == null || def.FavoredSkills.Length == 0)
            {
                return 0;
            }

            float best = 0f;
            foreach (var skill in def.FavoredSkills)
            {
                float level = player.GetSkillLevel(skill);
                if (level > best)
                {
                    best = level;
                }
            }

            return Mathf.FloorToInt(best);
        }

        private static void OnPicked(int index)
        {
            var player = Player.m_localPlayer;
            if (player != null && _offer != null && index >= 0 && index < _offer.Count)
            {
                var picked = _offer[index];
                if (picked.IsPath)
                {
                    LoadoutStore.SetPath(player, picked.Id);
                }
                else if (picked.Id == "fire_meteor_size")
                {
                    LoadoutStore.AddMeteorSize(player);
                }
                else
                {
                    LoadoutStore.AddUpgrade(player, picked.Id);
                    if (picked.Id == "fire_meteor_lava")
                    {
                        LoadoutStore.SetLava(player, true);
                    }
                }

                LoadoutStore.AddPowerPick(player);
                MessageHud.instance?.ShowMessage(
                    MessageHud.MessageType.Center,
                    picked.Title);
                Jotunn.Logger.LogInfo($"Blitz power picked: {picked.Id}");
            }

            _pending = false;
            _offer = null;
            DraftGui.Hide();

            if (player != null)
            {
                TryOffer(player);
            }
        }
    }
}
