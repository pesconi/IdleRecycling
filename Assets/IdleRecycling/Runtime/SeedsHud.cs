using System;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The seeds on the HUD (D18, IR.5a; D19, IR.5d), built by the Editor from the kit's pieces (StageHud): the seeds' button left
    /// of the money (the seed and how many there are to spend), the seed shop's page (the seeds, the money every seed earned adds
    /// for ever, four tabs and the items of the tab shown, and the parks' button) and the gallery of parks (a postcard per world
    /// the game shows: the park's picture once it was cleaned, how many times). The tabs (D19): the upgrades (an extra Bibopzi,
    /// the multiplier), the machines' paints (their own and the shop's, bought once and worn at will), the hats (ready as data;
    /// they come with the kit's, K.27) and the special Bibopzis (each bought once). No lottery: every price is shown. Texts are
    /// written from fixed buffers and only when they change; nothing is created at run time.
    /// </summary>
    public sealed class SeedsHud : MonoBehaviour
    {
        /// <summary>The worlds as the player reads them (D18; text keys), in the tuning's order.</summary>
        public static readonly string[] WorldNames = { "world.dump", "world.beach", "world.scrapyard" };

        /// <summary>The shop's tabs, in their buttons' order.</summary>
        public enum Tab
        {
            Upgrades,
            Paints,
            Hats,
            Specials,
        }

        public static readonly string[] TabNames = { "tab.upgrades", "tab.paints", "tab.hats", "tab.specials" };

        /// <summary>The upgrades' tab: what the shop sold before D19.</summary>
        public static readonly SeedItem[] UpgradeItems = { SeedItem.ExtraHelper, SeedItem.Multiplier };

        /// <summary>Item buttons on the card: the most a tab shows (the machines' own paint and the shop's four).</summary>
        public const int Slots = 5;

        /// <summary>The Resources folder of the gallery's pictures.</summary>
        public const string PostcardFolder = "Postcards";

        [Serializable]
        public struct Postcard
        {
            public GameObject root;
            public Image picture;
            public TMP_Text caption;
            [Tooltip("The worlds' menu (D19): plays this world, while the visit is fresh.")]
            public Button play;
            [Tooltip("The park's picture under Resources (empty: a world without its art).")]
            public string resource;
        }

        [Tooltip("The labels that only change with the language (titles, close, worlds, play), with their text keys.")]
        [SerializeField] private TextBinding fixedTexts;
        [SerializeField] private Button seedsButton;
        [SerializeField] private TMP_Text seedsLabel;
        [SerializeField] private string seedTag = "";
        [SerializeField] private GameObject shopPage;
        [SerializeField] private TMP_Text shopLine;
        [SerializeField] private Button[] tabs = new Button[4];
        [SerializeField] private TMP_Text[] tabLabels = new TMP_Text[4];
        [SerializeField] private LineHud.UpgradeButton[] items = new LineHud.UpgradeButton[Slots];
        [Tooltip("A round swatch on each item's left: a paint's colour, a special's body.")]
        [SerializeField] private Image[] swatches = new Image[Slots];
        [SerializeField] private Button galleryButton;
        [SerializeField] private Button shopClose;
        [SerializeField] private GameObject galleryPage;
        [Tooltip("The gallery's card: its height follows the postcards shown.")]
        [SerializeField] private RectTransform galleryCard;
        [SerializeField] private float galleryCardTop = 240f;
        [SerializeField] private float galleryCardBottom = 250f;
        [SerializeField] private float postcardStep = 420f;
        [SerializeField] private Postcard[] postcards = Array.Empty<Postcard>();
        [Tooltip("A postcard of a world not cleaned yet: its picture darkened by this.")]
        [SerializeField] private Color unseenTint = new Color(0.22f, 0.2f, 0.26f, 1f);
        [Tooltip("A world without its art yet: its frame filled with this (a covered postcard), never an empty hole.")]
        [SerializeField] private Color closedFill = new Color(0.82f, 0.76f, 0.7f, 1f);
        [SerializeField] private Button galleryClose;
        [SerializeField] private Color available = Color.green;
        [SerializeField] private Color unavailable = Color.gray;
        [SerializeField] private Color ink = Color.black;
        [SerializeField] private Material textOnColor;
        [SerializeField] private Material textOnCard;

        private readonly HudText seedsText = new HudText(32);
        private readonly HudText lineText = new HudText(64);
        private int textsVersion = -1;
        private readonly HudText[] itemTexts = { new HudText(), new HudText(), new HudText(), new HudText(), new HudText() };
        private readonly HudText[] postcardTexts = { new HudText(160), new HudText(160), new HudText(160) };
        private readonly int[] faceState = { -1, -1, -1, -1, -1 };
        private readonly int[] tabState = { -1, -1, -1, -1 };
        private Tab tab;
        private WorldLoop shownLoop;
        private LineTuning tuning;

        public event Action SeedsPressed;
        public event Action<SeedItem> BuyPressed;
        /// <summary>The machines are to wear paint <c>k</c> (0 their own; an owned paint of the shop).</summary>
        public event Action<int> WearPressed;

        /// <summary>A hat owned was tapped: the crew wears it (0: none).</summary>
        public event Action<int> HatPressed;
        public event Action GalleryPressed;

        /// <summary>A world's "jogar" in the worlds' menu (D19): the factory, fresh, starts there.</summary>
        public event Action<int> WorldPressed;
        public event Action ClosePressed;

        /// <summary>True while the shop or the gallery is up.</summary>
        public bool IsOpen => shopPage != null && (shopPage.activeSelf || galleryPage.activeSelf);
        public bool ShopShown => shopPage != null && shopPage.activeSelf;
        public bool GalleryShown => galleryPage != null && galleryPage.activeSelf;

        public string Validate()
        {
            if (seedsButton == null || seedsLabel == null || shopPage == null || shopLine == null || galleryButton == null
                || shopClose == null || galleryPage == null || galleryCard == null || galleryClose == null || textOnColor == null || textOnCard == null
                || fixedTexts == null)
            {
                return "a piece of the seeds' HUD is missing";
            }

            if (items == null || items.Length != Slots || swatches == null || swatches.Length != Slots
                || tabs == null || tabs.Length != TabNames.Length || tabLabels == null || tabLabels.Length != TabNames.Length)
            {
                return "the seed shop needs its tabs, items and swatches";
            }

            for (int i = 0; i < Slots; i++)
            {
                if (swatches[i] == null)
                {
                    return "a seed shop swatch is missing";
                }
            }

            for (int i = 0; i < tabs.Length; i++)
            {
                if (tabs[i] == null || tabLabels[i] == null)
                {
                    return "a seed shop tab is missing";
                }
            }

            foreach (LineHud.UpgradeButton item in items)
            {
                if (item.button == null || item.face == null || item.label == null)
                {
                    return "a seed shop button is missing a piece";
                }
            }

            if (postcards == null || postcards.Length != WorldNames.Length)
            {
                return "the gallery needs a postcard per world";
            }

            foreach (Postcard postcard in postcards)
            {
                if (postcard.root == null || postcard.picture == null || postcard.caption == null || postcard.play == null)
                {
                    return "a postcard is missing a piece";
                }
            }

            return null;
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[SeedsHud] " + error, this);
                enabled = false;
                return;
            }

            fixedTexts.Bind(GameTexts.Set);
            seedsButton.onClick.AddListener(() => SeedsPressed?.Invoke());
            for (int i = 0; i < items.Length; i++)
            {
                int slot = i;
                items[i].button.onClick.AddListener(() => Pressed(slot));
            }

            for (int i = 0; i < tabs.Length; i++)
            {
                var shown = (Tab)i;
                tabs[i].onClick.AddListener(() => ShowTab(shown));
            }

            galleryButton.onClick.AddListener(() => GalleryPressed?.Invoke());
            shopClose.onClick.AddListener(() => ClosePressed?.Invoke());
            galleryClose.onClick.AddListener(() => ClosePressed?.Invoke());
            for (int i = 0; i < postcards.Length; i++)
            {
                int world = i;
                postcards[i].play.onClick.AddListener(() => WorldPressed?.Invoke(world));
            }
            shopPage.SetActive(false);
            galleryPage.SetActive(false);
        }

        /// <summary>Writes the seeds' button and, while it is up, the shop (the game calls it when the loop changed).</summary>
        public void Show(WorldLoop loop)
        {
            seedsText.Clear().Append(seedTag).Append(' ').AppendShort(Math.Floor(loop.Seeds)).WriteTo(seedsLabel);
            shownLoop = loop;
            if (!ShopShown)
            {
                return;
            }

            if (GameTexts.Set.Version != textsVersion)
            {
                textsVersion = GameTexts.Set.Version;
                for (int i = 0; i < tabLabels.Length; i++)
                {
                    tabLabels[i].text = GameTexts.Get(TabNames[i]);
                }
            }

            lineText.Arg(0).Clear().Append(seedTag);
            lineText.Arg(1).Clear().AppendShort(Math.Floor(loop.Seeds));
            lineText.Arg(2).Clear().AppendShort(Math.Round((loop.MoneyMultiplier - 1d) * 100d));
            lineText.Clear().Format(GameTexts.Get("seeds.line")).WriteTo(shopLine);
            for (int i = 0; i < tabs.Length; i++)
            {
                SetTabFace(i, (Tab)i == tab);
            }

            int count = SlotCount(tab, tuning);
            for (int i = 0; i < Slots; i++)
            {
                bool used = i < count;
                items[i].button.gameObject.SetActive(used);
                if (used)
                {
                    WriteSlot(loop, i);
                }
            }
        }

        /// <summary>Items the tab shows: the upgrades two, the paints the machines' own and the shop's, the hats none and the cast's four (K.27), the specials three.</summary>
        public static int SlotCount(Tab tab, LineTuning tuning)
        {
            switch (tab)
            {
                case Tab.Upgrades:
                    return UpgradeItems.Length;
                case Tab.Paints:
                    return Math.Min(Slots, 1 + tuning.PaintCount);
                case Tab.Specials:
                    return LineTuning.SpecialCount;
                case Tab.Hats:
                    return Math.Min(Slots, 1 + tuning.HatCount);
                default:
                    return 0;
            }
        }

        // One item's button: its name and what it does on the first line, its price in seeds (or its state) on the second, its
        // swatch, and its face: green when a tap does something now.
        private void WriteSlot(WorldLoop loop, int slot)
        {
            HudText text = itemTexts[slot].Clear();
            Image swatch = swatches[slot];
            bool active;
            if (tab == Tab.Upgrades)
            {
                SeedItem item = UpgradeItems[slot];
                bool maxed = loop.IsMaxed(item);
                if (item == SeedItem.ExtraHelper)
                {
                    text.Append(GameTexts.Get("seeds.start_bibopzi"));
                }
                else
                {
                    text.Arg(0).Clear().AppendShort(Math.Round(loop.ShopMultiplierStep * 100d));
                    text.Format(GameTexts.Get("seeds.money"));
                }

                text.Arg(0).Clear().Append(loop.Level(item));
                text.Append("  <size=70%>").Format(GameTexts.Get("seeds.level")).Append("</size>\n");
                Price(text, loop, item, maxed ? GameTexts.Get("hud.max") : null);
                active = !maxed && loop.CanBuy(item);
                swatch.gameObject.SetActive(false);
            }
            else if (tab == Tab.Paints)
            {
                bool own = slot == 0;
                bool owned = loop.OwnsPaint(slot);
                bool worn = loop.Paint == slot;
                text.Append(GameTexts.Get(own ? ShopLooks.OwnPaintName : ShopLooks.PaintNames[slot - 1])).Append('\n');
                if (worn)
                {
                    text.Append(GameTexts.Get("seeds.worn"));
                }
                else if (owned)
                {
                    text.Append(GameTexts.Get("seeds.use"));
                }
                else
                {
                    Price(text, loop, PaintItem(slot), null);
                }

                active = !worn && (owned || loop.CanBuy(PaintItem(slot)));
                swatch.gameObject.SetActive(true);
                swatch.color = own ? ShopLooks.OwnPaintColor : ShopLooks.PaintColors[slot - 1];
            }
            else if (tab == Tab.Hats)
            {
                // Bought in order (one price, the next hat): the next one shows its price, the later ones wait for it.
                bool owned = loop.OwnsHat(slot);
                bool worn = loop.Hat == slot;
                bool next = slot == loop.Level(SeedItem.Hat) + 1;
                text.Append(GameTexts.Get(slot == 0 ? ShopLooks.NoHatName : ShopLooks.HatNames[slot - 1])).Append('\n');
                if (worn)
                {
                    text.Append(GameTexts.Get("seeds.worn"));
                }
                else if (owned)
                {
                    text.Append(GameTexts.Get("seeds.use"));
                }
                else if (next)
                {
                    Price(text, loop, SeedItem.Hat, null);
                }
                else
                {
                    text.Arg(0).Clear().Append(GameTexts.Get(ShopLooks.HatNames[slot - 2]));
                    text.Append("<size=70%>").Format(GameTexts.Get("seeds.after")).Append("</size>");
                }

                active = !worn && (owned || (next && loop.CanBuy(SeedItem.Hat)));
                swatch.gameObject.SetActive(false);
            }
            else
            {
                var item = (SeedItem)((int)SeedItem.Runner + slot);
                bool owned = loop.IsMaxed(item);
                text.Append(GameTexts.Get(ShopLooks.SpecialNames[slot])).Append("  <size=70%>").Append(GameTexts.Get(ShopLooks.SpecialDeeds[slot]))
                    .Append("</size>\n");
                Price(text, loop, item, owned ? GameTexts.Get("seeds.in_crew") : null);
                active = !owned && loop.CanBuy(item);
                swatch.gameObject.SetActive(true);
                swatch.color = ShopLooks.SpecialColors[slot];
            }

            text.WriteTo(items[slot].label);
            SetFace(slot, active);
        }

        private void Price(HudText text, WorldLoop loop, SeedItem item, string instead)
        {
            if (instead != null)
            {
                text.Append(instead);
            }
            else
            {
                text.Append(seedTag).Append(' ').AppendShort(Math.Ceiling(loop.Price(item)));
            }
        }

        private static SeedItem PaintItem(int paint) => (SeedItem)((int)SeedItem.FirstPaint + paint - 1);

        // A tap on an item: buy it, or (a paint owned) wear it.
        private void Pressed(int slot)
        {
            if (shownLoop == null)
            {
                return;
            }

            if (tab == Tab.Upgrades)
            {
                BuyPressed?.Invoke(UpgradeItems[slot]);
            }
            else if (tab == Tab.Paints)
            {
                if (shownLoop.OwnsPaint(slot))
                {
                    WearPressed?.Invoke(slot);
                }
                else
                {
                    BuyPressed?.Invoke(PaintItem(slot));
                }
            }
            else if (tab == Tab.Hats)
            {
                if (shownLoop.OwnsHat(slot))
                {
                    HatPressed?.Invoke(slot);
                }
                else if (slot == shownLoop.Level(SeedItem.Hat) + 1)
                {
                    BuyPressed?.Invoke(SeedItem.Hat);
                }
            }
            else if (tab == Tab.Specials)
            {
                BuyPressed?.Invoke((SeedItem)((int)SeedItem.Runner + slot));
            }
        }

        /// <summary>Shows <paramref name="shown"/>'s items.</summary>
        public void ShowTab(Tab shown)
        {
            TabPressed?.Invoke();
            tab = shown;
            if (shownLoop != null)
            {
                Show(shownLoop);
            }
        }

        /// <summary>A tab was tapped (the game plays the tap).</summary>
        public event Action TabPressed;

        public Tab Shown => tab;

        public void OpenShop(WorldLoop loop, LineTuning numbers)
        {
            tuning = numbers;
            galleryPage.SetActive(false);
            ReleasePostcards();
            shopPage.SetActive(true);
            seedsButton.gameObject.SetActive(false); // under the page: it comes back on closing
            Show(loop);
        }

        /// <summary>
        /// The worlds' menu and gallery (D19 item 2): a card per world, its park's postcard once cleaned, how many times it was
        /// cleaned, its record in active play time and the seeds a park of it pays played again; the worlds past
        /// <paramref name="openWorlds"/> closed. While <paramref name="choosing"/> (the visit fresh, nothing played yet), each world
        /// that can be played shows "jogar".
        /// </summary>
        public void OpenGallery(WorldLoop loop, int openWorlds, bool choosing)
        {
            shopPage.SetActive(false);
            seedsButton.gameObject.SetActive(false);
            for (int i = 0; i < postcards.Length; i++)
            {
                Postcard postcard = postcards[i];
                bool open = i < Math.Min(openWorlds, loop.WorldCount);
                int parks = i < loop.WorldCount ? loop.Parks(i) : 0;
                bool here = open && i == loop.World;
                if (postcard.picture.sprite == null && !string.IsNullOrEmpty(postcard.resource))
                {
                    postcard.picture.sprite = Resources.Load<Sprite>(postcard.resource); // while the gallery is up only
                }

                postcard.picture.color = postcard.picture.sprite == null ? closedFill : parks > 0 ? Color.white : unseenTint;
                HudText text = postcardTexts[i].Clear().Append(GameTexts.Get(WorldNames[i]));
                if (here)
                {
                    text.Append("  <size=70%>").Append(GameTexts.Get("worlds.here")).Append("</size>");
                }

                text.Append("\n<size=70%>");
                if (!open)
                {
                    text.Append(GameTexts.Get("worlds.closed"));
                }
                else if (parks > 0)
                {
                    text.Arg(0).Clear().Append(parks);
                    text.Arg(1).Clear().AppendTime(loop.Record(i));
                    text.Format(GameTexts.Get(parks == 1 ? "worlds.cleaned.one" : "worlds.cleaned.other"));
                    int cycle = loop.CycleOf(i);
                    bool replay = !(i == loop.FrontierWorld && cycle == loop.FrontierCycle);
                    text.Arg(0).Clear().Append(seedTag);
                    text.Arg(1).Clear().AppendShort(Math.Floor(loop.VisitSeeds(i, Math.Max(0, cycle), replay)));
                    text.Append('\n').Format(GameTexts.Get("worlds.again"));
                }
                else
                {
                    text.Append(GameTexts.Get("worlds.not_yet"));
                }

                text.Append("</size>").WriteTo(postcard.caption);
                postcard.play.gameObject.SetActive(choosing && open && !here && loop.CanPlay(i, openWorlds));
            }

            galleryCard.sizeDelta = new Vector2(galleryCard.sizeDelta.x, galleryCardTop + postcards.Length * postcardStep + galleryCardBottom);
            galleryPage.SetActive(true);
        }

        public void Close()
        {
            shopPage.SetActive(false);
            galleryPage.SetActive(false);
            ReleasePostcards();
            seedsButton.gameObject.SetActive(true);
        }

        // The pictures live in memory only while the gallery is up.
        private void ReleasePostcards()
        {
            foreach (Postcard postcard in postcards)
            {
                Sprite sprite = postcard.picture.sprite;
                if (sprite == null)
                {
                    continue;
                }

                postcard.picture.sprite = null;
                Resources.UnloadAsset(sprite.texture);
            }
        }

        // The tab shown: the main action's face; the others light.
        private void SetTabFace(int index, bool selected)
        {
            int state = selected ? 1 : 0;
            if (tabState[index] == state)
            {
                return;
            }

            tabState[index] = state;
            Image face = tabs[index].GetComponent<Image>();
            Color color = selected ? available : unavailable;
            face.color = color;
            Shadow slab = face.GetComponent<Shadow>();
            if (slab != null)
            {
                slab.effectColor = ClayUi.SlabColor(color);
            }

            tabLabels[index].fontSharedMaterial = selected ? textOnColor : textOnCard;
            tabLabels[index].color = selected ? Color.white : ink;
        }

        // 1: the seeds pay (green, white text); 0: unavailable (light face, ink text), as the line's buttons.
        private void SetFace(int index, bool affordable)
        {
            int state = affordable ? 1 : 0;
            if (faceState[index] == state)
            {
                return;
            }

            faceState[index] = state;
            LineHud.UpgradeButton item = items[index];
            Color face = affordable ? available : unavailable;
            item.face.color = face;
            Shadow slab = item.face.GetComponent<Shadow>();
            if (slab != null)
            {
                slab.effectColor = ClayUi.SlabColor(face);
            }

            item.label.fontSharedMaterial = affordable ? textOnColor : textOnCard;
            item.label.color = affordable ? Color.white : ink;
        }
    }
}
