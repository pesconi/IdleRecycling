using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The playable line's pure parts (IR.4, IR.4c): the session and its save, the lot's cleaning, the flow's batches, the HUD text.</summary>
    public sealed class LineTests
    {
        private static LineSession Fresh() => new LineSession(new LineTuning());

        [Test]
        public void ASaleEarnsItsValueAndCleansTheTerrain()
        {
            LineSession session = Fresh();
            double value = session.Rates.ValuePerItem;
            double earned = session.Deliver(10d);

            Assert.AreEqual(10d * value, earned, 1e-9);
            Assert.AreEqual(earned, session.Money, 1e-9);
            Assert.AreEqual(10d / session.Terrain.Goal, session.Terrain.Fraction, 1e-6);
            Assert.AreEqual(0d, session.Deliver(double.NaN));
            Assert.AreEqual(0d, session.Deliver(-1d));
            Assert.AreEqual(0d, session.Deliver(double.PositiveInfinity));
            Assert.AreEqual(0d, session.Deliver(1d, 0.5d), "a boost under 1 is refused");
        }

        [Test]
        public void APurchaseNeedsTheMoneyAndRaisesTheLevel()
        {
            LineSession session = Fresh();
            Assert.IsFalse(session.TryBuy(LineUpgrade.Hopper), "no money yet");
            session.Deliver(session.Price(LineUpgrade.Hopper) / session.Rates.ValuePerItem + 1d);
            int revision = session.Revision;

            Assert.IsTrue(session.TryBuy(LineUpgrade.Hopper));
            Assert.AreEqual(1, session.Level(LineUpgrade.Hopper));
            Assert.AreNotEqual(revision, session.Revision, "the views see the change");
        }

        [Test]
        public void TheWorldFinishesOnlyWhenItIsClean()
        {
            LineSession session = Fresh();
            Assert.AreEqual(0d, session.FinishWorld(3), "not clean yet");
            session.Deliver(session.Terrain.Goal);

            Assert.IsTrue(session.IsParkReady);
            Assert.AreEqual(session.Tuning.WorldSeeds(0, 0), session.FinishWorld(3), 1e-9, "the Lixão's seeds");
            Assert.AreEqual(1, session.Loop.World, "on to the Praia");
            Assert.AreEqual(0f, session.Terrain.Fraction);
        }

        [Test]
        public void TheCasualPlayerBuysTheCheapestUntilNothingFits()
        {
            LineSession session = Fresh();
            session.Deliver(2000d);
            int bought = session.BuyCheapest();

            Assert.Greater(bought, 0);
            for (int i = 0; i < LineTuning.UpgradeCount; i++)
            {
                Assert.IsFalse(session.CanBuy((LineUpgrade)i), "something still fits after " + bought + " purchases");
            }
        }

        [Test]
        public void TheSaveComesBackWhole()
        {
            LineSession session = Fresh();
            session.Deliver(3000d);
            session.BuyCheapest();
            session.Deliver(123d);
            string text = session.Save(638000000000000000L);
            StringAssert.StartsWith(LineSession.SaveVersion + ":", text);

            LineSession loaded = Fresh();
            Assert.IsTrue(loaded.TryLoad(text, out long savedAt));
            Assert.AreEqual(638000000000000000L, savedAt);
            Assert.AreEqual(session.Money, loaded.Money, 1e-9);
            Assert.AreEqual(session.Terrain.Progress, loaded.Terrain.Progress, 1e-9);
            for (int i = 0; i < LineTuning.UpgradeCount; i++)
            {
                Assert.AreEqual(session.Level((LineUpgrade)i), loaded.Level((LineUpgrade)i));
            }
        }

        [Test]
        public void ASaveFromTheSixAreaLotLoadsOntoTheEightAreaLot()
        {
            // IR.4e (T17): the lot went from 6 to 8 areas. The save holds the terrain's progress only, never an area count, so
            // a save of the old lot loads unchanged and the new lot shows the same share of it cleaned, area by area in order.
            LineSession before = Fresh();
            before.Terrain.Add(before.Terrain.Goal * 0.43d);
            string text = before.Save(638000000000000000L);
            StringAssert.DoesNotContain("area", text.ToLowerInvariant());

            LineSession after = Fresh();
            Assert.IsTrue(after.TryLoad(text, out _));
            float cleaned = after.Terrain.Fraction;
            Assert.AreEqual(0.43f, cleaned, 1e-5f);
            Assert.AreEqual(Share(cleaned, 6), Share(cleaned, 8), 1e-5f, "the same share of the lot is clean");
            for (int area = 1; area < 8; area++)
            {
                Assert.LessOrEqual(TerrainCleanup.AreaState(cleaned, area, 8), TerrainCleanup.AreaState(cleaned, area - 1, 8),
                    "the areas clean in order");
            }
        }

        private static float Share(float cleaned, int areas)
        {
            float sum = 0f;
            for (int area = 0; area < areas; area++)
            {
                sum += TerrainCleanup.AreaState(cleaned, area, areas);
            }

            return sum / areas;
        }

        [Test]
        public void ABadSaveIsRefusedAndChangesNothing()
        {
            LineSession session = Fresh();
            session.Deliver(77d);
            string good = session.Save(1L);
            string[] bad =
            {
                null, "", "IR3:", "IR2:", "IR1:" + good.Substring(4), "IR4:" + good.Substring(4), "IR3" + good.Substring(4), "XX:" + good,
                good.Substring(0, good.IndexOf('~')) + "garbage", "IR3:" + new string('9', 5000), good.Replace(':', ';'), good.Replace('/', '|'), good.Replace("W3;", "W4;"),
                "IR3:" + good.Substring(4, good.IndexOf('/') - 4) + "/", "IR3:/" + good.Substring(good.IndexOf('/') + 1),
            };

            foreach (string text in bad)
            {
                LineSession target = Fresh();
                target.Deliver(5d);
                double money = target.Money;
                double progress = target.Terrain.Progress;
                Assert.IsFalse(target.TryLoad(text, out long savedAt), text ?? "null");
                Assert.AreEqual(0L, savedAt);
                Assert.AreEqual(money, target.Money, 1e-12);
                Assert.AreEqual(progress, target.Terrain.Progress, 1e-12);
            }
        }

        [Test]
        public void TheLotIsCleanedAreaByAreaAndTheLastPieceGoesAt100()
        {
            Assert.AreEqual(1f, TerrainCleanup.AreaState(0.5f, 0, 6), 1e-6f, "the first areas are clean halfway");
            Assert.AreEqual(0f, TerrainCleanup.AreaState(0.5f, 5, 6), 1e-6f, "the last ones are still dirty");
            Assert.AreEqual(1f, TerrainCleanup.AreaState(1f, 5, 6), 1e-6f);
            Assert.AreEqual(0f, TerrainCleanup.AreaState(float.NaN, 0, 6));
            Assert.AreEqual(1f, TerrainCleanup.PieceScale(0f, 0f), 1e-6f, "a dirty area keeps every piece");
            Assert.AreEqual(0f, TerrainCleanup.PieceScale(1f, 1f), 1e-6f, "the last piece is gone when the area is clean");
            Assert.Less(TerrainCleanup.PieceScale(0.5f, 0f), TerrainCleanup.PieceScale(0.5f, 1f), "early pieces leave first");
            Assert.AreEqual(0, TerrainCleanup.Mood(0.2f, 0.34f, 0.7f));
            Assert.AreEqual(1, TerrainCleanup.Mood(0.5f, 0.34f, 0.7f));
            Assert.AreEqual(2, TerrainCleanup.Mood(0.9f, 0.34f, 0.7f));
            Assert.AreEqual(0.5f, TerrainCleanup.VillainScale(1f, 0.5f), 1e-6f);
        }

        [Test]
        public void TheScreenNeverShowsMoreItemsThanTheVisualRate()
        {
            Assert.AreEqual(1, LineFlow.BatchFor(0d, 5f));
            Assert.AreEqual(1, LineFlow.BatchFor(4.9d, 5f));
            Assert.AreEqual(2, LineFlow.BatchFor(5.1d, 5f));
            Assert.AreEqual(4, LineFlow.BatchFor(20d, 5f));
            Assert.AreEqual(1, LineFlow.BatchFor(double.NaN, 5f));
            Assert.AreEqual(1, LineFlow.BatchFor(double.PositiveInfinity, 5f));
            Assert.AreEqual(1 << 20, LineFlow.BatchFor(1e300, 5f));

            var kinds = new int[LineFlow.JunkKinds];
            for (long i = 0; i < 4000; i++)
            {
                kinds[LineFlow.Hash(i) % LineFlow.JunkKinds]++;
            }

            foreach (int count in kinds)
            {
                Assert.Greater(count, 800, "every kind of junk shows up");
            }
        }

        [Test]
        public void HudTextBuildsNumbersWithoutStrings()
        {
            var text = new HudText(32);
            Assert.AreEqual("NV 0", text.Clear().Append("NV ").Append(0).ToString());
            Assert.AreEqual("-120/8", text.Clear().Append(-120).Append('/').Append(8).ToString());
            Assert.AreEqual(int.MinValue.ToString(), text.Clear().Append(int.MinValue).ToString());
            Assert.AreEqual(32, text.Clear().Append(new string('x', 40)).Length, "full stops at the capacity");
        }
    }
}
