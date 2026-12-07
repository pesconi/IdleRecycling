using System;
using JungleDegree.StudioKit.Incremental;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>What the line does per second at the current levels and terrain, with every Bibopzi working normally.</summary>
    public struct LineRates
    {
        public double HopperRate;
        public double BeltRate;
        public double CrusherRate;
        /// <summary>Items per second the machines take: the slowest of the three (decision D4: the machines set it).</summary>
        public double Capacity;
        /// <summary>Bibopzis working (the starting ones plus one per level).</summary>
        public int Helpers;
        /// <summary>Items one Bibopzi carries in a trip (grows with the machines' levels).</summary>
        public double Load;
        /// <summary>Items per second the Bibopzis bring to the funnel at full speed (D4: they set how much arrives).</summary>
        public double Supply;
        /// <summary>Items per second that leave the line: what arrives, up to what the machines take.</summary>
        public double ItemsPerSecond;
        public double ValuePerItem;
        /// <summary>Money per second before the ad boost.</summary>
        public double MoneyPerSecond;
        /// <summary>What limits the line: a machine, or <see cref="LineUpgrade.Helpers"/> when the junk arrives too slowly.</summary>
        public LineUpgrade Bottleneck;
    }

    /// <summary>
    /// The single line (hopper → belt → crusher → press → sold block) fed by the Bibopzis (decision D4) as pure math over the
    /// kit's economy: the Bibopzis bring <c>helpers × load / trip</c> items a second (the trip to the area being cleaned), the machines take as much as the slowest
    /// of them, the crusher sets the value of each item and each terrain's items are worth more. Machine models change at the
    /// tier levels and double their rate. No state and no allocation: the game calls it when the economy's Revision changes.
    /// The tantrum's effect on the Bibopzis (<see cref="LineCrew.WorkFactor"/>) multiplies the supply on top of this.
    /// </summary>
    public static class LineModel
    {
        public static LineRates Compute(LineTuning tuning, IncrementalEconomy economy, int terrain, double cleaned = 0d)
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
                terrain, cleaned);
        }

        /// <summary>The rates at explicit levels (used to preview a purchase without buying it), with <paramref name="cleaned"/>
        /// (0 to 1) of the terrain clean: it picks the area the Bibopzis walk to, and so their trip (IR.4e).</summary>
        public static LineRates Compute(LineTuning tuning, IncrementalEconomy economy,
            int hopperLevel, int beltLevel, int crusherLevel, int helperLevel, int terrain, double cleaned = 0d)
        {
            var rates = new LineRates
            {
                HopperRate = MachineRate(tuning, economy.Upgrade((int)LineUpgrade.Hopper), hopperLevel),
                BeltRate = MachineRate(tuning, economy.Upgrade((int)LineUpgrade.Belt), beltLevel),
                CrusherRate = MachineRate(tuning, economy.Upgrade((int)LineUpgrade.Crusher), crusherLevel),
                Helpers = Helpers(tuning, helperLevel),
                Load = Load(tuning, hopperLevel, beltLevel, crusherLevel),
            };

            rates.Bottleneck = LineUpgrade.Hopper;
            rates.Capacity = rates.HopperRate;
            if (rates.BeltRate < rates.Capacity)
            {
                rates.Capacity = rates.BeltRate;
                rates.Bottleneck = LineUpgrade.Belt;
            }

            if (rates.CrusherRate < rates.Capacity)
            {
                rates.Capacity = rates.CrusherRate;
                rates.Bottleneck = LineUpgrade.Crusher;
            }

            rates.Supply = Clamp(rates.Helpers * rates.Load / tuning.TripSeconds(cleaned));
            if (rates.Supply < rates.Capacity)
            {
                rates.Bottleneck = LineUpgrade.Helpers;
            }

            rates.ItemsPerSecond = Flow(rates, 1d);
            rates.ValuePerItem = ItemValue(tuning, crusherLevel, terrain);
            rates.MoneyPerSecond = Clamp(rates.ItemsPerSecond * rates.ValuePerItem);
            return rates;
        }

        /// <summary>Items per second through the line when the Bibopzis work at <paramref name="workFactor"/> of their speed.</summary>
        public static double Flow(in LineRates rates, double workFactor)
        {
            return Math.Min(rates.Capacity, Clamp(rates.Supply * Math.Max(0d, workFactor)));
        }

        /// <summary>Bibopzis working at a level of the upgrade.</summary>
        public static int Helpers(LineTuning tuning, int helperLevel)
        {
            return tuning.StartingHelpers + Math.Max(0, helperLevel);
        }

        /// <summary>Items in one Bibopzi's load: the base, grown by the sum of the machines' levels.</summary>
        public static double Load(LineTuning tuning, int hopperLevel, int beltLevel, int crusherLevel)
        {
            int levels = Math.Max(0, hopperLevel) + Math.Max(0, beltLevel) + Math.Max(0, crusherLevel);
            return Clamp(tuning.BaseLoad * (1d + tuning.LoadPerMachineLevel * levels));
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
