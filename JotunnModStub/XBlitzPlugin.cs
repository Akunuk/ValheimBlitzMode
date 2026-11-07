using System;
using System.Collections;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using Jotunn.Entities;
using Jotunn.Managers;
using UnityEngine;
using XBlitz.Draft;
using XBlitz.Map;
using XBlitz.Patches;
using XBlitz.UI;

namespace XBlitz
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency(Jotunn.Main.ModGuid)]
    internal class XBlitzPlugin : BaseUnityPlugin
    {
        public const string PluginGUID = "com.xblitz.aram";
        public const string PluginName = "XBlitz";
        public const string PluginVersion = "0.32.2";

        internal static XBlitzPlugin Instance { get; private set; }
        internal static ConfigEntry<bool> EnableDraft { get; private set; }
        internal static ConfigEntry<KeyboardShortcut> RedraftKey { get; private set; }
        internal static ConfigEntry<bool> RestartClass { get; private set; }
        internal static ConfigEntry<bool> DemoEveryLevel { get; private set; }
        internal static ConfigEntry<bool> EnableArenaMap { get; private set; }
        internal static ConfigEntry<bool> FreezeMap { get; private set; }

        private Harmony _harmony;
        private bool _mapQueued;
        private float _stripAt;
        private int _maintPass;
        private bool _buffetReady;

        private void Awake()
        {
            Instance = this;
            EnableDraft = Config.Bind(
                "General",
                "EnableDraft",
                true,
                "Show the Blitz class draft when you spawn without a picked class.");
            RedraftKey = Config.Bind(
                "General",
                "RedraftKey",
                new KeyboardShortcut(KeyCode.F8),
                "Reset Blitz class, powers and class skill, then open the draft again.");
            RestartClass = Config.Bind(
                "General",
                "RestartClass",
                false,
                new ConfigDescription(
                    "TEST ONLY. Tick or press the button to reset class, powers and class skill, then open the draft.",
                    null,
                    new ConfigurationManagerAttributes
                    {
                        Order = -10,
                        HideDefaultButton = true,
                        CustomDrawer = DrawRestartClassButton
                    }));
            RestartClass.SettingChanged += (_, __) =>
            {
                if (RestartClass.Value)
                {
                    RestartClass.Value = false;
                    DraftController.Redraft();
                }
            };
            DemoEveryLevel = Config.Bind(
                "General",
                "DemoEveryLevel",
                true,
                new ConfigDescription(
                    "TEST ONLY. Offer power cards on every Elemental Magic level, and always show Lava + Split on Meteor.",
                    null,
                    new ConfigurationManagerAttributes { Order = -9 }));
            EnableArenaMap = Config.Bind(
                "Map",
                "EnableArenaMap",
                true,
                "Force a compact ocean-island lane at origin.");
            FreezeMap = Config.Bind(
                "Map",
                "FreezeMap",
                true,
                "Keep the current island as a template. No wipe, no restamp, leftover cleaner will not delete your hammer builds. Console xblitz_rebuild is the only full reset.");

            _harmony = new Harmony(PluginGUID);
            PatchAllSafe();
            HeightmapGetHeightPatch.Apply(_harmony);
            DungeonSkipPatch.Apply(_harmony);
            CommandManager.Instance.AddConsoleCommand(new RedraftCommand());
            CommandManager.Instance.AddConsoleCommand(new PowerCommand());
            CommandManager.Instance.AddConsoleCommand(new RebuildCommand());
            GUIManager.OnCustomGUIAvailable += DraftGui.EnsureBuilt;
            Jotunn.Logger.LogInfo($"{PluginName} {PluginVersion} loaded — see WORLD_GEN.md");
        }

        private void Update()
        {
            if (RedraftKey.Value.IsDown() && Player.m_localPlayer != null)
            {
                DraftController.Redraft();
            }

            if (!EnableArenaMap.Value)
            {
                return;
            }

            if (Player.m_localPlayer == null)
            {
                _mapQueued = false;
                _maintPass = 0;
                _buffetReady = false;
                return;
            }

            var player = Player.m_localPlayer;
            BlitzArena.Confine(player);
            if (!_mapQueued)
            {
                _mapQueued = true;
                StartCoroutine(BlitzMapStamp.StampWhenReady());
            }

            BlitzMapStamp.EnsureSwampWeather();
            bool inBase = BlitzArena.InBase(player.transform.position.x, player.transform.position.z);
            if (inBase)
            {
                if (!_buffetReady)
                {
                    _buffetReady = true;
                    BlitzMapStamp.EnsureBuffet();
                }
            }
            else
            {
                _buffetReady = false;
            }

            if (FreezeMap != null && FreezeMap.Value)
            {
                return;
            }

            if (Time.time < _stripAt)
            {
                return;
            }

            _stripAt = Time.time + 2f;
            BlitzMapStamp.PurgeLooseFoodInBases();
            BlitzMapStamp.PurgeDungeonLeftovers();
            if (_maintPass >= 8)
            {
                return;
            }

            _maintPass++;
            BlitzMapStamp.StripNature();
            BlitzMapStamp.StripMazeLeftovers();
            BlitzMapStamp.KillWildlife();
            BlitzMapStamp.EnsureSafetyFloor();
            if (_maintPass <= 2)
            {
                BlitzMapStamp.EnsureSwamp();
            }
        }

        private void OnDestroy()
        {
            GUIManager.OnCustomGUIAvailable -= DraftGui.EnsureBuilt;
            _harmony?.UnpatchSelf();
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void PatchAllSafe()
        {
            int ok = 0;
            int fail = 0;
            foreach (var type in typeof(XBlitzPlugin).Assembly.GetTypes())
            {
                if (!type.IsDefined(typeof(HarmonyPatch), false))
                {
                    continue;
                }

                try
                {
                    _harmony.CreateClassProcessor(type).Patch();
                    ok++;
                }
                catch (Exception e)
                {
                    fail++;
                    Logger.LogError("XBlitz patch failed " + type.Name + ": " + e.Message);
                }
            }

            Logger.LogInfo("XBlitz Harmony patch types ok=" + ok + " fail=" + fail);
        }

        private static void DrawRestartClassButton(ConfigEntryBase _)
        {
            if (GUILayout.Button("Restart class now", GUILayout.ExpandWidth(true)))
            {
                DraftController.Redraft();
            }
        }

        internal void QueuePowerOffer()
        {
            StartCoroutine(PowerOfferWhenIdle());
        }

        private IEnumerator PowerOfferWhenIdle()
        {
            yield return new WaitForSecondsRealtime(0.7f);
            for (int i = 0; i < 25; i++)
            {
                var player = Player.m_localPlayer;
                if (player != null && GUIManager.CustomGUIFront != null && !DraftController.IsBusy)
                {
                    ProgressionController.TryOffer(player);
                    if (DraftGui.IsOpen)
                    {
                        yield break;
                    }
                }

                yield return new WaitForSecondsRealtime(0.25f);
            }
        }

        internal void QueueDraft(Player player)
        {
            if (player == null || !EnableDraft.Value)
            {
                return;
            }

            StartCoroutine(DraftWhenReady());
        }

        private IEnumerator DraftWhenReady()
        {
            float timeout = 20f;
            float elapsed = 0f;
            while (elapsed < timeout)
            {
                if (Player.m_localPlayer != null && GUIManager.CustomGUIFront != null)
                {
                    DraftController.OnPlayerReady(Player.m_localPlayer);
                    yield break;
                }

                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            Jotunn.Logger.LogWarning("Blitz draft timed out waiting for HUD");
        }

        private class RedraftCommand : ConsoleCommand
        {
            public override string Name => "xblitz_redraft";
            public override string Help => "Reset class, powers and class skill, then open the draft again.";

            public override void Run(string[] args)
            {
                DraftController.Redraft();
            }
        }

        private class PowerCommand : ConsoleCommand
        {
            public override string Name => "xblitz_power";
            public override string Help => "Open the next Blitz power draft if you have a class.";

            public override void Run(string[] args)
            {
                var player = Player.m_localPlayer;
                if (player == null)
                {
                    return;
                }

                ProgressionController.TryOffer(player);
            }
        }

        private class RebuildCommand : ConsoleCommand
        {
            public override string Name => "xblitz_rebuild";
            public override string Help => "WIPE the island and restamp the Blitz template. Deletes hammer builds. FreezeMap does not block this.";

            public override void Run(string[] args)
            {
                if (Instance == null)
                {
                    return;
                }

                Instance.StartCoroutine(BlitzMapStamp.ForceRebuild());
            }
        }
    }
}
