using System;
using JungleDegree.StudioKit.Incremental;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>What the line does per second at the current levels and terrain.</summary>
    public struct LineRates
    {
        public double HopperRate;
        public double BeltRate;
        public double CrusherRate;
        public double HelperMultiplier;
        /// <summary>Items per second that leave the line: the slowest machine, sped up by the helpers.</summary>
        public double ItemsPerSecond;
        public double ValuePerItem;
        /// <summary>Money per second before the ad boost.</summary>
        public double MoneyPerSecond;
        /// <summary>The machine that limits the line (where the helpers stand).</summary>
        public LineUpgrade Bottleneck;
    }

    /// <summary>
    /// The single line (hopper → belt → crusher → press → sold block) as pure math over the kit's economy: the line
    /// moves as fast as its slowest machine, helpers multiply that, the crusher sets the value of each item and each
    /// terrain's items are worth more. Machine models change at the tier levels and double their rate. No state and
    /// no allocation: the game calls it when the economy's Revision changes.
    /// </summary>
    public static class LineModel
    {
        public static LineRates Compute(LineTuning tuning, IncrementalEconomy economy, int terrain)
        {
            if (tuning == null || economy == null)
            {
                throw new ArgumentNullException(tuning == null ? nameof(tuning) : nameof(economy));
            }

            return Compute(tuning, economy,
                economy.Level((int)LineUpgrade.Hopper),
                economy.Level((int)LineUpgrade.Belt),
                economy.Level((int)LineUpgrade.Crusher),
                economy.Level((int)LineUpgrade.Helpers),
                terrain);
        }

        /// <summary>The rates at explicit levels (used to preview a purchase without buying it).</summary>
        public static LineRates Compute(LineTuning tuning, IncrementalEconomy economy,
            int hopperLevel, int beltLevel, int crusherLevel, int helpers, int terrain)
        {
            var rates = new LineRates
            {
                HopperRate = MachineRate(tuning, economy.Upgrade((int)LineUpgrade.Hopper), hopperLevel),
                BeltRate = MachineRate(tuning, economy.Upgrade((int)LineUpgrade.Belt), beltLevel),
                CrusherRate = MachineRate(tuning, economy.Upgrade((int)LineUpgrade.Crusher), crusherLevel),
                HelperMultiplier = 1d + tuning.ThroughputPerHelper * Math.Max(0, helpers),
            };

            rates.Bottleneck = LineUpgrade.Hopper;
            double slowest = rates.HopperRate;
            if (rates.BeltRate < slowest)
            {
                slowest = rates.BeltRate;
                rates.Bottleneck = LineUpgrade.Belt;
            }

            if (rates.CrusherRate < slowest)
            {
                slowest = rates.CrusherRate;
                rates.Bottleneck = LineUpgrade.Crusher;
            }

            rates.ItemsPerSecond = slowest * rates.HelperMultiplier;
            rates.ValuePerItem = ItemValue(tuning, crusherLevel, terrain);
            rates.MoneyPerSecond = Clamp(rates.ItemsPerSecond * rates.ValuePerItem);
            return rates;
        }

        /// <summary>Model index of a machine at <paramref name="level"/>: 0 before the first tier level.</summary>
        public static int Tier(LineTuning tuning, int level)
        {
            int tier = 0;
            while (tier < tuning.TierLevelCount && level >= tuning.TierLevel(tier))
            {
                tier++;
            }

            return tier;
        }

        /// <summary>Items per second of one machine: the upgrade's additive effect, doubled at each model change.</summary>
        public static double MachineRate(LineTuning tuning, UpgradeDefinition upgrade, int level)
        {
            return Clamp(upgrade.EffectAt(level) * Math.Pow(tuning.TierRateMultiplier, Tier(tuning, level)));
        }

        /// <summary>Money of one sold item at a crusher level on a terrain (terrain 0 is the first).</summary>
        public static double ItemValue(LineTuning tuning, int crusherLevel, int terrain)
        {
            crusherLevel = Math.Max(0, crusherLevel);
            double value = tuning.BaseItemValue
                * (1d + tuning.ValuePerCrusherLevel * crusherLevel)
                * Math.Pow(tuning.TierValueMultiplier, Tier(tuning, crusherLevel))
                * Math.Pow(tuning.TerrainValueGrowth, Math.Max(0, terrain));
            return Clamp(value);
        }

        private static double Clamp(double value)
        {
            return double.IsNaN(value) ? 0d : Math.Min(double.MaxValue, Math.Max(0d, value));
        }
    }
}
