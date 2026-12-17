using System;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The HUD of the line, built by the Editor from the kit's pieces (StageHud): the money with the money really earned a
    /// second (D12: the last ~10 s, it drops in a tantrum), the "terreno limpo" bar, the upgrades (name and level; price
    /// and what that purchase adds now, "+12/s", or dimmed "não ajuda agora", D12; the main action's green when the money pays,
    /// the kit's "unavailable" when not; the one holding the line pulses gently), the numbers that jump off the bale pile
    /// (gold while the junk is gold), the "ver o parque" button at 100%, the park's card, a short toast, the villain's speech
    /// balloon (D14) and, at the top, the banner of the tantrum and what it left (D4, D13: the warning, the throw, a buried
    /// machine, the gold junk, the Bibopzis at the workshop), with the "proteger" button under the thumb and "desentupir!" over the
    /// buried machine, which opens the repair minigame's bar there (D22).
    /// Texts are written from fixed buffers and only when they change (<see cref="HudText"/>); every word comes from the
    /// language files by its key (<see cref="GameTexts"/>, D3).
    /// </summary>
    public sealed class LineHud : MonoBehaviour
    {
        /// <summary>The upgrades' names (text keys), in <see cref="LineUpgrade"/> order.</summary>
        public static readonly string[] UpgradeNames =
            { "upgrade.funnel", "upgrade.belt", "upgrade.crusher", "upgrade.bibopzis", "upgrade.machine", "upgrade.press" };

        /// <summary>The HUD's two rows of upgrade buttons, each from left to right: the line's order.</summary>
        public static readonly LineUpgrade[] TopRow = { LineUpgrade.Hopper, LineUpgrade.Belt, LineUpgrade.Crusher };

        /// <summary>The lower row (D22): the press, the world's own machine where it is sold, and the Bibopzis.</summary>
        public static readonly LineUpgrade[] BottomRow = { LineUpgrade.Press, LineUpgrade.WorldMachine, LineUpgrade.Helpers };

        /// <summary>The worlds' own machines by kind (D18): none, the Praia's washer (IR.5b), the Ferro-velho's magnet (IR.5c).</summary>
        public static readonly string[] WorldMachineNames = { null, "machine.washer", "machine.magnet" };

        /// <summary>What a button that adds nothing now says instead of its gain (D12; a text key).</summary>
        public const string HelpsNothing = "hud.helps_nothing";

        [Serializable]
        public struct UpgradeButton
        {
            public Button button;
            public Image face;
            public TMP_Text label;
        }

        [SerializeField] private TMP_Text money;
        [SerializeField] private RepairBoard board;
        [SerializeField] private RectTransform barFill;
        [Tooltip("Width of the fill at 0% (a round dot), in the bar's units.")]
        [SerializeField] private float barDot = 32f;
        [SerializeField] private TMP_Text barLine;
        [SerializeField] private UpgradeButton[] upgrades = new UpgradeButton[LineTuning.UpgradeCount];
        [Tooltip("The upgrade buttons' plates (style B, IR.31): the green one while the money pays, the cream one otherwise.")]
        [SerializeField] private Color payFace = new Color(0.68f, 0.9f, 0.55f, 1f);
        [SerializeField] private Sprite restPlate;
        [Tooltip("The cream plate's tint for a button that adds nothing now (the plate stays, a little duller).")]
        [SerializeField] private Color noHelpFace = new Color(0.86f, 0.82f, 0.76f, 1f);
        [Tooltip("What the pulse of the button holding the line leans to (the plate's own colour is multiplied by it).")]
        [SerializeField] private Color pulseTint = new Color(1f, 0.9f, 0.5f, 1f);
        [SerializeField] private Color ink = Color.black;
        [Tooltip("The text of a button that adds nothing now (dimmed ink).")]
        [SerializeField, Range(0.2f, 1f)] private float dimmedText = 0.8f;
        [Tooltip("How far the button holding the line lightens at the top of its pulse, and how often it pulses a second.")]
        [SerializeField, Range(0f, 0.6f)] private float pulse = 0.28f;
        [SerializeField, Min(0.1f)] private float pulsesPerSecond = 1.1f;
        [SerializeField] private Material textOnColor;
        [SerializeField] private Material textOnCard;
        [SerializeField] private string coinTag = "";
        [Tooltip("The bar's track: it goes with the upgrades once the lot is clean (IR.34, D46).")]
        [SerializeField] private GameObject barTrack;
        [Tooltip("The clear layer behind the park's card: a tap on it puts the card away, to keep playing in the park (IR.34).")]
        [SerializeField] private ClickVeil cardVeil;
        [SerializeField] private GameObject card;
        [SerializeField] private TMP_Text cardTitle;
        [SerializeField] private TMP_Text cardLine;
        [SerializeField] private Button nextButton;
        [Tooltip("The park's seeds (D18), the line on the factory starting anew, and the ad that doubles the seeds.")]
        [SerializeField] private TMP_Text cardSeeds;
        [SerializeField] private TMP_Text cardNote;
        [SerializeField] private Button cardDouble;
        [SerializeField] private string seedTag = "";
        [Tooltip("Where the next world's button stands beside the ad's button, and alone when there is no ad.")]
        [SerializeField] private Vector2 nextBeside = new Vector2(282f, 110f);
        [SerializeField] private TMP_Text[] gains = Array.Empty<TMP_Text>();
        [SerializeField] private Color gainColor = Color.white;
        [Tooltip("The numbers off the pile while the junk is gold (D13).")]
        [SerializeField] private Color goldGainColor = new Color(1f, 0.81f, 0.23f, 1f);
        [SerializeField] private GameObject toast;
        [SerializeField] private TMP_Text toastLine;
        [SerializeField, Min(0.5f)] private float toastSeconds = 2.2f;
        [SerializeField] private Image tantrumBanner;
        [SerializeField] private TMP_Text tantrumLine;
        [Tooltip("The banner's colour in a tantrum and on a buried machine, with the gold junk, and with Bibopzis at the workshop.")]
        [SerializeField] private Color dangerBanner = Color.red;
        [SerializeField] private Color goldBanner = Color.yellow;
        [SerializeField] private Color repairBanner = Color.gray;
        [SerializeField] private Button protectButton;
        [SerializeField] private Button unburyButton;
        [Tooltip("Where the dig-out button stands from the buried machine's top (canvas units).")]
        [SerializeField] private Vector2 unburyOffset = new Vector2(0f, 190f);
        [Tooltip("Farthest the dig-out button's middle goes from the screen's middle (canvas units), so it stays inside the side margins.")]
        [SerializeField, Min(0f)] private float unburySide = 240f;
        [Tooltip("What the \"proteger\" and \"desentupir\" buttons take the place of while they show (D5: the money and the bar's line, under the thumb, off the line).")]
        [SerializeField] private GameObject[] hiddenByProtect = Array.Empty<GameObject>();
        [Tooltip("The villain's speech balloon (D14) and its line.")]
        [SerializeField] private RectTransform speech;
        [SerializeField] private TMP_Text speechLine;
        [Tooltip("The balloon's tail, and where the balloon sits from the villain when the banners leave no room above it (IR.31: under the villain's chin, the tail pointing up, so the face stays in view).")]
        [SerializeField] private RectTransform speechTail;
        [SerializeField] private Vector2 speechBelow = new Vector2(0f, -230f);
        [Tooltip("How far the balloon's centre stands from the point it speaks from (canvas units), and how near the sides it may go.")]
        [SerializeField] private Vector2 speechOffset = new Vector2(0f, 120f);
        [SerializeField] private float speechSide = 170f;
        [Tooltip("The rewarded ad's button beside the money (IR.6): \"2×\" while offered, the boost's countdown while it runs.")]
        [SerializeField] private Button boostButton;
        [SerializeField] private TMP_Text boostLabel;
        [SerializeField] private string adTag = "";
        [Tooltip("The painting's chip and its new-piece modal (IR.15c).")]
        [SerializeField] private PaintingHud paintings;
        [Tooltip("The card on coming back (IR.6): what the line earned while away, the ad that doubles it and OK.")]
        [SerializeField] private GameObject offlineCard;
        [SerializeField] private TMP_Text offlineAmount;
        [SerializeField] private TMP_Text offlineLine;
        [SerializeField] private Button offlineDouble;
        [SerializeField] private Button offlineClose;

        [Tooltip("The labels that only change with the language (buttons and titles without an icon), with their text keys.")]
        [SerializeField] private TextBinding fixedTexts;
        [Tooltip("Where OK stands beside the ad's button, and alone when there is no ad.")]
        [SerializeField] private Vector2 closeBeside = new Vector2(282f, 110f);
        [Header("D19: the mission strip and the taps on the lot")]
        [Tooltip("The thin strip at the top with the mission now (under the tantrum's banner, which takes its place).")]
        [SerializeField] private GameObject missionStrip;
        [SerializeField] private TMP_Text missionLine;
        [Tooltip("The invisible full-screen catcher behind the controls (the junk in the air, the finds).")]
        [SerializeField] private TapCatcher taps;

        [Header("D22: the repair minigame over the buried machine")]
        [SerializeField] private RectTransform repairPanel;
        [Tooltip("Takes the finger anywhere on the lot, over the HUD's controls, while the bar is up.")]
        [SerializeField] private TapCatcher repairTaps;
        [SerializeField] private Image repairTrack;
        [SerializeField] private RectTransform repairZone;
        [SerializeField] private RectTransform repairMarker;
        [SerializeField] private Image[] repairPips = Array.Empty<Image>();
        [Tooltip("The coins of a hit, rising over the bar.")]
        [SerializeField] private TMP_Text repairGain;
        [SerializeField] private Color repairTrackColor = Color.black;
        [SerializeField] private Color repairMissColor = Color.red;
        [SerializeField] private Color pipOn = Color.green;
        [SerializeField] private Color pipOff = Color.gray;
        [Tooltip("Where the bar stands from the buried machine's top, and the farthest its middle goes from the screen's (canvas units).")]
        [SerializeField] private Vector2 repairOffset = new Vector2(0f, 230f);
        [SerializeField, Min(0f)] private float repairSide = 160f;

        private const float GainSeconds = 0.8f;
        private const float GainRise = 70f;
        private const float GainOverPanel = 170f;
        private const float PunchSeconds = 0.18f;
        private const float Punch = 0.08f;
        private const float BlinksPerSecond = 12f;

        private readonly HudText repairGainText = new HudText(48);
        private float repairGainLeft;
        private Vector2 repairGainFrom;
        private float punchLeft;
        private int hitsShown = -1;

        private readonly HudText moneyText = new HudText(64);
        private readonly HudText barText = new HudText();
        private readonly HudText[] upgradeTexts = new HudText[LineTuning.UpgradeCount];
        private readonly HudText cardText = new HudText();
        private readonly HudText cardLineText = new HudText();
        private readonly HudText cardSeedsText = new HudText(48);
        private readonly HudText cardNoteText = new HudText(192);
        private readonly HudText gainText = new HudText(48);
        private readonly HudText toastText = new HudText(48);
        private readonly HudText bannerText = new HudText(48);
        private readonly HudText speechText = new HudText(96);
        /// <summary>Canvas units kept free at the top of the balloon's parent for the mission and alert banners.</summary>
        private const float SpeechTopReserve = 200f;
        private readonly HudText boostText = new HudText(32);
        private readonly HudText offlineText = new HudText(48);
        private readonly HudText offlineLineText = new HudText(48);
        private readonly HudText missionText = new HudText(96);
        private int missionShown = int.MinValue;
        private bool stripAllowed = true;
        private readonly int[] faceState = new int[LineTuning.UpgradeCount];
        private readonly Color[] faceColor = new Color[LineTuning.UpgradeCount];
        private FloatingLabelPool gainPool;
        private float toastLeft;
        private float speechLeft;
        private float barShown = -1f;
        private int layerWorld = -1;
        private int layersDone;
        private int layerCount = 1;
        private int layerIndex;
        private int layerPercent;
        private int layerFlashed;
        private float layerFlashLeft;
        private const float LayerFlashSeconds = 2.2f;
        private int pulsing = -1;
        private float pulseClock;
        private int bannerKind = -1;
        private bool protectShown;
        private bool unburyShown;
        private bool gold;
        private int boostState = -1;
        private int boostSecond = -1;
        private bool boostWanted;
        private double boostFactor = 1d;
        private VillainLines villain = VillainLines.Montao;
        private TMP_Text unburyLabel;
        private TMP_Text cardDoubleLabel;
        private TMP_Text offlineDoubleLabel;
        private int textsVersion = -1;
        private int ownShown = -1;
        private bool clean;
        private bool showcase;

        // The first two of hiddenByProtect (the money's chip, the layer's chip) leave in the showcase; the third is the exit.
        private const int ShowcaseHidden = 2;
        private int layerKey = -2;
        private int layerTextsVersion = -1;

        public event Action<LineUpgrade> BuyPressed;
        /// <summary>The park's card was put away by a tap beside it (IR.34).</summary>
        public event Action CardClosed;
        public event Action NextPressed;
        public event Action ProtectPressed;
        public event Action UnburyPressed;
        /// <summary>A finger went down while the repair's bar is up (D22).</summary>
        public event Action RepairTapped;
        public event Action BoostPressed;
        public event Action OfflineDoublePressed;
        public event Action OfflineClosePressed;
        /// <summary>"VER NO ÁLBUM" on a finished painting's modal (IR.15d).</summary>
        public event Action AlbumRequested;
        public event Action SeedsDoublePressed;
        /// <summary>A finger went down on the lot, not on a control (screen pixels; D19).</summary>
        public event Action<Vector2> LotTapped;

        /// <summary>Closes the new-piece modal if it is up (a capture moving to the next pose).</summary>
        public void ClosePieceModal() => paintings.CloseModal();

        /// <summary>Finishes the new-piece modal's reveal (a capture).</summary>
        public void SettlePieceModal() => paintings.SettleModal();

        /// <summary>True while the "enquanto você estava fora" card is up.</summary>
        public bool OfflineShown => offlineCard != null && offlineCard.activeSelf;

        public bool CardShown => card != null && card.activeSelf;

        /// <summary>True while the villain's balloon is up.</summary>
        public bool Speaking => speech != null && speech.gameObject.activeSelf;

        /// <summary>The upgrade whose button pulses (it holds the line), or -1.</summary>
        public int Pulsing => pulsing;

        public string Validate()
        {
            if (money == null || barFill == null || barLine == null || barTrack == null || cardVeil == null || card == null || cardTitle == null
                || cardLine == null || nextButton == null || toast == null || toastLine == null || textOnColor == null || textOnCard == null
                || tantrumBanner == null || tantrumLine == null || protectButton == null || unburyButton == null
                || speech == null || speechLine == null
                || boostButton == null || boostLabel == null || offlineCard == null || offlineAmount == null || offlineLine == null
                || offlineDouble == null || offlineClose == null || cardSeeds == null || cardNote == null || cardDouble == null
                || missionStrip == null || missionLine == null || taps == null || fixedTexts == null || paintings == null || !paintings.IsValid
                || repairPanel == null || repairTaps == null || repairTrack == null || repairZone == null || repairMarker == null
                || repairGain == null || repairPips == null || repairPips.Length == 0 || board == null || board.Validate() != null)
            {
                return "a HUD piece is missing";
            }

            if (upgrades == null || upgrades.Length != LineTuning.UpgradeCount)
            {
                return "the HUD needs a button per upgrade";
            }

            foreach (UpgradeButton upgrade in upgrades)
            {
                if (upgrade.button == null || upgrade.face == null || upgrade.label == null)
                {
                    return "an upgrade button is missing a piece";
                }
            }

            return gains != null && gains.Length > 0 && FloatingLabelPool.Complete(gains) ? null : "the HUD needs its gain labels";
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[LineHud] " + error, this);
                enabled = false;
                return;
            }

            for (int i = 0; i < upgrades.Length; i++)
            {
                var upgrade = (LineUpgrade)i;
                upgrades[i].button.onClick.AddListener(() => BuyPressed?.Invoke(upgrade));
                faceState[i] = -1;
                upgradeTexts[i] = new HudText();
            }

            unburyLabel = unburyButton.GetComponentInChildren<TMP_Text>(true);
            cardDoubleLabel = cardDouble.GetComponentInChildren<TMP_Text>(true);
            offlineDoubleLabel = offlineDouble.GetComponentInChildren<TMP_Text>(true);
            fixedTexts.Bind(GameTexts.Set);
            WriteLanguage();
            ArrangeBottomRow(false);

            cardVeil.Clicked += () => CardClosed?.Invoke();
            nextButton.onClick.AddListener(() => NextPressed?.Invoke());
            protectButton.onClick.AddListener(() => ProtectPressed?.Invoke());
            unburyButton.onClick.AddListener(() => UnburyPressed?.Invoke());
            boostButton.onClick.AddListener(() => BoostPressed?.Invoke());
            offlineDouble.onClick.AddListener(() => OfflineDoublePressed?.Invoke());
            offlineClose.onClick.AddListener(() => OfflineClosePressed?.Invoke());
            paintings.AlbumRequested += () => AlbumRequested?.Invoke();
            cardDouble.onClick.AddListener(() => SeedsDoublePressed?.Invoke());
            taps.Tapped += point => LotTapped?.Invoke(point);
            repairTaps.Tapped += _ => RepairTapped?.Invoke();
            ShowRepair(null);
            ClearRepairGain();
            boostButton.gameObject.SetActive(false);
            offlineCard.SetActive(false);
            gainPool = new FloatingLabelPool(gains, 1.1f, 1f);
            card.SetActive(false);
            toast.SetActive(false);
            speech.gameObject.SetActive(false);
            ShowTrouble(TantrumPhase.Calm, false, LineCrew.NoMachine, false, 0d, 0d, 0);
        }

        /// <summary>
        /// The banner and the buttons of the tantrum and of what it left (D4, D13; the game calls it when the crew changed and
        /// once a second for the gold's countdown): the warning and the throw (and "proteger" until the Bibopzis are in cover);
        /// then a buried machine (and "desentupir", unless its repair is open: <paramref name="fixing"/>), the gold junk with its
        /// seconds, or the Bibopzis at the workshop.
        /// </summary>
        public void ShowTrouble(TantrumPhase phase, bool covering, int buried, bool fixing, double goldLeft, double goldValue, int repairing)
        {
            bool protect = phase != TantrumPhase.Calm && !covering;
            bool stuck = phase == TantrumPhase.Calm && buried != LineCrew.NoMachine;
            bool unbury = stuck && !fixing;
            gold = phase == TantrumPhase.Calm && goldLeft > 0d;
            int kind;
            bannerText.Clear();
            if (phase != TantrumPhase.Calm)
            {
                kind = 0;
                bannerText.Append(GameTexts.Get(covering ? "banner.covered" : phase == TantrumPhase.Warning ? villain.Coming : villain.Tantrum));
            }
            else if (stuck)
            {
                kind = 0;
                bannerText.Append(GameTexts.Get(villain.Buried[Mathf.Clamp(buried, 0, villain.Buried.Length - 1)]));
            }
            else if (gold)
            {
                kind = 1;
                bannerText.Arg(0).Clear().AppendDecimal(goldValue);
                bannerText.Arg(1).Clear().Append(Mathf.CeilToInt((float)goldLeft));
                bannerText.Format(GameTexts.Get("banner.gold"));
            }
            else if (repairing > 0)
            {
                kind = 2;
                bannerText.Arg(0).Clear().Append(repairing);
                bannerText.Format(GameTexts.Get(repairing == 1 ? "banner.repair.one" : "banner.repair.other"));
            }
            else
            {
                kind = -1;
            }

            if (kind != bannerKind)
            {
                bannerKind = kind;
                tantrumBanner.gameObject.SetActive(kind >= 0);
                if (kind >= 0)
                {
                    tantrumBanner.color = kind == 0 ? dangerBanner : kind == 1 ? goldBanner : repairBanner;
                    tantrumLine.fontSharedMaterial = kind == 1 ? textOnCard : textOnColor;
                    tantrumLine.color = kind == 1 ? ink : Color.white;
                }
            }

            if (kind >= 0)
            {
                bannerText.WriteTo(tantrumLine);
            }

            ShowStrip();

            if (protect == protectShown && unbury == unburyShown)
            {
                return;
            }

            protectShown = protect;
            unburyShown = unbury;
            boostButton.gameObject.SetActive(boostWanted && !protect && !clean); // "proteger" takes the money's row (D5)
            protectButton.gameObject.SetActive(protect);
            unburyButton.gameObject.SetActive(unbury);
            bool thumb = protect; // the dig-out button stands over the machine itself, not under the thumb
            for (int i = 0; i < hiddenByProtect.Length; i++)
            {
                hiddenByProtect[i].SetActive(!thumb && !(showcase && i < ShowcaseHidden));
            }
        }

        /// <summary>
        /// The texts that only change with the language (the labels without an icon follow by themselves, <see cref="fixedTexts"/>):
        /// the ad's buttons with their icon, the dig-out button, and the mission written again.
        /// </summary>
        private void WriteLanguage()
        {
            textsVersion = GameTexts.Set.Version;
            missionShown = int.MinValue;
            string twice = GameTexts.Get("ad.double");
            cardDoubleLabel.SetText(adTag + " " + twice);
            offlineDoubleLabel.SetText(adTag + " " + twice);
            SetVillain(villain);
        }

        /// <summary>
        /// The world's villain (D18): how the banner names its tantrum and what it leaves, and the button that puts the machine
        /// back ("desentupir!" on the dump, "secar!" on the beach).
        /// </summary>
        public void SetVillain(VillainLines lines)
        {
            villain = lines ?? VillainLines.Montao;
            if (unburyLabel != null)
            {
                unburyLabel.text = GameTexts.Get(villain.Fix);
            }
        }

        /// <summary>
        /// Puts <paramref name="rect"/> in place <paramref name="place"/> (from the left) of a row of <paramref name="parts"/>
        /// equal buttons on the screen's column, <see cref="ScreenFit.Gap"/> apart, keeping its height and y.
        /// </summary>
        public static void PlaceInRow(RectTransform rect, int place, int parts)
        {
            float margin = ScreenFit.SideMargin / ScreenFit.Width;
            float gap = ScreenFit.Gap / ScreenFit.Width;
            float width = (1f - 2f * margin - (parts - 1) * gap) / parts;
            float left = margin + place * (width + gap);
            rect.anchorMin = new Vector2(left, rect.anchorMin.y);
            rect.anchorMax = new Vector2(left + width, rect.anchorMax.y);
            rect.sizeDelta = new Vector2(0f, rect.sizeDelta.y);
            rect.anchoredPosition = new Vector2(0f, rect.anchoredPosition.y);
        }

        // The lower row with the world's own machine (three thirds) or without it (press and Bibopzis in halves).
        private void ArrangeBottomRow(bool own)
        {
            int shown = own ? 1 : 0;
            if (shown == ownShown)
            {
                return;
            }

            ownShown = shown;
            int parts = own ? BottomRow.Length : BottomRow.Length - 1;
            int place = 0;
            foreach (LineUpgrade upgrade in BottomRow)
            {
                var rect = (RectTransform)upgrades[(int)upgrade].button.transform;
                bool on = own || upgrade != LineUpgrade.WorldMachine;
                rect.gameObject.SetActive(on);
                if (on)
                {
                    PlaceInRow(rect, place++, parts);
                }
            }
        }

        /// <summary>
        /// Stands the dig-out button and the repair's bar over the buried machine (<paramref name="screenPoint"/>, pixels; D13,
        /// D22).
        /// </summary>
        public void PlaceOverBuried(Vector2 screenPoint, Camera canvasCamera)
        {
            var rect = (RectTransform)unburyButton.transform;
            var parent = (RectTransform)rect.parent;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPoint, canvasCamera, out Vector2 local))
            {
                Vector2 middle = local - parent.rect.center; // from the parent's pivot to its middle
                Vector2 at = middle + unburyOffset;
                at.x = Mathf.Clamp(at.x, -unburySide, unburySide); // inside the screen's column
                rect.anchoredPosition = at;
                at = middle + repairOffset;
                at.x = Mathf.Clamp(at.x, -repairSide, repairSide);
                repairPanel.anchoredPosition = at;
            }
        }

        /// <summary>The Bibopzis in repair (D25): their clocks over the lot and their strip.</summary>
        public void ShowRepairBoard(RepairWatch watch, Vector2[] screenPoints, int[] looks, Camera canvasCamera, float deltaTime)
        {
            board.Show(watch, screenPoints, looks, canvasCamera, deltaTime);
        }

        /// <summary>
        /// The repair minigame's bar (D22), every frame while <paramref name="game"/> is open: the marker's place, the green
        /// zone, a pip per hit and the blink of a miss; hidden otherwise. Allocates nothing.
        /// </summary>
        public void ShowRepair(RepairGame game)
        {
            bool open = game != null && game.Open;
            if (repairPanel.gameObject.activeSelf != open || repairTaps.gameObject.activeSelf != open)
            {
                repairPanel.gameObject.SetActive(open);
                repairTaps.gameObject.SetActive(open);
                hitsShown = -1;
                punchLeft = 0f;
                repairPanel.localScale = Vector3.one;
            }

            if (!open)
            {
                return;
            }

            if (game.Hits != hitsShown)
            {
                punchLeft = game.Hits > 0 ? PunchSeconds : 0f;
                hitsShown = game.Hits;
                float half = (float)game.ZoneWidth * 0.5f;
                float centre = (float)game.ZoneCentre;
                repairZone.anchorMin = new Vector2(centre - half, 0f);
                repairZone.anchorMax = new Vector2(centre + half, 1f);
                for (int i = 0; i < repairPips.Length; i++)
                {
                    repairPips[i].color = i < game.Hits ? pipOn : pipOff;
                }
            }

            float marker = (float)game.Marker;
            repairMarker.anchorMin = new Vector2(marker, 0.5f);
            repairMarker.anchorMax = new Vector2(marker, 0.5f);
            bool red = game.MissLeft > 0d && (int)(game.MissLeft * BlinksPerSecond) % 2 == 0;
            repairTrack.color = red ? repairMissColor : repairTrackColor;
        }

        /// <summary>The coins of a repair's hit rise over the bar (they outlive it on the last one).</summary>
        public void ShowRepairGain(double amount)
        {
            repairGainText.Clear().Append('+').Append(coinTag).AppendShort(amount).WriteTo(repairGain);
            repairGainFrom = repairPanel.anchoredPosition + new Vector2(0f, GainOverPanel);
            ((RectTransform)repairGain.transform).anchoredPosition = repairGainFrom;
            repairGain.gameObject.SetActive(true);
            repairGainLeft = GainSeconds;
        }

        public void ClearRepairGain()
        {
            repairGain.gameObject.SetActive(false);
            repairGainLeft = 0f;
        }

        private void WriteMoney(LineSession session)
        {
            moneyText.Clear().Append(coinTag).Append(' ').AppendShort(session.Money).WriteTo(money);
        }

        /// <summary>
        /// The rewarded ad's button beside the money (IR.6): <paramref name="offered"/> shows "2×" to tap; while the boost runs
        /// (<paramref name="remainingSeconds"/> above 0) it shows "2×" and its countdown in the reward's gold, not tappable;
        /// otherwise hidden. Written only when the state or the countdown's second changed; hidden under "proteger".
        /// </summary>
        public void ShowBoost(bool offered, double remainingSeconds)
        {
            int state = remainingSeconds > 0d ? 2 : offered ? 1 : 0;
            int second = state == 2 ? Mathf.CeilToInt((float)remainingSeconds) : -1;
            if (state == boostState && second == boostSecond)
            {
                return;
            }

            boostState = state;
            boostSecond = second;
            boostWanted = state != 0;
            boostButton.gameObject.SetActive(boostWanted && !protectShown && !clean);
            boostButton.interactable = state == 1;
            boostText.Clear();
            if (state == 1)
            {
                boostText.Append(adTag).Append(" 2×");
            }
            else if (state == 2)
            {
                boostText.Append("2× ").Append(second / 60).Append(':').Append(second % 60 / 10).Append(second % 10);
            }

            boostText.WriteTo(boostLabel);
        }

        /// <summary>
        /// The card on coming back (IR.6): <paramref name="amount"/> earned in <paramref name="seconds"/> away, with the ad
        /// that doubles it when <paramref name="canDouble"/>.
        /// </summary>
        public void ShowOffline(double amount, double seconds, bool canDouble)
        {
            WriteOfflineAmount(amount);
            int minutes = Mathf.Max(1, Mathf.FloorToInt((float)(seconds / 60d)));
            HudText time = offlineLineText.Arg(0).Clear();
            time.Arg(0).Clear().Append(minutes >= 60 ? minutes / 60 : minutes);
            time.Arg(1).Clear().Append(minutes % 60);
            time.Format(GameTexts.Get(minutes < 60 ? "time.minutes" : minutes % 60 > 0 ? "time.hours_minutes" : "time.hours"));
            offlineLineText.Clear().Format(GameTexts.Get("offline.worked")).WriteTo(offlineLine);
            SetOfflineDouble(canDouble);
            offlineCard.SetActive(true);
        }

        /// <summary>The card's money after the ad doubled it; the ad's button goes.</summary>
        public void ShowOfflineDoubled(double total)
        {
            WriteOfflineAmount(total);
            SetOfflineDouble(false);
        }

        public void HideOffline()
        {
            offlineCard.SetActive(false);
        }

        private void WriteOfflineAmount(double amount)
        {
            offlineText.Clear().Append('+').Append(coinTag).Append(' ').AppendShort(amount).WriteTo(offlineAmount);
        }

        /// <summary>The card's ad button, while the money away was not doubled yet: shown once an ad is loaded.</summary>
        public void OfferOfflineDouble(bool ready)
        {
            if (OfflineShown && offlineDouble.gameObject.activeSelf != ready)
            {
                SetOfflineDouble(ready);
            }
        }

        private void SetOfflineDouble(bool shown)
        {
            offlineDouble.gameObject.SetActive(shown);
            ((RectTransform)offlineClose.transform).anchoredPosition = new Vector2(shown ? closeBeside.x : 0f, closeBeside.y);
        }

        /// <summary>Writes everything that depends on the line's state (the game calls it when the state changed).</summary>
        public void Show(LineSession session, bool partyRunning)
        {
            if (GameTexts.Set.Version != textsVersion)
            {
                WriteLanguage();
            }

            boostFactor = session.BoostFactor;
            paintings.Show(session);
            WriteMoney(session);
            SetClean(session.IsParkReady || partyRunning);
            stripAllowed = !clean;
            ShowMission(session.Missions);
            ShowStrip();

            // The bar is the layer being cleaned (D26 C, IR.13): its own fill and "LAYER n/N · p%"; a finished layer is announced for a moment.
            float cleaned = session.Terrain.Fraction;
            int world = session.Loop.World;
            int layers = session.Tuning.WorldLayers(world);
            int done = PileLayers.Done(cleaned, layers);
            if (world == layerWorld && done == layersDone + 1 && done < layers)
            {
                layerFlashLeft = LayerFlashSeconds;
                layerFlashed = done;
            }

            layerWorld = world;
            layersDone = done;
            float within = (float)PileLayers.Within(cleaned, layers);
            if (within != barShown)
            {
                barShown = within;
                barFill.anchorMax = new Vector2(within, 1f);
                barFill.offsetMax = new Vector2(Mathf.Lerp(barDot, 0f, within) - 8f, barFill.offsetMax.y);
            }

            layerCount = layers;
            layerIndex = PileLayers.Index(cleaned, layers);
            layerPercent = PileLayers.Percent(cleaned, layers);
            WriteLayerLine();

            LineRates rates = session.Rates;
            if (!clean)
            {
                ArrangeBottomRow(session.Run.HasMachine);
            }

            for (int i = 0; i < upgrades.Length; i++)
            {
                var upgrade = (LineUpgrade)i;
                if (!session.Sells(upgrade))
                {
                    continue; // the world's own machine outside its world: its button is gone
                }

                bool maxed = session.IsMaxed(upgrade);
                double gain = maxed ? 0d : session.Gain(upgrade);
                bool helps = !maxed && !LineModel.HelpsNothing(gain, rates.MoneyPerSecond);
                bool affordable = !maxed && session.CanBuy(upgrade);
                HudText text = upgradeTexts[i].Clear();
                if (upgrade == LineUpgrade.WorldMachine)
                {
                    string machine = WorldMachineNames[Mathf.Clamp((int)session.Run.Machine, 0, WorldMachineNames.Length - 1)];
                    text.Arg(0).Clear().Append(GameTexts.GetOrNull(machine) ?? "");
                    text.Arg(1).Clear().Append(session.Level(upgrade));
                    text.Format(GameTexts.Get("hud.level"));
                }
                else if (upgrade != LineUpgrade.Helpers)
                {
                    text.Arg(0).Clear().Append(GameTexts.Get(UpgradeNames[i]));
                    text.Arg(1).Clear().Append(session.Level(upgrade));
                    text.Format(GameTexts.Get("hud.level"));
                }
                else if (rates.Helpers < session.Tuning.MaxCrew)
                {
                    text.Append(GameTexts.Get(UpgradeNames[i])).Append(' ').Append(rates.Helpers); // the crew on the lot, up to 8 (D19)
                }
                else if (rates.Backpack == rates.Shoes)
                {
                    text.Arg(0).Clear().Append(rates.Backpack);
                    text.Format(GameTexts.Get("hud.backpack")); // past the 8th the crew's gear, the backpack next...
                }
                else
                {
                    text.Arg(0).Clear().Append(rates.Shoes);
                    text.Format(GameTexts.Get("hud.shoes")); // ...or the shoes
                }

                text.Append('\n');
                if (maxed)
                {
                    text.Append(GameTexts.Get("hud.max"));
                }
                else
                {
                    text.Append(coinTag).Append(' ').AppendShort(session.Price(upgrade));
                    if (helps)
                    {
                        text.Append("  <size=70%>+").AppendGain(gain * boostFactor).Append("/s</size>"); // with the ad's 2× while it runs (IR.6)
                    }
                    else
                    {
                        // On a line of its own, so the narrow buttons do not shrink it away (IR.8d).
                        text.Append("\n<size=90%>").Append(GameTexts.Get(HelpsNothing)).Append("</size>");
                    }
                }

                text.WriteTo(upgrades[i].label);
                SetFace(i, !helps && !maxed ? 2 : affordable ? 1 : 0);
            }

            // The one holding the line pulses (D12): a machine, or the Bibopzis when the junk arrives too slowly.
            SetPulse(clean ? -1 : (int)rates.Bottleneck);
        }

        /// <summary>
        /// The clean lot (IR.34, D46): nothing left to upgrade, so the upgrades, the bar, the mission and the boost give way; the
        /// layer's chip stays (it reads "clean park") and MENU becomes the way out.
        /// </summary>
        private void SetClean(bool value)
        {
            if (value == clean)
            {
                return;
            }

            clean = value;
            barTrack.SetActive(!clean);
            boostButton.gameObject.SetActive(boostWanted && !protectShown && !clean);
            for (int i = 0; i < upgrades.Length; i++)
            {
                upgrades[i].button.gameObject.SetActive(!clean && (LineUpgrade)i != LineUpgrade.WorldMachine);
            }

            ownShown = -1; // the world's own machine's button is placed again by the next ArrangeBottomRow
            WriteLayerLine();
        }

        /// <summary>
        /// The clean park as a showcase (IR.34b, D47): the money's chip and the layer's give way too, so the exit is the only
        /// piece of the HUD on the screen (the cards of the celebration and the park's exit stay, being modal).
        /// </summary>
        public void SetShowcase(bool on)
        {
            if (on == showcase)
            {
                return;
            }

            showcase = on;
            for (int i = 0; i < ShowcaseHidden && i < hiddenByProtect.Length; i++)
            {
                hiddenByProtect[i].SetActive(!showcase && !protectShown);
            }
        }

        private void SetPulse(int upgrade)
        {
            if (upgrade == pulsing)
            {
                return;
            }

            if (pulsing >= 0)
            {
                upgrades[pulsing].face.color = faceColor[pulsing];
            }

            pulsing = upgrade;
            pulseClock = 0f;
        }

        // 1: the money pays (green, white text); 0: unavailable (light face, ink text), as the kit's pill buttons; 2: it adds
        // nothing now (light face, dimmed ink, D12).
        private void SetFace(int index, int state)
        {
            if (faceState[index] == state)
            {
                return;
            }

            faceState[index] = state;
            UpgradeButton upgrade = upgrades[index];
            Color face = state == 2 ? noHelpFace : state == 1 ? payFace : Color.white;
            faceColor[index] = face;
            upgrade.face.sprite = restPlate; // style B: one cream plate, the tint says pay / rest / no help
            upgrade.face.color = face;
            upgrade.label.fontSharedMaterial = textOnCard;
            upgrade.label.color = state == 2 ? UiRoleColors.WithAlpha(ink, dimmedText) : ink;
        }

        /// <summary>A gain jumps off the pile: "+" and the money (gold while the junk is gold).</summary>
        public void ShowGain(double amount)
        {
            gainText.Clear().Append('+').Append(coinTag).AppendShort(amount);
            gainPool.Show(gainText.Buffer, gainText.Length, gold ? goldGainColor : gainColor);
        }

        /// <summary>Seeds jump off the pile: "+", the seed and how many (a mission's, D19).</summary>
        public void ShowSeedGain(double seeds)
        {
            gainText.Clear().Append('+').Append(seedTag).AppendShort(seeds);
            gainPool.Show(gainText.Buffer, gainText.Length, goldGainColor);
        }

        /// <summary>A word jumps off the pile (a new model, a new Bibopzi): <paramref name="key"/> is its text key.</summary>
        public void ShowWord(string key)
        {
            gainText.Clear().Append(GameTexts.Get(key));
            gainPool.Show(gainText.Buffer, gainText.Length, gainColor);
        }

        /// <summary>
        /// The villain says <paramref name="line"/> (D14) in its balloon for <paramref name="seconds"/>, standing over
        /// <paramref name="screenPoint"/> (pixels, as the camera sees the point it speaks from), kept inside the screen's column.
        /// </summary>
        public void ShowSpeech(string line, Vector2 screenPoint, Camera canvasCamera, float seconds)
        {
            var parent = (RectTransform)speech.parent;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPoint, canvasCamera, out Vector2 local))
            {
                Vector2 at = local - parent.rect.center + speechOffset; // from the parent's pivot to its middle
                at.x = Mathf.Clamp(at.x, -speechSide, speechSide);
                // Short screens (16:9) put the villain right under the top banners: keep the balloon below them (IR.29).
                // The balloon then goes under the villain instead of over its face (IR.31), the tail turned to point up.
                float ceiling = parent.rect.height * 0.5f - SpeechTopReserve - speech.rect.height * 0.5f;
                bool below = at.y > ceiling;
                if (below)
                {
                    at = local - parent.rect.center + speechBelow;
                    at.x = Mathf.Clamp(at.x, -speechSide, speechSide);
                }

                speech.anchoredPosition = at;
                if (speechTail != null)
                {
                    float half = speech.rect.height * 0.5f - 4f;
                    speechTail.anchoredPosition = new Vector2(0f, below ? half : -half);
                }
            }

            speechText.Clear().Append(line).WriteTo(speechLine);
            speech.gameObject.SetActive(true);
            speechLeft = seconds;
        }

        public void HideSpeech()
        {
            speech.gameObject.SetActive(false);
            speechLeft = 0f;
        }

        /// <summary>
        /// The park's card (D18): <paramref name="world"/> became a park after <paramref name="items"/> items, its
        /// <paramref name="seeds"/> with what every seed adds (<paramref name="moneyPerSeed"/>), the factory starting anew, and
        /// the ad that doubles the seeds when <paramref name="canDouble"/>. D19: the visit's active play time
        /// (<paramref name="seconds"/>) and the world's record (<paramref name="record"/>); when <paramref name="beaten"/>, the new
        /// record and its bonus seeds (<paramref name="bonus"/>, once per time band).
        /// </summary>
        public void ShowCard(string world, double items, double seeds, double moneyPerSeed, bool canDouble, double seconds, double record,
            bool beaten, double bonus)
        {
            card.SetActive(true);
            cardText.Arg(0).Clear().Append(world);
            cardText.Clear().Format(GameTexts.Get("card.park")).WriteTo(cardTitle);
            HudText line = cardLineText.Clear();
            line.Arg(0).Clear().AppendShort(items);
            line.Arg(1).Clear().AppendTime(seconds);
            line.Format(GameTexts.Get(seconds > 0d ? "card.items_time" : "card.items")).WriteTo(cardLine); // untimed: no time
            HudText note = cardNoteText.Clear();
            if (beaten)
            {
                note.Append(GameTexts.Get("card.record_new"));
                if (bonus > 0d)
                {
                    note.Arg(0).Clear().Append(seedTag);
                    note.Arg(1).Clear().AppendShort(bonus);
                    note.Append(' ').Format(GameTexts.Get("card.bonus"));
                }
            }
            else
            {
                note.Arg(0).Clear().AppendTime(record);
                note.Format(GameTexts.Get("card.record"));
            }

            note.Arg(0).Clear().AppendDecimal(moneyPerSeed * 100d);
            note.Append('\n').Format(GameTexts.Get("card.per_seed")).WriteTo(cardNote);
            ShowCardSeeds(seeds);
            SetSeedsDouble(canDouble);
        }

        /// <summary>The card's seeds (after the ad doubled them, the ad's button goes).</summary>
        public void ShowCardSeeds(double seeds)
        {
            cardSeedsText.Arg(0).Clear().Append(seedTag);
            cardSeedsText.Arg(1).Clear().AppendShort(seeds);
            cardSeedsText.Clear().Format(GameTexts.Get("card.seeds")).WriteTo(cardSeeds);
        }

        /// <summary>The card's ad button, while its seeds were not doubled yet: shown once an ad is loaded.</summary>
        public void OfferSeedsDouble(bool ready)
        {
            if (CardShown && cardDouble.gameObject.activeSelf != ready)
            {
                SetSeedsDouble(ready);
            }
        }

        public void SetSeedsDouble(bool shown)
        {
            cardDouble.gameObject.SetActive(shown);
            ((RectTransform)nextButton.transform).anchoredPosition = new Vector2(shown ? nextBeside.x : 0f, nextBeside.y);
        }

        public void HideCard()
        {
            card.SetActive(false);
        }

        /// <summary>
        /// The mission strip (D19): what the mission now asks, how far it is and, when it pays seeds, the seed; written when the
        /// chain changed. One at a time; it pays by itself when done (the game shows the reward).
        /// </summary>
        public void ShowMission(MissionChain missions)
        {
            if (missions.Revision == missionShown)
            {
                return;
            }

            missionShown = missions.Revision;
            MissionLine.Write(missionText, missions, seedTag, coinTag);
            missionText.WriteTo(missionLine);
        }

        // The strip shows when nothing takes its place: not under the tantrum's banner, the toast or the park.
        private void ShowStrip()
        {
            bool shown = stripAllowed && bannerKind < 0 && !toast.activeSelf;
            if (missionStrip.activeSelf != shown)
            {
                missionStrip.SetActive(shown);
            }
        }

        /// <summary>The toast at the top: the world the factory starts in (its name; with its round when it comes back, D18).</summary>
        public void ShowWorldToast(string world, int cycle)
        {
            toastText.Clear();
            if (cycle > 0)
            {
                toastText.Arg(0).Clear().Append(world);
                toastText.Arg(1).Clear().Append(cycle + 1);
                toastText.Format(GameTexts.Get("toast.cycle"));
            }
            else
            {
                toastText.Append(world);
            }

            toastText.WriteTo(toastLine);
            toast.SetActive(true);
            toastLeft = toastSeconds;
            ShowStrip();
        }

        /// <summary>
        /// The layer chip's line (it never goes away, IR.34): "LAYER n/N", or "LAYER n CLEAN!" for a moment when one has just been
        /// finished, or "CLEAN PARK" once the lot is clean. A line wider than the chip is shortened by rule ("n/N", "n OK!"), never
        /// left out. Written when the layer, the flash, the lot or the language changed, so the width is measured rarely.
        /// </summary>
        private void WriteLayerLine()
        {
            bool flash = layerFlashLeft > 0f;
            int key = clean ? -1 : (flash ? layerFlashed : layerIndex + 1) * 64 + layerCount * 2 + (flash ? 1 : 0);
            if (key == layerKey && GameTexts.Set.Version == layerTextsVersion)
            {
                return;
            }

            layerKey = key;
            layerTextsVersion = GameTexts.Set.Version;
            if (clean)
            {
                barText.Clear().Append(GameTexts.Get("hud.park_clean")).WriteTo(barLine);
                return;
            }

            WriteLayerText(flash, false);
            if (barLine.preferredWidth > barLine.rectTransform.rect.width)
            {
                WriteLayerText(flash, true);
            }
        }

        private void WriteLayerText(bool flash, bool shortened)
        {
            barText.Clear();
            barText.Arg(0).Clear().Append(flash ? layerFlashed : layerIndex + 1);
            barText.Arg(1).Clear().Append(layerCount);
            barText.Arg(2).Clear().Append(layerPercent);
            string template = flash ? GameTexts.Get(shortened ? "hud.layer_done_short" : "hud.layer_done")
                : GameTexts.Get(shortened ? "hud.layer_short" : "hud.layer");
            barText.Format(template).WriteTo(barLine);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            gainPool.Tick(dt);
            if (layerFlashLeft > 0f)
            {
                layerFlashLeft -= dt;
                if (layerFlashLeft <= 0f)
                {
                    WriteLayerLine();
                }
            }

            if (toastLeft > 0f)
            {
                toastLeft -= dt;
                if (toastLeft <= 0f)
                {
                    toast.SetActive(false);
                    ShowStrip();
                }
            }

            if (punchLeft > 0f)
            {
                punchLeft = Mathf.Max(0f, punchLeft - dt);
                repairPanel.localScale = Vector3.one * (1f + Punch * punchLeft / PunchSeconds);
            }

            if (repairGainLeft > 0f)
            {
                repairGainLeft -= dt;
                float t = 1f - Mathf.Clamp01(repairGainLeft / GainSeconds);
                ((RectTransform)repairGain.transform).anchoredPosition = repairGainFrom + new Vector2(0f, GainRise * t);
                if (repairGainLeft <= 0f)
                {
                    repairGain.gameObject.SetActive(false);
                }
            }

            if (speechLeft > 0f)
            {
                speechLeft -= dt;
                if (speechLeft <= 0f)
                {
                    speech.gameObject.SetActive(false);
                }
            }

            if (pulsing >= 0 && !ReduceMotion.Active)
            {
                pulseClock += dt;
                float wave = 0.5f - 0.5f * Mathf.Cos(pulseClock * pulsesPerSecond * 2f * Mathf.PI);
                upgrades[pulsing].face.color = Color.Lerp(faceColor[pulsing], pulseTint, pulse * wave);
            }
        }
    }
}
