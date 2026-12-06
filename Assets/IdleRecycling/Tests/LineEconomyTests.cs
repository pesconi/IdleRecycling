using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Incremental;
using NUnit.Framework;

namespace JungleDegree.IdleRecycling.Tests
{
    public sealed class LineEconomyTests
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
        public void ApplicationIdIsTheDevelopmentOne()
        {
            StringAssert.EndsWith(".dev", GameIdentity.ApplicationId);
        }

        [Test]
        public void DefaultTuningIsValid()
        {
            Assert.IsTrue(tuning.IsValid(out string problem), problem);
            Assert.AreEqual(LineTuning.UpgradeCount, economy.UpgradeCount);
        }

        [Test]
        public void TheSlowestMachineLimitsTheLine()
        {
            LineRates rates = LineModel.Compute(tuning, economy, 0);

            Assert.AreEqual(LineUpgrade.Hopper, rates.Bottleneck);
            Assert.AreEqual(rates.HopperRate, rates.ItemsPerSecond, 1e-9);

            LineRates fasterBelt = LineModel.Compute(tuning, economy, 0, 5, 0, 0, 0);
            Assert.AreEqual(rates.ItemsPerSecond, fasterBelt.ItemsPerSecond, 1e-9, "a machine above the bottleneck adds nothing");
        }

        [Test]
        public void HelpersMultiplyTheWholeLine()
        {
            LineRates without = LineModel.Compute(tuning, economy, 0, 0, 0, 0, 0);
            LineRates withTwo = LineModel.Compute(tuning, economy, 0, 0, 0, 2, 0);

            Assert.AreEqual(without.ItemsPerSecond * (1d + 2d * tuning.ThroughputPerHelper), withTwo.ItemsPerSecond, 1e-9);
        }

        [Test]
        public void AMachineDoublesItsRateWhenItChangesModel()
        {
            int tierLevel = tuning.TierLevel(0);
            UpgradeDefinition hopper = economy.Upgrade((int)LineUpgrade.Hopper);

            Assert.AreEqual(0, LineModel.Tier(tuning, tierLevel - 1));
            Assert.AreEqual(1, LineModel.Tier(tuning, tierLevel));
            Assert.AreEqual(hopper.EffectAt(tierLevel) * tuning.TierRateMultiplier,
                LineModel.MachineRate(tuning, hopper, tierLevel), 1e-9);
        }

        [Test]
        public void TheCrusherRaisesTheValueOfEachItem()
        {
            double first = LineModel.ItemValue(tuning, 0, 0);
            double later = LineModel.ItemValue(tuning, 5, 0);

            Assert.AreEqual(tuning.BaseItemValue, first, 1e-9);
            Assert.Greater(later, first);
        }

        [Test]
        public void MoneyPerSecondIsItemsTimesValue()
        {
            economy.Earn(LineTuning.MoneyCurrency, 1e6);
            economy.TryBuy((int)LineUpgrade.Hopper, 3);
            economy.TryBuy((int)LineUpgrade.Crusher, 2);
            LineRates rates = LineModel.Compute(tuning, economy, 1);

            Assert.AreEqual(rates.ItemsPerSecond * rates.ValuePerItem, rates.MoneyPerSecond, 1e-9);
        }
    }
}
