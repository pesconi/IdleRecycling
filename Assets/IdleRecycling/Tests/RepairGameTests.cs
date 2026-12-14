using System;
using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The repair minigame over a buried machine (D22), pure and without Unity.</summary>
    public sealed class RepairGameTests
    {
        private LineTuning tuning;
        private RepairGame repair;

        [SetUp]
        public void SetUp()
        {
            tuning = new LineTuning();
            repair = new RepairGame(tuning);
        }

        [Test]
        public void TheMarkerGoesThereAndBack()
        {
            Assert.AreEqual(0d, RepairGame.MarkerAt(0d, 2d), 1e-12);
            Assert.AreEqual(0.5d, RepairGame.MarkerAt(0.25d, 2d), 1e-12);
            Assert.AreEqual(1d, RepairGame.MarkerAt(0.5d, 2d), 1e-12);
            Assert.AreEqual(0.5d, RepairGame.MarkerAt(0.75d, 2d), 1e-12);
            Assert.AreEqual(0d, RepairGame.MarkerAt(1d, 2d), 1e-12);
        }

        [Test]
        public void ThreeHitsClearWithANarrowerZoneEachTime()
        {
            for (int seed = 0; seed < 12; seed++)
            {
                repair.Start(seed);
                double width = double.MaxValue;
                for (int hit = 1; hit <= tuning.RepairHits; hit++)
                {
                    Assert.Less(repair.ZoneWidth, width);
                    width = repair.ZoneWidth;
                    Assert.That(repair.ZoneCentre - width * 0.5d, Is.GreaterThanOrEqualTo(-1e-9));
                    Assert.That(repair.ZoneCentre + width * 0.5d, Is.LessThanOrEqualTo(1d + 1e-9));
                    double aim = repair.NextCentre(repair.Elapsed + tuning.RepairPlayerHitSeconds);
                    repair.Tick(aim - repair.Elapsed);
                    Assert.AreEqual(repair.ZoneCentre, repair.Marker, 1e-9);
                    Assert.AreEqual(hit < tuning.RepairHits ? RepairTap.Hit : RepairTap.Cleared, repair.Tap(repair.Elapsed));
                }

                Assert.IsFalse(repair.Open);
                Assert.That(repair.Elapsed, Is.InRange(2d, 5d), "an average player is done in a few seconds");
            }
        }

        [Test]
        public void AHitNeverLeavesTheMarkerInTheNextZone()
        {
            repair.Start(3);
            double aim = repair.NextCentre(0d);
            repair.Tick(aim);
            Assert.AreEqual(RepairTap.Hit, repair.Tap(aim));
            Assert.Greater(Math.Abs(repair.Marker - repair.ZoneCentre), repair.ZoneWidth * 0.5d);
        }

        [Test]
        public void AMissOnlyLocksTheBarForAMoment()
        {
            repair.Start(0);
            Assert.AreEqual(RepairTap.Miss, repair.Tap(0d), "the marker starts at the end, out of the green");
            Assert.AreEqual(0, repair.Hits);
            Assert.AreEqual(tuning.RepairMissSeconds, repair.MissLeft, 1e-9);
            Assert.AreEqual(RepairTap.None, repair.Tap(tuning.RepairMissSeconds * 0.5d), "still blinking");
            double aim = repair.NextCentre(tuning.RepairMissSeconds);
            repair.Tick(aim);
            Assert.AreEqual(RepairTap.Hit, repair.Tap(aim));
        }

        [Test]
        public void TheSameSeedStandsTheZonesAtTheSamePlaces()
        {
            var other = new RepairGame(tuning);
            repair.Start(7);
            other.Start(7);
            Assert.AreEqual(repair.ZoneCentre, other.ZoneCentre);
            repair.Close();
            Assert.AreEqual(RepairTap.None, repair.Tap(1d), "closed");
        }

        [Test]
        public void TheMachineFreesItselfWithTheRepairOpenAndPaysNothing()
        {
            var session = new LineSession(tuning);
            session.Crew.Win();
            session.Tick(tuning.TantrumCalmSeconds + tuning.TantrumWarningSeconds + 0.02d);
            session.Tick(tuning.TantrumThrowSeconds);
            Assert.IsTrue(session.StartRepair());
            double money = session.Money;
            session.Tick(tuning.BuriedSeconds);
            Assert.AreEqual(LineCrew.NoMachine, session.Crew.Buried);
            Assert.IsFalse(session.Crew.Repair.Open);
            Assert.AreEqual(RepairTap.None, session.TapRepair(session.Crew.Repair.Elapsed, out double paid));
            Assert.AreEqual(0d, paid);
            Assert.AreEqual(money, session.Money);
        }
    }
}
