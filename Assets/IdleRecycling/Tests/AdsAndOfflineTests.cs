using System;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.IdleRecycling.Editor;
using JungleDegree.StudioKit.Ads;
using NUnit.Framework;
using UnityEditor;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>IR.6: the "2× ganho" ad's pacing and boost, the money paid on coming back, and the test-only ad units.</summary>
    public sealed class AdsAndOfflineTests
    {
        private static readonly long Noon = new DateTime(2026, 12, 8, 12, 0, 0, DateTimeKind.Utc).Ticks;

        private static long Seconds(double seconds) => (long)(seconds * TimeSpan.TicksPerSecond);

        [Test]
        public void TheOfferWaitsItsSpacingAndStopsAtTheDailyLimit()
        {
            var offers = new AdOffers(3, 300d);
            Assert.IsTrue(offers.CanOffer(Noon), "never watched: offered");
            offers.RecordWatched(Noon);
            Assert.IsFalse(offers.CanOffer(Noon + Seconds(299)));
            Assert.AreEqual(1d, offers.SecondsUntilOffer(Noon + Seconds(299)), 1e-6);
            Assert.IsTrue(offers.CanOffer(Noon + Seconds(300)));
            offers.RecordWatched(Noon + Seconds(300));
            offers.RecordWatched(Noon + Seconds(600));
            Assert.AreEqual(3, offers.WatchedOn(Noon + Seconds(600)));
            Assert.IsFalse(offers.CanOffer(Noon + Seconds(5000)), "limit reached for the day");
            Assert.IsTrue(double.IsPositiveInfinity(offers.SecondsUntilOffer(Noon + Seconds(5000))));
            Assert.IsTrue(offers.CanOffer(Noon + TimeSpan.TicksPerDay), "a new UTC day brings it back");
            Assert.IsTrue(offers.CanOffer(Noon - Seconds(10)), "a clock set backward never locks it");
        }

        [Test]
        public void ThePacingTextRoundTripsAndRefusesBadText()
        {
            var offers = new AdOffers(20, 300d);
            offers.RecordWatched(Noon);
            offers.RecordWatched(Noon + Seconds(400));
            var read = new AdOffers(20, 300d);
            Assert.IsTrue(read.TryRead(offers.Write()));
            Assert.AreEqual(offers.LastWatchedTicks, read.LastWatchedTicks);
            Assert.AreEqual(2, read.WatchedOn(Noon + Seconds(500)));
            Assert.IsFalse(read.CanOffer(Noon + Seconds(500)));

            Assert.IsTrue(new AdOffers(20, 300d).TryRead(new AdOffers(20, 300d).Write()), "never watched reads back");
            foreach (string bad in new[] { null, "", "A1:", "A2:1;0;1", "A1:x;0;1", "A1:-5;0;1", "A1:1;2;3", "A1:" + Noon + ";0;1",
                         "A1:" + Noon + ";" + Noon / TimeSpan.TicksPerDay + ";0", "A1:1;2;3;4", "A1:" + new string('9', 80) })
            {
                var target = new AdOffers(20, 300d);
                Assert.IsFalse(target.TryRead(bad), "refused: " + bad);
                Assert.IsTrue(target.CanOffer(Noon), "a refused text leaves a fresh pacing");
            }
        }

        [Test]
        public void TheBoostDoublesTheMoneyNotTheCleaningAndRunsOut()
        {
            var tuning = new LineTuning();
            var session = new LineSession(tuning);
            double plain = session.Deliver(10d, session.BoostFactor);
            double cleaned = session.Terrain.Progress;
            Assert.IsTrue(session.ActivateBoost());
            Assert.AreEqual(2d, session.BoostFactor);
            Assert.AreEqual(2d * plain, session.Deliver(10d, session.BoostFactor), 1e-9);
            Assert.AreEqual(2d * cleaned, session.Terrain.Progress, 1e-9, "the cleaning is not doubled (T7)");
            session.TickBoost(119d);
            Assert.IsTrue(session.Boost.IsActive);
            session.TickBoost(1d);
            Assert.IsFalse(session.Boost.IsActive);
            Assert.AreEqual(1d, session.BoostFactor);
        }

        [Test]
        public void ComingBackPaysTheCappedShareOfTheCalmLineAndTheAdDoublesIt()
        {
            var tuning = new LineTuning();
            var session = new LineSession(tuning);
            double rate = session.Rates.MoneyPerSecond;
            Assert.Greater(rate, 0d);

            double before = session.Money;
            double paid = session.ComeBack(Noon, Noon + Seconds(3600d), out double seconds);
            Assert.AreEqual(3600d, seconds, 1e-6);
            Assert.AreEqual(rate * 3600d * 0.25d, paid, 1e-6);
            Assert.AreEqual(before + paid, session.Money, 1e-6);
            Assert.AreEqual(0d, session.Terrain.Progress, "offline pays money only (T6)");

            double extra = session.MultiplyComeBack(paid);
            Assert.AreEqual(paid * (tuning.OfflineAdMultiplier - 1d), extra, 1e-6);

            Assert.AreEqual(rate * 7200d * 0.25d, session.ComeBack(Noon, Noon + Seconds(10d * 3600d), out seconds), 1e-6, "capped at 2 h");
            Assert.AreEqual(0d, session.ComeBack(Noon, Noon + Seconds(59d), out seconds), "under a minute: nothing");
            Assert.AreEqual(0d, session.ComeBack(Noon, Noon - Seconds(3600d), out seconds), "clock set backward: nothing");
            Assert.AreEqual(0d, session.ComeBack(0L, Noon, out seconds), "no save time: nothing");
            Assert.AreEqual(0d, session.MultiplyComeBack(double.NaN));
        }

        [Test]
        public void TheLineSaveKeepsItsFormatSoThePlayersSaveStillLoads()
        {
            var session = new LineSession(new LineTuning());
            session.Deliver(500d);
            session.TryBuy(LineUpgrade.Hopper);
            string text = session.Save(Noon);
            StringAssert.StartsWith(LineSession.SaveVersion + ":", text);
            Assert.AreEqual("IR2", LineSession.SaveVersion, "IR.6 adds a key of its own; the line's save is unchanged");
            var loaded = new LineSession(new LineTuning());
            Assert.IsTrue(loaded.TryLoad(text, out long savedAt));
            Assert.AreEqual(Noon, savedAt);
            Assert.AreEqual(session.Money, loaded.Money, 1e-9);
            Assert.AreEqual(1d, loaded.BoostFactor, "a loaded line has no boost");
        }

        [Test]
        public void TheAdUnitsAreEmptySoEveryBuildLoadsGooglesTestUnit()
        {
            AdUnitSettings units = PlayScene.EnsureAdUnits();
            Assert.IsNotNull(units);
            Assert.AreEqual(string.Empty, units.AndroidRewardedUnitId, "real units only at the store delivery (IR.7), by the user");
            string picked = AdUnitSettings.Pick(units.AndroidRewardedUnitId, AdUnitSettings.AndroidTestRewardedUnitId, false);
            Assert.AreEqual(AdUnitSettings.AndroidTestRewardedUnitId, picked);
            Assert.IsTrue(AdUnitSettings.IsGoogleTestUnit(picked));
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<AdUnitSettings>(PlayScene.AdUnitsPath));
        }
    }
}
