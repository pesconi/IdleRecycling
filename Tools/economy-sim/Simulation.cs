using System;
using System.Collections.Generic;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Incremental;

namespace JungleDegree.IdleRecycling.EconomySim
{
    /// <summary>How the scripted player buys.</summary>
    public enum BuyPolicy
    {
        /// <summary>Waits for the purchase with the best gain per cost and buys it the moment it is affordable.</summary>
        Efficient,
        /// <summary>Looks every <see cref="Scenario.CasualLookSeconds"/> and buys the cheapest affordable upgrades.</summary>
        Casual,
        /// <summary>
        /// Looks like the casual, but reads the "+X/s" of each button (D12): buys the affordable upgrade with the largest gain
        /// for its price, skipping the ones that "não ajuda agora", until none fits.
        /// </summary>
        BestGain,
    }

    /// <summary>One way of playing: buy policy, ads and the session pattern.</summary>
    public sealed class Scenario
    {
        public const double CasualLookSeconds = 20d;

        public string Name;
        public BuyPolicy Policy;
        /// <summary>Watches the 2× ad whenever it is off and this many seconds passed since the last one (0 = never).</summary>
        public double AdEverySeconds;
        /// <summary>Active seconds per session (0 = one endless session).</summary>
        public double SessionSeconds;
        /// <summary>Active seconds of the first session (0 = same as the others): a new player stays longer.</summary>
        public double FirstSessionSeconds;
        /// <summary>Seconds away between sessions.</summary>
        public double AwaySeconds;
        /// <summary>Doubles the offline earnings with an ad on every return.</summary>
        public bool OfflineAd;
        /// <summary>Terrains to finish before stopping (the targets cover the first three; the fourth is shown).</summary>
        public int Terrains = 4;
        /// <summary>Sends the Bibopzis to cover at the last moment of every tantrum's warning (D4); otherwise never.</summary>
        public bool Covers;
    }

    /// <summary>When a terrain reached 100%.</summary>
    public struct TerrainMark
    {
        public int Terrain;
        public double ActiveSeconds;
        public double WallSeconds;
        public int Hopper;
        public int Belt;
        public int Crusher;
        public int Helpers;
        public double MoneyPerSecond;
        public double ItemsPerSecond;
    }

    /// <summary>One return from offline.</summary>
    public struct OfflineReturn
    {
        public int Session;
        public int Terrain;
        public double CreditedSeconds;
        public double Money;
        /// <summary>Offline money divided by the cheapest next upgrade at the moment of return.</summary>
        public double CheapestUpgradesWorth;
        /// <summary>Offline money divided by the online money per minute (minutes of play it is worth).</summary>
        public double OnlineMinutesWorth;
    }

    /// <summary>A sample of the timeline.</summary>
    public struct TimelineSample
    {
        public double ActiveSeconds;
        public int Terrain;
        public double ProgressFraction;
        public double Money;
        public double MoneyPerSecond;
        public double ItemsPerSecond;
        /// <summary>Items per second the machines take and the Bibopzis bring at full speed (D4).</summary>
        public double Capacity;
        public double Supply;
        public int Hopper;
        public int Belt;
        public int Crusher;
        public int Helpers;
    }

    public sealed class SimulationResult
    {
        public Scenario Scenario;
        public readonly List<TerrainMark> Terrains = new List<TerrainMark>();
        public readonly List<OfflineReturn> Returns = new List<OfflineReturn>();
        public readonly List<TimelineSample> Timeline = new List<TimelineSample>();
        public int Purchases;
        /// <summary>Levels bought of each upgrade on the terrains the targets cover (D12: the crusher must not take them all).</summary>
        public readonly int[] BoughtByUpgrade = new int[LineTuning.UpgradeCount];
        /// <summary>Seconds the junk was gold, Bibopzi-seconds away being repaired, seconds a machine was buried (D13).</summary>
        public double GoldSeconds;
        public double RepairHelperSeconds;
        public double BuriedSeconds;
        /// <summary>Buried machines the player dug out with a tap.</summary>
        public int DugOut;
        /// <summary>First moment any upgrade was affordable (what the player can buy, whatever the policy).</summary>
        public double FirstAffordableSeconds = -1d;
        public double FirstPurchaseSeconds = -1d;
        public double FirstModelChangeSeconds = -1d;
        public double FirstHelperSeconds = -1d;
        /// <summary>Longest active wait between two purchases while on the first terrain.</summary>
        public double LongestWaitFirstTerrain;
        /// <summary>Longest active wait between two purchases on the terrains the targets cover.</summary>
        public double LongestWait;
        public int AdsWatched;
        public bool TimedOut;
    }

