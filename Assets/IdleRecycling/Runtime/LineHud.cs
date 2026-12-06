using System;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The HUD of the line, built by the Editor from the kit's pieces (StageHud): the money, the "terreno limpo" bar, the
    /// four upgrades (name, level and price; the main action's green when the money pays, the kit's "unavailable" when not),
    /// the numbers that jump off the bale pile, the "ver o parque" button at 100%, the park's card, a short toast and, in the
    /// villain's tantrum (D4), its banner and the "proteger" button that sends the Bibopzis to cover.
    /// Texts are written from fixed buffers and only when they change (<see cref="HudText"/>). Player texts are in
    /// Portuguese until the launch language is decided (D3).
    /// </summary>
    public sealed class LineHud : MonoBehaviour
    {
        public static readonly string[] UpgradeNames = { "FUNIL", "ESTEIRA", "TRITURADOR", "BIBOPZIS" };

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
        [SerializeField] private GameObject toast;
        [SerializeField] private TMP_Text toastLine;
        [SerializeField, Min(0.5f)] private float toastSeconds = 2.2f;
        [SerializeField] private GameObject tantrumBanner;
        [SerializeField] private TMP_Text tantrumLine;
        [SerializeField] private Button protectButton;
        [Tooltip("What the \"proteger\" button takes the place of while it shows (D5: the money and the bar's line, under the thumb, off the line).")]
        [SerializeField] private GameObject[] hiddenByProtect = Array.Empty<GameObject>();

        private readonly HudText moneyText = new HudText();
        private readonly HudText barText = new HudText();
        private readonly HudText[] upgradeTexts = { new HudText(), new HudText(), new HudText(), new HudText() };
        private readonly HudText cardText = new HudText();
        private readonly HudText cardLineText = new HudText();
        private readonly HudText gainText = new HudText(24);
        private readonly HudText toastText = new HudText(48);
        private readonly int[] faceState = { -1, -1, -1, -1 };
        private FloatingLabelPool gainPool;
        private float toastLeft;
        private float barShown = -1f;
        private TantrumPhase tantrumShown = (TantrumPhase)(-1);
        private bool coverShown;

        public event Action<LineUpgrade> BuyPressed;
        public event Action ParkPressed;
        public event Action NextPressed;
        public event Action ProtectPressed;

        public bool CardShown => card != null && card.activeSelf;

        public string Validate()
        {
            if (money == null || barFill == null || barLine == null || parkButton == null || card == null || cardTitle == null
                || cardLine == null || nextButton == null || toast == null || toastLine == null || textOnColor == null || textOnCard == null
                || tantrumBanner == null || tantrumLine == null || protectButton == null)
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
            gainPool = new FloatingLabelPool(gains, 1.1f, 1f);
            parkButton.gameObject.SetActive(false);
            card.SetActive(false);
            toast.SetActive(false);
            ShowTantrum(TantrumPhase.Calm, false);
        }

        /// <summary>
        /// The tantrum's banner while the villain rages, and the "proteger" button until the Bibopzis are in cover (the game
        /// calls it when the tantrum changed).
        /// </summary>
        public void ShowTantrum(TantrumPhase phase, bool covering)
        {
            if (phase == tantrumShown && covering == coverShown)
            {
                return;
            }

            tantrumShown = phase;
            coverShown = covering;
            tantrumBanner.SetActive(phase != TantrumPhase.Calm);
            bool protect = phase != TantrumPhase.Calm && !covering;
            protectButton.gameObject.SetActive(protect);
            foreach (GameObject piece in hiddenByProtect)
            {
                // The bar's line also gives way to the park's button; the park never comes during a tantrum.
                piece.SetActive(!protect && !(parkButton.gameObject.activeSelf && Array.IndexOf(hiddenByPark, piece) >= 0));
            }

            if (phase != TantrumPhase.Calm)
            {
                tantrumLine.text = covering ? "BIBOPZIS PROTEGIDOS!" : phase == TantrumPhase.Warning ? "O MONTÃO VAI TER UMA BIRRA!" : "BIRRA!";
            }
        }

        /// <summary>Writes everything that depends on the line's state (the game calls it when the state changed).</summary>
        public void Show(LineSession session, bool partyRunning)
        {
            moneyText.Clear().Append(coinTag).Append(' ').AppendShort(session.Money).WriteTo(money);

            float cleaned = session.Terrain.Fraction;
            if (cleaned != barShown)
            {
                barShown = cleaned;
                barFill.anchorMax = new Vector2(cleaned, 1f);
                barFill.offsetMax = new Vector2(Mathf.Lerp(barDot, 0f, cleaned) - 8f, barFill.offsetMax.y);
            }

            barText.Clear().Append("TERRENO LIMPO ").Append(Mathf.FloorToInt(cleaned * 100f)).Append('%').WriteTo(barLine);

            for (int i = 0; i < upgrades.Length; i++)
            {
                var upgrade = (LineUpgrade)i;
                bool maxed = session.IsMaxed(upgrade);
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
                    text.Append(coinTag).Append(' ').AppendShort(session.Price(upgrade));
                }

                text.WriteTo(upgrades[i].label);
                SetFace(i, affordable ? 1 : 0);
            }

            bool parkReady = session.IsParkReady && !partyRunning && !card.activeSelf;
            SetParkButton(parkReady);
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

        // 1: the money pays (green, white text); 0: unavailable (light face, ink text), as the kit's pill buttons.
        private void SetFace(int index, int state)
        {
            if (faceState[index] == state)
            {
                return;
            }

            faceState[index] = state;
            UpgradeButton upgrade = upgrades[index];
            Color face = state == 1 ? available : unavailable;
            upgrade.face.color = face;
            Shadow slab = upgrade.face.GetComponent<Shadow>();
            if (slab != null)
            {
                slab.effectColor = ClayUi.SlabColor(face);
            }

            upgrade.label.fontSharedMaterial = state == 1 ? textOnColor : textOnCard;
            upgrade.label.color = state == 1 ? Color.white : ink;
        }

        /// <summary>A gain jumps off the pile: "+" and the money.</summary>
        public void ShowGain(double amount)
        {
            gainText.Clear().Append('+').Append(coinTag).AppendShort(amount);
            gainPool.Show(gainText.Buffer, gainText.Length, gainColor);
        }

        /// <summary>A word jumps off the pile (a new model, a new Bibopzi).</summary>
        public void ShowWord(string word)
        {
            gainText.Clear().Append(word);
            gainPool.Show(gainText.Buffer, gainText.Length, gainColor);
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
            gainPool.Tick(Time.deltaTime);
            if (toastLeft > 0f)
            {
                toastLeft -= Time.deltaTime;
                if (toastLeft <= 0f)
                {
                    toast.SetActive(false);
                }
            }
        }
    }
}
