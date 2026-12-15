using System;
using JungleDegree.StudioKit.Incremental;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>The upgrades, in the order of <see cref="LineTuning.CreateUpgrades"/> and of the kit's save: new ones go at the end.</summary>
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
        /// <summary>
        /// The world's own machine (D18: the Praia's washer, the Ferro-velho's magnet): each level makes every item worth more
        /// (the magnet also lets the line take more, IR.5c) and its model changes at the tier levels; a world without one
        /// (<see cref="WorldMachineKind.None"/>) does not sell it.
        /// </summary>
        WorldMachine = 4,
        /// <summary>
        /// The press (D22), in every world: each level compacts more, so the sold bale is worth more; its model changes at the
        /// tier levels. It never limits what the line takes.
        /// </summary>
        Press = 5,
    }

    /// <summary>The machine a world adds to the line (D18), as data per world (<see cref="LineTuning.WorldMachineOf"/>).</summary>
    public enum WorldMachineKind
    {
        None = 0,
        /// <summary>The Praia's washer: the washed item is worth more (IR.5b).</summary>
        Washer = 1,
        /// <summary>The Ferro-velho's magnet separator (IR.5c): it takes the metal out before the crusher, so the machines take
        /// more (<see cref="LineTuning.MagnetLiftStep"/>) and the metal sold apart pays a bonus (<see cref="LineTuning.MagnetValueStep"/>).</summary>
        Magnet = 2,
    }

    /// <summary>How a world's villain throws its tantrum (D14, D18): the same rule and reward, its own look.</summary>
    public enum TantrumKind
    {
        /// <summary>The Montão throws junk over the lot.</summary>
        Throw = 0,
        /// <summary>The Praia's boss sends a wave of junk across the sand and soaks a machine (IR.5b).</summary>
        Wave = 1,
        /// <summary>The Ferro-velho's boss sends big scrap rolling across the field and dents a machine (IR.5c).</summary>
        Roll = 2,
    }

    /// <summary>
    /// Every number of the line's economy as data (decision T5, curve in docs/economia.md). The game reads it from
    /// a settings asset; the economy simulation (Tools/economy-sim) reads the same defaults, so the documented curve
    /// is the curve the game plays. Pure data, no state: levels and money live in the kit's IncrementalEconomy.
    /// </summary>
    [Serializable]
    public sealed class LineTuning
    {
        public const int UpgradeCount = 6;

        /// <summary>The upgrades of a save written before the world's machine (IR.5b): the kit's codec loads the newer ones at 0.</summary>
        public const int LegacyUpgradeCount = 4;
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
        [Tooltip("The helpers' upgrade goes this far, counted as Bibopzis (the upgrade's last level is this minus the starting ones): "
                 + "past the crew's most (maxCrew) a level buys the crew's gear instead of a Bibopzi (D19).")]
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
        [Tooltip("The repair minigame (D22): how many bar lengths the marker runs a second (there and back).")]
        [SerializeField] private double repairMarkerSpeed = 1.2d;
        [Tooltip("The green zone's width at the first hit, as a share of the bar...")]
        [SerializeField, Range(0.05f, 1f)] private double repairZone = 0.3d;
        [Tooltip("...and how much narrower it gets with every hit.")]
        [SerializeField] private double repairZoneShrink = 0.055d;
        [Tooltip("Hits that clear the machine.")]
        [SerializeField, Min(1)] private int repairHits = 3;
        [Tooltip("Seconds the bar blinks after a miss (taps wait: mashing does not pay).")]
        [SerializeField] private double repairMissSeconds = 0.3d;
        [Tooltip("Every hit but the last pays these seconds of the line's money...")]
        [SerializeField] private double repairHitMoneySeconds = 0.5d;
        [Tooltip("...and the last one, which clears the machine, these.")]
        [SerializeField] private double repairBonusSeconds = 3d;
        [Tooltip("Seconds the scripted players (simulation, autoplay) take to read the bar before they aim at each hit.")]
        [SerializeField] private double repairPlayerHitSeconds = 0.8d;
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

        [Header("Worlds (D18): each one starts the factory anew; items to clean, value, trips and seeds of each, in order")]
        [Tooltip("Items to clean in each world on its first visit (Lixão, Praia, Ferro-velho).")]
        [SerializeField] private double[] worldGoals = { 24000d, 900000d, 5500000d };
        [Tooltip("Each world's items are worth this many times a Lixão item (before the cycle, the seeds and the shop).")]
        [SerializeField] private double[] worldValues = { 1d, 3d, 9d };
        [Tooltip("Each world's trips take this many times the Lixão's (its own map sets it; 1 while it reuses the Lixão's).")]
        [SerializeField] private double[] worldTripScales = { 1d, 1d, 1d };
        [Tooltip("Seeds the player takes from each world when it becomes a park, on its first visit.")]
        [SerializeField] private double[] worldSeeds = { 10d, 30d, 80d };
        [Tooltip("Each world's own machine (D18): none in the Lixão, the Praia's washer, the Ferro-velho's magnet (IR.5c).")]
        [SerializeField] private WorldMachineKind[] worldMachines = { WorldMachineKind.None, WorldMachineKind.Washer, WorldMachineKind.Magnet };
        [Tooltip("How each world's villain throws its tantrum (D14): the Montão throws, the Praia's boss sends a wave, the Ferro-velho's rolls scrap.")]
        [SerializeField] private TantrumKind[] worldTantrums = { TantrumKind.Throw, TantrumKind.Wave, TantrumKind.Roll };
        [Tooltip("Minutes of active play each world is made for (D18: ~15, ~45, ~2 h): the record's bands are shares of it.")]
        [SerializeField] private double[] worldTargetMinutes = { 15d, 45d, 120d };
        [Tooltip("Layers of each world's pile of junk (D26 C, IR.13): the goal cut in equal parts, cleaned from the top of the pile down.")]
        [SerializeField] private int[] worldLayers = { 8, 16, 24 };
        [Tooltip("Layers of the pile one piece of a world's painting takes (IR.15b): the Lixão 1, the Praia 2, the Ferro-velho 3. A painting has PaintingCatalog.PiecesPerPainting pieces, so the world's layers are the pieces times this.")]
        [SerializeField] private int[] paintingLayersPerPiece = { 1, 2, 3 };

        [Header("The world's machine (D18): each level makes every item worth more")]
        [SerializeField] private double worldMachineBaseCost = 600d;
        [SerializeField] private double worldMachineCostGrowth = 1.3d;
        [Tooltip("Added to the item value multiplier per level of the world's machine (1 + this × level), times the tiers' value step.")]
        [SerializeField] private double worldMachineValueStep = 0.08d;
        [Tooltip("The magnet (IR.5c): added to the item value multiplier per level instead of the washer's step (the metal sold apart).")]
        [SerializeField] private double magnetValueStep = 0.04d;
        [Tooltip("The magnet (IR.5c): the machines take 1 + this × (level - magnetLiftFrom) times more items (no tier step), for the wall of levels 50-100 (T23).")]
        [SerializeField] private double magnetLiftStep = 0.06d;
        [Tooltip("The magnet's level from which it lifts the machines: a big magnet catches the metal, a small one only sorts it (so the world's start stays the cycle's).")]
        [SerializeField, Min(0)] private int magnetLiftFrom = 25;

        [Header("The press (D22): each level compacts more, so every item sold is worth more")]
        [SerializeField] private double pressBaseCost = 600d;
        [SerializeField] private double pressCostGrowth = 1.32d;
        [Tooltip("Added to the item value multiplier per level of the press (1 + this × level), times the tiers' value step.")]
        [SerializeField] private double pressValueStep = 0.05d;
        [Tooltip("Value multiplier per press model change.")]
        [SerializeField] private double pressTierValueMultiplier = 1.1d;

        [Header("The worlds' menu (D19 item 2): replaying a world, records")]
        [Tooltip("A world played again (not the next one of the loop) pays this share of its seeds.")]
        [SerializeField, Range(0f, 1f)] private double replaySeedShare = 0.5d;
        [Tooltip("The record's bands, as shares of the world's target minutes (descending): finishing under a band not reached before pays a bonus once.")]
        [SerializeField] private double[] recordBands = { 1.5d, 1d, 0.75d, 0.5d };
        [Tooltip("Each new band reached pays this share of the world's first-visit seeds (at least 1).")]
        [SerializeField] private double recordBandSeedShare = 0.25d;

        [Header("The cycle (D18): after the last world the worlds come back, harder and paying more seeds")]
        [SerializeField] private double cycleGoalGrowth = 20d;
        [SerializeField] private double cycleValueGrowth = 28d;
        [SerializeField] private double cycleSeedGrowth = 2.5d;

        [Header("Seeds (D18): money for ever, and the seed shop")]
        [Tooltip("Every seed ever earned adds this to the money multiplier (0.02 = +2%), for ever: spending them keeps it.")]
        [SerializeField] private double moneyPerSeed = 0.02d;
        [Tooltip("The park's ad multiplies the seeds of that park by this.")]
        [SerializeField] private double seedAdMultiplier = 2d;
        [Tooltip("Shop: one more Bibopzi from the start of every world, per level.")]
        [SerializeField] private double extraHelperBaseCost = 4d;
        [SerializeField] private double extraHelperCostGrowth = 3d;
        [SerializeField, Min(1)] private int extraHelperMax = 4;
        [Tooltip("Shop: the money multiplier, +this per level.")]
        [SerializeField] private double shopMultiplierStep = 0.25d;
        [SerializeField] private double shopMultiplierBaseCost = 6d;
        [SerializeField] private double shopMultiplierCostGrowth = 1.6d;
        [Tooltip("Shop: the Bibopzis' work hats of the kit (K.27), one more per level in the catalogue's order, for looks only (IR.5b).")]
        [SerializeField] private double hatBaseCost = 6d;
        [SerializeField] private double hatCostGrowth = 1.5d;
        [SerializeField, Min(1)] private int hatCount = 4;

        [Header("The crew (D19): at most this many Bibopzis on a map, then the Bibopzis' gear")]
        [Tooltip("Most Bibopzis on a map, all of them on the screen; the helpers' levels past it buy a backpack and shoes, in turn.")]
        [SerializeField, Min(1)] private int maxCrew = 8;
        [Tooltip("Each backpack level adds this to every Bibopzi's load (0.125 = +12.5%: the ninth Bibopzi's worth, D19).")]
        [SerializeField] private double backpackStep = 0.125d;
        [Tooltip("Each shoes level adds this to every Bibopzi's pace (trips this much more often).")]
        [SerializeField] private double shoesStep = 0.125d;

        [Header("Special Bibopzis (D19): bought once with seeds, in the crew from the start of every world, one place of the crew each")]
        [Tooltip("Seeds of the runner, the carrier and the tough one, in that order.")]
        [SerializeField] private double[] specialCosts = { 12d, 20d, 30d };
        [Tooltip("The runner's pace over a Bibopzi's (1.3 = +30%).")]
        [SerializeField] private double runnerPace = 1.3d;
        [Tooltip("The carrier's load over a Bibopzi's.")]
        [SerializeField] private double carrierLoad = 2d;
        [Tooltip("The tough one's repair time over a Bibopzi's (0.5 = back in half the time).")]
        [SerializeField, Range(0.05f, 1f)] private double toughRepair = 0.5d;
        [Tooltip("Seeds of each paint of the machines (looks only), besides the machines' own one that every player has.")]
        [SerializeField] private double[] paintCosts = { 8d, 12d, 18d, 25d };

        [Header("Missions (D19): one at a time on a thin strip, each the next of a chain")]
        [Tooltip("What each mission asks, in order (MissionKind).")]
        [SerializeField] private MissionKind[] missionKinds =
        {
            MissionKind.Buy, MissionKind.Buy, MissionKind.Buy, MissionKind.Buy, MissionKind.ModelChange, MissionKind.CleanArea,
            MissionKind.Buy, MissionKind.Find, MissionKind.Protect, MissionKind.Deflect, MissionKind.Buy, MissionKind.CleanArea,
            MissionKind.ModelChange, MissionKind.Buy,
        };
        [Tooltip("The upgrade a Buy mission names (LineUpgrade; -1 = any machine); unused by the other kinds.")]
        [SerializeField] private int[] missionArgs = { 0, 1, 2, 3, -1, -1, -1, -1, -1, -1, 3, -1, -1, -1 };
        [Tooltip("How many of it each mission asks.")]
        [SerializeField] private double[] missionTargets = { 2d, 2d, 1d, 1d, 1d, 1d, 8d, 1d, 1d, 3d, 2d, 2d, 2d, 20d };
        [Tooltip("After the last mission the chain goes on from this one...")]
        [SerializeField, Min(0)] private int missionRepeatFrom = 4;
        [Tooltip("...asking this much more each time round (1 + this × round).")]
        [SerializeField] private double missionRoundGrowth = 0.5d;
        [Tooltip("A mission pays this many seconds of the calm line's money...")]
        [SerializeField] private double missionRewardSeconds = 12d;
        [Tooltip("...and at least this much money.")]
        [SerializeField] private double missionMinReward = 12d;
        [Tooltip("Every this many missions, the reward is seeds instead (moderately, D19).")]
        [SerializeField, Min(1)] private int missionSeedEvery = 4;
        [SerializeField] private double missionSeeds = 1d;

        [Header("Finds (D19): a rare shiny piece on the belt or the lot; a tap gives money or a short 2× (never seeds)")]
        [Tooltip("Seconds between two finds: from this...")]
        [SerializeField] private double findMinSeconds = 45d;
        [Tooltip("...to this, spread with no randomness.")]
        [SerializeField] private double findMaxSeconds = 90d;
        [Tooltip("Seconds a find stays to be tapped.")]
        [SerializeField] private double findShownSeconds = 10d;
        [Tooltip("A find of money pays this many seconds of the calm line's money.")]
        [SerializeField] private double findMoneySeconds = 15d;
        [Tooltip("Every this many finds, the find is a short boost instead.")]
        [SerializeField, Min(1)] private int findBoostEvery = 3;
        [SerializeField] private double findBoostMultiplier = 2d;
        [SerializeField] private double findBoostSeconds = 20d;

        [Header("The tantrum, actively (D19): a tap on junk in the air knocks it aside for coins")]
        [Tooltip("Pieces a throw sends (the most a player can knock aside in one tantrum).")]
        [SerializeField, Min(1)] private int deflectsPerThrow = 8;
        [Tooltip("A piece knocked aside pays this many seconds of the calm line's money.")]
        [SerializeField] private double deflectMoneySeconds = 1.5d;
        [Tooltip("A new world's first tantrum waits for a win (an area clean or a machine's new model), then this many seconds of calm (D19).")]
        [SerializeField] private double firstTantrumAfterWin = 25d;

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
        public double RepairMarkerSpeed => repairMarkerSpeed;
        public double RepairZone => repairZone;
        public double RepairZoneShrink => repairZoneShrink;
        public int RepairHits => repairHits;
        public double RepairMissSeconds => repairMissSeconds;
        public double RepairHitMoneySeconds => repairHitMoneySeconds;
        public double RepairBonusSeconds => repairBonusSeconds;
        public double RepairPlayerHitSeconds => repairPlayerHitSeconds;
        public double GoldSeconds => goldSeconds;
        public double GoldValue => goldValue;
        public double NearSeconds => nearSeconds;
        public double NearTripFraction => nearTripFraction;
        public double TierRateMultiplier => tierRateMultiplier;
        public double TierValueMultiplier => tierValueMultiplier;

        /// <summary>The worlds of the game as data (the game shows the ones whose art is ready, D18).</summary>
        public int WorldCount => worldGoals.Length;

        /// <summary>Layers of the pile of <paramref name="world"/> (see <see cref="PileLayers"/>).</summary>
        public int WorldLayers(int world) => worldLayers[world];

        /// <summary>Layers of the pile a piece of the painting of <paramref name="world"/> takes (IR.15b).</summary>
        public int PaintingLayersPerPiece(int world) => paintingLayersPerPiece[world];
        public double MoneyPerSeed => moneyPerSeed;
        public double SeedAdMultiplier => seedAdMultiplier;
        public double ShopMultiplierStep => shopMultiplierStep;

        /// <summary>Items to clean in <paramref name="world"/> on visit <paramref name="cycle"/> (0 = the first).</summary>
        public double WorldGoal(int world, int cycle) => Math.Ceiling(Grown(worldGoals[world], cycleGoalGrowth, cycle));

        /// <summary>How many times a Lixão item on the first visit an item of <paramref name="world"/> is worth on visit <paramref name="cycle"/>.</summary>
        public double WorldValue(int world, int cycle) => Grown(worldValues[world], cycleValueGrowth, cycle);

        public double WorldTripScale(int world) => worldTripScales[world];

        /// <summary>The machine <paramref name="world"/> adds to the line (none past the data).</summary>
        public WorldMachineKind WorldMachineOf(int world) =>
            worldMachines != null && world >= 0 && world < worldMachines.Length ? worldMachines[world] : WorldMachineKind.None;

        /// <summary>How <paramref name="world"/>'s villain throws its tantrum.</summary>
        public TantrumKind TantrumOf(int world) =>
            worldTantrums != null && world >= 0 && world < worldTantrums.Length ? worldTantrums[world] : TantrumKind.Throw;

        public double PressValueStep => pressValueStep;
        public double PressTierValueMultiplier => pressTierValueMultiplier;
        public double WorldMachineValueStep => worldMachineValueStep;
        public double MagnetValueStep => magnetValueStep;
        public double MagnetLiftStep => magnetLiftStep;
        public int MagnetLiftFrom => magnetLiftFrom;

        /// <summary>The value step of the machine of <paramref name="kind"/> (the washer's, or the magnet's).</summary>
        public double MachineValueStep(WorldMachineKind kind) => kind == WorldMachineKind.Magnet ? magnetValueStep : worldMachineValueStep;

        /// <summary>The share more items the machines take per level of the machine of <paramref name="kind"/> (only the magnet's).</summary>
        public double MachineLiftStep(WorldMachineKind kind) => kind == WorldMachineKind.Magnet ? magnetLiftStep : 0d;

        /// <summary>The level of the machine of <paramref name="kind"/> from which it lifts the machines.</summary>
        public int MachineLiftFrom(WorldMachineKind kind) => kind == WorldMachineKind.Magnet ? magnetLiftFrom : 0;
        public double ReplaySeedShare => replaySeedShare;
        public int RecordBandCount => recordBands?.Length ?? 0;

        /// <summary>Active seconds under which a visit of <paramref name="world"/> reaches record band <paramref name="band"/>.</summary>
        public double RecordBandSeconds(int world, int band) => worldTargetMinutes[world] * 60d * recordBands[band];

        /// <summary>Seeds one new record band of <paramref name="world"/> pays (at least 1).</summary>
        public double RecordBandSeeds(int world) => Math.Max(1d, Math.Round(worldSeeds[world] * recordBandSeedShare));

        /// <summary>Hats on sale (the kit's work hats, K.27).</summary>
        public int HatCount => hatCount;

        /// <summary>Seeds taken from <paramref name="world"/> when it becomes a park on visit <paramref name="cycle"/> (before the ad).</summary>
        public double WorldSeeds(int world, int cycle) => Math.Round(Grown(worldSeeds[world], cycleSeedGrowth, cycle));

        private static double Grown(double first, double growth, int cycle)
        {
            double value = first * Math.Pow(growth, Math.Max(0, cycle));
            return double.IsNaN(value) ? 0d : Math.Min(double.MaxValue, value);
        }

        /// <summary>
        /// The seed shop as the kit's data, in <see cref="SeedItem"/> order, paid in seeds (one allocation, at load): the extra
        /// Bibopzi, the multiplier, the hats, the three special Bibopzis (one level each) and the paints (one level each).
        /// </summary>
        public UpgradeDefinition[] CreateSeedShop()
        {
            var items = new UpgradeDefinition[SeedShopCount];
            items[(int)SeedItem.ExtraHelper] = new UpgradeDefinition(WorldLoop.SeedCurrency, extraHelperBaseCost, extraHelperCostGrowth,
                extraHelperMax, UpgradeEffectGrowth.Additive, 0d, 1d);
            items[(int)SeedItem.Multiplier] = new UpgradeDefinition(WorldLoop.SeedCurrency, shopMultiplierBaseCost, shopMultiplierCostGrowth, 0,
                UpgradeEffectGrowth.Additive, 1d, shopMultiplierStep);
            items[(int)SeedItem.Hat] = new UpgradeDefinition(WorldLoop.SeedCurrency, hatBaseCost, hatCostGrowth, hatCount,
                UpgradeEffectGrowth.Additive, 0d, 1d);
            for (int i = 0; i < SpecialCount; i++)
            {
                items[(int)SeedItem.Runner + i] = Once(specialCosts[i]);
            }

            for (int i = 0; i < PaintCount; i++)
            {
                items[(int)SeedItem.FirstPaint + i] = Once(paintCosts[i]);
            }

            return items;
        }

        private static UpgradeDefinition Once(double cost) =>
            new UpgradeDefinition(WorldLoop.SeedCurrency, cost, 1d, 1, UpgradeEffectGrowth.Additive, 0d, 1d);

        /// <summary>The seed shop's items: the three of D18, the specials and the paints (D19).</summary>
        public int SeedShopCount => (int)SeedItem.FirstPaint + PaintCount;

        /// <summary>The special Bibopzis (runner, carrier, tough).</summary>
        public const int SpecialCount = 3;

        /// <summary>Paints of the machines on sale (the machines' own one is free and not counted).</summary>
        public int PaintCount => paintCosts?.Length ?? 0;

        public int MaxCrew => maxCrew;
        public double BackpackStep => backpackStep;
        public double ShoesStep => shoesStep;
        public double RunnerPace => runnerPace;
        public double CarrierLoad => carrierLoad;
        public double ToughRepair => toughRepair;

        public int MissionCount => missionKinds?.Length ?? 0;
        public MissionKind MissionKindAt(int index) => missionKinds[index];
        public int MissionArgAt(int index) => missionArgs[index];
        public double MissionTargetAt(int index) => missionTargets[index];
        public int MissionRepeatFrom => missionRepeatFrom;
        public double MissionRoundGrowth => missionRoundGrowth;
        public double MissionRewardSeconds => missionRewardSeconds;
        public double MissionMinReward => missionMinReward;
        public int MissionSeedEvery => missionSeedEvery;
        public double MissionSeeds => missionSeeds;

        public double FindMinSeconds => findMinSeconds;
        public double FindMaxSeconds => findMaxSeconds;
        public double FindShownSeconds => findShownSeconds;
        public double FindMoneySeconds => findMoneySeconds;
        public int FindBoostEvery => findBoostEvery;
        public double FindBoostMultiplier => findBoostMultiplier;

        /// <summary>The short boost a find gives (its multiplier and seconds; one at a time, never stacked).</summary>
        public TimedMultiplier CreateFindBoost() => new TimedMultiplier(findBoostMultiplier, findBoostSeconds, findBoostSeconds);

        public int DeflectsPerThrow => deflectsPerThrow;
        public double DeflectMoneySeconds => deflectMoneySeconds;
        public double FirstTantrumAfterWin => firstTantrumAfterWin;
        public double OfflineAdMultiplier => offlineAdMultiplier;
        public int AdDailyLimit => adDailyLimit;
        public double AdSpacingSeconds => adSpacingSeconds;
        public int TierLevelCount => tierLevels.Length;
        public int TierLevel(int index) => tierLevels[index];

        /// <summary>The upgrades as the kit's data, in <see cref="LineUpgrade"/> order (one allocation, at load).</summary>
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
                new UpgradeDefinition(MoneyCurrency, worldMachineBaseCost, worldMachineCostGrowth, 0,
                    UpgradeEffectGrowth.Additive, 1d, worldMachineValueStep),
                new UpgradeDefinition(MoneyCurrency, pressBaseCost, pressCostGrowth, 0,
                    UpgradeEffectGrowth.Additive, 1d, pressValueStep),
            };
        }

        /// <summary>The cleaning of one visit to a world: its goal as the kit's stage (one stage per visit, D18).</summary>
        public StageGoalCurve CreateWorldGoal(int world, int cycle) => new StageGoalCurve(WorldGoal(world, cycle), 1d);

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
            else if (!(repairMarkerSpeed > 0d && !double.IsInfinity(repairMarkerSpeed) && repairHits >= 1 && repairZone <= 1d
                         && repairZoneShrink >= 0d && repairZone - repairZoneShrink * (repairHits - 1) > 0d
                         && IsFiniteAtLeast(repairMissSeconds, 0d) && IsFiniteAtLeast(repairHitMoneySeconds, 0d)
                         && IsFiniteAtLeast(repairBonusSeconds, 0d) && IsFiniteAtLeast(repairPlayerHitSeconds, 0d)))
            {
                problem = "the repair minigame's numbers are invalid";
            }
            else if (!(tierRateMultiplier >= 1d && tierValueMultiplier >= 1d && pressTierValueMultiplier >= 1d
                         && IsFiniteAtLeast(pressValueStep, 0d)))
            {
                problem = "multipliers must be at least 1 and the press's step not negative";
            }
            else if (tierLevels == null || !IsAscendingPositive(tierLevels))
            {
                problem = "tier levels must be positive and ascending";
            }
            else if (!WorldsAreValid())
            {
                problem = "the worlds need a goal, a value, a trip scale and seeds each, and a cycle that only grows";
            }
            else if (!SeedShopIsValid())
            {
                problem = "the seeds' bonus, ad or shop is invalid";
            }
            else if (!(maxCrew >= 1 && maxCrew <= maxHelpers && maxCrew >= startingHelpers + extraHelperMax + SpecialCount
                         && IsFiniteAtLeast(backpackStep, 0d) && IsFiniteAtLeast(shoesStep, 0d)
                         && IsFiniteAtLeast(runnerPace, 1d) && IsFiniteAtLeast(carrierLoad, 1d) && toughRepair > 0d && toughRepair <= 1d))
            {
                problem = "the crew needs room for the starting, the shop's and the special Bibopzis, and gear and specials that only help";
            }
            else if (!MissionsAreValid())
            {
                problem = "every mission needs a kind, an upgrade that exists, a target above 0, and the chain a place to go on from";
            }
            else if (!(findMinSeconds > 0d && findMaxSeconds >= findMinSeconds && !double.IsInfinity(findMaxSeconds)
                         && findShownSeconds > 0d && findShownSeconds < findMinSeconds && IsFiniteAtLeast(findMoneySeconds, 0d)
                         && CreateFindBoost().IsValid && IsFiniteAtLeast(deflectMoneySeconds, 0d) && IsFiniteAtLeast(firstTantrumAfterWin, 0d)))
            {
                problem = "the finds, the knocked-aside junk or the first tantrum's wait are invalid";
            }
            else if (!CreateOffline().IsValid || !CreateAdBoost().IsValid
                     || !(offlineAdMultiplier >= 1d) || adDailyLimit < 1 || !(adSpacingSeconds >= 0d) || double.IsInfinity(adSpacingSeconds))
            {
                problem = "terrain, offline or ad settings are invalid";
            }

            return problem == null;
        }

        private bool WorldsAreValid()
        {
            if (!IsPositive(worldGoals) || !IsPositive(worldValues) || !IsPositive(worldTripScales) || !IsPositive(worldSeeds)
                || worldValues.Length != worldGoals.Length || worldTripScales.Length != worldGoals.Length
                || worldSeeds.Length != worldGoals.Length || worldGoals.Length > WorldLoop.MostWorlds
                || worldMachines == null || worldMachines.Length != worldGoals.Length
                || worldTantrums == null || worldTantrums.Length != worldGoals.Length
                || !IsPositive(worldTargetMinutes) || worldTargetMinutes.Length != worldGoals.Length
                || worldLayers == null || worldLayers.Length != worldGoals.Length || !LayersAreValid() || !PieceLayersAreValid()
                || !IsPositive(recordBands) || recordBands.Length > WorldLoop.MostBands
                || !(replaySeedShare >= 0d && replaySeedShare <= 1d) || !IsFiniteAtLeast(recordBandSeedShare, 0d)
                || !IsFiniteAtLeast(worldMachineValueStep, 0d) || !IsFiniteAtLeast(magnetValueStep, 0d)
                || !IsFiniteAtLeast(magnetLiftStep, 0d) || magnetLiftFrom < 0)
            {
                return false;
            }

            for (int i = 0; i < worldGoals.Length; i++)
            {
                if (!Enum.IsDefined(typeof(WorldMachineKind), worldMachines[i]) || !Enum.IsDefined(typeof(TantrumKind), worldTantrums[i]))
                {
                    return false;
                }
            }

            for (int i = 1; i < recordBands.Length; i++)
            {
                if (!(recordBands[i] < recordBands[i - 1]))
                {
                    return false;
                }
            }

            foreach (double growth in new[] { cycleGoalGrowth, cycleValueGrowth, cycleSeedGrowth })
            {
                if (!(growth >= 1d) || double.IsInfinity(growth))
                {
                    return false;
                }
            }

            return true;
        }

        private bool SeedShopIsValid()
        {
            if (!(moneyPerSeed >= 0d) || double.IsInfinity(moneyPerSeed) || !(seedAdMultiplier >= 1d) || double.IsInfinity(seedAdMultiplier)
                || !(shopMultiplierStep >= 0d) || double.IsInfinity(shopMultiplierStep)
                || specialCosts == null || specialCosts.Length != SpecialCount || paintCosts == null || PaintCount > WorldLoop.MostPaints)
            {
                return false;
            }

            foreach (UpgradeDefinition item in CreateSeedShop())
            {
                if (!item.IsValid)
                {
                    return false;
                }
            }

            return true;
        }

        private bool MissionsAreValid()
        {
            int count = MissionCount;
            if (count == 0 || missionArgs == null || missionTargets == null || missionArgs.Length != count || missionTargets.Length != count
                || missionRepeatFrom >= count || !IsFiniteAtLeast(missionRoundGrowth, 0d) || !IsFiniteAtLeast(missionRewardSeconds, 0d)
                || !IsFiniteAtLeast(missionMinReward, 0d) || missionSeedEvery < 1 || !IsFiniteAtLeast(missionSeeds, 0d))
            {
                return false;
            }

            for (int i = 0; i < count; i++)
            {
                bool kind = Enum.IsDefined(typeof(MissionKind), missionKinds[i]);
                bool arg = missionKinds[i] != MissionKind.Buy || (missionArgs[i] >= -1 && missionArgs[i] < UpgradeCount);
                if (!kind || !arg || !(missionTargets[i] >= 1d) || double.IsInfinity(missionTargets[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsFiniteAtLeast(double value, double least) => value >= least && !double.IsInfinity(value);

        // The layers of a pile: at least 1 and at most MostLayers (the view's data holds that many).
        private bool LayersAreValid()
        {
            foreach (int layers in worldLayers)
            {
                if (layers < 1 || layers > PileLayers.MostLayers)
                {
                    return false;
                }
            }

            return true;
        }

        // A painting has its pieces times the layers of one piece, and that is the world's layers: the album and the pile agree.
        private bool PieceLayersAreValid()
        {
            if (paintingLayersPerPiece == null || paintingLayersPerPiece.Length != worldLayers.Length)
            {
                return false;
            }

            for (int world = 0; world < worldLayers.Length; world++)
            {
                if (paintingLayersPerPiece[world] < 1
                    || paintingLayersPerPiece[world] * PaintingCatalog.PiecesPerPainting != worldLayers[world])
                {
                    return false;
                }
            }

            return true;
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
