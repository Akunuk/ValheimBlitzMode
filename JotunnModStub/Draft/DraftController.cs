using System.Collections.Generic;
using Jotunn.Managers;
using XBlitz.UI;

namespace XBlitz.Draft
{
    internal static class DraftController
    {
        private static List<ClassDef> _offer;
        private static BuildId _pickedBuild;
        private static bool _pending;

        public static bool IsBusy => _pending || DraftGui.IsOpen;

        public static void OnPlayerReady(Player player)
        {
            if (GUIManager.IsHeadless() || player == null || !player.IsOwner())
            {
                return;
            }

            if (LoadoutStore.TryGet(player, out _, out _))
            {
                ProgressionController.TryOffer(player);
                return;
            }

            if (DraftGui.IsOpen || _pending)
            {
                return;
            }

            StartBuildOffer();
        }

        public static void Redraft()
        {
            var player = Player.m_localPlayer;
            if (player == null)
            {
                Jotunn.Logger.LogWarning("No local player to redraft");
                return;
            }

            if (LoadoutStore.TryGet(player, out string classId, out _))
            {
                var def = ClassCatalog.Get(classId);
                var skills = player.GetSkills();
                if (def?.FavoredSkills != null && skills != null)
                {
                    foreach (var skill in def.FavoredSkills)
                    {
                        skills.ResetSkill(skill);
                    }
                }
            }

            LoadoutStore.Clear(player);
            _pickedBuild = BuildId.None;
            _pending = false;
            ProgressionController.ResetBusy();
            DraftGui.Hide();
            MessageHud.instance?.ShowMessage(MessageHud.MessageType.Center, "Blitz reset");
            StartBuildOffer();
        }

        private static void StartBuildOffer()
        {
            _pending = true;
            DraftGui.ShowBuildOffer(OnBuildPicked);
        }

        private static void OnBuildPicked(BuildId build)
        {
            _pickedBuild = build;
            _offer = ClassCatalog.RollOffer(build, 3);
            Jotunn.Logger.LogInfo($"Blitz build picked: {build}");
            string heading = build == BuildId.Melee ? "Choose your melee class" : "Choose your ranged class";
            DraftGui.ShowClassOffer(heading, _offer, OnClassPicked);
        }

        private static void OnClassPicked(int index)
        {
            var player = Player.m_localPlayer;
            ClassDef picked = null;
            if (player != null && _offer != null && index >= 0 && index < _offer.Count)
            {
                picked = _offer[index];
                LoadoutStore.Save(player, picked.Id, _pickedBuild);
                StarterKit.Give(player, picked);
                MessageHud.instance?.ShowMessage(
                    MessageHud.MessageType.Center,
                    $"{_pickedBuild} · {picked.Title}");
            }

            _pending = false;
            _pickedBuild = BuildId.None;
            _offer = null;
            DraftGui.Hide();
            if (player != null)
            {
                ProgressionController.TryOffer(player);
            }
        }
    }
}
