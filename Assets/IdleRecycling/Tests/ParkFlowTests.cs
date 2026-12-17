using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The clean lot's way to the park without a button (IR.34, D46): beat, reveal, cheering, play, and the way back to work.</summary>
    public sealed class ParkFlowTests
    {
        [Test]
        public void ALotWithJunkLeftStaysAtWork()
        {
            var flow = new ParkFlow();
            for (int i = 0; i < 100; i++)
            {
                Assert.AreEqual(ParkStep.None, flow.Step(1f, false, false));
            }

            Assert.AreEqual(ParkPhase.Working, flow.Phase);
            Assert.IsFalse(flow.Revealed);
        }

        [Test]
        public void ACleanLotRevealsAfterTheBeatAndThenPlaysOnce()
        {
            var flow = new ParkFlow();
            Assert.AreEqual(ParkStep.None, flow.Step(0.1f, true, false)); // the beat starts
            Assert.AreEqual(ParkPhase.Beat, flow.Phase);
            Assert.AreEqual(ParkStep.None, flow.Step(ParkFlow.BeatSeconds - 0.2f, true, false));
            Assert.AreEqual(ParkStep.Reveal, flow.Step(0.3f, true, false));
            Assert.IsTrue(flow.Revealed);
            Assert.AreEqual(ParkStep.None, flow.Step(ParkFlow.CelebrateSeconds - 0.5f, true, false));
            Assert.AreEqual(ParkStep.Play, flow.Step(0.6f, true, false));
            Assert.AreEqual(ParkPhase.Playing, flow.Phase);
            for (int i = 0; i < 1000; i++)
            {
                Assert.AreEqual(ParkStep.None, flow.Step(1f, true, false), "the Bibopzis play until the player leaves: no time limit");
            }

            Assert.IsTrue(flow.Revealed);
        }

        [Test]
        public void TheShowcaseStartsAtTheRevealStaysWhilePlayingAndEndsWithTheLot()
        {
            var flow = new ParkFlow();
            Assert.IsFalse(flow.Showcase);
            flow.Step(0.1f, true, false);
            Assert.IsFalse(flow.Showcase, "the beat still shows the line");
            flow.Step(ParkFlow.BeatSeconds, true, false);
            Assert.IsTrue(flow.Showcase, "the reveal opens the showcase");
            flow.Step(ParkFlow.CelebrateSeconds + 0.1f, true, false);
            Assert.AreEqual(ParkPhase.Playing, flow.Phase);
            Assert.IsTrue(flow.Showcase, "the Bibopzis play in the showcase");
            flow.Reset();
            Assert.IsFalse(flow.Showcase, "a new visit gives the line back");
        }

        [Test]
        public void ReducedMotionShortensTheBeatAndTheCheering()
        {
            var flow = new ParkFlow();
            flow.Step(0f, true, true);
            Assert.AreEqual(ParkStep.Reveal, flow.Step(ParkFlow.ReducedBeatSeconds + 0.01f, true, true));
            Assert.AreEqual(ParkStep.Play, flow.Step(ParkFlow.ReducedCelebrateSeconds + 0.01f, true, true));
            Assert.Less(ParkFlow.ReducedBeatSeconds, ParkFlow.BeatSeconds);
            Assert.Less(ParkFlow.ReducedCelebrateSeconds, ParkFlow.CelebrateSeconds);
        }

        [Test]
        public void SkipRevealsAtOnceOnlyTheFirstTime()
        {
            var flow = new ParkFlow();
            Assert.IsTrue(flow.Skip(false));
            Assert.IsTrue(flow.Revealed);
            Assert.IsFalse(flow.Skip(false));
            Assert.AreEqual(ParkStep.Play, flow.Step(ParkFlow.CelebrateSeconds + 0.1f, true, false), "no second reveal after a skip");
        }

        [Test]
        public void ANewVisitStartsAtWorkAgain()
        {
            var flow = new ParkFlow();
            flow.Step(0f, true, false);
            flow.Step(5f, true, false);
            Assert.IsTrue(flow.Revealed);
            flow.Reset();
            Assert.AreEqual(ParkPhase.Working, flow.Phase);
            Assert.IsFalse(flow.Revealed);

            flow.Step(0f, true, false);
            flow.Step(5f, true, false);
            flow.Step(0f, false, false); // the lot is not clean any more (a save of another world)
            Assert.AreEqual(ParkPhase.Working, flow.Phase);
        }
    }
}
