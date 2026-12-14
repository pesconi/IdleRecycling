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
            Assert.AreEqual("com.jungledegree.junktopark", GameIdentity.StoreApplicationId);
            StringAssert.EndsWith(".dev", GameIdentity.ApplicationId);
        }

        [Test]
        public void DefaultTuningIsValid()
        {
            Assert.IsTrue(tuning.IsValid(out string problem), problem);
            Assert.AreEqual(LineTuning.UpgradeCount, economy.UpgradeCount);
        }

        [Test]
        public void TheSlowestMachineSetsWhatTheLineTakes()
        {
            LineRates rates = LineModel.Compute(tuning, economy, 0, 0, 0, 20, WorldRun.Plain);

            Assert.AreEqual(LineUpgrade.Hopper, rates.Bottleneck, "with Bibopzis to spare the slowest machine limits");
            Assert.AreEqual(rates.HopperRate, rates.Capacity, 1e-9);
            Assert.AreEqual(rates.Capacity, rates.ItemsPerSecond, 1e-9);

            LineRates fasterBelt = LineModel.Compute(tuning, economy, 0, 5, 0, 20, WorldRun.Plain);
            Assert.AreEqual(rates.Capacity, fasterBelt.Capacity, 1e-9, "a machine above the bottleneck adds nothing");
        }

        [Test]
        public void TheBibopzisSetHowMuchJunkArrives()
        {
            LineRates start = LineModel.Compute(tuning, economy, WorldRun.Plain);

            Assert.AreEqual(tuning.StartingHelpers, start.Helpers, "the game starts with the first Bibopzi");
            Assert.AreEqual(start.Helpers * start.Load / tuning.TripSeconds(0d), start.Supply, 1e-9);
            Assert.AreEqual(LineUpgrade.Helpers, start.Bottleneck, "one Bibopzi brings less than the first machines take");
            Assert.AreEqual(start.Supply, start.ItemsPerSecond, 1e-9);

            LineRates two = LineModel.Compute(tuning, economy, 0, 0, 0, 1, WorldRun.Plain);
            Assert.AreEqual(start.Helpers + 1, two.Helpers);
            Assert.AreEqual(start.Supply * two.Helpers / start.Helpers, two.Supply, 1e-9, "each Bibopzi brings a load a trip");
        }

        [Test]
        public void TheLoadGrowsWithTheMachines()
        {
            double first = LineModel.Load(tuning, 0, 0, 0);
            double later = LineModel.Load(tuning, 3, 2, 1);

            Assert.AreEqual(tuning.BaseLoad, first, 1e-9);
            Assert.AreEqual(tuning.BaseLoad * (1d + 6d * tuning.LoadPerMachineLevel), later, 1e-9);
            Assert.AreEqual(first, LineModel.Load(tuning, -4, 0, 0), 1e-9, "a negative level counts as none");
        }

        [Test]
        public void TheWorkFactorScalesOnlyTheArrivals()
        {
            LineRates rates = LineModel.Compute(tuning, economy, 0, 0, 0, 0, WorldRun.Plain);

            Assert.AreEqual(rates.Supply * 0.5d, LineModel.Flow(rates, 0.5d), 1e-9);
            Assert.AreEqual(0d, LineModel.Flow(rates, 0d));
            Assert.AreEqual(0d, LineModel.Flow(rates, -1d));
            Assert.AreEqual(rates.Capacity, LineModel.Flow(rates, 1e6d), 1e-9, "never more than the machines take");
        }

        [Test]
        public void TheBibopzisUpgradeCountsTheOnesBoughtUpToTheMost()
        {
            UpgradeDefinition helpers = economy.Upgrade((int)LineUpgrade.Helpers);

            Assert.AreEqual(tuning.MaxHelpers - tuning.StartingHelpers, helpers.MaxLevel);
            Assert.AreEqual(tuning.MaxHelpers, LineModel.Helpers(tuning, helpers.MaxLevel));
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
            double first = LineModel.ItemValue(tuning, 0, 1d);
            double later = LineModel.ItemValue(tuning, 5, 1d);

            Assert.AreEqual(tuning.BaseItemValue, first, 1e-9);
            Assert.Greater(later, first);
        }

        [Test]
        public void MoneyPerSecondIsItemsTimesValue()
        {
            economy.Earn(LineTuning.MoneyCurrency, 1e6);
            economy.TryBuy((int)LineUpgrade.Hopper, 3);
            economy.TryBuy((int)LineUpgrade.Crusher, 2);
            LineRates rates = LineModel.Compute(tuning, economy, new WorldRun(3d, 1d, 0));

            Assert.AreEqual(rates.ItemsPerSecond * rates.ValuePerItem, rates.MoneyPerSecond, 1e-9);
        }
    }
}
