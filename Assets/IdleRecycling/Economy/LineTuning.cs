using System;
using JungleDegree.StudioKit.Incremental;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>The four upgrades, in the order of <see cref="LineTuning.CreateUpgrades"/>.</summary>
    public enum LineUpgrade
    {
        /// <summary>Hopper at the top of the line: items per second it takes in.</summary>
        Hopper = 0,
        /// <summary>Belt: how fast items travel, as items per second the belt carries.</summary>
        Belt = 1,
        /// <summary>Crusher: items per second it processes and the value of each pressed block.</summary>
        Crusher = 2,
        /// <summary>Studio helper robots (Bibopzis): one more per level carries junk from the ground to the funnel (D4).</summary>
        Helpers = 3,
    }

    /// <summary>
    /// Every number of the line's economy as data (decision T5, curve in docs/economia.md). The game reads it from
    /// a settings asset; the economy simulation (Tools/economy-sim) reads the same defaults, so the documented curve
    /// is the curve the game plays. Pure data, no state: levels and money live in the kit's IncrementalEconomy.
    /// </summary>
    [Serializable]
    public sealed class LineTuning
    {
        public const int UpgradeCount = 4;
        public const int MoneyCurrency = 0;
        public const int CurrencyCount = 1;

        [Header("Hopper: items per second")]
        [SerializeField] private double hopperBaseCost = 6d;
        [SerializeField] private double hopperCostGrowth = 1.22d;
        [SerializeField] private double hopperBaseRate = 3d;
        [SerializeField] private double hopperRatePerLevel = 0.9d;

        [Header("Belt: items per second carried")]
        [SerializeField] private double beltBaseCost = 10d;
        [SerializeField] private double beltCostGrowth = 1.23d;
        [SerializeField] private double beltBaseRate = 3.65d;
        [SerializeField] private double beltRatePerLevel = 0.96d;

        [Header("Crusher: items per second processed and value per item")]
        [SerializeField] private double crusherBaseCost = 15d;
        [SerializeField] private double crusherCostGrowth = 1.24d;
        [SerializeField] private double crusherBaseRate = 3.3d;
        [SerializeField] private double crusherRatePerLevel = 0.9d;
        [Tooltip("Value of one item at crusher level 0, before the terrain and tier multipliers.")]
        [SerializeField] private double baseItemValue = 1d;
        [Tooltip("Added to the item value multiplier per crusher level (1 + this × level).")]
        [SerializeField] private double valuePerCrusherLevel = 0.1d;

        [Header("Bibopzis: they carry the junk from the ground to the funnel (D4), one more per level")]
        [SerializeField] private double helperBaseCost = 30d;
        [SerializeField] private double helperCostGrowth = 2.4d;
        [Tooltip("Bibopzis working before any purchase.")]
        [SerializeField, Min(1)] private int startingHelpers = 1;
        [Tooltip("Most Bibopzis in all (the upgrade's last level is this minus the starting ones).")]
        [SerializeField, Min(1)] private int maxHelpers = 40;
        [Tooltip("Seconds of one round trip (walk to the junk, pick a load, carry it to the funnel, throw it in) to each area of "
                 + "the lot, in the order they are cleaned (the nearest first): the trips grow as the lot gets cleaner (IR.4e, T17).")]
        [SerializeField] private double[] tripSecondsByArea = { 7.8d, 9.5d, 15.1d, 16.3d, 17.5d, 19.9d, 23.7d, 26.4d };
        [Tooltip("Items in one load before any machine level.")]
        [SerializeField] private double baseLoad = 17d;
        [Tooltip("The load grows by this × the sum of the three machines' levels (a bigger line takes bigger loads).")]
        [SerializeField] private double loadPerMachineLevel = 0.15d;

        [Header("The villain's tantrum (D4, D13): a warning, a throw over the lot; gold for hiding, repairs and a buried machine for not")]
        [Tooltip("Seconds of calm between two tantrums (the first comes after one calm).")]
        [SerializeField] private double tantrumCalmSeconds = 80d;
        [Tooltip("Seconds of warning before the throw (the player can send the Bibopzis to cover).")]
        [SerializeField] private double tantrumWarningSeconds = 3.5d;
        [SerializeField] private double tantrumThrowSeconds = 2.5d;
        [Tooltip("One in this many Bibopzis out in the open is hit by a throw.")]
        [SerializeField, Min(1)] private int hitOneIn = 2;
        [Tooltip("A hit Bibopzi is dented and away being repaired for at least this many seconds...")]
        [SerializeField] private double repairMinSeconds = 30d;
        [Tooltip("...and at most this many (spread by its place and the tantrum's number); it comes back by itself.")]
        [SerializeField] private double repairMaxSeconds = 60d;
        [Tooltip("Bibopzis that always keep working, whatever the throw hits.")]
        [SerializeField, Min(1)] private int minWorkingHelpers = 1;
        [Tooltip("When nobody hid, one machine is buried for this many seconds (a tap digs it out)...")]
        [SerializeField] private double buriedSeconds = 20d;
        [Tooltip("...and takes this fraction of its items meanwhile.")]
        [SerializeField, Range(0f, 1f)] private double buriedRate = 0f;
        [Tooltip("When the Bibopzis hid, the thrown junk is gold: for this many seconds after the throw...")]
        [SerializeField] private double goldSeconds = 15d;
        [Tooltip("...every item sold is worth this many times as much.")]
        [SerializeField] private double goldValue = 2.5d;
        [Tooltip("After a throw, junk lies near the line for this many seconds...")]
        [SerializeField] private double nearSeconds = 15d;
        [Tooltip("...and a trip then takes this fraction of its time.")]
        [SerializeField, Range(0.1f, 1f)] private double nearTripFraction = 0.75d;

        [Header("Machine models: rates double at each marked level")]
        [Tooltip("Levels where a machine changes model (ascending).")]
        [SerializeField] private int[] tierLevels = { 10, 25, 50, 100, 150, 200, 300 };
        [SerializeField] private double tierRateMultiplier = 2d;
        [Tooltip("Value multiplier per crusher model change.")]
        [SerializeField] private double tierValueMultiplier = 1.25d;

        [Header("Terrains: items to clean and the value of each terrain's items")]
        [SerializeField] private double firstTerrainGoal = 24000d;
        [SerializeField] private double terrainGoalGrowth = 6d;
        [Tooltip("Each terrain's items are worth this many times the previous terrain's.")]
        [SerializeField] private double terrainValueGrowth = 1.5d;

        [Header("Offline and rewarded ads")]
        [SerializeField] private double offlineMaxSeconds = 2d * 3600d;
        [SerializeField, Range(0f, 1f)] private double offlineEfficiency = 0.25d;
        [SerializeField] private double offlineMinSeconds = 60d;
        [SerializeField] private double adMultiplier = 2d;
        [SerializeField] private double adSeconds = 120d;
        [Tooltip("Most boost time that can be stacked by watching again.")]
        [SerializeField] private double adMaxSeconds = 240d;
        [SerializeField] private double offlineAdMultiplier = 2d;
        [Tooltip("Most \"2× ganho\" ads offered in one UTC day (IR.6).")]
        [SerializeField, Min(1)] private int adDailyLimit = 20;
        [Tooltip("Seconds on the real clock from one \"2× ganho\" ad watched to the next offer (IR.6).")]
        [SerializeField] private double adSpacingSeconds = 300d;

        public double HopperBaseRate => hopperBaseRate;
        public double BeltBaseRate => beltBaseRate;
        public double CrusherBaseRate => crusherBaseRate;
        public double BaseItemValue => baseItemValue;
        public double ValuePerCrusherLevel => valuePerCrusherLevel;
        public int StartingHelpers => startingHelpers;
        public int MaxHelpers => maxHelpers;
        /// <summary>Areas of the lot, as many as trip times (the game's lot has the same count, checked by its tests).</summary>
        public int TripAreaCount => tripSecondsByArea.Length;

        /// <summary>The area the Bibopzis fetch from when <paramref name="cleaned"/> (0 to 1) of the lot is clean: the first one not clean yet.</summary>
        public int TripArea(double cleaned)
        {
            double share = double.IsNaN(cleaned) ? 0d : Math.Max(0d, Math.Min(1d, cleaned));
            return Math.Min(tripSecondsByArea.Length - 1, (int)(share * tripSecondsByArea.Length));
        }

        /// <summary>Seconds of one round trip when <paramref name="cleaned"/> (0 to 1) of the lot is clean.</summary>
        public double TripSeconds(double cleaned) => tripSecondsByArea[TripArea(cleaned)];

        /// <summary>The trip of area <paramref name="area"/> (in cleaning order).</summary>
        public double TripSecondsOfArea(int area) => tripSecondsByArea[area];
        public double BaseLoad => baseLoad;
        public double LoadPerMachineLevel => loadPerMachineLevel;
        public double TantrumCalmSeconds => tantrumCalmSeconds;
        public double TantrumWarningSeconds => tantrumWarningSeconds;
        public double TantrumThrowSeconds => tantrumThrowSeconds;
        public int HitOneIn => hitOneIn;
        public double RepairMinSeconds => repairMinSeconds;
        public double RepairMaxSeconds => repairMaxSeconds;
        public int MinWorkingHelpers => minWorkingHelpers;
        public double BuriedSeconds => buriedSeconds;
        public double BuriedRate => buriedRate;
        public double GoldSeconds => goldSeconds;
        public double GoldValue => goldValue;
        public double NearSeconds => nearSeconds;
        public double NearTripFraction => nearTripFraction;
        public double TierRateMultiplier => tierRateMultiplier;
        public double TierValueMultiplier => tierValueMultiplier;
        public double TerrainValueGrowth => terrainValueGrowth;
        public double OfflineAdMultiplier => offlineAdMultiplier;
        public int AdDailyLimit => adDailyLimit;
        public double AdSpacingSeconds => adSpacingSeconds;
        public int TierLevelCount => tierLevels.Length;
        public int TierLevel(int index) => tierLevels[index];

        /// <summary>The four upgrades as the kit's data, in <see cref="LineUpgrade"/> order (one allocation, at load).</summary>
        public UpgradeDefinition[] CreateUpgrades()
        {
            return new[]
            {
                new UpgradeDefinition(MoneyCurrency, hopperBaseCost, hopperCostGrowth, 0,
                    UpgradeEffectGrowth.Additive, hopperBaseRate, hopperRatePerLevel),
                new UpgradeDefinition(MoneyCurrency, beltBaseCost, beltCostGrowth, 0,
                    UpgradeEffectGrowth.Additive, beltBaseRate, beltRatePerLevel),
                new UpgradeDefinition(MoneyCurrency, crusherBaseCost, crusherCostGrowth, 0,
                    UpgradeEffectGrowth.Additive, crusherBaseRate, crusherRatePerLevel),
                new UpgradeDefinition(MoneyCurrency, helperBaseCost, helperCostGrowth, Math.Max(1, maxHelpers - startingHelpers),
                    UpgradeEffectGrowth.Additive, startingHelpers, 1d),
            };
        }

        public StageGoalCurve CreateTerrainGoals() => new StageGoalCurve(firstTerrainGoal, terrainGoalGrowth);

        public OfflineEarnings CreateOffline() => new OfflineEarnings(offlineMaxSeconds, offlineEfficiency, offlineMinSeconds);

        public TimedMultiplier CreateAdBoost() => new TimedMultiplier(adMultiplier, adSeconds, adMaxSeconds);

        /// <summary>The pacing of the "2× ganho" offer (daily limit and spacing), with nothing watched yet.</summary>
        public AdOffers CreateAdOffers() => new AdOffers(adDailyLimit, adSpacingSeconds);

        /// <summary>True when every number is usable; the game refuses to start the line otherwise.</summary>
        public bool IsValid(out string problem)
        {
            problem = null;
            UpgradeDefinition[] upgrades = CreateUpgrades();
            for (int i = 0; i < upgrades.Length; i++)
            {
                if (!upgrades[i].IsValid)
                {
                    problem = "upgrade " + (LineUpgrade)i + " is invalid";
                    return false;
                }
            }

            if (!(hopperBaseRate > 0d && beltBaseRate > 0d && crusherBaseRate > 0d && baseItemValue > 0d))
            {
                problem = "base rates and item value must be positive";
            }
            else if (!(hopperRatePerLevel >= 0d && beltRatePerLevel >= 0d && crusherRatePerLevel >= 0d
                         && valuePerCrusherLevel >= 0d && loadPerMachineLevel >= 0d))
            {
                problem = "per-level steps must not be negative";
            }
            else if (!(startingHelpers >= 1 && maxHelpers > startingHelpers && IsPositive(tripSecondsByArea) && baseLoad > 0d))
            {
                problem = "the Bibopzis need a start below their most, a trip time and a load";
            }
            else if (!(tantrumCalmSeconds > 0d && tantrumWarningSeconds > 0d && tantrumThrowSeconds > 0d && hitOneIn >= 1
                         && repairMinSeconds >= 0d && repairMaxSeconds >= repairMinSeconds && !double.IsInfinity(repairMaxSeconds)
                         && minWorkingHelpers >= 1 && minWorkingHelpers <= startingHelpers
                         && buriedSeconds >= 0d && !double.IsInfinity(buriedSeconds) && buriedRate >= 0d && buriedRate <= 1d
                         && goldSeconds >= 0d && !double.IsInfinity(goldSeconds) && goldValue >= 1d && !double.IsInfinity(goldValue)
                         && nearSeconds >= 0d && nearTripFraction > 0d && nearTripFraction <= 1d))
            {
                problem = "the tantrum's times and factors are invalid";
            }
            else if (!(tierRateMultiplier >= 1d && tierValueMultiplier >= 1d && terrainValueGrowth >= 1d))
            {
                problem = "multipliers must be at least 1";
            }
            else if (tierLevels == null || !IsAscendingPositive(tierLevels))
            {
                problem = "tier levels must be positive and ascending";
            }
            else if (!CreateTerrainGoals().IsValid || !CreateOffline().IsValid || !CreateAdBoost().IsValid
                     || !(offlineAdMultiplier >= 1d) || adDailyLimit < 1 || !(adSpacingSeconds >= 0d) || double.IsInfinity(adSpacingSeconds))
            {
                problem = "terrain, offline or ad settings are invalid";
            }

            return problem == null;
        }

        private static bool IsPositive(double[] values)
        {
            if (values == null || values.Length == 0)
            {
                return false;
            }

            foreach (double value in values)
            {
                if (!(value > 0d) || double.IsInfinity(value))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsAscendingPositive(int[] levels)
        {
            for (int i = 0; i < levels.Length; i++)
            {
                if (levels[i] <= 0 || (i > 0 && levels[i] <= levels[i - 1]))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