    /// <summary>
    /// Plays the line with the kit's own IncrementalEconomy, StageProgress, TimedMultiplier and OfflineEarnings and the
    /// game's <see cref="LineCrew"/> (the Bibopzis and the villain's tantrum, D4) in steps of <see cref="StepSeconds"/>, so
    /// the numbers in docs/economia.md are what the game's code computes. Deterministic: no randomness, no clock.
    /// </summary>
    public static class Simulation
    {
        public const double StepSeconds = 0.5d;
        public const double TimelineEverySeconds = 30d;
        public const double MaxActiveSeconds = 20d * 3600d;
        public const double CelebrationSeconds = 8d;
        /// <summary>Terrains the targets cover (docs/economia.md); later ones are shown, not tuned yet.</summary>
        public const int TargetTerrains = 3;

        public static SimulationResult Run(LineTuning tuning, Scenario scenario)
        {
            var result = new SimulationResult { Scenario = scenario };
            var economy = new IncrementalEconomy(LineTuning.CurrencyCount, tuning.CreateUpgrades());
            var terrain = new StageProgress(tuning.CreateTerrainGoals());
            TimedMultiplier ad = tuning.CreateAdBoost();
            AdOffers offers = tuning.CreateAdOffers(); // the game's daily limit and spacing, on the wall clock (IR.6)
            OfflineEarnings offline = tuning.CreateOffline();
            var crew = new LineCrew(tuning);

            double active = 0d;
            double wall = 0d;
            double sessionClock = 0d;
            double lastPurchase = 0d;
            double lastAd = double.NegativeInfinity;
            double nextLook = 0d;
            double nextSample = 0d;
            int session = 0;
            var levelsBefore = new int[LineTuning.UpgradeCount];

            while (result.Terrains.Count < scenario.Terrains)
            {
                if (active >= MaxActiveSeconds)
                {
                    result.TimedOut = true;
                    break;
                }

                LineRates rates = LineModel.Compute(tuning, economy, terrain.Stage, terrain.Fraction);
                if (active >= nextSample && terrain.Stage < TargetTerrains)
                {
                    result.Timeline.Add(Sample(active, terrain, economy, rates));
                    nextSample += TimelineEverySeconds;
                }

                if (scenario.AdEverySeconds > 0d && !ad.IsActive && active - lastAd >= scenario.AdEverySeconds && offers.CanOffer(WallTicks(wall)))
                {
                    if (ad.Activate())
                    {
                        offers.RecordWatched(WallTicks(wall));
                        lastAd = active;
                        result.AdsWatched++;
                    }
                }

                if (scenario.Covers && crew.Phase == TantrumPhase.Warning && crew.PhaseLeft <= StepSeconds)
                {
                    crew.Protect();
                }

                double items = LineModel.Flow(rates, crew.WorkFactor(rates.Helpers), crew.MachineCapacity(rates)) * StepSeconds;
                double gold = crew.ValueFactor;
                crew.Tick(StepSeconds, rates.Helpers);
                economy.Earn(LineTuning.MoneyCurrency, items * rates.ValuePerItem * gold * ad.Current);
                result.GoldSeconds += gold > 1d ? StepSeconds : 0d;
                result.RepairHelperSeconds += (1d - Working(crew, rates.Helpers)) * rates.Helpers * StepSeconds;
                result.BuriedSeconds += crew.Buried != LineCrew.NoMachine ? StepSeconds : 0d;
                terrain.Add(items);
                if (result.FirstAffordableSeconds < 0d && AnyAffordable(economy))
                {
                    result.FirstAffordableSeconds = active + StepSeconds;
                }

                ad.Tick(StepSeconds);
                active += StepSeconds;
                wall += StepSeconds;
                sessionClock += StepSeconds;

                if (terrain.IsGoalReached)
                {
                    result.Terrains.Add(Mark(terrain.Stage, active, wall, economy, rates));
                    terrain.TryAdvance();
                    crew.Reset();
                    active += CelebrationSeconds;
                    wall += CelebrationSeconds;
                    sessionClock += CelebrationSeconds;
                }

                for (int i = 0; i < levelsBefore.Length; i++)
                {
                    levelsBefore[i] = economy.Level(i);
                }

                bool looks = scenario.Policy != BuyPolicy.Efficient && active >= nextLook;
                if (looks && crew.Unbury())
                {
                    result.DugOut++; // the casual looks every 20 s: a buried machine is dug out then (D13)
                }

                int bought = scenario.Policy == BuyPolicy.Efficient
                    ? BuyEfficient(tuning, economy, terrain.Stage, terrain.Fraction)
                    : !looks ? 0
                    : scenario.Policy == BuyPolicy.BestGain ? BuyBestGain(tuning, economy, terrain.Stage, terrain.Fraction)
                    : BuyCheapest(economy);
                if (looks)
                {
                    nextLook += Scenario.CasualLookSeconds;
                }

                if (bought > 0 && terrain.Stage < TargetTerrains)
                {
                    for (int i = 0; i < levelsBefore.Length; i++)
                    {
                        result.BoughtByUpgrade[i] += economy.Level(i) - levelsBefore[i];
                    }
                }

                if (bought > 0)
                {
                    RecordPurchase(result, tuning, economy, terrain.Stage, active, ref lastPurchase, bought);
                }

                double sessionLength = session == 0 && scenario.FirstSessionSeconds > 0d ? scenario.FirstSessionSeconds : scenario.SessionSeconds;
                if (scenario.SessionSeconds > 0d && sessionClock >= sessionLength)
                {
                    session++;
                    sessionClock = 0d;
                    lastPurchase = active; // a wait does not carry across the time away
                    ComeBack(tuning, scenario, economy, terrain, ad, offline, result, session, ref wall);
                    crew.Reset(); // a new session starts calm, as a loaded game does
                    lastAd = double.NegativeInfinity;
                }
            }

            result.Timeline.Add(Sample(active, terrain, economy, LineModel.Compute(tuning, economy, terrain.Stage, terrain.Fraction)));
            return result;
        }

