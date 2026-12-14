using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The menu's shop (D23): what each tab shows, what the player has of each item and its picture.</summary>
    public sealed class ShopCatalogTests
    {
        private readonly LineTuning tuning = new LineTuning();

        [Test]
        public void AFreshShopWearsItsOwnLooksAndLocksTheLaterHats()
        {
            var loop = new WorldLoop(tuning);
            Assert.AreEqual(ItemState.Worn, ShopCatalog.State(loop, ShopTab.Hats, 0), "no hat");
            Assert.AreEqual(ItemState.Unaffordable, ShopCatalog.State(loop, ShopTab.Hats, 1), "the next hat shows its price");
            Assert.AreEqual(ItemState.Locked, ShopCatalog.State(loop, ShopTab.Hats, 2), "the later ones wait");
            Assert.AreEqual(ItemState.Worn, ShopCatalog.State(loop, ShopTab.Paints, 0), "the factory's colours");
            Assert.AreEqual(ItemState.Unaffordable, ShopCatalog.State(loop, ShopTab.Specials, 0));
            Assert.AreEqual(0, ShopCatalog.DefaultSlot(loop, ShopTab.Hats, tuning), "the hat worn");
        }

        [Test]
        public void OnlyTheFirstHatAndPaintAreNotSold()
        {
            foreach (ShopTab tab in (ShopTab[])System.Enum.GetValues(typeof(ShopTab)))
            {
                for (int slot = 0; slot < ShopCatalog.Count(tab, tuning); slot++)
                {
                    bool sold = ShopCatalog.TryItem(tab, slot, out _);
                    Assert.AreEqual(slot > 0 || tab == ShopTab.Specials || tab == ShopTab.Bonus, sold, tab + " " + slot);
                }

                Assert.LessOrEqual(ShopCatalog.Count(tab, tuning), ShopCatalog.Slots, tab.ToString());
            }
        }

        [Test]
        public void EveryItemHasAPictureAndTextsInBothLanguages()
        {
            var loop = new WorldLoop(tuning);
            foreach (ShopTab tab in (ShopTab[])System.Enum.GetValues(typeof(ShopTab)))
            {
                for (int slot = 0; slot < ShopCatalog.Count(tab, tuning); slot++)
                {
                    string picture = ShopCatalog.Picture(loop, tab, slot);
                    Assert.IsNotNull(Resources.Load<Sprite>(picture), picture);
                    Assert.AreNotEqual(ShopCatalog.Name(tab, slot), GameTexts.Get(ShopCatalog.Name(tab, slot)));
                    Assert.AreNotEqual(ShopCatalog.Note(tab, slot), GameTexts.Get(ShopCatalog.Note(tab, slot)));
                }
            }

            // The crew's screen: every hat on every body colour.
            for (int hat = 0; hat <= tuning.HatCount; hat++)
            {
                for (int body = 0; body <= LineTuning.SpecialCount; body++)
                {
                    Assert.IsNotNull(Resources.Load<Sprite>(ShopCatalog.Figure(hat, body)), ShopCatalog.Figure(hat, body));
                }
            }
        }
    }
}
