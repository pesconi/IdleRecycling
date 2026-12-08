using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The Bibopzis at work and the villain's tantrum (D4, IR.4c; D13, IR.4h), pure and without Unity.</summary>
    public sealed class LineCrewTests
    {
        private LineTuning tuning;
        private LineCrew crew;

        [SetUp]
        public void SetUp()
        {
            tuning = new LineTuning();
            crew = new LineCrew(tuning);
        }

        private void ToWarning(int helpers) => crew.Tick(tuning.TantrumCalmSeconds + 0.01d, helpers);

        private void ToThrow(int helpers) => crew.Tick(tuning.TantrumWarningSeconds, helpers);

        private void ToCalm(int helpers) => crew.Tick(tuning.TantrumThrowSeconds, helpers);

        [Test]
        public void ATantrumWarnsThenThrowsThenCalmsDown()
        {
            Assert.AreEqual(TantrumPhase.Calm, crew.Phase);
            Assert.AreEqual(1d, crew.WorkFactor(3), 1e-12);

            ToWarning(3);
            Assert.AreEqual(TantrumPhase.Warning, crew.Phase, "the warning comes before the throw");
            Assert.AreEqual(1d, crew.WorkFactor(3), 1e-12, "the warning alone stops nobody");

            ToThrow(3);
            Assert.AreEqual(TantrumPhase.Throwing, crew.Phase);

            ToCalm(3);
            Assert.AreEqual(TantrumPhase.Calm, crew.Phase);
            Assert.AreEqual(1, crew.Tantrums);
            Assert.Greater(crew.NearLeft, 0d, "the thrown junk lies near the line");
        }

        [Test]
        public void OutInTheOpenTheStruckGoToBeRepairedAndComeBackByThemselves()
        {
            ToWarning(4);
            ToThrow(4);

            Assert.Greater(crew.LastHits, 0);
            Assert.IsFalse(crew.LastCovered);
            int away = 0;
            for (int i = 0; i < 4; i++)
            {
                if (crew.InRepair(i))
                {
                    away++;
                    Assert.That(crew.RepairLeft(i), Is.InRange(tuning.RepairMinSeconds, tuning.RepairMaxSeconds));
                    Assert.AreEqual(crew.RepairLeft(i), crew.RepairLength(i), 1e-9);
                }
            }

            Assert.AreEqual(crew.LastHits, away);
            Assert.AreEqual((4d - away) / 4d, crew.WorkFactor(4), 1e-9, "the ones being repaired bring nothing");
            Assert.IsFalse(crew.InRepair(5), "a Bibopzi not on the lot is never hit");

            crew.Tick(tuning.RepairMaxSeconds + 1d, 4);
            Assert.AreEqual(0, CountAway(4), "every one comes back by itself: no Bibopzi is ever lost");
        }

        [Test]
        public void AtLeastOneAlwaysKeepsWorking()
        {
            var everybody = new LineCrew(With("hitOneIn", 1));
            everybody.Tick(tuning.TantrumCalmSeconds + tuning.TantrumWarningSeconds + 0.02d, 8);
            Assert.AreEqual(TantrumPhase.Throwing, everybody.Phase);
            Assert.AreEqual(7, everybody.LastHits, "all but one of eight");
            Assert.IsFalse(everybody.InRepair(0), "the first one stays at work");
            Assert.AreEqual(1d / 8d, everybody.WorkFactor(8), 1e-9);

            var alone = new LineCrew(With("hitOneIn", 1));
            alone.Tick(tuning.TantrumCalmSeconds + tuning.TantrumWarningSeconds + 0.02d, 1);
            Assert.AreEqual(0, alone.LastHits, "a lone Bibopzi is never sent away");
        }

        [Test]
        public void NotHidingBuriesAMachineThatATapDigsOut()
        {
            var session = new LineSession(tuning);
            LineRates rates = session.Rates;
            Assert.AreEqual(LineCrew.NoMachine, session.Crew.Buried);
            Assert.AreEqual(rates.Capacity, session.MachineCapacity, 1e-12);

            session.Tick(tuning.TantrumCalmSeconds + tuning.TantrumWarningSeconds + 0.02d);
            Assert.AreEqual(LineCrew.BuriedBy(0), session.Crew.Buried, "the first tantrum buries the funnel");
            Assert.AreEqual(tuning.BuriedRate * rates.HopperRate, session.MachineCapacity, 1e-9);
            Assert.AreEqual(0d, session.ItemsPerSecond, 1e-12, "a buried funnel takes nothing in");

            Assert.IsTrue(session.Unbury());
            Assert.IsFalse(session.Unbury(), "nothing left to dig out");
            Assert.AreEqual(rates.Capacity, session.MachineCapacity, 1e-12);

            Assert.AreEqual(1, LineCrew.BuriedBy(1));
            Assert.AreEqual(2, LineCrew.BuriedBy(2));
            Assert.AreEqual(0, LineCrew.BuriedBy(3), "funnel, belt and crusher in turn");
        }

        [Test]
        public void ABuriedMachineDigsItselfOutInTime()
        {
            ToWarning(2);
            ToThrow(2);
            Assert.AreNotEqual(LineCrew.NoMachine, crew.Buried);
            crew.Tick(tuning.BuriedSeconds + 0.01d, 2);
            Assert.AreEqual(LineCrew.NoMachine, crew.Buried);
        }

        [Test]
        public void HidingSavesEverybodyAndTurnsTheJunkToGold()
        {
            Assert.IsFalse(crew.Protect(), "nothing to hide from while calm");
            ToWarning(4);

            Assert.IsTrue(crew.Protect());
            Assert.IsFalse(crew.Protect(), "already in cover");
            Assert.AreEqual(0d, crew.WorkFactor(4), "in cover nobody carries");

            ToThrow(4);
            Assert.AreEqual(0, crew.LastHits);
            Assert.IsTrue(crew.LastCovered);
            Assert.AreEqual(0, CountAway(4));
            Assert.AreEqual(LineCrew.NoMachine, crew.Buried, "nothing is buried when they hid");
            Assert.AreEqual(1d, crew.ValueFactor, "the gold comes once the throw is over");

            ToCalm(4);
            Assert.IsFalse(crew.Covering, "they come out when the throw ends");
            Assert.AreEqual(1d / tuning.NearTripFraction, crew.WorkFactor(4), 1e-9, "and the near junk shortens the trips");
            Assert.AreEqual(tuning.GoldValue, crew.ValueFactor, 1e-12);
            Assert.That(tuning.GoldValue, Is.InRange(2d, 3d), "D13: gold items are worth 2 to 3 times as much");
            Assert.AreEqual(tuning.GoldSeconds, crew.GoldLeft, 1e-9);

            crew.Tick(tuning.GoldSeconds + 0.01d, 4);
            Assert.AreEqual(1d, crew.ValueFactor, "the gold lasts its seconds");
        }

        [Test]
        public void HidingTooLateEarnsNoGold()
        {
            ToWarning(4);
            ToThrow(4);
            Assert.Greater(crew.LastHits, 0, "out in the open when the junk flew");
            Assert.IsTrue(crew.Protect(), "they may still duck during the throw...");
            ToCalm(4);
            Assert.AreEqual(1d, crew.ValueFactor, "...but only hiding in time turns the junk to gold");
        }

        [Test]
        public void TheGoldPaysOnEveryItemSold()
        {
            var session = new LineSession(tuning);
            double plain = session.Deliver(10d);
            session.Tick(tuning.TantrumCalmSeconds + 0.01d);
            Assert.IsTrue(session.Protect());
            session.Tick(tuning.TantrumWarningSeconds + tuning.TantrumThrowSeconds);
            Assert.AreEqual(TantrumPhase.Calm, session.Crew.Phase);
            Assert.AreEqual(plain * tuning.GoldValue, session.Deliver(10d), 1e-9);
        }

        [Test]
        public void WhoIsHitAndHowLongTheRepairIsAreFixed()
        {
            Assert.IsTrue(LineCrew.IsStruck(3, 7, 1), "one in one hits everybody");
            Assert.IsTrue(LineCrew.IsStruck(0, 0, 2));
            Assert.IsFalse(LineCrew.IsStruck(1, 0, 2));
            Assert.IsTrue(LineCrew.IsStruck(1, 1, 2), "the next tantrum hits the others");

            double shortest = double.MaxValue;
            double longest = 0d;
            for (int index = 0; index < 8; index++)
            {
                for (int tantrum = 0; tantrum < 8; tantrum++)
                {
                    double seconds = LineCrew.RepairSeconds(tuning, index, tantrum);
                    Assert.AreEqual(seconds, LineCrew.RepairSeconds(tuning, index, tantrum), "no randomness");
                    shortest = System.Math.Min(shortest, seconds);
                    longest = System.Math.Max(longest, seconds);
                }
            }

            Assert.AreEqual(tuning.RepairMinSeconds, shortest, 1e-9);
            Assert.AreEqual(tuning.RepairMaxSeconds, longest, 1e-9);
            Assert.That(tuning.RepairMinSeconds, Is.GreaterThanOrEqualTo(30d), "D13: away 30 to 60 s");
            Assert.That(tuning.RepairMaxSeconds, Is.LessThanOrEqualTo(60d));
        }

        [Test]
        public void ALongStepRunsEveryPhaseAndAResetCalmsEverything()
        {
            crew.Tick(10d * (tuning.TantrumCalmSeconds + tuning.TantrumWarningSeconds + tuning.TantrumThrowSeconds), 2);
            Assert.GreaterOrEqual(crew.Tantrums, 9);

            ToWarning(2);
            ToThrow(2);
            crew.Reset();
            Assert.AreEqual(TantrumPhase.Calm, crew.Phase);
            Assert.AreEqual(0, CountAway(2));
            Assert.AreEqual(LineCrew.NoMachine, crew.Buried);
            Assert.AreEqual(1d, crew.ValueFactor);
            Assert.AreEqual(0d, crew.NearLeft);
            crew.Tick(double.NaN, 2);
            crew.Tick(-1d, 2);
            Assert.AreEqual(tuning.TantrumCalmSeconds, crew.PhaseLeft, 1e-9, "a bad step changes nothing");
        }

        [Test]
        public void TheSessionRunsTheCrewAndTheSaveKeepsItsFormat()
        {
            var session = new LineSession(tuning);
            double full = session.ItemsPerSecond;
            Assert.AreEqual(session.Rates.ItemsPerSecond, full, 1e-12);

            session.Tick(tuning.TantrumCalmSeconds + 0.01d);
            Assert.AreEqual(TantrumPhase.Warning, session.Crew.Phase);
            Assert.IsTrue(session.Protect());
            Assert.AreEqual(0d, session.ItemsPerSecond, "nothing arrives while they hide");

            string save = session.Save(1L);
            StringAssert.StartsWith("IR2:", save, "D13 adds nothing to the save: the tantrum is not saved");
            var loaded = new LineSession(tuning);
            Assert.IsTrue(loaded.TryLoad(save, out _));
            Assert.AreEqual(TantrumPhase.Calm, loaded.Crew.Phase, "the tantrum is not saved");
            Assert.AreEqual(1d, loaded.Crew.ValueFactor);
            Assert.IsFalse(loaded.TryLoad("IR1:" + save.Substring(4), out _), "the old line's save is refused");
        }

        [Test]
        public void ASaveWrittenBeforeD13StillLoads()
        {
            // The user's save on the phone, as IR.4b wrote it (format unchanged since IR.4c): terrain 2 at 52%, levels 26/29/22/8.
            var before = new LineSession(tuning);
            before.Economy.Earn(LineTuning.MoneyCurrency, 1e12);
            for (int i = 0; i < 26; i++) before.TryBuy(LineUpgrade.Hopper);
            for (int i = 0; i < 29; i++) before.TryBuy(LineUpgrade.Belt);
            for (int i = 0; i < 22; i++) before.TryBuy(LineUpgrade.Crusher);
            for (int i = 0; i < 8; i++) before.TryBuy(LineUpgrade.Helpers);
            before.Deliver(before.Terrain.Goal);
            before.TryOpenNextTerrain();
            before.Deliver(0.52d * before.Terrain.Goal);
            string save = before.Save(42L);

            var after = new LineSession(tuning);
            Assert.IsTrue(after.TryLoad(save, out long savedAt));
            Assert.AreEqual(42L, savedAt);
            Assert.AreEqual(1, after.Terrain.Stage);
            Assert.AreEqual(0.52d, after.Terrain.Fraction, 1e-6); // the fraction is a float
            Assert.AreEqual(29, after.Level(LineUpgrade.Belt));
            Assert.AreEqual(9, after.Helpers);
            Assert.AreEqual(save, after.Save(42L), "the same text back: keys and format kept");
        }

        private LineTuning With(string field, object value)
        {
            var other = new LineTuning();
            typeof(LineTuning).GetField(field, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .SetValue(other, value);
            return other;
        }

        private int CountAway(int helpers)
        {
            int away = 0;
            for (int i = 0; i < helpers; i++)
            {
                away += crew.InRepair(i) ? 1 : 0;
            }

            return away;
        }
    }
}