        // The wall clock as UTC ticks for the ad pacing: the simulation starts at midnight of day 1.
        private static long WallTicks(double wallSeconds) => TimeSpan.TicksPerDay + (long)(wallSeconds * TimeSpan.TicksPerSecond);

        private static void ComeBack(LineTuning tuning, Scenario scenario, IncrementalEconomy economy, StageProgress terrain,
            TimedMultiplier ad, OfflineEarnings offline, SimulationResult result, int session, ref double wall)
        {
            LineRates rates = LineModel.Compute(tuning, economy, terrain.Stage, terrain.Fraction);
            long savedAt = TimeSpan.FromSeconds(1d).Ticks;
            long now = savedAt + TimeSpan.FromSeconds(scenario.AwaySeconds).Ticks;
            double credited = offline.CreditedSeconds(savedAt, now);
            double boost = scenario.OfflineAd ? tuning.OfflineAdMultiplier : 1d;
            double money = offline.Amount(rates.MoneyPerSecond, credited) * boost;

            double cheapest = double.PositiveInfinity;
            for (int i = 0; i < economy.UpgradeCount; i++)
            {
                if (!economy.IsMaxed(i))
                {
                    cheapest = Math.Min(cheapest, economy.CostToBuy(i));
                }
            }

            result.Returns.Add(new OfflineReturn
            {
                Session = session,
                Terrain = terrain.Stage,
                CreditedSeconds = credited,
                Money = money,

                CheapestUpgradesWorth = money / cheapest,
                OnlineMinutesWorth = rates.MoneyPerSecond > 0d ? money / (rates.MoneyPerSecond * 60d) : 0d,
            });

            economy.Earn(LineTuning.MoneyCurrency, money);
            // Offline pays money only: the terrain is cleaned by the line the player watches (decision T6).
            ad.Tick(double.MaxValue); // a boost does not run while away
            wall += scenario.AwaySeconds;
        }

