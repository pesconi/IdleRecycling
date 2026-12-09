using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Incremental;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>D19 (IR.5d): the crew of 8 with backpack and shoes, the special Bibopzis and paints of the seed shop, the missions, the finds and the deflects.</summary>
    public sealed class CrewShopAndHooksTests
    {
        private readonly LineTuning tuning = new LineTuning();

        [Test]
        public void TheCrewStopsAtEightAndThenGrowsItsGearInTurn()
        {
            int level = tuning.MaxCrew - tuning.StartingHelpers;
            LineModel.CrewShape(tuning, level, WorldRun.Plain, out int members, out int backpack, out int shoes, out double crew);
            Assert.AreEqual(tuning.MaxCrew, members);
            Assert.AreEqual(0, backpack + shoes);
            Assert.AreEqual(tuning.MaxCrew, crew, 1e-9);

            LineModel.CrewShape(tuning, level + 1, WorldRun.Plain, out members, out backpack, out shoes, out crew);
            Assert.AreEqual(tuning.MaxCrew, members, "never more than 8 on screen");
            Assert.AreEqual(1, backpack, "the backpack first");
            Assert.AreEqual(0, shoes);
            Assert.AreEqual(tuning.MaxCrew * (1d + tuning.BackpackStep), crew, 1e-9);

            LineModel.CrewShape(tuning, level + 2, WorldRun.Plain, out members, out backpack, out shoes, out _);
            Assert.AreEqual(1, backpack);
            Assert.AreEqual(1, shoes, "then the shoes");
        }

        [Test]
        public void NoLevelBringsLessThanTheBibopzisItGaveBefore()
        {
            // The save migration of D19 keeps the level: the crew it gives now never brings less than one Bibopzi per level did.
            for (int level = 0; level <= tuning.MaxHelpers - tuning.StartingHelpers; level++)
            {
                LineModel.CrewShape(tuning, level, WorldRun.Plain, out _, out _, out _, out double crew);
                Assert.GreaterOrEqual(crew + 1e-9, LineModel.Helpers(tuning, level), "level " + level);
            }
        }

        [Test]
        public void TheSpecialsTakeASlotAndBringTheirOwn()
        {
            int runner = 1 << ((int)SeedItem.Runner - (int)SeedItem.Runner);
            int carrier = 1 << ((int)SeedItem.Carrier - (int)SeedItem.Runner);
            int tough = 1 << ((int)SeedItem.Tough - (int)SeedItem.Runner);
            LineModel.CrewShape(tuning, 0, new WorldRun(1d, 1d, 0, runner), out int members, out _, out _, out double crew);
            Assert.AreEqual(2, members, "the special joins the first Bibopzi");
            Assert.AreEqual(1d + tuning.RunnerPace, crew, 1e-9);
            LineModel.CrewShape(tuning, 0, new WorldRun(1d, 1d, 0, carrier), out _, out _, out _, out crew);
            Assert.AreEqual(1d + tuning.CarrierLoad, crew, 1e-9);
            LineModel.CrewShape(tuning, 0, new WorldRun(1d, 1d, 0, tough), out _, out _, out _, out crew);
            Assert.AreEqual(2d, crew, 1e-9, "the tough one carries like any");

            int all = runner | carrier | tough;
            Assert.AreEqual(0, LineModel.SlotOf(SeedItem.Runner, all));
            Assert.AreEqual(2, LineModel.SlotOf(SeedItem.Tough, all));
            Assert.AreEqual(0, LineModel.SlotOf(SeedItem.Tough, tough));
            Assert.AreEqual(-1, LineModel.SlotOf(SeedItem.Carrier, runner | tough));
        }

        [Test]
        public void TheShopSellsEachSpecialOnceAndTheToughOneIsRepairedInHalfTheTime()
        {
            var session = new LineSession(tuning);
            session.Loop.EarnSeeds(100d);
            Assert.IsTrue(session.TryBuySeedItem(SeedItem.Tough));
            Assert.IsFalse(session.TryBuySeedItem(SeedItem.Tough), "once");
            Assert.AreEqual(tuning.StartingHelpers + 1, session.Helpers);
            Assert.AreEqual(0, session.Crew.Tough, "the specials take the first slots");

            // On a crew of 8, the tough one is the first the throw strikes (from the last one down): half the repair.
            var crew = new LineCrew(tuning);
            int struck = 7;
            while (!LineCrew.IsStruck(struck, 0, tuning.HitOneIn))
            {
                struck--;
            }

            crew.SetTough(struck);
            crew.Tick(tuning.TantrumCalmSeconds + 0.01d, 8);
            crew.Tick(tuning.TantrumWarningSeconds, 8);
            Assert.IsTrue(crew.InRepair(struck));
            Assert.AreEqual(LineCrew.RepairSeconds(tuning, struck, 0) * tuning.ToughRepair, crew.RepairLength(struck), 1e-9);
        }

        [Test]
        public void APaintIsWornOnlyOnceBought()
        {
            var loop = new WorldLoop(tuning);
            Assert.IsTrue(loop.OwnsPaint(0));
            Assert.IsFalse(loop.TryWear(1));
            loop.EarnSeeds(100d);
            Assert.IsTrue(loop.TryBuy(SeedItem.FirstPaint));
            Assert.IsTrue(loop.TryWear(1));
            Assert.AreEqual(1, loop.Paint);
            Assert.IsTrue(loop.TryWear(0), "the machines' own paint is always there");
            Assert.AreEqual(100d, loop.SeedsEarned, 1e-9, "a mission's seeds count for ever");
        }

        [Test]
        public void TheFirstTantrumWaitsForAWin()
        {
            var session = new LineSession(tuning);
            Assert.IsTrue(session.Crew.WaitingForWin);
            session.Tick(10d * tuning.TantrumCalmSeconds);
            Assert.AreEqual(TantrumPhase.Calm, session.Crew.Phase, "no tantrum before the player wins something");

            session.Deliver(session.Terrain.Goal / tuning.TripAreaCount + 1d); // the first area clean
            Assert.IsFalse(session.Crew.WaitingForWin);
            session.Tick(tuning.FirstTantrumAfterWin - 0.5d);
            Assert.AreEqual(TantrumPhase.Calm, session.Crew.Phase, "the win is enjoyed first");
            session.Tick(1d);
            Assert.AreEqual(TantrumPhase.Warning, session.Crew.Phase);
        }

        [Test]
        public void MissionsChainAndPayMoneyOrSeeds()
        {
            var session = new LineSession(tuning);
            Assert.AreEqual(MissionKind.Buy, session.Missions.Kind);
            session.Deliver(1e6d / session.Rates.ValuePerItem);
            double money = session.Money;
            int target = (int)session.Missions.Target;
            for (int i = 0; i < target; i++)
            {
                Assert.IsTrue(session.TryBuy((LineUpgrade)session.Missions.Arg));
            }

            Assert.AreEqual(1, session.MissionsPaid);
            Assert.AreEqual(1, session.Missions.Number, "the next one in the chain");
            Assert.GreaterOrEqual(session.LastMissionMoney, tuning.MissionMinReward);

            for (int n = 0; n < tuning.MissionCount * 3; n++)
            {
                int index = MissionChain.IndexOf(tuning, n);
                Assert.IsTrue(index >= 0 && index < tuning.MissionCount);
                Assert.GreaterOrEqual(MissionChain.TargetOf(tuning, n), tuning.MissionTargetAt(index));
            }

            Assert.IsTrue(MissionChain.PaysSeedsAt(tuning, tuning.MissionSeedEvery - 1));
            Assert.IsFalse(MissionChain.PaysSeedsAt(tuning, 0));
        }

        [Test]
        public void AFindShowsInItsWindowAndPaysOnATap()
        {
            var session = new LineSession(tuning);
            Assert.IsFalse(session.TapFind(out _, out _));
            double interval = FindClock.Interval(tuning, 0);
            Assert.IsTrue(interval >= tuning.FindMinSeconds && interval <= tuning.FindMaxSeconds);
            session.TickFinds(interval + 0.01d);
            Assert.IsTrue(session.Finds.Showing);
            double before = session.Money;
            Assert.IsTrue(session.TapFind(out FindKind kind, out double paid));
            Assert.AreEqual(FindKind.Money, kind);
            Assert.AreEqual(before + paid, session.Money, 1e-9);
            Assert.AreEqual(0d, session.Loop.SeedsEarned, "a find never gives seeds");

            for (int i = 1; i < tuning.FindBoostEvery; i++)
            {
                session.TickFinds(FindClock.Interval(tuning, i) + 0.01d);
                Assert.IsTrue(session.TapFind(out kind, out _));
            }

            Assert.AreEqual(FindKind.Boost, kind);
            Assert.AreEqual(tuning.FindBoostMultiplier, session.BoostFactor, 1e-9);
            session.TickFinds(FindClock.Interval(tuning, tuning.FindBoostEvery) + 0.01d);
            Assert.IsTrue(session.Finds.Showing);
            session.TickFinds(tuning.FindShownSeconds + 0.01d);
            Assert.IsFalse(session.Finds.Showing, "an untaken find goes away");
        }

        [Test]
        public void JunkKnockedAsidePaysOnlyDuringAThrow()
        {
            var session = new LineSession(tuning);
            session.Crew.Win();
            Assert.AreEqual(0d, session.Deflect());
            session.Tick(tuning.TantrumCalmSeconds + tuning.TantrumWarningSeconds + 0.02d);
            Assert.AreEqual(TantrumPhase.Throwing, session.Crew.Phase);
            for (int i = 0; i < tuning.DeflectsPerThrow; i++)
            {
                Assert.Greater(session.Deflect(), 0d);
            }

            Assert.AreEqual(0d, session.Deflect(), "only the throw's pieces");
        }

        [Test]
        public void TheUsersIr5aSaveMigratesKeepingTheSeedsAndTheShop()
        {
            // The user's save on the OPPO (IR.5a, W1): the Lixão on its second visit, 35 seeds to spend.
            string codec = new LineSession(tuning).Save(5L);
            codec = codec.Substring(codec.IndexOf('/') + 1);
            string legacy = LineSession.SaveVersion + ":W1;0;1;35;45;0;1;1;0;1;0;0/" + codec;

            var after = new LineSession(tuning);
            Assert.IsTrue(after.TryLoad(legacy, out long savedAt));
            Assert.AreEqual(5L, savedAt);
            Assert.AreEqual(0, after.Loop.World);
            Assert.AreEqual(1, after.Loop.Cycle);
            Assert.AreEqual(35d, after.Loop.Seeds, 1e-9);
            Assert.AreEqual(45d, after.Loop.SeedsEarned, 1e-9);
            Assert.AreEqual(1, after.Loop.Level(SeedItem.ExtraHelper));
            Assert.AreEqual(1, after.Loop.Level(SeedItem.Multiplier));
            Assert.AreEqual(0, after.Loop.Specials);
            Assert.AreEqual(0, after.Loop.Paint);
            Assert.AreEqual(0, after.Missions.Number);

            string saved = after.Save(6L);
            StringAssert.StartsWith(LineSession.SaveVersion + ":" + WorldLoop.SaveVersion + ";", saved);
            var again = new LineSession(tuning);
            Assert.IsTrue(again.TryLoad(saved, out _));
            Assert.AreEqual(saved, again.Save(6L));
        }
    }
}
