using JungleDegree.IdleRecycling.Economy;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>What the repair board reads off the crew (D25, IR.11): who is away, for how long, and the moment of the hit.</summary>
    public sealed class RepairWatchTests
    {
        private LineTuning tuning;
        private LineCrew crew;
        private RepairWatch watch;

        [SetUp]
        public void SetUp()
        {
            tuning = new LineTuning();
            crew = new LineCrew(tuning);
            watch = new RepairWatch(8);
        }

        private void Throw(int helpers)
        {
            crew.Tick(tuning.TantrumCalmSeconds + 0.01d, helpers);
            crew.Tick(tuning.TantrumWarningSeconds, helpers);
        }

        [Test]
        public void NobodyIsAwayBeforeTheThrow()
        {
            watch.Refresh(crew, 8);
            Assert.AreEqual(0, watch.Active);
            for (int i = 0; i < watch.Capacity; i++)
            {
                Assert.IsFalse(watch.InRepair(i));
                Assert.IsFalse(watch.Fresh(i));
            }
        }

        [Test]
        public void TheStruckAreReadWithTheirTimeAndFlaggedFreshOnlyOnce()
        {
            Throw(8);
            Assert.Greater(crew.LastHits, 0);
            watch.Refresh(crew, 8);
            Assert.AreEqual(crew.LastHits, watch.Active);
            for (int i = 0; i < 8; i++)
            {
                Assert.AreEqual(crew.InRepair(i), watch.InRepair(i));
                Assert.AreEqual(crew.InRepair(i), watch.Fresh(i), "the hit is flagged on the reading that finds it");
                if (watch.InRepair(i))
                {
                    Assert.AreEqual((float)crew.RepairLeft(i), watch.SecondsLeft(i), 1e-4f);
                    Assert.AreEqual(1f, watch.Share(i), 1e-4f, "a repair starts whole");
                }
            }

            watch.Refresh(crew, 8);
            for (int i = 0; i < 8; i++)
            {
                Assert.IsFalse(watch.Fresh(i), "the flash happens once");
            }
        }

        [Test]
        public void TheShareFallsAsTheSecondsRunAndIsGoneWhenTheyAreBack()
        {
            Throw(8);
            watch.Refresh(crew, 8);
            int away = -1;
            for (int i = 0; i < 8 && away < 0; i++)
            {
                away = watch.InRepair(i) ? i : -1;
            }

            Assert.GreaterOrEqual(away, 0);
            float length = (float)crew.RepairLength(away);
            crew.Tick(length * 0.5f, 8);
            watch.Refresh(crew, 8);
            Assert.AreEqual(0.5f, watch.Share(away), 0.02f);

            crew.Tick(tuning.RepairMaxSeconds + 1d, 8);
            watch.Refresh(crew, 8);
            Assert.AreEqual(0, watch.Active, "everyone is back");
            Assert.AreEqual(0f, watch.SecondsLeft(away));
        }

        [Test]
        public void OnlyTheShownAreWatchedAndOutOfRangeAsksAreSafe()
        {
            Throw(8);
            watch.Refresh(crew, 0);
            Assert.AreEqual(0, watch.Active, "no figure shown, none watched");
            watch.Refresh(crew, 99);
            Assert.AreEqual(crew.LastHits, watch.Active);
            Assert.IsFalse(watch.InRepair(-1));
            Assert.IsFalse(watch.InRepair(99));
            Assert.AreEqual(0f, watch.SecondsLeft(-3));
            Assert.AreEqual(0f, watch.Share(99));
        }
    }
}
