using JungleDegree.IdleRecycling.Editor;
using NUnit.Framework;
using UnityEngine.TestTools.Constraints;
using Is = UnityEngine.TestTools.Constraints.Is;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>The adaptive quality's decision (decision T16), fed frames as the device would: 30 per second.</summary>
    public sealed class QualityLadderTests
    {
        private const float Frame = 1000f / 30f;
        private const float NoGpu = 0f;

        private static QualityLadder NewLadder() => new QualityLadder(StageQuality.Tiers, StageQuality.Steering);

        /// <summary>Feeds <paramref name="seconds"/> of frames; returns the steps taken.</summary>
        private static int Run(QualityLadder ladder, float seconds, float gpuMs, float frameMs = Frame)
        {
            int changes = 0;
            int frames = (int)(seconds * 1000f / frameMs);
            for (int i = 0; i < frames; i++)
            {
                if (ladder.Sample(frameMs, gpuMs))
                {
                    changes++;
                }
            }

            return changes;
        }

        [Test]
        public void TheScenesStepsAndSteeringAreValid()
        {
            Assert.IsNull(QualityLadder.Problem(StageQuality.Tiers, StageQuality.Steering));
            Assert.AreEqual(1f, StageQuality.Tiers[0].renderScale, "the best step draws at full resolution");
            QualityTier lowest = StageQuality.Tiers[StageQuality.Tiers.Length - 1];
            Assert.AreEqual(QualityLadder.RenderScaleFloor, lowest.renderScale, "the least step stops at the floor");
            Assert.IsTrue(lowest.simpleShadows && lowest.simpleOutlines && lowest.sparseGround && lowest.plainCard);
            Assert.IsFalse(StageQuality.Tiers[StageQuality.Tiers.Length - 2].sparseGround, "only the last step thins the ground cover");
            Assert.IsTrue(lowest.smallPaintings, "the weak steps load the paintings at half size (T53)");
            Assert.IsFalse(StageQuality.Tiers[0].smallPaintings, "the best step loads them whole");
            // The largest step up must not take a window just under the room over the budget (no oscillation by design).
            for (int i = 1; i < StageQuality.Tiers.Length; i++)
            {
                float growth = StageQuality.Tiers[i - 1].renderScale / StageQuality.Tiers[i].renderScale;
                Assert.Less(StageQuality.Steering.gpuUpBelowMs * growth * growth, StageQuality.Steering.gpuDownAboveMs, "step " + i);
            }
        }

        [Test]
        public void BadLaddersAreRefused()
        {
            QualitySteering steering = StageQuality.Steering;
            Assert.IsNotNull(QualityLadder.Problem(new QualityTier[0], steering));
            Assert.IsNotNull(QualityLadder.Problem(new[] { new QualityTier(0.6f) }, steering), "under the floor");
            Assert.IsNotNull(QualityLadder.Problem(new[] { new QualityTier(1.1f) }, steering), "over full");
            Assert.IsNotNull(QualityLadder.Problem(new[] { new QualityTier(0.8f), new QualityTier(0.9f) }, steering), "better further down");
            Assert.IsNotNull(QualityLadder.Problem(new[] { new QualityTier(1f, simpleShadows: true), new QualityTier(0.9f) }, steering),
                "a detail back further down");
            QualitySteering crossed = steering;
            crossed.gpuUpBelowMs = crossed.gpuDownAboveMs;
            Assert.IsNotNull(QualityLadder.Problem(StageQuality.Tiers, crossed), "room at the budget");
            Assert.Throws<System.ArgumentException>(() => new QualityLadder(StageQuality.Tiers, crossed));
        }

        [Test]
        public void WithinTheBudgetItStaysAtTheBest()
        {
            QualityLadder ladder = NewLadder();
            Assert.AreEqual(0, Run(ladder, 600f, 22f), "22 ms of GPU (the reference phone's ceiling) is within budget");
            Assert.AreEqual(0, ladder.Tier);
            Assert.IsTrue(ladder.GpuSignal);
        }

        [Test]
        public void OverTheBudgetItComesDownQuicklyToTheFloor()
        {
            QualityLadder ladder = NewLadder();
            Run(ladder, 5f, 30f);
            Assert.AreEqual(1, ladder.Tier, "one step within the first seconds");
            Run(ladder, 60f, 30f);
            Assert.AreEqual(ladder.LowestTier, ladder.Tier, "keeps stepping down");
            Assert.AreEqual(0, Run(ladder, 60f, 30f), "and stays at the least step");
        }

        [Test]
        public void ItGoesBackUpSlowlyOneStepAtATime()
        {
            QualityLadder ladder = NewLadder();
            Run(ladder, 60f, 30f);
            int lowest = ladder.Tier;
            Run(ladder, StageQuality.Steering.upHoldSeconds - 2f, 10f);
            Assert.AreEqual(lowest, ladder.Tier, "no step up before the calm");
            Run(ladder, 3f + StageQuality.Steering.settleSeconds, 10f);
            Assert.AreEqual(lowest - 1, ladder.Tier, "one step up after the calm");
            Run(ladder, 600f, 10f);
            Assert.AreEqual(0, ladder.Tier, "back to the best with room");
        }

        [Test]
        public void BetweenTheThresholdsNothingMoves()
        {
            QualityLadder ladder = NewLadder();
            Run(ladder, 60f, 30f);
            int tier = ladder.Tier;
            Assert.AreEqual(0, Run(ladder, 600f, 22f), "neither over budget nor with room");
            Assert.AreEqual(tier, ladder.Tier);
        }

        [Test]
        public void AFailedStepUpDoublesTheCalmAndItDoesNotOscillate()
        {
            // A load that only fits one step down: up is over the budget, down has room.
            QualityLadder ladder = NewLadder();
            int changes = 0;
            float hold = ladder.UpHoldSeconds;
            for (int frame = 0; frame < 30 * 1800; frame++)
            {
                float gpu = ladder.Tier == 0 ? 30f : 12f;
                if (ladder.Sample(Frame, gpu))
                {
                    changes++;
                }
            }

            Assert.Greater(ladder.UpHoldSeconds, hold, "the calm needed grew");
            Assert.AreEqual(StageQuality.Steering.upHoldMaxSeconds, ladder.UpHoldSeconds, 1e-3f, "up to its most");
            // 30 minutes: tries at 15, 30, 60, 120, 240 s and then every 240 s; each try is two changes.
            Assert.LessOrEqual(changes, 2 * (4 + 1800 / 240) + 1, "a few tries, not a step every few seconds");
        }

        [Test]
        public void WithoutTheGpusTimeItJudgesTheFrameAndProbesUpBlindly()
        {
            QualityLadder ladder = NewLadder();
            Assert.AreEqual(0, Run(ladder, 120f, NoGpu), "30 fps held: nothing to do");
            Assert.IsFalse(ladder.GpuSignal);
            Run(ladder, 2.5f, NoGpu, 50f);
            Assert.AreEqual(1, ladder.Tier, "frames missed: one step down at once (long on the step already)");
            Run(ladder, StageQuality.Steering.blindUpHoldSeconds - 5f, NoGpu);
            Assert.AreEqual(1, ladder.Tier, "no headroom seen: no step up before the blind calm");
            Run(ladder, 10f, NoGpu);
            Assert.AreEqual(0, ladder.Tier, "a try up after the blind calm");
        }

        [Test]
        public void JudgingAllocatesNothing()
        {
            QualityLadder ladder = NewLadder();
            Run(ladder, 5f, 30f);
            float gpu = 30f;
            Assert.That(() =>
            {
                // Several windows judged, steps taken and a full window of samples (the sort's longest).
                for (int i = 0; i < 600; i++)
                {
                    gpu = i % 7 == 0 ? 12f : 30f - i * 0.01f;
                    ladder.Sample(i % 3 == 0 ? 2f : Frame, gpu);
                }
            }, Is.Not.AllocatingGCMemory());
        }

        [Test]
        public void APinnedStepNeverMoves()
        {
            QualityLadder ladder = NewLadder();
            ladder.Pin(99);
            Assert.AreEqual(ladder.LowestTier, ladder.Tier, "clamped to the ladder");
            Assert.AreEqual(0, Run(ladder, 120f, 5f));
            ladder.Pin(0);
            Assert.AreEqual(0, Run(ladder, 120f, 40f));
            Assert.AreEqual(0, ladder.Tier);
            Assert.Greater(ladder.LastGpuP95, 39f, "still measured");
            ladder.Unpin();
            Run(ladder, 5f, 40f);
            Assert.AreEqual(1, ladder.Tier);
        }

        [Test]
        public void TheGatesQualityArgumentIsReadOnlyWhenValid()
        {
            const int count = 6;
            Assert.AreEqual(AdaptiveQuality.Auto, AdaptiveQuality.ReadPin(new string[0], count));
            Assert.AreEqual(AdaptiveQuality.Auto, AdaptiveQuality.ReadPin(null, count));
            Assert.AreEqual(0, AdaptiveQuality.ReadPin(new[] { AdaptiveQuality.QualityArgument, "max" }, count));
            Assert.AreEqual(5, AdaptiveQuality.ReadPin(new[] { AdaptiveQuality.QualityArgument, "min" }, count));
            Assert.AreEqual(3, AdaptiveQuality.ReadPin(new[] { AdaptiveQuality.QualityArgument, "3" }, count));
            Assert.AreEqual(AdaptiveQuality.Auto, AdaptiveQuality.ReadPin(new[] { AdaptiveQuality.QualityArgument, "auto" }, count));
            Assert.AreEqual(AdaptiveQuality.Auto, AdaptiveQuality.ReadPin(new[] { AdaptiveQuality.QualityArgument, "6" }, count), "past the ladder");
            Assert.AreEqual(AdaptiveQuality.Auto, AdaptiveQuality.ReadPin(new[] { AdaptiveQuality.QualityArgument, "-1" }, count));
            Assert.AreEqual(AdaptiveQuality.Auto, AdaptiveQuality.ReadPin(new[] { AdaptiveQuality.QualityArgument, "2.5" }, count));
            Assert.AreEqual(AdaptiveQuality.Auto, AdaptiveQuality.ReadPin(new[] { AdaptiveQuality.QualityArgument }, count), "no value");
            Assert.AreEqual(AdaptiveQuality.Manual, AdaptiveQuality.ReadPin(new[] { GameBoot.RenderScaleArgument, "0.9",
                AdaptiveQuality.QualityArgument, "max" }, count), "a render scale by hand turns it off");
        }
    }
}
