using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The Bibopzis at work and the villain's tantrum (D4, IR.4c), pure and without Unity.</summary>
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

        [Test]
        public void ATantrumWarnsThenThrowsThenCalmsDown()
        {
            Assert.AreEqual(TantrumPhase.Calm, crew.Phase);
            Assert.AreEqual(1d, crew.WorkFactor(3), 1e-12);

            ToWarning(3);
            Assert.AreEqual(TantrumPhase.Warning, crew.Phase, "the warning comes before the throw");
            Assert.AreEqual(1d, crew.WorkFactor(3), 1e-12, "the warning alone slows nobody");

            ToThrow(3);
            Assert.AreEqual(TantrumPhase.Throwing, crew.Phase);

            crew.Tick(tuning.TantrumThrowSeconds, 3);
            Assert.AreEqual(TantrumPhase.Calm, crew.Phase);
            Assert.AreEqual(1, crew.Tantrums);
            Assert.Greater(crew.NearLeft, 0d, "the thrown junk lies near the line");
        }

        [Test]
        public void TheOnesOutInTheOpenAreHitAndSlowed()
        {
            ToWarning(4);
            ToThrow(4);

            Assert.Greater(crew.LastHits, 0);
            int hit = 0;
            for (int i = 0; i < 4; i++)
            {
                if (crew.IsHit(i))
                {
                    hit++;
                    Assert.AreEqual(tuning.HitSeconds, crew.SlowLeft(i), 1e-9);
                }
            }

            Assert.AreEqual(crew.LastHits, hit);
            double expected = (hit * tuning.HitSpeed + (4 - hit)) / 4d;
            Assert.AreEqual(expected, crew.WorkFactor(4), 1e-9);
            Assert.IsFalse(crew.IsHit(5), "a Bibopzi not on the lot is never hit");

            crew.Tick(tuning.HitSeconds + 1d, 4);
            Assert.AreEqual(0, CountHit(4), "the slowness wears off");
        }

        [Test]
        public void CoverStopsTheWorkButSavesFromTheHits()
        {
            Assert.IsFalse(crew.Protect(), "nothing to hide from while calm");
            ToWarning(4);

            Assert.IsTrue(crew.Protect());
            Assert.IsFalse(crew.Protect(), "already in cover");
            Assert.AreEqual(0d, crew.WorkFactor(4), "in cover nobody carries");

            ToThrow(4);
            Assert.AreEqual(0, crew.LastHits);
            Assert.AreEqual(0, CountHit(4));

            crew.Tick(tuning.TantrumThrowSeconds, 4);
            Assert.IsFalse(crew.Covering, "they come out when the throw ends");
            Assert.AreEqual(1d / tuning.NearTripFraction, crew.WorkFactor(4), 1e-9, "and the near junk shortens the trips");
        }

        [Test]
        public void WhoIsHitIsFixedAndShifts()
        {
            Assert.IsTrue(LineCrew.IsStruck(3, 7, 1), "one in one hits everybody");
            Assert.IsTrue(LineCrew.IsStruck(0, 0, 2));
            Assert.IsFalse(LineCrew.IsStruck(1, 0, 2));
            Assert.IsTrue(LineCrew.IsStruck(1, 1, 2), "the next tantrum hits the others");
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
            Assert.AreEqual(0, CountHit(2));
            Assert.AreEqual(0d, crew.NearLeft);
            crew.Tick(double.NaN, 2);
            crew.Tick(-1d, 2);
            Assert.AreEqual(tuning.TantrumCalmSeconds, crew.PhaseLeft, 1e-9, "a bad step changes nothing");
        }

        [Test]
        public void TheSessionRunsTheCrewAndAnOldSaveIsRefused()
        {
            var session = new LineSession(tuning);
            double full = session.ItemsPerSecond;
            Assert.AreEqual(session.Rates.ItemsPerSecond, full, 1e-12);

            session.Tick(tuning.TantrumCalmSeconds + 0.01d);
            Assert.AreEqual(TantrumPhase.Warning, session.Crew.Phase);
            Assert.IsTrue(session.Protect());
            Assert.AreEqual(0d, session.ItemsPerSecond, "nothing arrives while they hide");

            string save = session.Save(1L);
            StringAssert.StartsWith("IR2:", save);
            var loaded = new LineSession(tuning);
            Assert.IsTrue(loaded.TryLoad(save, out _));
            Assert.AreEqual(TantrumPhase.Calm, loaded.Crew.Phase, "the tantrum is not saved");
            Assert.IsFalse(loaded.TryLoad("IR1:" + save.Substring(4), out _), "the old line's save is refused");
        }

        private int CountHit(int helpers)
        {
            int hit = 0;
            for (int i = 0; i < helpers; i++)
            {
                hit += crew.IsHit(i) ? 1 : 0;
            }

            return hit;
        }
    }
}
