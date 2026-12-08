using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Incremental;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    /// <summary>What each purchase adds now and the money really earned a second (D12, IR.4h), pure and without Unity.</summary>
    public sealed class LineClarityTests
    {
        private LineTuning tuning;
        private IncrementalEconomy economy;

        [SetUp]
        public void SetUp()
        {
            tuning = new LineTuning();
            economy = new IncrementalEconomy(LineTuning.CurrencyCount, tuning.CreateUpgrades());
        }

        [Test]
        public void EachButtonsGainIsTheMoneyASecondThatLevelAdds()
        {
            economy.Earn(LineTuning.MoneyCurrency, 1e9);
            for (int i = 0; i < 4; i++)
            {
                economy.TryBuy((int)LineUpgrade.Hopper);
                economy.TryBuy((int)LineUpgrade.Belt);
                economy.TryBuy((int)LineUpgrade.Crusher);
            }

            for (int u = 0; u < LineTuning.UpgradeCount; u++)
            {
                var upgrade = (LineUpgrade)u;
                double before = LineModel.Compute(tuning, economy, WorldRun.Plain).MoneyPerSecond;
                double gain = LineModel.Gain(tuning, economy, upgrade, WorldRun.Plain);
                var copy = new IncrementalEconomy(LineTuning.CurrencyCount, tuning.CreateUpgrades());
                copy.Earn(LineTuning.MoneyCurrency, 1e9);
                for (int i = 0; i < 4; i++)
                {
                    copy.TryBuy((int)LineUpgrade.Hopper);
                    copy.TryBuy((int)LineUpgrade.Belt);
                    copy.TryBuy((int)LineUpgrade.Crusher);
                }

                copy.TryBuy(u);
                double after = LineModel.Compute(tuning, copy, WorldRun.Plain).MoneyPerSecond;
                Assert.AreEqual(after - before, gain, 1e-9, upgrade + ": the gain shown is what buying it does");
            }
        }

        [Test]
        public void AMachineAboveTheSlowestHelpsNothingWhileTheMachinesHoldTheLine()
        {
            economy.Earn(LineTuning.MoneyCurrency, 1e12);
            for (int i = 0; i < 6; i++)
            {
                economy.TryBuy((int)LineUpgrade.Helpers); // plenty of Bibopzis: the machines hold the line
            }

            LineRates rates = LineModel.Compute(tuning, economy, WorldRun.Plain);
            Assert.AreEqual(LineUpgrade.Hopper, rates.Bottleneck);
            double belt = LineModel.Gain(tuning, economy, LineUpgrade.Belt, WorldRun.Plain);
            Assert.IsTrue(LineModel.HelpsNothing(belt, rates.MoneyPerSecond), "the belt is not the slowest: \"não ajuda agora\"");
            Assert.IsFalse(LineModel.HelpsNothing(LineModel.Gain(tuning, economy, LineUpgrade.Hopper, WorldRun.Plain), rates.MoneyPerSecond));
            Assert.IsFalse(LineModel.HelpsNothing(LineModel.Gain(tuning, economy, LineUpgrade.Crusher, WorldRun.Plain), rates.MoneyPerSecond),
                "the crusher always raises the value");
            Assert.AreEqual(0d, LineModel.Gain(tuning, economy, LineUpgrade.Helpers, WorldRun.Plain), 1e-9, "more Bibopzis add nothing past the machines");
        }

        [Test]
        public void NoTwoMachinesEverTieAtTheBottom()
        {
            // A tie would show "não ajuda agora" on both and stall a player who reads the gains (IR.4h simulator).
            UpgradeDefinition[] upgrades = tuning.CreateUpgrades();
            for (int a = 0; a <= 160; a++)
            {
                for (int b = 0; b <= 160; b++)
                {
                    for (int m = 0; m < 3; m++)
                    {
                        for (int n = m + 1; n < 3; n++)
                        {
                            double first = LineModel.MachineRate(tuning, upgrades[m], a);
                            double second = LineModel.MachineRate(tuning, upgrades[n], b);
                            Assert.Greater(System.Math.Abs(first - second), 1e-6, $"machines {m} at {a} and {n} at {b} tie");
                        }
                    }
                }
            }
        }

        [Test]
        public void AMaxedUpgradeGainsNothing()
        {
            economy.Earn(LineTuning.MoneyCurrency, 1e300);
            while (economy.TryBuy((int)LineUpgrade.Helpers))
            {
            }

            Assert.AreEqual(0d, LineModel.Gain(tuning, economy, LineUpgrade.Helpers, WorldRun.Plain));
        }

        [Test]
        public void TheRecentRateIsWhatWasEarnedOverTheLastTenSeconds()
        {
            var rate = new RecentRate(10);
            Assert.AreEqual(0d, rate.PerSecond);
            rate.Add(5d);
            Assert.AreEqual(5d, rate.PerSecond, 1e-9, "the first sale reads over one second, not less");
            for (int s = 0; s < 10; s++)
            {
                rate.Tick(1d);
                rate.Add(10d);
            }

            Assert.AreEqual(10d, rate.PerSecond, 1e-9, "ten seconds of 10 a second");
            int revision = rate.Revision;
            rate.Tick(0.5d);
            Assert.AreEqual(revision, rate.Revision, "a part of a second rewrites nothing");
            for (int s = 0; s < 5; s++)
            {
                rate.Tick(1d); // a tantrum: nothing sold
            }

            Assert.AreEqual(5d, rate.PerSecond, 1e-9, "it drops while nothing is sold (half the window empty)");
            rate.Tick(100d);
            Assert.AreEqual(0d, rate.PerSecond, 1e-9, "a long pause empties it");
            rate.Add(double.NaN);
            rate.Add(-3d);
            rate.Tick(double.PositiveInfinity);
            Assert.AreEqual(0d, rate.PerSecond, 1e-9, "bad numbers are ignored");
        }
    }
}
