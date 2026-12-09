using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Incremental;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The loop of D18 (IR.5a): worlds that start the factory anew, seeds, their shop, the gallery, the cycle, the save and its migration.</summary>
    public sealed class WorldLoopTests
    {
        private readonly LineTuning tuning = new LineTuning();

        private LineSession Clean(LineSession session)
        {
            session.Deliver(session.Terrain.Goal);
            Assert.IsTrue(session.IsParkReady);
            return session;
        }

        [Test]
        public void TheWorldsAreDataWithGrowingGoalsValuesAndSeeds()
        {
            Assert.IsTrue(tuning.IsValid(out string problem), problem);
            Assert.AreEqual(3, tuning.WorldCount, "D18: Lixão, Praia, Ferro-velho");
            for (int world = 1; world < tuning.WorldCount; world++)
            {
                Assert.Greater(tuning.WorldGoal(world, 0), tuning.WorldGoal(world - 1, 0));
                Assert.Greater(tuning.WorldValue(world, 0), tuning.WorldValue(world - 1, 0));
                Assert.Greater(tuning.WorldSeeds(world, 0), tuning.WorldSeeds(world - 1, 0));
            }

            Assert.AreEqual(24000d, tuning.WorldGoal(0, 0), "the Lixão is the lot the user approved");
            Assert.Greater(tuning.WorldGoal(0, 1), tuning.WorldGoal(0, 0), "the cycle comes back harder");
            Assert.Greater(tuning.WorldSeeds(0, 1), tuning.WorldSeeds(0, 0), "and pays more seeds");
            Assert.Greater(tuning.WorldValue(0, 1), tuning.WorldValue(tuning.WorldCount - 1, 0),
                "the Lixão's second visit is worth more than the last world: the new start is faster");
        }

        [Test]
        public void TheParkGivesSeedsAndTheFactoryStartsAnewInTheNextWorld()
        {
            var session = new LineSession(tuning);
            session.Economy.Earn(LineTuning.MoneyCurrency, 1e9);
            session.TryBuy(LineUpgrade.Hopper);
            session.TryBuy(LineUpgrade.Helpers);
            Clean(session);
            int revision = session.Revision;

            double seeds = session.FinishWorld(3);

            Assert.AreEqual(tuning.WorldSeeds(0, 0), seeds, 1e-9);
            Assert.AreEqual(seeds, session.Loop.Seeds, 1e-9);
            Assert.AreEqual(seeds, session.Loop.SeedsEarned, 1e-9);
            Assert.AreEqual(1, session.Loop.Parks(0), "the gallery's postcard");
            Assert.AreEqual(1, session.Loop.World);
            Assert.AreEqual(0d, session.Money, "D18: the money starts anew");
            Assert.AreEqual(0, session.Level(LineUpgrade.Hopper), "and the levels");
            Assert.AreEqual(tuning.StartingHelpers, session.Helpers, "and the Bibopzis");
            Assert.AreEqual(tuning.WorldGoal(1, 0), session.Terrain.Goal, 1e-9);
            Assert.IsFalse(session.IsParkReady);
            Assert.AreNotEqual(revision, session.Revision, "the views see the new world");
        }

        [Test]
        public void TheSeedsAddMoneyForEverAndTheNewWorldStartsFaster()
        {
            var session = new LineSession(tuning);
            double first = session.Rates.MoneyPerSecond;
            Clean(session).FinishWorld(1); // the store build of IR.5a: the Lixão again, on its next visit
            double second = session.Rates.MoneyPerSecond;

            double expected = tuning.WorldValue(0, 1) * (1d + tuning.MoneyPerSeed * tuning.WorldSeeds(0, 0));
            Assert.AreEqual(first * expected, second, 1e-9, "same levels, the value of the visit and of every seed earned");
            Assert.AreEqual(0, session.Loop.World);
            Assert.AreEqual(1, session.Loop.Cycle);

            Assert.IsTrue(session.TryBuySeedItem(SeedItem.ExtraHelper));
            Assert.Less(session.Loop.Seeds, session.Loop.SeedsEarned, "the seeds were spent...");
            Assert.Greater(session.Rates.MoneyPerSecond, second,
                "...the bonus of the seeds earned stays, and the shop's Bibopzi works from the start");
            Assert.AreEqual(tuning.StartingHelpers + 1, session.Helpers);
        }

        [Test]
        public void TheShopSellsWithSeedsOnly()
        {
            var loop = new WorldLoop(tuning);
            Assert.IsFalse(loop.TryBuy(SeedItem.Multiplier), "no seeds yet");
            Assert.IsTrue(loop.TryStartAt(0, 0, 100d, 0));
            double before = loop.MoneyMultiplier;
            Assert.IsTrue(loop.TryBuy(SeedItem.Multiplier));
            Assert.AreEqual(before * (1d + tuning.ShopMultiplierStep), loop.MoneyMultiplier, 1e-9);
            Assert.IsTrue(loop.TryBuy(SeedItem.Hat));
            Assert.AreEqual(before * (1d + tuning.ShopMultiplierStep), loop.MoneyMultiplier, 1e-9, "a hat is for looks");
            while (loop.TryBuy(SeedItem.ExtraHelper))
            {
            }

            Assert.IsTrue(loop.IsMaxed(SeedItem.ExtraHelper) || loop.Seeds < loop.Price(SeedItem.ExtraHelper));
        }

        [Test]
        public void TheParksAdDoublesItsSeedsOnce()
        {
            var session = new LineSession(tuning);
            Assert.IsFalse(session.DoubleParkSeeds(), "only once the park is ready");
            Clean(session);
            Assert.IsTrue(session.DoubleParkSeeds());
            Assert.IsFalse(session.DoubleParkSeeds(), "once");
            string saved = session.Save(5L);
            var loaded = new LineSession(tuning);
            Assert.IsTrue(loaded.TryLoad(saved, out _));
            Assert.IsTrue(loaded.Loop.SeedsDoubled, "closing the app on the card keeps the doubled seeds");

            double seeds = loaded.FinishWorld(3);
            Assert.AreEqual(tuning.WorldSeeds(0, 0) * tuning.SeedAdMultiplier, seeds, 1e-9);
            Assert.IsFalse(loaded.Loop.SeedsDoubled, "the next park starts undoubled");
        }

        [Test]
        public void AfterTheLastWorldTheWorldsComeBackOnTheNextCycle()
        {
            var session = new LineSession(tuning);
            for (int world = 0; world < tuning.WorldCount; world++)
            {
                Assert.AreEqual(world, session.Loop.World);
                Assert.AreEqual(0, session.Loop.Cycle);
                Clean(session).FinishWorld(tuning.WorldCount);
            }

            Assert.AreEqual(0, session.Loop.World);
            Assert.AreEqual(1, session.Loop.Cycle);
            Assert.AreEqual(tuning.WorldGoal(0, 1), session.Terrain.Goal, 1e-9);
            for (int world = 0; world < tuning.WorldCount; world++)
            {
                Assert.AreEqual(1, session.Loop.Parks(world));
            }
        }

        [Test]
        public void TheLoopComesBackWholeFromTheSave()
        {
            var session = new LineSession(tuning);
            Clean(session).FinishWorld(3);
            Clean(session).FinishWorld(3);
            session.TryBuySeedItem(SeedItem.Multiplier);
            session.Deliver(1234d);
            session.TryBuy(LineUpgrade.Crusher);
            string text = session.Save(99L);
            StringAssert.StartsWith("IR3:W3;", text);

            var loaded = new LineSession(tuning);
            Assert.IsTrue(loaded.TryLoad(text, out long savedAt));
            Assert.AreEqual(99L, savedAt);
            Assert.AreEqual(2, loaded.Loop.World);
            Assert.AreEqual(session.Loop.Seeds, loaded.Loop.Seeds, 1e-9);
            Assert.AreEqual(session.Loop.SeedsEarned, loaded.Loop.SeedsEarned, 1e-9);
            Assert.AreEqual(1, loaded.Loop.Level(SeedItem.Multiplier));
            Assert.AreEqual(1, loaded.Loop.Parks(1));
            Assert.AreEqual(session.Terrain.Progress, loaded.Terrain.Progress, 1e-9);
            Assert.AreEqual(session.Money, loaded.Money, 1e-9);
            Assert.AreEqual(session.Rates.MoneyPerSecond, loaded.Rates.MoneyPerSecond, 1e-9);
            Assert.AreEqual(text, loaded.Save(99L), "the same text back");
        }

        [Test]
        public void ABadLoopTextIsRefusedAndChangesNothing()
        {
            var loop = new WorldLoop(tuning);
            loop.TryStartAt(1, 2, 40d, 3);
            string good = loop.Write();
            string[] bad =
            {
                null, "", "W1", "W2", "W4" + good.Substring(2), good.Replace(";40;40;0;0;0;", ";40;40;0;1;0;"),
                good.Replace(";40;40;0;0;0;", ";40;40;0;0;-1;"), good.Replace(";40;40;0;0;0;0;", ";40;40;0;0;0;NaN;"), good + ";1;1;1;1;1;1;1;1;1", good.Replace(";1;2;", ";9;2;"),
                good.Replace(";1;2;", ";-1;2;"), good.Replace(";1;2;", ";1;99999;"), good.Replace(";40;40;", ";50;40;"),
                good.Replace(";40;40;", ";NaN;40;"), good.Replace(";40;40;", ";40;Infinity;"), good.Replace(";40;40;0;", ";40;40;2;"),
                good.Replace(";40;40;0;0;", ";40;40;0;99;"), good.Substring(0, good.LastIndexOf(';')) + ";-3", new string('1', 5000),
            };

            foreach (string text in bad)
            {
                var target = new WorldLoop(tuning);
                target.TryStartAt(0, 1, 7d, 1);
                string before = target.Write();
                Assert.IsFalse(target.TryRead(text), text ?? "null");
                Assert.AreEqual(before, target.Write(), text ?? "null");
            }

            var fewer = new WorldLoop(tuning);
            Assert.IsTrue(fewer.TryRead("W1;0;0;3;3;0;0;0;0;1"), "a save with fewer worlds loads with the new ones at no park");
            Assert.AreEqual(1, fewer.Parks(0));
            Assert.AreEqual(0, fewer.Parks(1));
        }

        /// <summary>The text an IR.4–IR.6 build wrote (IR2): the kit's codec with the terrain's stage and progress.</summary>
        private static string LegacySave(int terrain, double progress, double money, int[] levels, long savedAt)
        {
            var snapshot = new IncrementalSnapshot(LineTuning.CurrencyCount, LineTuning.UpgradeCount)
            {
                Stage = terrain,
                StageProgress = progress,
                SavedAtUtcTicks = savedAt,
            };
            snapshot.Balances[LineTuning.MoneyCurrency] = money;
            System.Array.Copy(levels, snapshot.Levels, levels.Length);
            return "IR2:" + IncrementalSaveCodec.Write(snapshot);
        }

        [Test]
        public void TheUsersSaveOnThePhoneMigratesWithoutLosingAnything()
        {
            // The user's save on the OPPO (IR.4b–IR.6): terrain 2 at 52%, levels 26/29/22/8, some money.
            string legacy = LegacySave(1, 0.52d * 144000d, 7.5e6d, new[] { 26, 29, 22, 8 }, 42L);

            var after = new LineSession(tuning);
            Assert.IsTrue(after.TryLoad(legacy, out long savedAt));
            Assert.AreEqual(42L, savedAt);
            Assert.AreEqual(0, after.Loop.World, "the Lixão (its map is the one the old terrains reused)...");
            Assert.AreEqual(1, after.Loop.Cycle, "...on its second visit, as terrain 2 was");
            Assert.AreEqual(0.52d, after.Terrain.Fraction, 1e-6, "the same share cleaned");
            Assert.AreEqual(7.5e6d, after.Money, 1e-6, "the money kept");
            Assert.AreEqual(26, after.Level(LineUpgrade.Hopper));
            Assert.AreEqual(29, after.Level(LineUpgrade.Belt));
            Assert.AreEqual(22, after.Level(LineUpgrade.Crusher));
            Assert.AreEqual(8, after.Level(LineUpgrade.Helpers), "the levels kept");
            Assert.AreEqual(8, after.Helpers, "D19: 8 Bibopzis on the map...");
            Assert.AreEqual(1, after.Rates.Backpack, "...and the 9th one's level as the first backpack");
            Assert.AreEqual(tuning.WorldSeeds(0, 0), after.Loop.Seeds, 1e-9, "the park of terrain 1 gives its seeds");
            Assert.AreEqual(1, after.Loop.Parks(0), "and its postcard");

            Assert.Greater(after.Rates.MoneyPerSecond, 0d);

            string migrated = after.Save(43L);
            StringAssert.StartsWith(LineSession.SaveVersion + ":", migrated, "written in the new format from then on");
            var again = new LineSession(tuning);
            Assert.IsTrue(again.TryLoad(migrated, out _));
            Assert.AreEqual(after.Loop.Seeds, again.Loop.Seeds, 1e-9, "migrated once: the seeds are not given twice");
        }

        [Test]
        public void ALegacySaveOnTheFirstTerrainStaysInTheLixaosFirstVisit()
        {
            var after = new LineSession(tuning);
            Assert.IsTrue(after.TryLoad(LegacySave(0, 6000d, 50d, new[] { 3, 2, 1, 0 }, 7L), out _));
            Assert.AreEqual(0, after.Loop.World);
            Assert.AreEqual(0, after.Loop.Cycle);
            Assert.AreEqual(0.25d, after.Terrain.Fraction, 1e-6);
            Assert.AreEqual(0d, after.Loop.Seeds, "no park yet, no seeds");
            Assert.AreEqual(3, after.Level(LineUpgrade.Hopper));
        }

        [Test]
        public void ABadLegacySaveIsRefusedAndChangesNothing()
        {
            string[] bad =
            {
                "IR2:", "IR2:I1|1|1|x|0|0;0;0;0", LegacySave(1, 10d, 1d, new[] { 0, 0, 0, 999 }, 1L),
                "IR2:I1|1|99999|0|0|0;0;0;0",
            };

            foreach (string text in bad)
            {
                var target = new LineSession(tuning);
                target.Deliver(5d);
                string before = target.Save(1L);
                Assert.IsFalse(target.TryLoad(text, out long savedAt), text);
                Assert.AreEqual(0L, savedAt);
                Assert.AreEqual(before, target.Save(1L), text);
            }
        }
    }
}
