using System;
using JungleDegree.IdleRecycling.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The shop (D23): the tabs (hats, paints, specials, bonuses), the item chosen in a large picture with its name and what it
    /// does, the tab's items as thumbnails under it and one button that buys or wears it. Every price is shown; no lottery.
    /// </summary>
    public sealed class ShopScreen : MenuScreen
    {
        [Serializable]
        public struct Thumb
        {
            public Button button;
            public GameObject selected;
            public Image picture;
            public GameObject locked;
            public TMP_Text tag;
        }

        [SerializeField] private Button[] tabs = new Button[4];
        [SerializeField] private Image[] tabFaces = new Image[4];
        [SerializeField] private TMP_Text[] tabLabels = new TMP_Text[4];
        [SerializeField] private Image picture;
        [Tooltip("The showcase fits a figure whole and fills itself with a view of the factory.")]
        [SerializeField] private AspectRatioFitter pictureFit;
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text itemNote;
        [SerializeField] private Thumb[] thumbs = new Thumb[ShopCatalog.Slots];
        [Tooltip("The thumbnails' spacing, canvas units (they sit centred).")]
        [SerializeField] private float thumbStep = 188f;
        [SerializeField] private Button action;
        [SerializeField] private Image actionFace;
        [SerializeField] private TMP_Text actionLabel;

        private readonly HudText nameText = new HudText(64);
        private readonly HudText noteText = new HudText(128);
        private readonly HudText actionText = new HudText(64);
        private readonly HudText[] tagTexts = { new HudText(), new HudText(), new HudText(), new HudText(), new HudText() };
        private ShopTab tab;
        private int slot = -1;

        public ShopTab Tab => tab;
        public int Slot => slot;

        public override string Validate()
        {
            if (picture == null || pictureFit == null || itemName == null || itemNote == null || action == null || actionFace == null || actionLabel == null
                || tabs.Length != ShopCatalog.TabNames.Length || tabFaces.Length != tabs.Length || tabLabels.Length != tabs.Length
                || thumbs.Length != ShopCatalog.Slots)
            {
                return "a piece of the shop is missing";
            }

            foreach (Thumb thumb in thumbs)
            {
                if (thumb.button == null || thumb.selected == null || thumb.picture == null || thumb.locked == null || thumb.tag == null)
                {
                    return "a shop thumbnail is missing a piece";
                }
            }

            return null;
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

            for (int i = 0; i < thumbs.Length; i++)
            {
                int picked = i;
                thumbs[i].button.onClick.AddListener(() =>
                {
                    Menu.RaiseTapped();
                    slot = picked;
                    Refresh();
                });
            }

            action.onClick.AddListener(Act);
        }

        /// <summary>Shows <paramref name="shown"/>'s items, with <paramref name="chosen"/> in the showcase (-1: the tab's own choice).</summary>
        public void Show(ShopTab shown, int chosen = -1)
        {
            tab = shown;
            slot = chosen;
            if (Menu.IsOpen)
            {
                Refresh();
            }
        }

        public override void Refresh()
        {
            WorldLoop loop = Menu.Session.Loop;
            LineTuning tuning = Menu.Session.Tuning;
            int count = ShopCatalog.Count(tab, tuning);
            if (slot < 0 || slot >= count)
            {
                slot = ShopCatalog.DefaultSlot(loop, tab, tuning);
            }

            for (int i = 0; i < tabs.Length; i++)
            {
                tabLabels[i].text = GameTexts.Get(ShopCatalog.TabNames[i]);
                Menu.Face(tabFaces[i], tabLabels[i], (ShopTab)i == tab);
            }

            picture.sprite = Menu.Picture(ShopCatalog.Picture(loop, tab, slot));
            picture.enabled = picture.sprite != null;
            bool view = tab == ShopTab.Paints || (tab == ShopTab.Bonus && slot == 1);
            pictureFit.aspectMode = view ? AspectRatioFitter.AspectMode.EnvelopeParent : AspectRatioFitter.AspectMode.FitInParent;
            WriteName(loop);
            WriteNote(loop);
            for (int i = 0; i < thumbs.Length; i++)
            {
                bool used = i < count;
                thumbs[i].button.gameObject.SetActive(used);
                if (used)
                {
                    WriteThumb(loop, i, count);
                }
            }

            WriteAction(loop);
        }

        public override void ReleasePictures()
        {
            picture.sprite = null;
            foreach (Thumb thumb in thumbs)
            {
                thumb.picture.sprite = null;
            }

            slot = -1;
        }

        private void WriteName(WorldLoop loop)
        {
            nameText.Clear();
            if (tab == ShopTab.Bonus && slot == 1)
            {
                nameText.Arg(0).Clear().AppendShort(Math.Round(loop.ShopMultiplierStep * 100d));
                nameText.Format(GameTexts.Get(ShopCatalog.Name(tab, slot)));
            }
            else
            {
                nameText.Append(GameTexts.Get(ShopCatalog.Name(tab, slot)));
            }

            if (tab == ShopTab.Bonus)
            {
                nameText.Arg(0).Clear().Append(loop.Level(slot == 0 ? SeedItem.ExtraHelper : SeedItem.Multiplier));
                nameText.Append("  <size=60%>").Format(GameTexts.Get("seeds.level")).Append("</size>");
            }

            nameText.WriteTo(itemName);
        }

        private void WriteNote(WorldLoop loop)
        {
            noteText.Clear();
            if (tab == ShopTab.Specials)
            {
                noteText.Arg(0).Clear().Append(GameTexts.Get(ShopLooks.SpecialDeeds[slot]));
                noteText.Format(GameTexts.Get(ShopCatalog.Note(tab, slot)));
            }
            else
            {
                noteText.Append(GameTexts.Get(ShopCatalog.Note(tab, slot)));
            }

            noteText.WriteTo(itemNote);
        }

        private void WriteThumb(WorldLoop loop, int index, int count)
        {
            Thumb thumb = thumbs[index];
            var rect = (RectTransform)thumb.button.transform;
            var place = new Vector2((index - (count - 1) * 0.5f) * thumbStep, rect.anchoredPosition.y);
            if (rect.anchoredPosition != place)
            {
                rect.anchoredPosition = place;
            }

            ItemState state = ShopCatalog.State(loop, tab, index);
            thumb.picture.sprite = Menu.Picture(ShopCatalog.Picture(loop, tab, index));
            thumb.picture.enabled = thumb.picture.sprite != null;
            thumb.selected.SetActive(index == slot);
            thumb.locked.SetActive(state == ItemState.Locked);
            HudText text = tagTexts[index].Clear();
            switch (state)
            {
                case ItemState.Worn:
                    text.Append(GameTexts.Get("seeds.worn"));
                    break;
                case ItemState.Owned:
                    text.Append(GameTexts.Get("shop.owned"));
                    break;
                case ItemState.InCrew:
                    text.Append(GameTexts.Get("seeds.in_crew"));
                    break;
                case ItemState.Maxed:
                    text.Append(GameTexts.Get("hud.max"));
                    break;
                case ItemState.Locked:
                    text.Append(GameTexts.Get("shop.locked"));
                    break;
                default:
                    Price(text, loop, index);
                    break;
            }

            text.WriteTo(thumb.tag);
        }

        private void Price(HudText text, WorldLoop loop, int index)
        {
            ShopCatalog.TryItem(tab, index, out SeedItem item);
            text.Append(Menu.SeedTag).Append(' ').AppendShort(Math.Ceiling(loop.Price(item)));
        }

        private void WriteAction(WorldLoop loop)
        {
            ItemState state = ShopCatalog.State(loop, tab, slot);
            HudText text = actionText.Clear();
            switch (state)
            {
                case ItemState.Buyable:
                case ItemState.Unaffordable:
                    text.Append(GameTexts.Get("shop.buy")).Append("  ");
                    Price(text, loop, slot);
                    break;
                case ItemState.Owned:
                    text.Append(GameTexts.Get("seeds.use"));
                    break;
                case ItemState.Worn:
                    text.Append(GameTexts.Get("seeds.worn"));
                    break;
                case ItemState.InCrew:
                    text.Append(GameTexts.Get("seeds.in_crew"));
                    break;
                case ItemState.Maxed:
                    text.Append(GameTexts.Get("hud.max"));
                    break;
                default:
                    // Hats are bought in order: this one waits for the one before it.
                    text.Arg(0).Clear().Append(GameTexts.Get(ShopCatalog.Name(tab, slot - 1)));
                    text.Format(GameTexts.Get("seeds.after"));
                    break;
            }

            text.WriteTo(actionLabel);
            Menu.Face(actionFace, actionLabel, state == ItemState.Buyable || state == ItemState.Owned);
        }

        // The main button: buy the item shown, or wear it; a tap the seeds do not pay is refused by the game.
        private void Act()
        {
            if (slot < 0)
            {
                return;
            }

            ItemState state = ShopCatalog.State(Menu.Session.Loop, tab, slot);
            if (state == ItemState.Owned)
            {
                if (tab == ShopTab.Hats)
                {
                    Menu.RaiseHat(slot);
                }
                else
                {
                    Menu.RaiseWear(slot);
                }
            }
            else if ((state == ItemState.Buyable || state == ItemState.Unaffordable) && ShopCatalog.TryItem(tab, slot, out SeedItem item))
            {
                Menu.RaiseBuy(item);
            }
        }
    }
}
