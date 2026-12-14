using JungleDegree.IdleRecycling.Economy;

namespace JungleDegree.IdleRecycling
{
    /// <summary>The shop's tabs, in their buttons' order (D23).</summary>
    public enum ShopTab
    {
        Hats,
        Paints,
        Specials,
        Bonus,
    }

    /// <summary>What the player has of an item.</summary>
    public enum ItemState
    {
        Worn,
        Owned,
        Buyable,
        Unaffordable,
        /// <summary>A hat bought only after the one before it.</summary>
        Locked,
        /// <summary>A special Bibopzi already in the crew.</summary>
        InCrew,
        Maxed,
    }

    /// <summary>
    /// The shop's items as data (D19, D23): how many each tab shows, what the player has of each, what a tap on the main button
    /// does, its name, what it says about itself and the picture that shows it (rendered by the Editor, under
    /// <see cref="Folder"/>). Prices and effects stay in the economy; nothing here allocates after start.
    /// </summary>
    public static class ShopCatalog
    {
        /// <summary>The Resources folder of the items' pictures.</summary>
        public const string Folder = "Shop";

        /// <summary>The picture of the bales' money (the multiplier's).</summary>
        public const string MoneyPicture = Folder + "/bonus_money";

        public static readonly string[] TabNames = { "tab.hats", "tab.paints", "tab.specials", "tab.bonus" };

        /// <summary>The most items a tab shows.</summary>
        public const int Slots = 5;

        private static readonly SeedItem[] BonusItems = { SeedItem.ExtraHelper, SeedItem.Multiplier };
        private static readonly string[] BonusNames = { "seeds.start_bibopzi", "seeds.money" };
        private static readonly string[] BonusNotes = { "shop.note.start_bibopzi", "shop.note.money" };
        private static readonly string[] SpecialNotes = { "shop.note.special", "shop.note.special", "shop.note.special" };

        // figure_<hat>_<body>: body 0 the crew's colour, 1.. the specials'.
        private static readonly string[][] Figures = Build(5, 1 + LineTuning.SpecialCount);
        private static readonly string[] Paints = { Folder + "/paint_0", Folder + "/paint_1", Folder + "/paint_2", Folder + "/paint_3", Folder + "/paint_4" };

        private static string[][] Build(int hats, int bodies)
        {
            var names = new string[hats][];
            for (int hat = 0; hat < hats; hat++)
            {
                names[hat] = new string[bodies];
                for (int body = 0; body < bodies; body++)
                {
                    names[hat][body] = Folder + "/figure_" + hat + "_" + body;
                }
            }

            return names;
        }

        /// <summary>A Bibopzi in <paramref name="hat"/> (0 none), in the crew's colour (body 0) or special <c>body - 1</c>'s.</summary>
        public static string Figure(int hat, int body) => Figures[hat][body];

        public static int Count(ShopTab tab, LineTuning tuning)
        {
            switch (tab)
            {
                case ShopTab.Hats:
                    return 1 + tuning.HatCount;
                case ShopTab.Paints:
                    return 1 + tuning.PaintCount;
                case ShopTab.Specials:
                    return LineTuning.SpecialCount;
                default:
                    return BonusItems.Length;
            }
        }

        /// <summary>The seed shop's item behind slot <paramref name="slot"/> (false: it is not sold, as the first hat and paint).</summary>
        public static bool TryItem(ShopTab tab, int slot, out SeedItem item)
        {
            switch (tab)
            {
                case ShopTab.Hats:
                    item = SeedItem.Hat;
                    return slot > 0;
                case ShopTab.Paints:
                    item = (SeedItem)((int)SeedItem.FirstPaint + slot - 1);
                    return slot > 0;
                case ShopTab.Specials:
                    item = (SeedItem)((int)SeedItem.Runner + slot);
                    return true;
                default:
                    item = BonusItems[slot];
                    return true;
            }
        }

        public static ItemState State(WorldLoop loop, ShopTab tab, int slot)
        {
            switch (tab)
            {
                case ShopTab.Hats:
                    if (loop.Hat == slot)
                    {
                        return ItemState.Worn;
                    }

                    if (loop.OwnsHat(slot))
                    {
                        return ItemState.Owned;
                    }

                    if (slot != loop.Level(SeedItem.Hat) + 1)
                    {
                        return ItemState.Locked;
                    }

                    break;
                case ShopTab.Paints:
                    if (loop.Paint == slot)
                    {
                        return ItemState.Worn;
                    }

                    if (loop.OwnsPaint(slot))
                    {
                        return ItemState.Owned;
                    }

                    break;
            }

            TryItem(tab, slot, out SeedItem item);
            if (loop.IsMaxed(item))
            {
                return tab == ShopTab.Specials ? ItemState.InCrew : ItemState.Maxed;
            }

            return loop.CanBuy(item) ? ItemState.Buyable : ItemState.Unaffordable;
        }

        /// <summary>The item shown when a tab opens: the one worn, else the first not owned yet, else the first.</summary>
        public static int DefaultSlot(WorldLoop loop, ShopTab tab, LineTuning tuning)
        {
            if (tab == ShopTab.Hats)
            {
                return loop.Hat;
            }

            if (tab == ShopTab.Paints)
            {
                return loop.Paint;
            }

            int count = Count(tab, tuning);
            for (int slot = 0; slot < count; slot++)
            {
                ItemState state = State(loop, tab, slot);
                if (state == ItemState.Buyable || state == ItemState.Unaffordable)
                {
                    return slot;
                }
            }

            return 0;
        }

        public static string Name(ShopTab tab, int slot)
        {
            switch (tab)
            {
                case ShopTab.Hats:
                    return slot == 0 ? ShopLooks.NoHatName : ShopLooks.HatNames[slot - 1];
                case ShopTab.Paints:
                    return slot == 0 ? ShopLooks.OwnPaintName : ShopLooks.PaintNames[slot - 1];
                case ShopTab.Specials:
                    return ShopLooks.SpecialNames[slot];
                default:
                    return BonusNames[slot];
            }
        }

        /// <summary>What the item is or does, a text key.</summary>
        public static string Note(ShopTab tab, int slot)
        {
            switch (tab)
            {
                case ShopTab.Hats:
                    return "shop.note.hat";
                case ShopTab.Paints:
                    return "shop.note.paint";
                case ShopTab.Specials:
                    return SpecialNotes[slot];
                default:
                    return BonusNotes[slot];
            }
        }

        /// <summary>The picture of the item, with the crew's hat on the Bibopzis that show it.</summary>
        public static string Picture(WorldLoop loop, ShopTab tab, int slot)
        {
            switch (tab)
            {
                case ShopTab.Hats:
                    return Figure(slot, 0);
                case ShopTab.Paints:
                    return Paints[slot];
                case ShopTab.Specials:
                    return Figure(loop.Hat, 1 + slot);
                default:
                    return slot == 0 ? Figure(loop.Hat, 0) : MoneyPicture;
            }
        }
    }
}
