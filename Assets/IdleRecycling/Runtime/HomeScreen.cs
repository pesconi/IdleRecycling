using System;
using JungleDegree.IdleRecycling.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The home panel (IR.15a, the user's choice of 2026-12-15): it comes up at every launch over the factory, which keeps
    /// running, and replaces the corner's list. Painting space at the top (today the world's postcard, which 15b/15c fill with
    /// the park's pieces), the seeds, the settings, the layer being cleaned with its bar, JOGAR, the shortcuts to the worlds,
    /// the shop, the crew and the album (shut until 15d), and the mission. The postcard is held only while the panel is up.
    /// </summary>
    public sealed class HomeScreen : MenuScreen
    {
        public const int ShortcutCount = 3;

        [Tooltip("The painting space: the current world's postcard for now.")]
        [SerializeField] private Image painting;
        [Tooltip("A world without its postcard: the space is filled with this, never an empty hole.")]
        [SerializeField] private Color paintingEmpty = new Color(0.82f, 0.76f, 0.7f, 1f);
        [SerializeField] private string[] resources = Array.Empty<string>();
        [SerializeField] private TMP_Text worldName;
        [SerializeField] private TMP_Text layerTitle;
        [SerializeField] private TMP_Text layerNote;
        [SerializeField] private RectTransform barFill;
        [Tooltip("The fill's width when empty: never thinner than a round dot.")]
        [SerializeField] private float barDot = 48f;
        [SerializeField] private TMP_Text barText;
        [SerializeField] private TMP_Text seeds;
        [SerializeField] private TMP_Text mission;
        [SerializeField] private string coinTag = "";
        [SerializeField] private Button play;
        [SerializeField] private Button settings;
        [Tooltip("The worlds', the shop's and the crew's shortcuts, in this order.")]
        [SerializeField] private Button[] shortcuts = new Button[ShortcutCount];
        [Tooltip("Shown but shut: the album comes with IR.15d.")]
        [SerializeField] private Button album;

        private readonly HudText seedsText = new HudText(32);
        private readonly HudText titleText = new HudText(64);
        private readonly HudText noteText = new HudText(64);
        private readonly HudText barLine = new HudText(16);
        private readonly HudText missionText = new HudText(96);
        private int missionShown = int.MinValue;
        private float barShown = -1f;

        public override string Validate()
        {
            if (painting == null || worldName == null || layerTitle == null || layerNote == null || barFill == null || barText == null
                || seeds == null || mission == null || play == null || settings == null || album == null || shortcuts == null
                || shortcuts.Length != ShortcutCount || resources == null || resources.Length != WorldsScreen.WorldNames.Length)
            {
                return "a piece of the home panel is missing";
            }

            foreach (Button shortcut in shortcuts)
            {
                if (shortcut == null)
                {
                    return "a shortcut of the home panel is missing";
                }
            }

            return null;
        }

        protected override void Listen()
        {
            play.onClick.AddListener(Menu.RaiseClose);
            settings.onClick.AddListener(() => Menu.RaisePage(MenuPage.Settings));
            shortcuts[0].onClick.AddListener(() => Menu.RaisePage(MenuPage.Worlds));
            shortcuts[1].onClick.AddListener(Menu.RaiseSeeds); // the shop, at the hats, as the seeds' button opens it
            shortcuts[2].onClick.AddListener(() => Menu.RaisePage(MenuPage.Crew));
            album.interactable = false;
        }

        public override void Opened()
        {
            missionShown = int.MinValue;
            barShown = -1f;
        }

        public override void Refresh()
        {
            LineSession session = Menu.Session;
            int world = Mathf.Clamp(session.Loop.World, 0, resources.Length - 1);
            Sprite picture = Menu.Picture(resources[world]);
            if (painting.sprite != picture)
            {
                painting.sprite = picture;
                painting.color = picture == null ? paintingEmpty : Color.white;
            }

            seedsText.Clear().Append(Menu.SeedTag).Append(' ').AppendShort(Math.Floor(session.Loop.Seeds)).WriteTo(seeds);
            worldName.text = LineGame.WorldName(session.Loop.World);

            float cleaned = session.Terrain.Fraction;
            int layers = session.Tuning.WorldLayers(session.Loop.World);
            titleText.Clear();
            titleText.Arg(0).Clear().Append(PileLayers.Index(cleaned, layers) + 1);
            titleText.Arg(1).Clear().Append(layers);
            titleText.Format(GameTexts.Get("home.layer")).WriteTo(layerTitle);

            noteText.Clear();
            noteText.Arg(0).Clear().Append(session.Loop.Cycle + 1);
            noteText.Arg(1).Clear().Append(coinTag).AppendShort(session.Rates.MoneyPerSecond);
            noteText.Format(GameTexts.Get("home.note")).WriteTo(layerNote);

            float within = (float)PileLayers.Within(cleaned, layers);
            if (within != barShown)
            {
                barShown = within;
                barFill.anchorMax = new Vector2(within, 1f);
                barFill.offsetMax = new Vector2(Mathf.Lerp(barDot, 0f, within) - 8f, barFill.offsetMax.y);
            }

            barLine.Clear().Append(PileLayers.Percent(cleaned, layers)).Append('%').WriteTo(barText);

            MissionChain missions = session.Missions;
            if (missions.Revision != missionShown)
            {
                missionShown = missions.Revision;
                MissionLine.Write(missionText, missions, Menu.SeedTag, coinTag);
                missionText.WriteTo(mission);
            }
        }

        public override void ReleasePictures()
        {
            painting.sprite = null;
        }
    }
}
