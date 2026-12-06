using System;
using JungleDegree.StudioKit.Incremental;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>The four upgrades, in the order of <see cref="LineTuning.CreateUpgrades"/>.</summary>
    public enum LineUpgrade
    {
        /// <summary>Hopper at the top of the line: items per second that fall in.</summary>
        Hopper = 0,
        /// <summary>Belt: how fast items travel, as items per second the belt carries.</summary>
        Belt = 1,
        /// <summary>Crusher: items per second it processes and the value of each pressed block.</summary>
        Crusher = 2,
        /// <summary>Studio helper robots: each one works at the bottleneck and speeds the whole line.</summary>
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
        [SerializeField] private double hopperBaseRate = 1d;
        [SerializeField] private double hopperRatePerLevel = 0.3d;

        [Header("Belt: items per second carried")]
        [SerializeField] private double beltBaseCost = 10d;
        [SerializeField] private double beltCostGrowth = 1.23d;
        [SerializeField] private double beltBaseRate = 1.2d;
        [SerializeField] private double beltRatePerLevel = 0.32d;

        [Header("Crusher: items per second processed and value per item")]
        [SerializeField] private double crusherBaseCost = 15d;
        [SerializeField] private double crusherCostGrowth = 1.24d;
        [SerializeField] private double crusherBaseRate = 1.1d;
        [SerializeField] private double crusherRatePerLevel = 0.3d;
        [Tooltip("Value of one item at crusher level 0, before the terrain and tier multipliers.")]
        [SerializeField] private double baseItemValue = 1d;
        [Tooltip("Added to the item value multiplier per crusher level (1 + this × level).")]
        [SerializeField] private double valuePerCrusherLevel = 0.1d;

        [Header("Helpers: one robot per level, each a throughput bonus")]
        [SerializeField] private double helperBaseCost = 150d;
        [SerializeField] private double helperCostGrowth = 3.2d;
        [SerializeField, Min(1)] private int maxHelpers = 8;
        [Tooltip("Each helper multiplies the line's throughput by (1 + this × helpers).")]
        [SerializeField] private double throughputPerHelper = 0.25d;

        [Header("Machine models: rates double at each marked level")]
        [Tooltip("Levels where a machine changes model (ascending).")]
        [SerializeField] private int[] tierLevels = { 10, 25, 50, 100, 150, 200, 300 };
        [SerializeField] private double tierRateMultiplier = 2d;
        [Tooltip("Value multiplier per crusher model change.")]
        [SerializeField] private double tierValueMultiplier = 1.25d;

        [Header("Terrains: items to clean and the value of each terrain's items")]
        [SerializeField] private double firstTerrainGoal = 5000d;
        [SerializeField] private double terrainGoalGrowth = 14d;
        [Tooltip("Each terrain's items are worth this many times the previous terrain's.")]
        [SerializeField] private double terrainValueGrowth = 2d;

        [Header("Offline and rewarded ads")]
        [SerializeField] private double offlineMaxSeconds = 2d * 3600d;
        [SerializeField, Range(0f, 1f)] private double offlineEfficiency = 0.25d;
        [SerializeField] private double offlineMinSeconds = 60d;
        [SerializeField] private double adMultiplier = 2d;
        [SerializeField] private double adSeconds = 120d;
        [Tooltip("Most boost time that can be stacked by watching again.")]
        [SerializeField] private double adMaxSeconds = 240d;
        [SerializeField] private double offlineAdMultiplier = 2d;

        public double HopperBaseRate => hopperBaseRate;
        public double BeltBaseRate => beltBaseRate;
        public double CrusherBaseRate => crusherBaseRate;
        public double BaseItemValue => baseItemValue;
        public double ValuePerCrusherLevel => valuePerCrusherLevel;
        public int MaxHelpers => maxHelpers;
        public double ThroughputPerHelper => throughputPerHelper;
        public double TierRateMultiplier => tierRateMultiplier;
        public double TierValueMultiplier => tierValueMultiplier;
        public double TerrainValueGrowth => terrainValueGrowth;
        public double OfflineAdMultiplier => offlineAdMultiplier;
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
                new UpgradeDefinition(MoneyCurrency, helperBaseCost, helperCostGrowth, maxHelpers,
                    UpgradeEffectGrowth.Additive, 0d, 1d),
            };
        }

        public StageGoalCurve CreateTerrainGoals() => new StageGoalCurve(firstTerrainGoal, terrainGoalGrowth);

        public OfflineEarnings CreateOffline() => new OfflineEarnings(offlineMaxSeconds, offlineEfficiency, offlineMinSeconds);

        public TimedMultiplier CreateAdBoost() => new TimedMultiplier(adMultiplier, adSeconds, adMaxSeconds);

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
                         && valuePerCrusherLevel >= 0d && throughputPerHelper >= 0d))
            {
                problem = "per-level steps must not be negative";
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
                     || !(offlineAdMultiplier >= 1d))
            {
                problem = "terrain, offline or ad settings are invalid";
            }

            return problem == null;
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
