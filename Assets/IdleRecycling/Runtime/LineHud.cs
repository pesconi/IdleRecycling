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
    /// second (D12: the last ~10 s, it drops in a tantrum), the "terreno limpo" bar, the four upgrades (name and level; price
    /// and what that purchase adds now, "+12/s", or dimmed "não ajuda agora", D12; the main action's green when the money pays,
    /// the kit's "unavailable" when not; the one holding the line pulses gently), the numbers that jump off the bale pile
    /// (gold while the junk is gold), the "ver o parque" button at 100%, the park's card, a short toast, the villain's speech
    /// balloon (D14) and, at the top, the banner of the tantrum and what it left (D4, D13: the warning, the throw, a buried
    /// machine, the gold junk, the Bibopzis at the workshop), with the "proteger" button under the thumb and "desentupir!" over the buried machine.
    /// Texts are written from fixed buffers and only when they change (<see cref="HudText"/>). Player texts are in
    /// Portuguese until the launch language is decided (D3).
    /// </summary>
    public sealed class LineHud : MonoBehaviour
    {
        public static readonly string[] UpgradeNames = { "FUNIL", "ESTEIRA", "TRITURADOR", "BIBOPZIS" };

        /// <summary>The machines as the banner and the dig-out button name them (the funnel, the belt, the crusher).</summary>
        public static readonly string[] MachineNames = { "O FUNIL", "A ESTEIRA", "O TRITURADOR" };

        /// <summary>What a button that adds nothing now says instead of its gain (D12).</summary>
        public const string HelpsNothing = "NÃO AJUDA AGORA";

        [Serializable]
        public struct UpgradeButton
        {
            public Button button;
            public Image face;
            public TMP_Text label;
        }

        [SerializeField] private TMP_Text money;
        [SerializeField] private RectTransform barFill;
        [Tooltip("Width of the fill at 0% (a round dot), in the bar's units.")]
        [SerializeField] private float barDot = 32f;
        [SerializeField] private TMP_Text barLine;
        [SerializeField] private UpgradeButton[] upgrades = new UpgradeButton[LineTuning.UpgradeCount];
        [SerializeField] private Color available = Color.green;
        [SerializeField] private Color unavailable = Color.gray;
        [SerializeField] private Color ink = Color.black;
        [Tooltip("The text of a button that adds nothing now (dimmed ink).")]
        [SerializeField, Range(0.2f, 1f)] private float dimmedText = 0.55f;
        [Tooltip("How far the button holding the line lightens at the top of its pulse, and how often it pulses a second.")]
        [SerializeField, Range(0f, 0.6f)] private float pulse = 0.28f;
        [SerializeField, Min(0.1f)] private float pulsesPerSecond = 1.1f;
        [SerializeField] private Material textOnColor;
        [SerializeField] private Material textOnCard;
        [SerializeField] private string coinTag = "";
        [SerializeField] private Button parkButton;
        [Tooltip("What the park's button takes the place of (the bar and its line).")]
        [SerializeField] private GameObject[] hiddenByPark = Array.Empty<GameObject>();
        [SerializeField] private GameObject card;
        [SerializeField] private TMP_Text cardTitle;
        [SerializeField] private TMP_Text cardLine;
        [SerializeField] private Button nextButton;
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
        [Tooltip("How far the balloon's centre stands from the point it speaks from (canvas units), and how near the sides it may go.")]
        [SerializeField] private Vector2 speechOffset = new Vector2(0f, 120f);
        [SerializeField] private float speechSide = 170f;

        private readonly HudText moneyText = new HudText(64);
        private readonly HudText barText = new HudText();
        private readonly HudText[] upgradeTexts = { new HudText(), new HudText(), new HudText(), new HudText() };
        private readonly HudText cardText = new HudText();
        private readonly HudText cardLineText = new HudText();
        private readonly HudText gainText = new HudText(24);
        private readonly HudText toastText = new HudText(48);
        private readonly HudText bannerText = new HudText(48);
        private readonly HudText speechText = new HudText(96);
        private readonly int[] faceState = { -1, -1, -1, -1 };
        private readonly Color[] faceColor = new Color[LineTuning.UpgradeCount];
        private FloatingLabelPool gainPool;
        private float toastLeft;
        private float speechLeft;
        private float barShown = -1f;
        private double rateShown;
        private int pulsing = -1;
        private float pulseClock;
        private int bannerKind = -1;
        private bool protectShown;
        private bool unburyShown;
        private bool gold;

        public event Action<LineUpgrade> BuyPressed;
        public event Action ParkPressed;
        public event Action NextPressed;
        public event Action ProtectPressed;
        public event Action UnburyPressed;

        public bool CardShown => card != null && card.activeSelf;

        /// <summary>True while the villain's balloon is up.</summary>
        public bool Speaking => speech != null && speech.gameObject.activeSelf;

        /// <summary>The upgrade whose button pulses (it holds the line), or -1.</summary>
        public int Pulsing => pulsing;

        public string Validate()
        {
            if (money == null || barFill == null || barLine == null || parkButton == null || card == null || cardTitle == null
                || cardLine == null || nextButton == null || toast == null || toastLine == null || textOnColor == null || textOnCard == null
                || tantrumBanner == null || tantrumLine == null || protectButton == null || unburyButton == null
                || speech == null || speechLine == null)
            {
                return "a HUD piece is missing";
            }

            if (upgrades == null || upgrades.Length != LineTuning.UpgradeCount)
            {
                return "the HUD needs the four upgrades";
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
            }

            parkButton.onClick.AddListener(() => ParkPressed?.Invoke());
            nextButton.onClick.AddListener(() => NextPressed?.Invoke());
            protectButton.onClick.AddListener(() => ProtectPressed?.Invoke());
            unburyButton.onClick.AddListener(() => UnburyPressed?.Invoke());
            gainPool = new FloatingLabelPool(gains, 1.1f, 1f);
            parkButton.gameObject.SetActive(false);
            card.SetActive(false);
            toast.SetActive(false);
            speech.gameObject.SetActive(false);
            ShowTrouble(TantrumPhase.Calm, false, LineCrew.NoMachine, 0d, 0d, 0);
        }

        /// <summary>
        /// The banner and the buttons of the tantrum and of what it left (D4, D13; the game calls it when the crew changed and
        /// once a second for the gold's countdown): the warning and the throw (and "proteger" until the Bibopzis are in cover);
        /// then a buried machine (and "desentupir"), the gold junk with its seconds, or the Bibopzis at the workshop.
        /// </summary>
        public void ShowTrouble(TantrumPhase phase, bool covering, int buried, double goldLeft, double goldValue, int repairing)
        {
            bool protect = phase != TantrumPhase.Calm && !covering;
            bool unbury = phase == TantrumPhase.Calm && buried != LineCrew.NoMachine;
            gold = phase == TantrumPhase.Calm && goldLeft > 0d;
            int kind;
            bannerText.Clear();
            if (phase != TantrumPhase.Calm)
            {
                kind = 0;
                bannerText.Append(covering ? "BIBOPZIS PROTEGIDOS!" : phase == TantrumPhase.Warning ? "O MONTÃO VAI TER UMA BIRRA!" : "BIRRA!");
            }
            else if (unbury)
            {
                kind = 0;
                bannerText.Append(MachineNames[Mathf.Clamp(buried, 0, MachineNames.Length - 1)]).Append(" FOI SOTERRAD")
                    .Append(buried == (int)LineUpgrade.Belt ? 'A' : 'O').Append('!');
            }
            else if (gold)
            {
                kind = 1;
                bannerText.Append("LIXO DOURADO! ×").AppendDecimal(goldValue).Append(" · ").Append(Mathf.CeilToInt((float)goldLeft)).Append(" s");
            }
            else if (repairing > 0)
            {
                kind = 2;
                bannerText.Append(repairing).Append(repairing == 1 ? " BIBOPZI NO CONSERTO" : " BIBOPZIS NO CONSERTO");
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

            if (protect == protectShown && unbury == unburyShown)
            {
                return;
            }

            protectShown = protect;
            unburyShown = unbury;
            protectButton.gameObject.SetActive(protect);
            unburyButton.gameObject.SetActive(unbury);
            bool thumb = protect; // the dig-out button stands over the machine itself, not under the thumb
            foreach (GameObject piece in hiddenByProtect)
            {
                // The bar's line also gives way to the park's button; the park never comes during a tantrum.
                piece.SetActive(!thumb && !(parkButton.gameObject.activeSelf && Array.IndexOf(hiddenByPark, piece) >= 0));
            }
        }

        /// <summary>Stands the dig-out button over the buried machine (<paramref name="screenPoint"/>, pixels; D13: one tap digs it out).</summary>
        public void PlaceUnbury(Vector2 screenPoint, Camera canvasCamera)
        {
            var rect = (RectTransform)unburyButton.transform;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)rect.parent, screenPoint, canvasCamera, out Vector2 local))
            {
                Vector2 at = local - ((RectTransform)rect.parent).rect.center + unburyOffset; // from the parent's pivot to its middle
                at.x = Mathf.Clamp(at.x, -unburySide, unburySide); // inside the screen's column
                rect.anchoredPosition = at;
            }
        }

        /// <summary>The money really earned a second (D12), shown beside the money; written when it changes.</summary>
        public void ShowRate(LineSession session, double perSecond)
        {
            rateShown = perSecond;
            WriteMoney(session);
        }

        private void WriteMoney(LineSession session)
        {
            moneyText.Clear().Append(coinTag).Append(' ').AppendShort(session.Money)
                .Append("  <size=62%>+").AppendShort(rateShown).Append("/s</size>").WriteTo(money);
        }

        /// <summary>Writes everything that depends on the line's state (the game calls it when the state changed).</summary>
        public void Show(LineSession session, bool partyRunning)
        {
            WriteMoney(session);

            float cleaned = session.Terrain.Fraction;
            if (cleaned != barShown)
            {
                barShown = cleaned;
                barFill.anchorMax = new Vector2(cleaned, 1f);
                barFill.offsetMax = new Vector2(Mathf.Lerp(barDot, 0f, cleaned) - 8f, barFill.offsetMax.y);
            }

            barText.Clear().Append("TERRENO LIMPO ").Append(Mathf.FloorToInt(cleaned * 100f)).Append('%').WriteTo(barLine);

            LineRates rates = session.Rates;
            for (int i = 0; i < upgrades.Length; i++)
            {
                var upgrade = (LineUpgrade)i;
                bool maxed = session.IsMaxed(upgrade);
                double gain = maxed ? 0d : session.Gain(upgrade);
                bool helps = !maxed && !LineModel.HelpsNothing(gain, rates.MoneyPerSecond);
                bool affordable = !maxed && session.CanBuy(upgrade);
                HudText text = upgradeTexts[i].Clear().Append(UpgradeNames[i]).Append(' ');
                if (upgrade == LineUpgrade.Helpers)
                {
                    text.Append(session.Helpers); // all of them, the ones on the lot and the ones beyond (D4)
                }
                else
                {
                    text.Append("NV ").Append(session.Level(upgrade));
                }

                text.Append('\n');
                if (maxed)
                {
                    text.Append("MÁX");
                }
                else
                {
                    text.Append(coinTag).Append(' ').AppendShort(session.Price(upgrade)).Append("  <size=70%>");
                    if (helps)
                    {
                        text.Append('+').AppendShort(gain).Append("/s");
                    }
                    else
                    {
                        text.Append(HelpsNothing);
                    }

                    text.Append("</size>");
                }

                text.WriteTo(upgrades[i].label);
                SetFace(i, !helps && !maxed ? 2 : affordable ? 1 : 0);
            }

            // The one holding the line pulses (D12): a machine, or the Bibopzis when the junk arrives too slowly.
            SetPulse(partyRunning || session.IsParkReady ? -1 : (int)rates.Bottleneck);

            bool parkReady = session.IsParkReady && !partyRunning && !card.activeSelf;
            SetParkButton(parkReady);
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

        private void SetParkButton(bool shown)
        {
            if (parkButton.gameObject.activeSelf == shown)
            {
                return;
            }

            parkButton.gameObject.SetActive(shown);
            for (int i = 0; i < hiddenByPark.Length; i++)
            {
                if (hiddenByPark[i] != null)
                {
                    hiddenByPark[i].SetActive(!shown);
                }
            }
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
            Color face = state == 1 ? available : unavailable;
            faceColor[index] = face;
            upgrade.face.color = face;
            Shadow slab = upgrade.face.GetComponent<Shadow>();
            if (slab != null)
            {
                slab.effectColor = ClayUi.SlabColor(face);
            }

            upgrade.label.fontSharedMaterial = state == 1 ? textOnColor : textOnCard;
            upgrade.label.color = state == 1 ? Color.white : state == 2 ? UiRoleColors.WithAlpha(ink, dimmedText) : ink;
        }

        /// <summary>A gain jumps off the pile: "+" and the money (gold while the junk is gold).</summary>
        public void ShowGain(double amount)
        {
            gainText.Clear().Append('+').Append(coinTag).AppendShort(amount);
            gainPool.Show(gainText.Buffer, gainText.Length, gold ? goldGainColor : gainColor);
        }

        /// <summary>A word jumps off the pile (a new model, a new Bibopzi).</summary>
        public void ShowWord(string word)
        {
            gainText.Clear().Append(word);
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
                speech.anchoredPosition = at;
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

        /// <summary>The park's card: the terrain that became a park and how many items it took.</summary>
        public void ShowCard(int terrainNumber, double items)
        {
            card.SetActive(true);
            SetParkButton(false);
            cardText.Clear().Append("TERRENO ").Append(terrainNumber).Append(" VIROU PARQUE!").WriteTo(cardTitle);
            cardLineText.Clear().AppendShort(items).Append(" ITENS RECICLADOS").WriteTo(cardLine);
        }

        public void HideCard()
        {
            card.SetActive(false);
        }

        public void ShowToast(string prefix, int number)
        {
            toastText.Clear().Append(prefix).Append(number).WriteTo(toastLine);
            toast.SetActive(true);
            toastLeft = toastSeconds;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            gainPool.Tick(dt);
            if (toastLeft > 0f)
            {
                toastLeft -= dt;
                if (toastLeft <= 0f)
                {
                    toast.SetActive(false);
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

            if (pulsing >= 0)
            {
                pulseClock += dt;
                float wave = 0.5f - 0.5f * Mathf.Cos(pulseClock * pulsesPerSecond * 2f * Mathf.PI);
                upgrades[pulsing].face.color = Color.Lerp(faceColor[pulsing], Color.white, pulse * wave);
            }
        }
    }
}
