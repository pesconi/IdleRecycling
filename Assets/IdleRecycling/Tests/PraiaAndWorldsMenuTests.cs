using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>
    /// IR.5b: the Praia's washer (sold only there, each level makes every item worth more), the worlds' menu (a world played
    /// again pays less; a record pays its bands once), the hats bought in order and worn, and the phone's IR.5d save (W2)
    /// migrating with nothing lost.
    /// </summary>
    public sealed class PraiaAndWorldsMenuTests
    {
        private readonly LineTuning tuning = new LineTuning();

        private static LineSession Clean(LineSession session)
        {
            session.Deliver(session.Terrain.Goal);
            Assert.IsTrue(session.IsParkReady);
            return session;
        }

        // A save as the IR.5d build writes it: the Lixão's second visit at 35%, a shop item and a paint bought, a mission on.
        private const string PhoneSave =
            "IR3:W2;0;1;12;35;0;1;3;0;10;1;1;0;0;0;0;1;0;0;0;1/I1|42|0|5000|168000|30;28;25;12";

        [Test]
        public void TheWasherIsSoldOnlyOnThePraiaAndMakesEveryItemWorthMore()
        {
            var session = new LineSession(tuning);
            Assert.IsFalse(session.Run.HasMachine, "the Lixão has no machine of its own");
            Assert.IsFalse(session.Sells(LineUpgrade.WorldMachine));
            Assert.IsFalse(session.TryBuy(LineUpgrade.WorldMachine), "not sold there");

            Clean(session).FinishWorld(2);
            Assert.AreEqual(1, session.Loop.World, "the Praia after the Lixão");
            Assert.AreEqual(WorldMachineKind.Washer, session.Run.Machine);
            Assert.AreEqual(TantrumKind.Wave, tuning.TantrumOf(1), "its villain sends a wave");
            Assert.IsTrue(session.Sells(LineUpgrade.WorldMachine));
            double before = session.Rates.ValuePerItem;
            session.Economy.Earn(LineTuning.MoneyCurrency, session.Price(LineUpgrade.WorldMachine));
            Assert.IsTrue(session.TryBuy(LineUpgrade.WorldMachine));
            Assert.Greater(session.Rates.ValuePerItem, before, "a washed item is worth more");
        }

        [Test]
        public void ARecordPaysItsBandsOnceAndAWorldPlayedAgainPaysLess()
        {
            var session = new LineSession(tuning);
            session.Loop.AddPlaySeconds(tuning.RecordBandSeconds(0, tuning.RecordBandCount - 1) * 0.8d); // well under every band
            Assert.IsTrue(Clean(session).Loop.BeatsRecord);
            double bonus = session.Loop.RecordBonus;
            Assert.Greater(bonus, 0d, "the first record pays its bands");
            double seeds = session.FinishWorld(2);
            Assert.AreEqual(tuning.WorldSeeds(0, 0) + bonus, seeds, 1e-9);
            Assert.Greater(session.Loop.Record(0), 0d, "the record kept");

            // The Praia's visit is fresh: the menu may send the factory back to the Lixão, which pays less played again.
            Assert.IsTrue(session.CanChooseWorld);
            Assert.IsTrue(session.ChooseWorld(0, 2));
            Assert.AreEqual(0, session.Loop.World);
            Assert.IsTrue(session.Loop.IsReplay);
            Assert.Less(session.Loop.ParkSeeds, tuning.WorldSeeds(0, 0), "played again: less than the first time");
            session.Loop.AddPlaySeconds(tuning.RecordBandSeconds(0, tuning.RecordBandCount - 1) * 0.5d);
            Clean(session);
            Assert.AreEqual(0d, session.Loop.RecordBonus, "the same bands are not paid twice");
            session.FinishWorld(2);
            Assert.AreEqual(1, session.Loop.World, "after a replay, the way forward again");

            session.Economy.Earn(LineTuning.MoneyCurrency, 1e9d);
            Assert.IsTrue(session.TryBuy(LineUpgrade.Hopper));
            Assert.IsFalse(session.CanChooseWorld, "once something was played on the visit, the menu cannot change it");
            Assert.IsFalse(session.ChooseWorld(0, 2));
        }

        [Test]
        public void TheHatsAreBoughtInOrderAndWornByChoice()
        {
            var loop = new WorldLoop(tuning);
            Assert.AreEqual(ShopLooks.HatNames.Length, tuning.HatCount, "a name per hat");
            Assert.IsNull(ShopLooks.Validate(tuning));
            Assert.IsFalse(loop.TryWearHat(1), "not bought");
            loop.EarnSeeds(loop.Price(SeedItem.Hat));
            Assert.IsTrue(loop.TryBuy(SeedItem.Hat));
            Assert.IsTrue(loop.OwnsHat(1));
            Assert.IsFalse(loop.OwnsHat(2), "in order: the next one comes with the next level");
            Assert.IsTrue(loop.TryWearHat(1));
            Assert.AreEqual(1, loop.Hat);
            Assert.IsTrue(loop.TryWearHat(0), "none again");
            string text = loop.Write();
            var back = new WorldLoop(tuning);
            Assert.IsTrue(back.TryRead(text));
            Assert.AreEqual(text, back.Write());
        }

        [Test]
        public void ThePhonesSaveOfIr5dMigratesWithNothingLost()
        {
            var after = new LineSession(tuning);
            Assert.IsTrue(after.TryLoad(PhoneSave, out long savedAt), "the IR.5d save loads");
            Assert.AreEqual(42L, savedAt);
            Assert.AreEqual(0, after.Loop.World);
            Assert.AreEqual(1, after.Loop.Cycle);
            Assert.AreEqual(5000d, after.Terrain.Progress, 1e-6, "the same progress");
            Assert.AreEqual(168000d, after.Money, 1e-9, "the money kept");
            Assert.AreEqual(30, after.Level(LineUpgrade.Hopper));
            Assert.AreEqual(28, after.Level(LineUpgrade.Belt));
            Assert.AreEqual(25, after.Level(LineUpgrade.Crusher));
            Assert.AreEqual(12, after.Level(LineUpgrade.Helpers));
            Assert.AreEqual(0, after.Level(LineUpgrade.WorldMachine), "the new upgrade starts at zero");
            Assert.AreEqual(12d, after.Loop.Seeds, 1e-9);
            Assert.AreEqual(35d, after.Loop.SeedsEarned, 1e-9);
            Assert.AreEqual(1, after.Loop.Paint, "the paint worn");
            Assert.AreEqual(1, after.Loop.Parks(0));
            Assert.AreEqual(0, after.Loop.Hat, "no hat yet");
            Assert.AreEqual(WorldLoop.Untimed, after.Loop.VisitSeconds, "a visit begun before the clock is untimed...");

            Clean(after);
            Assert.IsFalse(after.Loop.BeatsRecord, "...so it sets no record");
            Assert.AreEqual(0d, after.Loop.RecordBonus, "and pays no band");

            StringAssert.StartsWith("IR3:W3;", Reload(PhoneSave), "written in the new format from then on");
        }

        private string Reload(string text)
        {
            var session = new LineSession(tuning);
            Assert.IsTrue(session.TryLoad(text, out _));
            string written = session.Save(43L);
            var again = new LineSession(tuning);
            Assert.IsTrue(again.TryLoad(written, out _));
            Assert.AreEqual(written, again.Save(43L), "the same text back");
            return written;
        }
    }
}
