using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>
    /// The press upgrade (D22, IR.8b): sold in every world, each level makes every item worth more without moving what the line
    /// takes, its model changes at the machines' levels, missions count it, and a save written before it loads with it at 0.
    /// </summary>
    public sealed class PressTests
    {
        private readonly LineTuning tuning = new LineTuning();

        // A save of the build before the press: the kit's part holds five levels (funnel, belt, crusher, Bibopzis, washer).
        private const string SaveWithoutPress =
            "IR3:W3;1;0;12;35;0;1;3;0;1;0;0;600;10;1;1;0;0;0;0;1;0;0;0;3;1;900;2;0;0;0;0;0;0/I1|42|0|5000|168000|30;28;25;12;7";

        private static void Buy(LineSession session, LineUpgrade upgrade, int levels = 1)
        {
            for (int i = 0; i < levels; i++)
            {
                session.Economy.Earn(LineTuning.MoneyCurrency, session.Price(upgrade));
                Assert.IsTrue(session.TryBuy(upgrade), upgrade + " level " + (session.Level(upgrade) + 1));
            }
        }

        [Test]
        public void EveryWorldSellsThePressWhichRaisesOnlyTheValue()
        {
            var session = new LineSession(tuning);
            for (int world = 0; world < tuning.WorldCount; world++)
            {
                Assert.AreEqual(world, session.Loop.World);
                Assert.IsTrue(session.Sells(LineUpgrade.Press));
                LineRates before = session.Rates;
                double gain = session.Gain(LineUpgrade.Press);
                Buy(session, LineUpgrade.Press);
                LineRates after = session.Rates;

                Assert.AreEqual(before.Capacity, after.Capacity, 1e-9, "the press never limits the line");
                Assert.AreEqual(before.ItemsPerSecond, after.ItemsPerSecond, 1e-9);
                Assert.AreEqual(before.ValuePerItem * (1d + tuning.PressValueStep), after.ValuePerItem, after.ValuePerItem * 1e-9);
                Assert.AreEqual(after.MoneyPerSecond - before.MoneyPerSecond, gain, after.MoneyPerSecond * 1e-9, "the gain on its button");

                session.Deliver(session.Terrain.Goal);
                session.FinishWorld(tuning.WorldCount);
            }
        }

        [Test]
        public void ThePressChangesModelAtTheMachinesLevels()
        {
            var session = new LineSession(tuning);
            int first = tuning.TierLevel(0);
            Buy(session, LineUpgrade.Press, first - 1);
            Assert.AreEqual(0, session.Tier(LineUpgrade.Press));
            Assert.IsFalse(session.HasWon);
            double before = session.Rates.ValuePerItem;

            Buy(session, LineUpgrade.Press);
            Assert.AreEqual(1, session.Tier(LineUpgrade.Press));
            Assert.IsTrue(session.HasWon, "a new model is a win (D19)");
            double step = (1d + tuning.PressValueStep * first) / (1d + tuning.PressValueStep * (first - 1));
            Assert.AreEqual(before * step * tuning.PressTierValueMultiplier, session.Rates.ValuePerItem, before * 1e-9);
            Assert.AreEqual(LineMachines.Press, LineMachines.MachineOf(LineUpgrade.Press, WorldMachineKind.Washer), "its own machine on the line");
            Assert.AreEqual(LineUpgrade.Press, LineMachines.UpgradeOf(LineMachines.Press));
            Assert.IsTrue(LineMachines.Present(LineMachines.Press, WorldMachineKind.None), "in every world");
        }

        [Test]
        public void AMissionForAnyMachineCountsThePress()
        {
            var session = new LineSession(tuning);
            int any = 0;
            while (tuning.MissionKindAt(any) != MissionKind.Buy || tuning.MissionArgAt(any) >= 0)
            {
                any++;
            }

            Assert.IsTrue(session.Missions.TrySet(any, 0d));
            Buy(session, LineUpgrade.Press);
            Assert.AreEqual(1d, session.Missions.Count);
        }

        [Test]
        public void ASaveWrittenBeforeThePressLoadsWithItAtZero()
        {
            var session = new LineSession(tuning);
            Assert.IsTrue(session.TryLoad(SaveWithoutPress, out long savedAt));
            Assert.AreEqual(42L, savedAt);
            Assert.AreEqual(1, session.Loop.World);
            Assert.AreEqual(5000d, session.Terrain.Progress, 1e-6);
            Assert.AreEqual(168000d, session.Money, 1e-9);
            Assert.AreEqual(30, session.Level(LineUpgrade.Hopper));
            Assert.AreEqual(28, session.Level(LineUpgrade.Belt));
            Assert.AreEqual(25, session.Level(LineUpgrade.Crusher));
            Assert.AreEqual(12, session.Level(LineUpgrade.Helpers));
            Assert.AreEqual(7, session.Level(LineUpgrade.WorldMachine));
            Assert.AreEqual(0, session.Level(LineUpgrade.Press));
            Assert.AreEqual(12d, session.Loop.Seeds, 1e-9);

            Buy(session, LineUpgrade.Press, 3);
            var again = new LineSession(tuning);
            Assert.IsTrue(again.TryLoad(session.Save(43L), out _));
            Assert.AreEqual(3, again.Level(LineUpgrade.Press), "and is kept from then on");
        }
    }
}
