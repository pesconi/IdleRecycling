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
        /// <summary>Watches the 2× ad whenever it is off and this many seconds passed since the last one (0 = never); also
        /// watches every park's ad that doubles its seeds (D18).</summary>
        public double AdEverySeconds;
        /// <summary>Active seconds per session (0 = one endless session).</summary>
        public double SessionSeconds;
        /// <summary>Active seconds of the first session (0 = same as the others): a new player stays longer.</summary>
        public double FirstSessionSeconds;
        /// <summary>Seconds away between sessions.</summary>
        public double AwaySeconds;
        /// <summary>Doubles the offline earnings with an ad on every return.</summary>
        public bool OfflineAd;
        /// <summary>Worlds to turn into parks before stopping: the three of the game and the Lixão's second visit (D18).</summary>
        public int Worlds = 4;
        /// <summary>Worlds the game shows (D18: three; one while the others have no art, as the store build of IR.5a).</summary>
        public int OpenWorlds = 3;
        /// <summary>Sends the Bibopzis to cover at the last moment of every tantrum's warning (D4); otherwise never.</summary>
        public bool Covers;
        /// <summary>Taps every piece of junk it can knock aside during a throw (D19).</summary>
        public bool Deflects;
        /// <summary>Taps every find the moment it shows (D19); otherwise only when it looks.</summary>
        public bool TapsFinds;
    }

    /// <summary>When a world became a park.</summary>
    public struct WorldMark
    {
        /// <summary>1 = Lixão.</summary>
        public int World;
        /// <summary>0 = the first visit.</summary>
        public int Cycle;
        /// <summary>Active seconds since the start of the game, and since the start of this visit.</summary>
        public double ActiveSeconds;
        public double VisitSeconds;
        public double WallSeconds;
        public int Hopper;
        public int Belt;
        public int Crusher;
        public int Helpers;
        public int Press;
        public double MoneyPerSecond;
        public double ItemsPerSecond;
        /// <summary>Seeds this park gave, and every seed earned by then.</summary>
        public double Seeds;
        public double SeedsEarned;
        /// <summary>Seeds of the record bands this park paid (D19).</summary>
        public double RecordBonus;
        /// <summary>Levels bought in the first <see cref="Simulation.StartWindowSeconds"/> of the visit (D18: the new world starts faster).</summary>
        public int LevelsAtStart;
        /// <summary>The seed shop's levels when the visit started: extra Bibopzis, multiplier.</summary>
        public int ExtraHelpers;
        public int Multiplier;
    }

    /// <summary>One return from offline.</summary>
    public struct OfflineReturn
    {
        public int Session;
        /// <summary>The visit (0 = the Lixão's first) the player came back to.</summary>
        public int Visit;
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
        public int World;
        public int Cycle;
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
        public int Press;
        public double Seeds;
    }

    public sealed class SimulationResult
    {
        public Scenario Scenario;
        public readonly List<WorldMark> Worlds = new List<WorldMark>();
        public readonly List<OfflineReturn> Returns = new List<OfflineReturn>();
        public readonly List<TimelineSample> Timeline = new List<TimelineSample>();
        public int Purchases;
        /// <summary>Levels bought of each upgrade on the visits the targets cover (D12: the crusher must not take them all).</summary>
        public readonly int[] BoughtByUpgrade = new int[LineTuning.UpgradeCount];
        /// <summary>Levels of the world's own machine bought on each visit the targets cover (the washer, the magnet).</summary>
        public readonly int[] MachineBoughtOfVisit = new int[Simulation.TargetWorlds];
        /// <summary>Seconds the junk was gold, Bibopzi-seconds away being repaired, seconds a machine was buried (D13).</summary>
        public double GoldSeconds;
        public double RepairHelperSeconds;
        public double BuriedSeconds;
        /// <summary>Buried machines the player dug out with the repair minigame (D22), the seconds those took and what they paid.</summary>
        public int DugOut;
        public double DugOutSeconds;
        public double RepairMoney;
        /// <summary>First moment any upgrade was affordable (what the player can buy, whatever the policy).</summary>
        public double FirstAffordableSeconds = -1d;
        public double FirstPurchaseSeconds = -1d;
        public double FirstModelChangeSeconds = -1d;
        public double FirstHelperSeconds = -1d;
        /// <summary>Longest active wait between two purchases while on the first visit (the Lixão).</summary>
        public double LongestWaitFirstWorld;
        /// <summary>Longest active wait between two purchases on the visits the targets cover.</summary>
        public double LongestWait;
        /// <summary>Longest active wait between two purchases on each visit the targets cover.</summary>
        public readonly double[] LongestWaitOfVisit = new double[TargetWorlds];
        private const int TargetWorlds = Simulation.TargetWorlds;
        public int AdsWatched;
        /// <summary>D19 hooks: missions paid, finds tapped, junk knocked aside.</summary>
        public int Missions;
        public int FindsTapped;
        public int Deflected;
        /// <summary>First area of the lot clean and first tantrum (-1 = none), longest gap between two milestones in the first minutes.</summary>
        public double FirstAreaSeconds = -1d;
        public double FirstTantrumSeconds = -1d;
        public double LongestMilestoneGap;
        public bool TimedOut;
    }

    /// <summary>
    /// Plays the line with the kit's own IncrementalEconomy, StageProgress, TimedMultiplier and OfflineEarnings, the game's
    /// <see cref="LineCrew"/> (the Bibopzis and the villain's tantrum, D4) and <see cref="WorldLoop"/> (the worlds, seeds and their
    /// shop, D18), in steps of <see cref="StepSeconds"/>, so the numbers in docs/economia.md are what the game's code computes.
    /// Each world's park gives its seeds and the factory starts anew in the next one. Deterministic: no randomness, no clock.
    /// </summary>
    public static class Simulation
    {
        public const double StepSeconds = 0.5d;
        public const double TimelineEverySeconds = 30d;
        public const double MaxActiveSeconds = 30d * 3600d;
        public const double CelebrationSeconds = 8d;
        /// <summary>Visits the targets cover (the three worlds, D18); the Lixão's second visit is checked on its own.</summary>
        public const int TargetWorlds = 3;
        /// <summary>The window at the start of each visit where "the new world starts faster" is measured (D18).</summary>
        public const double StartWindowSeconds = 180d;
        /// <summary>The first minutes whose pacing is measured (D19: a milestone every 30–60 s).</summary>
        public const double PacingWindowSeconds = 600d;

        // The open repair (D22) as an average player plays it: a moment to read the bar, then a tap with the marker mid-zone;
        // the machine stays stopped and the line's time runs meanwhile.
        private static void PlayRepair(LineTuning tuning, LineSession session, SimulationResult result, ref double aim)
        {
            RepairGame repair = session.Crew.Repair;
            if (!repair.Open)
            {
                aim = -1d;
                return;
            }

            if (aim < 0d)
            {
                aim = repair.NextCentre(repair.Elapsed + tuning.RepairPlayerHitSeconds);
            }
            else if (repair.Elapsed >= aim)
            {
                RepairTap tap = session.TapRepair(aim, out double money);
                result.RepairMoney += money;
                if (tap == RepairTap.Cleared)
                {
                    result.DugOut++;
                    result.DugOutSeconds += aim;
                }

                aim = tap == RepairTap.Hit ? repair.NextCentre(aim + tuning.RepairPlayerHitSeconds) : -1d;
            }
        }

        public static SimulationResult Run(LineTuning tuning, Scenario scenario)
        {
            var result = new SimulationResult { Scenario = scenario };
            // The game's own session (D19): the hooks (missions, finds, the first tantrum after a win) as the game runs them.
            var session = new LineSession(tuning);
            IncrementalEconomy economy = session.Economy;
            WorldLoop loop = session.Loop;
            LineCrew crew = session.Crew;
            AdOffers offers = tuning.CreateAdOffers(); // the game's daily limit and spacing, on the wall clock (IR.6)

            double active = 0d;
            double wall = 0d;
            double sessionClock = 0d;
            double lastPurchase = 0d;
            double lastMilestone = 0d;
            double lastAd = double.NegativeInfinity;
            double nextLook = 0d;
            double nextSample = 0d;
            double visitStart = 0d;
            int levelsAtStart = -1;
            int visit = 0;
            int sessionNumber = 0;
            int missionsSeen = 0;
            var levelsBefore = new int[LineTuning.UpgradeCount];
            (int extra, int multiplier) shopAtStart = (0, 0);
            double repairAim = -1d;

            while (result.Worlds.Count < scenario.Worlds)
            {
                if (active >= MaxActiveSeconds)
                {
                    result.TimedOut = true;
                    break;
                }

                LineRates rates = session.Rates;
                if (active >= nextSample && visit < TargetWorlds)
                {
                    result.Timeline.Add(Sample(active, session));
                    nextSample += TimelineEverySeconds;
                }

                if (scenario.AdEverySeconds > 0d && !session.Boost.IsActive && active - lastAd >= scenario.AdEverySeconds && offers.CanOffer(WallTicks(wall)))
                {
                    if (session.ActivateBoost())
                    {
                        offers.RecordWatched(WallTicks(wall));
                        lastAd = active;
                        result.AdsWatched++;
                    }
                }

                if (scenario.Covers && crew.Phase == TantrumPhase.Warning && crew.PhaseLeft <= StepSeconds)
                {
                    session.Protect();
                }

                if (scenario.Deflects && crew.Phase == TantrumPhase.Throwing)
                {
                    while (session.Deflect() > 0d)
                    {
                        result.Deflected++;
                    }
                }

                if (result.FirstTantrumSeconds < 0d && crew.Phase != TantrumPhase.Calm)
                {
                    result.FirstTantrumSeconds = active;
                }

                double gold = crew.ValueFactor;
                double items = session.ItemsPerSecond * StepSeconds;
                session.Deliver(items, session.BoostFactor);
                session.Tick(StepSeconds);
                result.GoldSeconds += gold > 1d ? StepSeconds : 0d;
                result.RepairHelperSeconds += (1d - Working(crew, rates.Helpers)) * rates.Helpers * StepSeconds;
                result.BuriedSeconds += crew.Buried != LineCrew.NoMachine ? StepSeconds : 0d;
                if (result.FirstAffordableSeconds < 0d && AnyAffordable(economy))
                {
                    result.FirstAffordableSeconds = active + StepSeconds;
                }

                if (result.FirstAreaSeconds < 0d && tuning.TripArea(session.Terrain.Fraction) > 0)
                {
                    result.FirstAreaSeconds = active + StepSeconds;
                    Milestone(result, active + StepSeconds, ref lastMilestone);
                }

                session.TickBoost(StepSeconds);
                session.TickFinds(StepSeconds);
                active += StepSeconds;
                wall += StepSeconds;
                sessionClock += StepSeconds;
                if (levelsAtStart < 0 && active - visitStart >= StartWindowSeconds)
                {
                    levelsAtStart = TotalLevels(economy);
                }

                if (session.IsParkReady)
                {
                    // The park (D18): its seeds (twice for the player who watches ads), the shop, the factory anew in the next world.
                    if (scenario.AdEverySeconds > 0d)
                    {
                        session.DoubleParkSeeds();
                    }

                    double earned = loop.ParkSeeds;
                    WorldMark mark = Mark(loop, active, active - visitStart, wall, economy, session.Rates);
                    mark.LevelsAtStart = levelsAtStart < 0 ? TotalLevels(economy) : levelsAtStart;
                    mark.ExtraHelpers = shopAtStart.extra;
                    mark.Multiplier = shopAtStart.multiplier;
                    session.FinishWorld(scenario.OpenWorlds);
                    mark.Seeds = earned;
                    mark.SeedsEarned = loop.SeedsEarned;
                    mark.RecordBonus = loop.LastRecordBonus;
                    result.Worlds.Add(mark);
                    BuySeedItems(loop);
                    shopAtStart = (loop.Level(SeedItem.ExtraHelper), loop.Level(SeedItem.Multiplier));
                    visit++;
                    active += CelebrationSeconds;
                    wall += CelebrationSeconds;
                    sessionClock += CelebrationSeconds;
                    visitStart = active;
                    levelsAtStart = -1;
                    lastPurchase = active;
                }

                for (int i = 0; i < levelsBefore.Length; i++)
                {
                    levelsBefore[i] = economy.Level(i);
                }

                bool looks = scenario.Policy == BuyPolicy.Efficient || active >= nextLook;
                if (looks && scenario.Policy != BuyPolicy.Efficient)
                {
                    session.StartRepair(); // the casual looks every 20 s: a buried machine's repair is opened then (D13, D22)
                }

                PlayRepair(tuning, session, result, ref repairAim);

                // A find is tapped when the player looks (the efficient one never looks away); D19.
                if ((looks || scenario.TapsFinds) && session.TapFind(out FindKind _, out double _))
                {
                    result.FindsTapped++;
                    Milestone(result, active, ref lastMilestone);
                }

                int bought = scenario.Policy == BuyPolicy.Efficient
                    ? BuyEfficient(tuning, session)
                    : !looks ? 0
                    : scenario.Policy == BuyPolicy.BestGain ? BuyBestGain(tuning, session)
                    : session.BuyCheapest();
                if (looks && scenario.Policy != BuyPolicy.Efficient)
                {
                    nextLook += Scenario.CasualLookSeconds;
                }

                if (bought > 0 && visit < TargetWorlds)
                {
                    for (int i = 0; i < levelsBefore.Length; i++)
                    {
                        result.BoughtByUpgrade[i] += economy.Level(i) - levelsBefore[i];
                    }

                    result.MachineBoughtOfVisit[visit] += economy.Level((int)LineUpgrade.WorldMachine) - levelsBefore[(int)LineUpgrade.WorldMachine];
                }

                if (bought > 0)
                {
                    RecordPurchase(result, tuning, economy, visit, active, ref lastPurchase, bought);
                    Milestone(result, active, ref lastMilestone);
                }

                if (session.MissionsPaid != missionsSeen)
                {
                    result.Missions += session.MissionsPaid - missionsSeen;
                    missionsSeen = session.MissionsPaid;
                    Milestone(result, active, ref lastMilestone);
                }

                double sessionLength = sessionNumber == 0 && scenario.FirstSessionSeconds > 0d ? scenario.FirstSessionSeconds : scenario.SessionSeconds;
                if (scenario.SessionSeconds > 0d && sessionClock >= sessionLength)
                {
                    sessionNumber++;
                    sessionClock = 0d;
                    lastPurchase = active; // a wait does not carry across the time away
                    ComeBack(scenario, session, result, sessionNumber, visit, ref wall);
                    session.StartCalm(); // a new session starts calm, as a loaded game does
                    lastAd = double.NegativeInfinity;
                }
            }

            result.Timeline.Add(Sample(active, session));
            return result;
        }

        // A moment the player feels as progress (a purchase, a mission paid, an area clean, a find): the longest gap between two
        // in the first minutes is the pacing target (D19).
        private static void Milestone(SimulationResult result, double active, ref double lastMilestone)
        {
            if (active <= PacingWindowSeconds)
            {
                result.LongestMilestoneGap = Math.Max(result.LongestMilestoneGap, active - lastMilestone);
            }

            lastMilestone = active;
        }

        // The seed shop after each park: the cheapest of the items that change the game (the hats and paints are for looks).
        private static void BuySeedItems(WorldLoop loop)
        {
            while (true)
            {
                SeedItem pick = SeedItem.Multiplier;
                double price = loop.Price(SeedItem.Multiplier);
                for (int i = 0; i < GameChangers.Length; i++)
                {
                    SeedItem item = GameChangers[i];
                    if (!loop.IsMaxed(item) && loop.Price(item) < price)
                    {
                        pick = item;
                        price = loop.Price(item);
                    }
                }

                if (!loop.TryBuy(pick))
                {
                    return;
                }
            }
        }

        private static readonly SeedItem[] GameChangers = { SeedItem.ExtraHelper, SeedItem.Runner, SeedItem.Carrier, SeedItem.Tough };

        // The levels of the upgrades every world has (IR.5c): a world's own machine (the washer, the magnet) is a novelty
        // of that world, cheap at first, so counting it would read as a faster start what is only one more thing to buy.
        private static int TotalLevels(IncrementalEconomy economy)
        {
            int levels = 0;
            for (int i = 0; i < economy.UpgradeCount; i++)
            {
                levels += i == (int)LineUpgrade.WorldMachine ? 0 : economy.Level(i);
            }

            return levels;
        }

        // The wall clock as UTC ticks for the ad pacing: the simulation starts at midnight of day 1.
        private static long WallTicks(double wallSeconds) => TimeSpan.TicksPerDay + (long)(wallSeconds * TimeSpan.TicksPerSecond);

        private static void ComeBack(Scenario scenario, LineSession session, SimulationResult result, int sessionNumber, int visit, ref double wall)
        {
            IncrementalEconomy economy = session.Economy;
            long savedAt = TimeSpan.FromSeconds(1d).Ticks;
            long now = savedAt + TimeSpan.FromSeconds(scenario.AwaySeconds).Ticks;
            double perSecond = session.Rates.MoneyPerSecond;
            double money = session.ComeBack(savedAt, now, out double credited);
            if (scenario.OfflineAd)
            {
                money += session.MultiplyComeBack(money);
            }

            double cheapest = double.PositiveInfinity;
            for (int i = 0; i < economy.UpgradeCount; i++)
            {
                if (!economy.IsMaxed(i) && session.Sells((LineUpgrade)i))
                {
                    cheapest = Math.Min(cheapest, economy.CostToBuy(i));
                }
            }

            result.Returns.Add(new OfflineReturn
            {
                Session = sessionNumber,
                Visit = visit,
                CreditedSeconds = credited,
                Money = money,
                CheapestUpgradesWorth = money / cheapest,
                OnlineMinutesWorth = perSecond > 0d ? money / (perSecond * 60d) : 0d,
            });

            // Offline pays money only: the world is cleaned by the line the player watches (decision T6). A boost does not run while away.
            session.TickBoost(double.MaxValue);
            wall += scenario.AwaySeconds;
        }

        // Buys the plan that pays for itself soonest, the moment all of it is affordable, until none is.
        private static int BuyEfficient(LineTuning tuning, LineSession session)
        {
            IncrementalEconomy economy = session.Economy;
            int bought = 0;
            var plan = new int[LineTuning.UpgradeCount];
            while (BestPlan(tuning, economy, session.Run, plan, session.Terrain.Fraction) && CostOf(economy, plan) <= session.Money)
            {
                for (int i = 0; i < plan.Length; i++)
                {
                    if (plan[i] > 0 && session.TryBuy((LineUpgrade)i, plan[i]))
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
        public static bool BestPlan(LineTuning tuning, IncrementalEconomy economy, in WorldRun run, int[] best, double cleaned = 0d)
        {
            LineRates now = LineModel.Compute(tuning, economy, run, cleaned);
            double balance = economy.Balance(LineTuning.MoneyCurrency);
            var plan = new int[LineTuning.UpgradeCount];
            double bestSeconds = double.PositiveInfinity;
            for (int kind = 0; kind < 5; kind++)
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
                else if (kind == 2)
                {
                    LineStep(tuning, economy, plan);
                }
                else if (kind == 3)
                {
                    plan[(int)LineUpgrade.Press] = 1; // the press (D22): more value per item
                }
                else if (run.HasMachine)
                {
                    plan[(int)LineUpgrade.WorldMachine] = 1; // the world's machine (D18): more value per item
                }
                else
                {
                    continue;
                }

                if (!IsBuyable(economy, plan))
                {
                    continue;
                }

                LineRates next = LineModel.Compute(tuning, economy,
                    economy.Level(0) + plan[0], economy.Level(1) + plan[1], economy.Level(2) + plan[2],
                    economy.Level(3) + plan[3], economy.Level(4) + plan[4], economy.Level(5) + plan[5], run, cleaned);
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
        private static void LineStep(LineTuning tuning, IncrementalEconomy economy, int[] plan)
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
        private static int BuyBestGain(LineTuning tuning, LineSession session)
        {
            IncrementalEconomy economy = session.Economy;
            int bought = 0;
            while (true)
            {
                double money = session.Rates.MoneyPerSecond;
                int best = -1;
                double bestWorth = 0d;
                for (int i = 0; i < economy.UpgradeCount; i++)
                {
                    if (!session.CanBuy((LineUpgrade)i))
                    {
                        continue;
                    }

                    double gain = session.Gain((LineUpgrade)i);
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

                if (best < 0 || !session.TryBuy((LineUpgrade)best))
                {
                    return bought;
                }

                bought++;
            }
        }

        private static void RecordPurchase(SimulationResult result, LineTuning tuning, IncrementalEconomy economy,
            int visit, double active, ref double lastPurchase, int bought)
        {
            double wait = active - lastPurchase;
            if (visit < TargetWorlds)
            {
                result.LongestWait = Math.Max(result.LongestWait, wait);
                result.LongestWaitOfVisit[visit] = Math.Max(result.LongestWaitOfVisit[visit], wait);
            }
            if (visit == 0 && result.Purchases > 0)
            {
                result.LongestWaitFirstWorld = Math.Max(result.LongestWaitFirstWorld, wait);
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

        private static WorldMark Mark(WorldLoop loop, double active, double visitSeconds, double wall, IncrementalEconomy economy, LineRates rates)
        {
            return new WorldMark
            {
                World = loop.World + 1,
                Cycle = loop.Cycle,
                ActiveSeconds = active,
                VisitSeconds = visitSeconds,
                WallSeconds = wall,
                Hopper = economy.Level(0),
                Belt = economy.Level(1),
                Crusher = economy.Level(2),
                Helpers = rates.Helpers,
                Press = economy.Level((int)LineUpgrade.Press),
                MoneyPerSecond = rates.MoneyPerSecond,
                ItemsPerSecond = rates.ItemsPerSecond,
            };
        }

        private static TimelineSample Sample(double active, LineSession session)
        {
            WorldLoop loop = session.Loop;
            StageProgress terrain = session.Terrain;
            IncrementalEconomy economy = session.Economy;
            LineRates rates = session.Rates;
            return new TimelineSample
            {
                ActiveSeconds = active,
                World = loop.World + 1,
                Cycle = loop.Cycle,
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
                Press = economy.Level((int)LineUpgrade.Press),
                Seeds = loop.SeedsEarned,
            };
        }
    }
}
