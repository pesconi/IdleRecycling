using System;
using JungleDegree.IdleRecycling.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The shop (D23, recomposed in IR.27c): the tabs (hats, paints, specials, bonuses) over a list of cards, one per item, each
    /// with its picture, name, what it does, its price and ONE action. The state shows in the card's shape: green buy and gold
    /// price; grey and brick-red when the seeds do not reach; cream wear; gold ring and check when in use; gold max; dimmed with a
    /// lock and its condition. Every price is shown; no lottery.
    /// </summary>
    public sealed class ShopScreen : MenuScreen
    {
        /// <summary>A small square of an item (the crew's hat picker uses it).</summary>
        [Serializable]
        public struct Thumb
        {
            public Button button;
            public GameObject selected;
            public Image picture;
            public GameObject locked;
            public TMP_Text tag;
        }

        /// <summary>One card of the list (a pool of <see cref="ShopCatalog.Slots"/>, built once).</summary>
        [Serializable]
        public struct ShopCard
        {
            public RectTransform root;
            public GameObject rim;
            public Image picture;
            public GameObject locked;
            public TMP_Text name;
            public TMP_Text note;
            public GameObject pill;
            public Image pillFace;
            public TMP_Text price;
            public Button action;
            public Image face;
            public TMP_Text label;
        }

        [SerializeField] private Button[] tabs = new Button[4];
        [SerializeField] private Image[] tabFaces = new Image[4];
        [SerializeField] private TMP_Text[] tabLabels = new TMP_Text[4];
        [SerializeField] private ShopCard[] cards = new ShopCard[ShopCatalog.Slots];
        [SerializeField] private Sprite[] bonusIcons = new Sprite[2];
        [SerializeField] private Color brick = new Color(0.62f, 0.16f, 0.1f, 1f);
        [SerializeField] private Color ink = new Color(0.17f, 0.11f, 0.04f, 1f);

        private readonly HudText[] nameTexts = NewTexts(64);
        private readonly HudText[] noteTexts = NewTexts(128);
        private readonly HudText[] priceTexts = NewTexts(32);
        private readonly HudText[] labelTexts = NewTexts(32);
        private ShopTab tab;

        public ShopTab Tab => tab;

        public override string Validate()
        {
            if (tabs.Length != ShopCatalog.TabNames.Length || tabFaces.Length != tabs.Length || tabLabels.Length != tabs.Length || cards.Length != ShopCatalog.Slots)
            {
                return "a piece of the shop is missing";
            }

            foreach (ShopCard card in cards)
            {
                if (card.root == null || card.rim == null || card.picture == null || card.locked == null || card.name == null || card.note == null
                    || card.pill == null || card.pillFace == null || card.price == null || card.action == null || card.face == null || card.label == null)
                {
                    return "a shop card is missing a piece";
                }
            }

            return null;
        }

        private static HudText[] NewTexts(int capacity)
        {
            var texts = new HudText[ShopCatalog.Slots];
            for (int i = 0; i < texts.Length; i++)
            {
                texts[i] = new HudText(capacity);
            }

            return texts;
        }

        protected override void Listen()
        {
            for (int i = 0; i < tabs.Length; i++)
            {
                var shown = (ShopTab)i;
                tabs[i].onClick.AddListener(() =>
                {
                    Menu.RaiseTapped();
                    Show(shown);
                });
            }

            for (int i = 0; i < cards.Length; i++)
            {
                int picked = i;
                cards[i].action.onClick.AddListener(() => Act(picked));
            }
        }

        /// <summary>Shows <paramref name="shown"/>'s items; <paramref name="chosen"/> is kept for callers that pointed at one item.</summary>
        public void Show(ShopTab shown, int chosen = -1)
        {
            tab = shown;
            if (Menu.IsOpen)
            {
                Refresh();
            }
        }

        public override void Refresh()
        {
            WorldLoop loop = Menu.Session.Loop;
            int count = ShopCatalog.Count(tab, Menu.Session.Tuning);
            for (int i = 0; i < tabs.Length; i++)
            {
                tabLabels[i].text = GameTexts.Get(ShopCatalog.TabNames[i]);
                Menu.Face(tabFaces[i], tabLabels[i], (ShopTab)i == tab ? PlateKind.Gold : PlateKind.Dark);
            }

            for (int i = 0; i < cards.Length; i++)
            {
                bool used = i < count;
                cards[i].root.gameObject.SetActive(used);
                if (used)
                {
                    WriteCard(loop, i);
                }
            }
        }

        public override void ReleasePictures()
        {
            foreach (ShopCard card in cards)
            {
                card.picture.sprite = null;
            }
        }

        // One card by its state: the shape tells it (plate, ring, price, lock) before the words do.
        private void WriteCard(WorldLoop loop, int index)
        {
            ShopCard card = cards[index];
            ItemState state = ShopCatalog.State(loop, tab, index);
            card.picture.sprite = tab == ShopTab.Bonus && index < bonusIcons.Length && bonusIcons[index] != null
                ? bonusIcons[index] : Menu.Picture(ShopCatalog.Picture(loop, tab, index));
            card.picture.enabled = card.picture.sprite != null;
            card.locked.SetActive(state == ItemState.Locked);
            bool inUse = state == ItemState.Worn || state == ItemState.InCrew;
            card.rim.SetActive(inUse);

            HudText name = nameTexts[index].Clear();
            if (tab == ShopTab.Bonus && index == 1)
            {
                name.Arg(0).Clear().AppendShort(Math.Round(loop.ShopMultiplierStep * 100d));
                name.Format(GameTexts.Get(ShopCatalog.Name(tab, index)));
            }
            else
            {
                name.Append(GameTexts.Get(ShopCatalog.Name(tab, index)));
            }

            if (tab == ShopTab.Bonus)
            {
                name.Arg(0).Clear().Append(loop.Level(index == 0 ? SeedItem.ExtraHelper : SeedItem.Multiplier));
                name.Append("  <size=60%>").Format(GameTexts.Get("seeds.level")).Append("</size>");
            }

            name.WriteTo(card.name);

            HudText note = noteTexts[index].Clear();
            if (state == ItemState.Locked)
            {
                // Hats are bought in order: this one waits for the one before it.
                note.Arg(0).Clear().Append(GameTexts.Get(ShopCatalog.Name(tab, index - 1)));
                note.Format(GameTexts.Get("seeds.after"));
            }
            else if (tab == ShopTab.Specials)
            {
                note.Arg(0).Clear().Append(GameTexts.Get(ShopLooks.SpecialDeeds[index]));
                note.Format(GameTexts.Get(ShopCatalog.Note(tab, index)));
            }
            else
            {
                note.Append(GameTexts.Get(ShopCatalog.Note(tab, index)));
            }

            note.WriteTo(card.note);

            bool priced = state == ItemState.Buyable || state == ItemState.Unaffordable;
            card.pill.SetActive(priced);
            if (priced)
            {
                HudText price = priceTexts[index].Clear();
                ShopCatalog.TryItem(tab, index, out SeedItem item);
                price.AppendShort(Math.Ceiling(loop.Price(item)));
                price.WriteTo(card.price);
                bool short_ = state == ItemState.Unaffordable;
                card.price.color = short_ ? brick : ink;
                card.pillFace.color = short_ ? new Color(0.82f, 0.78f, 0.72f, 1f) : Color.white;
            }

            PlateKind kind = state == ItemState.Buyable || inUse ? PlateKind.Action
                : state == ItemState.Owned ? PlateKind.Soft
                : state == ItemState.Maxed ? PlateKind.Gold : PlateKind.Muted;
            HudText label = labelTexts[index].Clear();
            switch (state)
            {
                case ItemState.Buyable:
                case ItemState.Unaffordable:
                    label.Append(GameTexts.Get("shop.buy"));
                    break;
                case ItemState.Owned:
                    label.Append(GameTexts.Get("seeds.use"));
                    break;
                case ItemState.Worn:
                    label.Append(GameTexts.Get("seeds.worn"));
                    break;
                case ItemState.InCrew:
                    label.Append(GameTexts.Get("seeds.in_crew"));
                    break;
                case ItemState.Maxed:
                    label.Append(GameTexts.Get("hud.max"));
                    break;
                default:
                    label.Append(GameTexts.Get("shop.locked"));
                    break;
            }

            label.WriteTo(card.label);
            Menu.Face(card.face, card.label, kind);
            card.action.interactable = state == ItemState.Buyable || state == ItemState.Unaffordable || state == ItemState.Owned;
        }

        // The card's button: buy the item, or wear it; a tap the seeds do not pay is refused by the game.
        private void Act(int index)
        {
            ItemState state = ShopCatalog.State(Menu.Session.Loop, tab, index);
            if (state == ItemState.Owned)
            {
                if (tab == ShopTab.Hats)
                {
                    Menu.RaiseHat(index);
                }
                else
                {
                    Menu.RaiseWear(index);
                }
            }
            else if ((state == ItemState.Buyable || state == ItemState.Unaffordable) && ShopCatalog.TryItem(tab, index, out SeedItem item))
            {
                Menu.RaiseBuy(item);
            }
        }
    }
}