        // Buys the plan that pays for itself soonest, the moment all of it is affordable, until none is.
        private static int BuyEfficient(LineTuning tuning, IncrementalEconomy economy, int terrainIndex, double cleaned)
        {
            int bought = 0;
            var plan = new int[LineTuning.UpgradeCount];
            while (BestPlan(tuning, economy, terrainIndex, plan, cleaned) && CostOf(economy, plan) <= economy.Balance(LineTuning.MoneyCurrency))
            {
                for (int i = 0; i < plan.Length; i++)
                {
                    if (plan[i] > 0 && economy.TryBuy(i, plan[i]))
                    {
                        bought += plan[i];
                    }
                }
            }

            return bought;
        }

        /// <summary>
        /// The plan with the shortest payback (seconds to afford it at the current money per second plus seconds for
        /// the extra money per second to repay it), at the full-speed rates. Plans: one crusher level (more value per
        /// item), one more Bibopzi (more junk arriving), and the line step: the levels that lift every machine at least to
        /// the slowest machine's next level, since a single machine above the slowest one adds nothing.
        /// </summary>
        public static bool BestPlan(LineTuning tuning, IncrementalEconomy economy, int terrainIndex, int[] best, double cleaned = 0d)
        {
            LineRates now = LineModel.Compute(tuning, economy, terrainIndex, cleaned);
            double balance = economy.Balance(LineTuning.MoneyCurrency);
            var plan = new int[LineTuning.UpgradeCount];
            double bestSeconds = double.PositiveInfinity;
            for (int kind = 0; kind < 3; kind++)
            {
                Array.Clear(plan, 0, plan.Length);
                if (kind == 0)
                {
                    plan[(int)LineUpgrade.Crusher] = 1;
                }
                else if (kind == 1)
                {
                    plan[(int)LineUpgrade.Helpers] = 1;
                }
                else
                {
                    LineStep(tuning, economy, now, plan);
                }

                if (!IsBuyable(economy, plan))
                {
                    continue;
                }

                LineRates next = LineModel.Compute(tuning, economy,
                    economy.Level(0) + plan[0], economy.Level(1) + plan[1], economy.Level(2) + plan[2],
                    economy.Level(3) + plan[3], terrainIndex, cleaned);
                double extra = next.MoneyPerSecond - now.MoneyPerSecond;
                if (!(extra > 0d))
                {
                    continue;
                }

                double cost = CostOf(economy, plan);
                double seconds = Math.Max(0d, cost - balance) / now.MoneyPerSecond + cost / extra;
                if (seconds < bestSeconds)
                {
                    bestSeconds = seconds;
                    Array.Copy(plan, best, plan.Length);
                }
            }

            return bestSeconds < double.PositiveInfinity;
        }

        // Levels that bring hopper, belt and crusher to at least the bottleneck machine's rate one level up.
        private static void LineStep(LineTuning tuning, IncrementalEconomy economy, LineRates now, int[] plan)
        {
            int slowest = 0;
            for (int i = 1; i < 3; i++)
            {
                if (LineModel.MachineRate(tuning, economy.Upgrade(i), economy.Level(i))
                    < LineModel.MachineRate(tuning, economy.Upgrade(slowest), economy.Level(slowest)))
                {
                    slowest = i;
                }
            }

            double target = LineModel.MachineRate(tuning, economy.Upgrade(slowest), economy.Level(slowest) + 1);
            for (int i = 0; i < 3; i++)
            {
                while (LineModel.MachineRate(tuning, economy.Upgrade(i), economy.Level(i) + plan[i]) < target && plan[i] < 1000)
                {
                    plan[i]++;
                }
            }
        }

