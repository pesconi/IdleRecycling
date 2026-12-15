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

        private static string Gain(double value, char mark = ',')
        {
            var buffer = new char[GainNumber.MaxLength];
            return new string(buffer, 0, GainNumber.Format(value, buffer, mark));
        }

        [Test]
        public void AGainUnderTenShowsDecimalsAndNeverReadsZeroWhenTheBuyHelps()
        {
            Assert.AreEqual("0,39", Gain(0.39));
            Assert.AreEqual("0,29", Gain(0.29), "0,29 is not 0,28 by the float's error");
            Assert.AreEqual("0,5", Gain(0.5), "the trailing zero goes");
            Assert.AreEqual("0,05", Gain(0.05));
            Assert.AreEqual("0,01", Gain(LineModel.SmallestGain), "the least gain a button shows");
            Assert.AreEqual("0.37", Gain(0.3705, '.'), "English: a point; rounded down, never more than the buy gives");
            Assert.AreEqual("2,4", Gain(2.46));
            Assert.AreEqual("3", Gain(3.0));
            Assert.AreEqual("9,9", Gain(9.99));
            Assert.AreEqual("9,9", Gain(9.999999999), "the float nudge never carries a hair under ten over to a character that is no digit");
            Assert.AreEqual("12", Gain(12.9), "from 10 on the kit's number, as before");
            Assert.AreEqual("1,5K", Gain(1500d).Replace('.', ','));
        }

        [Test]
        public void EveryButtonThatHelpsShowsAGainOfAtLeastOneCentOnThePhonesState()
        {
            // The captured state (IR.17): Lixão, hopper, belt and crusher at 3, two Bibopzis, press at 0.
            economy.Earn(LineTuning.MoneyCurrency, 1e9);
            for (int i = 0; i < 3; i++)
            {
                economy.TryBuy((int)LineUpgrade.Hopper);
                economy.TryBuy((int)LineUpgrade.Belt);
                economy.TryBuy((int)LineUpgrade.Crusher);
            }

            economy.TryBuy((int)LineUpgrade.Helpers);
            LineRates rates = LineModel.Compute(tuning, economy, WorldRun.Plain);
            int helping = 0;
            for (int u = 0; u < LineTuning.UpgradeCount; u++)
            {
                double gain = LineModel.Gain(tuning, economy, (LineUpgrade)u, WorldRun.Plain);
                if (LineModel.HelpsNothing(gain, rates.MoneyPerSecond))
                {
                    continue;
                }

                helping++;
                string text = Gain(gain);
                Assert.AreNotEqual("0", text, (LineUpgrade)u + " helps (" + gain + "/s) and must not read +0/s");
                Assert.IsTrue(text[0] != '0' || text.Length > 1, text);
            }

            Assert.AreEqual(3, helping, "the hopper, the crusher and the press help; the belt and the Bibopzis do not (the hopper holds the line)");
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
