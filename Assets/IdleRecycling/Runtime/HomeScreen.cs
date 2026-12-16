using System;
using JungleDegree.IdleRecycling.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The home panel (IR.15a, the user's choice of 2026-12-15; style B since IR.26, D36): it comes up at every launch over the
    /// factory, which keeps running, and replaces the corner's list. The title at the top (the camera leaves it free), the seeds'
    /// chip and the settings, the layer being cleaned with its bar, PLAY, the mission and the nav bar to the worlds, the shop,
    /// the crew and the album (IR.15d). The painting the player chose shows faint behind. The images are held only while the panel is up.
    /// </summary>
    public sealed class HomeScreen : MenuScreen
    {
        public const int ShortcutCount = 3;

        [Tooltip("The painting the player chose for the background (PINTURA COMPLETA), faint behind the whole panel.")]
        [SerializeField] private Image backdrop;
        [SerializeField] private TMP_Text layerTitle;
        [SerializeField] private TMP_Text layerNote;
        [SerializeField] private RectTransform barFill;
        [Tooltip("The fill's width when empty: never thinner than a round dot.")]
        [SerializeField] private float barDot = 40f;
        [SerializeField] private TMP_Text barText;
        [SerializeField] private TMP_Text seeds;
        [Tooltip("The seeds' chip: a press opens the shop, as the seeds' button does.")]
        [SerializeField] private Button seedsChip;
        [SerializeField] private HomeJuice juice;
        [Tooltip("The title, its stars and its leaf: scaled whole to the screen's shape.")]
        [SerializeField] private RectTransform titleArea;
        [Tooltip("The play HUD's pieces: the panel shows the factory itself behind it, so they step aside while it is up.")]
        [SerializeField] private CanvasGroup[] playLayer;
        [SerializeField] private TMP_Text mission;
        [SerializeField] private string coinTag = "";
        [SerializeField] private Button play;
        [SerializeField] private Button settings;
        [Tooltip("The worlds', the shop's and the crew's shortcuts, in this order.")]
        [SerializeField] private Button[] shortcuts = new Button[ShortcutCount];
        [Tooltip("The album's shortcut (IR.15d).")]
        [SerializeField] private Button album;

        private readonly HudText seedsText = new HudText(32);
        private readonly HudText titleText = new HudText(64);
        private readonly HudText noteText = new HudText(64);
        private readonly HudText barLine = new HudText(16);
        private readonly HudText missionText = new HudText(96);
        private readonly PaintingSlot backdropImage = new PaintingSlot();
        private int missionShown = int.MinValue;
        private float barShown = -1f;
        private double seedsShown = -1d;
        private PortraitFraming framing;
        private const float BarInset = 4f;

        public override string Validate()
        {
            if (juice == null || seedsChip == null || layerTitle == null || layerNote == null || barFill == null || barText == null
                || seeds == null || mission == null || play == null || settings == null || album == null || shortcuts == null
                || shortcuts.Length != ShortcutCount || backdrop == null)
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
            seedsChip.onClick.AddListener(Menu.RaiseSeeds);
            settings.onClick.AddListener(() => Menu.RaisePage(MenuPage.Settings));
            shortcuts[0].onClick.AddListener(() => Menu.RaisePage(MenuPage.Worlds));
            shortcuts[1].onClick.AddListener(Menu.RaiseSeeds); // the shop, at the hats, as the seeds' button opens it
            shortcuts[2].onClick.AddListener(() => Menu.RaisePage(MenuPage.Crew));
            album.onClick.AddListener(() => Menu.RaisePage(MenuPage.Album));
        }

        public override void Opened()
        {
            missionShown = int.MinValue;
            barShown = -1f;
            seedsShown = -1d;
            if (framing == null)
            {
                framing = FindAnyObjectByType<PortraitFraming>();
            }

            if (framing != null)
            {
                framing.Framed -= FitTitle;
                framing.Framed += FitTitle;
                framing.SetHome(true);
                FitTitle(framing.Aspect);
            }

            SetPlayLayer(false);
            juice.Begin();
        }

        // A short screen (16:9) shrinks the title whole, so the factory keeps its room under it.
        private void FitTitle(float aspect)
        {
            if (aspect > 0f)
            {
                titleArea.localScale = Vector3.one * HomeLayout.TitleScale(aspect);
                titleArea.anchoredPosition = new Vector2(0f, HomeLayout.TitleTop(aspect));
            }
        }

        private void SetPlayLayer(bool shown)
        {
            if (playLayer == null)
            {
                return;
            }

            for (int i = 0; i < playLayer.Length; i++)
            {
                playLayer[i].alpha = shown ? 1f : 0f;
                playLayer[i].blocksRaycasts = shown;
            }
        }

        // The panel closed: the camera takes back the whole screen for the factory.
        private void OnDisable()
        {
            SetPlayLayer(true);
            if (framing != null)
            {
                framing.Framed -= FitTitle;
                framing.SetHome(false);
            }
        }

        public override void Refresh()
        {
            LineSession session = Menu.Session;
            PaintingProgress paintings = session.Paintings;
            bool small = StageDetail.SmallPaintings; // T53: the weak steps hold the half-size images
            backdrop.sprite = backdropImage.Set(paintings.Chosen >= 0 ? PaintingCatalog.Resource(PaintingCatalog.At(paintings.Chosen), small) : null);
            backdrop.enabled = backdrop.sprite != null;

            double whole = Math.Floor(session.Loop.Seeds);
            if (seedsShown >= 0d && whole > seedsShown)
            {
                juice.Pulse();
            }

            seedsShown = whole;
            seedsText.Clear().AppendShort(whole).WriteTo(seeds);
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
                barFill.offsetMax = new Vector2(Mathf.Lerp(barDot, 0f, within) - BarInset, barFill.offsetMax.y);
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
            backdropImage.Clear();
            backdrop.sprite = null;
            backdrop.enabled = false;
        }
    }
}