        private static bool AnyAffordable(IncrementalEconomy economy)
        {
            for (int i = 0; i < economy.UpgradeCount; i++)
            {
                if (economy.CanBuy(i))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsBuyable(IncrementalEconomy economy, int[] plan)
        {
            for (int i = 0; i < plan.Length; i++)
            {
                if (plan[i] > 0 && economy.Upgrade(i).LevelsLeft(economy.Level(i)) < plan[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static double CostOf(IncrementalEconomy economy, int[] plan)
        {
            double cost = 0d;
            for (int i = 0; i < plan.Length; i++)
            {
                cost += economy.CostToBuy(i, plan[i]);
            }

            return cost;
        }

        // The share of the Bibopzis working (not away being repaired), whatever the cover and the near junk.
        private static double Working(LineCrew crew, int helpers)
        {
            if (helpers <= 0)
            {
                return 1d;
            }

            int away = 0;
            for (int i = 0; i < Math.Min(helpers, crew.Tracked); i++)
            {
                away += crew.InRepair(i) ? 1 : 0;
            }

            return 1d - (double)away / helpers;
        }

        // Reads every button's "+X/s" (LineModel.Gain, D12) and buys the best gain for its price, again and again.
        private static int BuyBestGain(LineTuning tuning, IncrementalEconomy economy, int terrainIndex, double cleaned)
        {
            int bought = 0;
            while (true)
            {
                double money = LineModel.Compute(tuning, economy, terrainIndex, cleaned).MoneyPerSecond;
                int best = -1;
                double bestWorth = 0d;
                for (int i = 0; i < economy.UpgradeCount; i++)
                {
                    if (!economy.CanBuy(i))
                    {
                        continue;
                    }

                    double gain = LineModel.Gain(tuning, economy, (LineUpgrade)i, terrainIndex, cleaned);
                    if (LineModel.HelpsNothing(gain, money))
                    {
                        continue;
                    }

                    double worth = gain / economy.CostToBuy(i);
                    if (worth > bestWorth)
                    {
                        bestWorth = worth;
                        best = i;
                    }
                }

                if (best < 0 || !economy.TryBuy(best))
                {
                    return bought;
                }

                bought++;
            }
        }

        private static int BuyCheapest(IncrementalEconomy economy)
        {
            int bought = 0;
            while (true)
            {
                int cheapest = -1;
                double cost = double.PositiveInfinity;
                for (int i = 0; i < economy.UpgradeCount; i++)
                {
                    double next = economy.IsMaxed(i) ? double.PositiveInfinity : economy.CostToBuy(i);
                    if (next < cost)
                    {
                        cost = next;
                        cheapest = i;
                    }
                }

                if (cheapest < 0 || !economy.TryBuy(cheapest))
                {
                    return bought;
                }

                bought++;
            }
        }

        private static void RecordPurchase(SimulationResult result, LineTuning tuning, IncrementalEconomy economy,
            int terrainIndex, double active, ref double lastPurchase, int bought)
        {
            double wait = active - lastPurchase;
            if (terrainIndex < TargetTerrains)
            {
                result.LongestWait = Math.Max(result.LongestWait, wait);
            }
            if (terrainIndex == 0 && result.Purchases > 0)
            {
                result.LongestWaitFirstTerrain = Math.Max(result.LongestWaitFirstTerrain, wait);
            }

            lastPurchase = active;
            result.Purchases += bought;
            if (result.FirstPurchaseSeconds < 0d)
            {
                result.FirstPurchaseSeconds = active;
            }

            if (result.FirstModelChangeSeconds < 0d
                && (LineModel.Tier(tuning, economy.Level(0)) > 0 || LineModel.Tier(tuning, economy.Level(1)) > 0
                    || LineModel.Tier(tuning, economy.Level(2)) > 0))
            {
                result.FirstModelChangeSeconds = active;
            }

            if (result.FirstHelperSeconds < 0d && economy.Level((int)LineUpgrade.Helpers) > 0)
            {
                result.FirstHelperSeconds = active;
            }
        }

        private static TerrainMark Mark(int terrainIndex, double active, double wall, IncrementalEconomy economy, LineRates rates)
        {
            return new TerrainMark
            {
                Terrain = terrainIndex + 1,
                ActiveSeconds = active,
                WallSeconds = wall,
                Hopper = economy.Level(0),
                Belt = economy.Level(1),
                Crusher = economy.Level(2),
                Helpers = economy.Level(3),
                MoneyPerSecond = rates.MoneyPerSecond,
                ItemsPerSecond = rates.ItemsPerSecond,
            };
        }

        private static TimelineSample Sample(double active, StageProgress terrain, IncrementalEconomy economy, LineRates rates)
        {
            return new TimelineSample
            {
                ActiveSeconds = active,
                Terrain = terrain.Stage + 1,
                ProgressFraction = terrain.Fraction,
                Money = economy.Balance(LineTuning.MoneyCurrency),
                MoneyPerSecond = rates.MoneyPerSecond,
                ItemsPerSecond = rates.ItemsPerSecond,
                Capacity = rates.Capacity,
                Supply = rates.Supply,
                Hopper = economy.Level(0),
                Belt = economy.Level(1),
                Crusher = economy.Level(2),
                Helpers = rates.Helpers,
            };
        }
    }
}
