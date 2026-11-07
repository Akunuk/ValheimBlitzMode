using System;
using System.Collections.Generic;
using Jotunn.Managers;
using UnityEngine;
using UnityEngine.UI;
using XBlitz.Draft;

namespace XBlitz.UI
{
    internal static class DraftGui
    {
        private static GameObject _root;
        private static GameObject _title;
        private static readonly GameObject[] Cards = new GameObject[3];
        private static readonly Text[] CardTitles = new Text[3];
        private static readonly Text[] CardBodies = new Text[3];
        private static Action<int> _onPick;
        private static bool _open;

        public static bool IsOpen => _open;

        public static void EnsureBuilt()
        {
            if (_root != null || GUIManager.CustomGUIFront == null)
            {
                return;
            }

            _root = GUIManager.Instance.CreateWoodpanel(
                parent: GUIManager.CustomGUIFront.transform,
                anchorMin: new Vector2(0.5f, 0.5f),
                anchorMax: new Vector2(0.5f, 0.5f),
                position: Vector2.zero,
                width: 920f,
                height: 420f,
                draggable: false);
            _root.SetActive(false);

            _title = GUIManager.Instance.CreateText(
                text: "Blitz",
                parent: _root.transform,
                anchorMin: new Vector2(0.5f, 1f),
                anchorMax: new Vector2(0.5f, 1f),
                position: new Vector2(0f, -36f),
                font: GUIManager.Instance.AveriaSerifBold,
                fontSize: 28,
                color: GUIManager.Instance.ValheimOrange,
                outline: true,
                outlineColor: Color.black,
                width: 800f,
                height: 40f,
                addContentSizeFitter: false);

            float[] x = { -280f, 0f, 280f };
            for (int i = 0; i < 3; i++)
            {
                int index = i;
                var card = GUIManager.Instance.CreateWoodpanel(
                    parent: _root.transform,
                    anchorMin: new Vector2(0.5f, 0.5f),
                    anchorMax: new Vector2(0.5f, 0.5f),
                    position: new Vector2(x[i], -20f),
                    width: 250f,
                    height: 260f,
                    draggable: false);
                Cards[i] = card;

                var titleGo = GUIManager.Instance.CreateText(
                    text: "Card",
                    parent: card.transform,
                    anchorMin: new Vector2(0.5f, 1f),
                    anchorMax: new Vector2(0.5f, 1f),
                    position: new Vector2(0f, -28f),
                    font: GUIManager.Instance.AveriaSerifBold,
                    fontSize: 22,
                    color: GUIManager.Instance.ValheimOrange,
                    outline: true,
                    outlineColor: Color.black,
                    width: 220f,
                    height: 32f,
                    addContentSizeFitter: false);
                CardTitles[i] = titleGo.GetComponent<Text>();

                var bodyGo = GUIManager.Instance.CreateText(
                    text: "…",
                    parent: card.transform,
                    anchorMin: new Vector2(0.5f, 0.5f),
                    anchorMax: new Vector2(0.5f, 0.5f),
                    position: new Vector2(0f, 16f),
                    font: GUIManager.Instance.AveriaSerif,
                    fontSize: 16,
                    color: Color.white,
                    outline: true,
                    outlineColor: Color.black,
                    width: 210f,
                    height: 110f,
                    addContentSizeFitter: false);
                CardBodies[i] = bodyGo.GetComponent<Text>();

                var button = GUIManager.Instance.CreateButton(
                    text: "Select",
                    parent: card.transform,
                    anchorMin: new Vector2(0.5f, 0f),
                    anchorMax: new Vector2(0.5f, 0f),
                    position: new Vector2(0f, 36f),
                    width: 160f,
                    height: 42f);
                button.GetComponent<Button>().onClick.AddListener(() => _onPick?.Invoke(index));
            }
        }

        public static void ShowClassOffer(string heading, IReadOnlyList<ClassDef> offer, Action<int> onPick)
        {
            var titles = new string[offer.Count];
            var bodies = new string[offer.Count];
            for (int i = 0; i < offer.Count; i++)
            {
                titles[i] = offer[i].Title;
                bodies[i] = offer[i].Description;
            }

            ShowOffer(heading, titles, bodies, onPick);
        }

        public static void ShowPowerOffer(string heading, IReadOnlyList<PowerDef> offer, Action<int> onPick)
        {
            var titles = new string[offer.Count];
            var bodies = new string[offer.Count];
            for (int i = 0; i < offer.Count; i++)
            {
                titles[i] = offer[i].Title;
                bodies[i] = offer[i].Description;
            }

            ShowOffer(heading, titles, bodies, onPick);
        }

        public static void ShowOffer(
            string heading,
            IReadOnlyList<string> titles,
            IReadOnlyList<string> bodies,
            Action<int> onPick)
        {
            EnsureBuilt();
            if (_root == null)
            {
                return;
            }

            SetTitle(heading);
            _onPick = onPick;
            int count = titles != null ? titles.Count : 0;
            for (int i = 0; i < 3; i++)
            {
                bool used = i < count;
                Cards[i].SetActive(used);
                if (!used)
                {
                    continue;
                }

                CardTitles[i].text = titles[i];
                CardBodies[i].text = i < bodies.Count ? bodies[i] : string.Empty;
            }

            SetOpen(true);
        }

        public static void ShowBuildOffer(Action<BuildId> onPick)
        {
            EnsureBuilt();
            if (_root == null)
            {
                return;
            }

            SetTitle("Choose your build");
            _onPick = index =>
            {
                if (index == 0)
                {
                    onPick(BuildId.Melee);
                }
                else if (index == 1)
                {
                    onPick(BuildId.Ranged);
                }
            };

            Cards[0].SetActive(true);
            Cards[1].SetActive(true);
            Cards[2].SetActive(false);
            CardTitles[0].text = "Melee";
            CardBodies[0].text = "Then pick Warrior (1H / 2H), Berserker (axes) or Scout (knives).";
            CardTitles[1].text = "Ranged";
            CardBodies[1].text = "Then pick Scout (bows) or Mage (Valheim elemental / blood magic).";
            SetOpen(true);
        }

        public static void Hide()
        {
            SetOpen(false);
            _onPick = null;
        }

        private static void SetTitle(string text)
        {
            var title = _title != null ? _title.GetComponent<Text>() : null;
            if (title != null)
            {
                title.text = text;
            }
        }

        private static void SetOpen(bool open)
        {
            if (_root != null)
            {
                _root.SetActive(open);
            }

            // Jötunn counts BlockInput(true/false). Melee→class would +1 twice
            // and Hide only −1, leaving WASD and mouse look dead.
            if (_open == open)
            {
                return;
            }

            _open = open;
            GUIManager.BlockInput(open);
        }
    }
}
