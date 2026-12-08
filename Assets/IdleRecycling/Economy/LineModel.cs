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
    /// of them, the crusher sets the value of each item and the world's visit (D18, <see cref="WorldRun"/>) multiplies it. Machine models change at the
    /// tier levels and double their rate. No state and no allocation: the game calls it when the economy's Revision changes.
    /// The tantrum's effect on the Bibopzis (<see cref="LineCrew.WorkFactor"/>) multiplies the supply on top of this.
    /// </summary>
    public static class LineModel
    {
        public static LineRates Compute(LineTuning tuning, IncrementalEconomy economy, in WorldRun run, double cleaned = 0d)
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
                run, cleaned);
        }

        /// <summary>The rates at explicit levels (used to preview a purchase without buying it), with <paramref name="cleaned"/>
        /// (0 to 1) of the terrain clean: it picks the area the Bibopzis walk to, and so their trip (IR.4e).</summary>
        public static LineRates Compute(LineTuning tuning, IncrementalEconomy economy,
            int hopperLevel, int beltLevel, int crusherLevel, int helperLevel, in WorldRun run, double cleaned = 0d)
        {
            var rates = new LineRates
            {
                HopperRate = MachineRate(tuning, economy.Upgrade((int)LineUpgrade.Hopper), hopperLevel),
                BeltRate = MachineRate(tuning, economy.Upgrade((int)LineUpgrade.Belt), beltLevel),
                CrusherRate = MachineRate(tuning, economy.Upgrade((int)LineUpgrade.Crusher), crusherLevel),
                Helpers = Helpers(tuning, helperLevel, run.ExtraHelpers),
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

            rates.Supply = Clamp(rates.Helpers * rates.Load / (tuning.TripSeconds(cleaned) * run.TripScale));
            if (rates.Supply < rates.Capacity)
            {
                rates.Bottleneck = LineUpgrade.Helpers;
            }

            rates.ItemsPerSecond = Flow(rates, 1d);
            rates.ValuePerItem = ItemValue(tuning, crusherLevel, run.ValueMultiplier);
            rates.MoneyPerSecond = Clamp(rates.ItemsPerSecond * rates.ValuePerItem);
            return rates;
        }

        /// <summary>Items per second through the line when the Bibopzis work at <paramref name="workFactor"/> of their speed.</summary>
        public static double Flow(in LineRates rates, double workFactor) => Flow(rates, workFactor, rates.Capacity);

        /// <summary>The same with the machines taking <paramref name="capacity"/> items a second (a buried machine, D13).</summary>
        public static double Flow(in LineRates rates, double workFactor, double capacity)
        {
            return Math.Min(Clamp(capacity), Clamp(rates.Supply * Math.Max(0d, workFactor)));
        }

        /// <summary>
        /// Money a second one more level of <paramref name="upgrade"/> adds now (decision D12: the "+12/s" on its button), at
        /// full speed and calm, at the current levels, terrain and area; 0 when it is maxed or helps nothing now (a machine
        /// above the slowest one while the machines hold the line).
        /// </summary>
        public static double Gain(LineTuning tuning, IncrementalEconomy economy, LineUpgrade upgrade, in WorldRun run, double cleaned = 0d)
        {
            if (tuning == null || economy == null)
            {
                throw new ArgumentNullException(tuning == null ? nameof(tuning) : nameof(economy));
            }

            int index = (int)upgrade;
            if (economy.IsMaxed(index))
            {
                return 0d;
            }

            int hopper = economy.Level((int)LineUpgrade.Hopper);
            int belt = economy.Level((int)LineUpgrade.Belt);
            int crusher = economy.Level((int)LineUpgrade.Crusher);
            int helpers = economy.Level((int)LineUpgrade.Helpers);
            LineRates now = Compute(tuning, economy, hopper, belt, crusher, helpers, run, cleaned);
            LineRates next = Compute(tuning, economy,
                hopper + (upgrade == LineUpgrade.Hopper ? 1 : 0), belt + (upgrade == LineUpgrade.Belt ? 1 : 0),
                crusher + (upgrade == LineUpgrade.Crusher ? 1 : 0), helpers + (upgrade == LineUpgrade.Helpers ? 1 : 0), run, cleaned);
            return Clamp(next.MoneyPerSecond - now.MoneyPerSecond);
        }

        /// <summary>
        /// True when a gain of <paramref name="gain"/> on <paramref name="moneyPerSecond"/> is too small to tell (D12: the
        /// button says "não ajuda agora"): under <see cref="HelpsNothingShare"/> of the money a second (a tie of two machines, which the numbers keep from happening), or under <see cref="SmallestGain"/>.
        /// </summary>
        public static bool HelpsNothing(double gain, double moneyPerSecond) => !(gain > HelpsNothingShare * moneyPerSecond) || !(gain >= SmallestGain);

        /// <summary>The smallest gain a button shows ("+0,01/s"); below it the button says "não ajuda agora" (D12).</summary>
        public const double SmallestGain = 0.01d;

        /// <summary>A gain below this share of the money a second "não ajuda agora" (D12).</summary>
        public const double HelpsNothingShare = 1e-6d;

        /// <summary>Bibopzis working at a level of the upgrade, with the seed shop's <paramref name="extra"/> ones from the start (D18).</summary>
        public static int Helpers(LineTuning tuning, int helperLevel, int extra = 0)
        {
            return tuning.StartingHelpers + Math.Max(0, extra) + Math.Max(0, helperLevel);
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

        /// <summary>Money of one sold item at a crusher level, times the visit's <paramref name="valueMultiplier"/> (<see cref="WorldRun.ValueMultiplier"/>).</summary>
        public static double ItemValue(LineTuning tuning, int crusherLevel, double valueMultiplier)
        {
            crusherLevel = Math.Max(0, crusherLevel);
            double value = tuning.BaseItemValue
                * (1d + tuning.ValuePerCrusherLevel * crusherLevel)
                * Math.Pow(tuning.TierValueMultiplier, Tier(tuning, crusherLevel))
                * Math.Max(0d, valueMultiplier);
            return Clamp(value);
        }

        private static double Clamp(double value)
        {
            return double.IsNaN(value) ? 0d : Math.Min(double.MaxValue, Math.Max(0d, value));
        }
    }
}
