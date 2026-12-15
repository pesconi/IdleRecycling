using System;
using JungleDegree.StudioKit.Incremental;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>
    /// One player's line: the kit's economy (money and the upgrades' levels), the world being cleaned and the loop of
    /// worlds above it (<see cref="WorldLoop"/>, D18: seeds, their shop, the gallery, the cycle), and the Bibopzis with the
    /// villain's tantrum (<see cref="LineCrew"/>, decision D4), with the rates of <see cref="LineModel"/> cached by revision.
    /// The game ticks it (<see cref="Tick"/>), runs the line at <see cref="ItemsPerSecond"/> and delivers items here as the
    /// line sells them (money and cleaning move together, as in the economy simulation: <c>money = items × value × boost</c>,
    /// <c>world += items</c>), buys upgrades, and once the park is revealed finishes the world (<see cref="FinishWorld"/>: the
    /// seeds are earned and the factory starts anew in the next world). Saved as versioned text (<see cref="Save"/>):
    /// <c>IR3:</c>, the loop's text, '/' and the kit's validated <see cref="IncrementalSaveCodec"/> text (the tantrum is not
    /// saved); an <c>IR2:</c> save of the terrains before D18 is migrated (<see cref="TryLoad"/>). No allocation per frame.
    /// </summary>
    public sealed class LineSession
    {
        /// <summary>
        /// Version of the game's save text. IR3 (D18): the loop of worlds and seeds before the line. IR2 (D4) saves are
        /// migrated on load (<see cref="Migrate"/>); IR1 saves (no real players had them) are refused.
        /// </summary>
        public const string SaveVersion = "IR3";

        /// <summary>The save before D18: one line through terrains of growing goals, money and levels carried along.</summary>
        public const string LegacySaveVersion = "IR2";

        /// <summary>The goals of the terrains before D18 (<c>ceil(24 000 × 6^terrain)</c>), to carry a legacy save's cleaning over.</summary>
        public const double LegacyFirstGoal = 24000d;
        public const double LegacyGoalGrowth = 6d;

        private const char VersionSeparator = ':';
        private const char PartSeparator = '/';
        private const char PaintingSeparator = '~';
        /// <summary>Extra characters tolerated after the line's text so an oversized pieces part still falls back to an empty album.</summary>
        private const int PaintingTextSlack = 256;

        private readonly LineTuning tuning;
        private readonly IncrementalEconomy economy;
        private readonly WorldLoop loop;
        private readonly PaintingProgress paintings = new PaintingProgress();
        private readonly IncrementalSnapshot snapshot;
        private readonly LineCrew crew;
        private readonly TimedMultiplier boost;
        private readonly TimedMultiplier findBoost;
        private readonly FindClock finds;
        private readonly OfflineEarnings offline;
        private StageProgress terrain;
        private int terrainCarry;
        private LineRates rates;
        private int ratesEconomyRevision = -1;
        private int ratesLoopRevision = -1;
        private int ratesArea = -1;
        private WorldRun run;
        private int areasCleaned;
        private int missionsPaid;
        private double lastMissionMoney;
        private double lastMissionSeeds;

        public LineSession(LineTuning tuning)
        {
            if (tuning == null)
            {
                throw new ArgumentNullException(nameof(tuning));
            }

            if (!tuning.IsValid(out string problem))
            {
                throw new ArgumentException("line tuning: " + problem, nameof(tuning));
            }

            this.tuning = tuning;
            economy = new IncrementalEconomy(LineTuning.CurrencyCount, tuning.CreateUpgrades());
            loop = new WorldLoop(tuning);
            snapshot = new IncrementalSnapshot(LineTuning.CurrencyCount, LineTuning.UpgradeCount);
            crew = new LineCrew(tuning);
            boost = tuning.CreateAdBoost();
            findBoost = tuning.CreateFindBoost();
            finds = new FindClock(tuning);
            offline = tuning.CreateOffline();
            terrain = new StageProgress(tuning.CreateWorldGoal(loop.World, loop.Cycle));
            run = loop.Run;
            crew.Reset(waitForWin: true); // a new player's first tantrum comes after a first win (D19)
        }

        public LineTuning Tuning => tuning;
        public IncrementalEconomy Economy => economy;

        /// <summary>The cleaning of the world being worked (one stage: the visit's goal, D18).</summary>
        public StageProgress Terrain => terrain;

        /// <summary>The worlds, the seeds and their shop, the gallery (D18).</summary>
        public WorldLoop Loop => loop;

        /// <summary>The pieces of the album's paintings earned so far (IR.15c).</summary>
        public PaintingProgress Paintings => paintings;
        public LineCrew Crew => crew;

        /// <summary>
        /// The rewarded ad's "2× ganho" (T7: money, not cleaning), run on play time by the game (<see cref="TickBoost"/>). Not
        /// saved: a boost does not run while away, as in the economy simulation.
        /// </summary>
        public TimedMultiplier Boost => boost;

        /// <summary>Money multiplier now: the ad's or a find's while one runs (the larger: they never stack), 1 otherwise.</summary>
        public double BoostFactor => Math.Max(boost.Current, findBoost.Current);

        /// <summary>A find's short boost (D19), run on play time with the ad's.</summary>
        public TimedMultiplier FindBoost => findBoost;

        /// <summary>When the rare finds show (D19).</summary>
        public FindClock Finds => finds;

        /// <summary>The chain of missions (D19, kept by the loop and saved with it).</summary>
        public MissionChain Missions => loop.Missions;

        /// <summary>Missions paid so far in this session (grows by one with each; the HUD celebrates on it).</summary>
        public int MissionsPaid => missionsPaid;

        /// <summary>What the last mission paid: money, or seeds.</summary>
        public double LastMissionMoney => lastMissionMoney;
        public double LastMissionSeeds => lastMissionSeeds;
        public double Money => economy.Balance(LineTuning.MoneyCurrency);

        /// <summary>Grows on every change of money, levels, cleaning, world, seeds or shop (the HUD and the views redraw on it).</summary>
        public int Revision => economy.Revision + terrain.Revision + terrainCarry + loop.Revision;

        /// <summary>What the line does now (recomputed when a level, the world, the seeds, the shop or the area being cleaned changed).</summary>
        public LineRates Rates
        {
            get
            {
                int area = tuning.TripArea(terrain.Fraction);
                if (ratesEconomyRevision != economy.Revision || ratesLoopRevision != loop.Revision || ratesArea != area)
                {
                    run = loop.Run;
                    rates = LineModel.Compute(tuning, economy, run, terrain.Fraction);
                    crew.SetTough(LineModel.SlotOf(SeedItem.Tough, run.Specials));
                    ratesEconomyRevision = economy.Revision;
                    ratesLoopRevision = loop.Revision;
                    ratesArea = area;
                }

                return rates;
            }
        }

        /// <summary>The line on this visit to the world (value, trips, the shop's Bibopzis).</summary>
        public WorldRun Run
        {
            get
            {
                _ = Rates; // refreshes the run with the rates
                return run;
            }
        }

        public int Level(LineUpgrade upgrade) => economy.Level((int)upgrade);

        /// <summary>Bibopzis on the lot (the starting ones, the shop's and the ones bought).</summary>
        public int Helpers => Rates.Helpers;

        /// <summary>Items per second through the line now: what the Bibopzis bring as the tantrum leaves them, up to the machines.</summary>
        public double ItemsPerSecond => LineModel.Flow(Rates, crew.WorkFactor(Rates.Helpers), MachineCapacity);

        /// <summary>Items per second the machines take now (a buried machine takes less, D13).</summary>
        public double MachineCapacity => crew.MachineCapacity(Rates);

        /// <summary>Money a second one more level of <paramref name="upgrade"/> adds now (D12, <see cref="LineModel.Gain"/>).</summary>
        public double Gain(LineUpgrade upgrade) => LineModel.Gain(tuning, economy, upgrade, Run, terrain.Fraction);

        /// <summary>The rewarded ad was watched: "2× ganho" for its seconds more (false when at its cap).</summary>
        public bool ActivateBoost() => boost.Activate();

        /// <summary>Runs the boosts' clocks (the ad's and a find's) <paramref name="seconds"/> of play.</summary>
        public void TickBoost(double seconds)
        {
            boost.Tick(seconds);
            findBoost.Tick(seconds);
        }

        /// <summary>Runs the finds' clock <paramref name="seconds"/> of play (not during the park's party).</summary>
        public void TickFinds(double seconds) => finds.Tick(seconds);

        /// <summary>
        /// The player is back after the line was saved at <paramref name="savedAtUtcTicks"/> (T6, IR.6): the kit's
        /// <see cref="OfflineEarnings"/> credit the time away (capped; nothing under its minimum or with the clock set back) at
        /// its share of the calm line's money a second (no tantrum while away, D13), paid now, money only (the world is cleaned
        /// only in view). Returns the money paid and the seconds credited (0 and 0 when nothing).
        /// </summary>
        public double ComeBack(long savedAtUtcTicks, long nowUtcTicks, out double creditedSeconds)
        {
            creditedSeconds = offline.CreditedSeconds(savedAtUtcTicks, nowUtcTicks);
            double money = offline.Amount(Rates.MoneyPerSecond, creditedSeconds);
            if (!(money > 0d))
            {
                creditedSeconds = 0d;
                return 0d;
            }

            economy.Earn(LineTuning.MoneyCurrency, money);
            return money;
        }

        /// <summary>
        /// The ad on the "enquanto você estava fora" card was watched: the return's <paramref name="paid"/> money is multiplied
        /// by <see cref="LineTuning.OfflineAdMultiplier"/> (the part beyond what was paid). Returns the extra money.
        /// </summary>
        public double MultiplyComeBack(double paid)
        {
            if (!(paid > 0d) || double.IsInfinity(paid))
            {
                return 0d;
            }

            double extra = Math.Min(double.MaxValue, paid * (tuning.OfflineAdMultiplier - 1d));
            if (!(extra > 0d))
            {
                return 0d;
            }

            economy.Earn(LineTuning.MoneyCurrency, extra);
            return extra;
        }

        /// <summary>The player's tap on the buried machine's button: the repair minigame opens (<see cref="LineCrew.StartRepair"/>).</summary>
        public bool StartRepair() => crew.StartRepair();

        /// <summary>
        /// A tap on the open repair <paramref name="at"/> seconds after its start (D22): a hit pays a few seconds of the calm
        /// line's money, the last one the bonus for clearing the machine; <paramref name="money"/> is what it paid.
        /// </summary>
        public RepairTap TapRepair(double at, out double money)
        {
            RepairTap tap = crew.TapRepair(at);
            double seconds = tap == RepairTap.Hit ? tuning.RepairHitMoneySeconds : tap == RepairTap.Cleared ? tuning.RepairBonusSeconds : 0d;
            money = seconds > 0d ? Pay(seconds * Rates.MoneyPerSecond) : 0d;
            return tap;
        }

        /// <summary>Runs the Bibopzis and the tantrum <paramref name="seconds"/> (the line itself is run by the caller).</summary>
        public void Tick(double seconds)
        {
            crew.Tick(seconds, Rates.Helpers);
            if (!IsParkReady)
            {
                loop.AddPlaySeconds(seconds); // the record's clock (D19): active play on this visit
            }
        }

        /// <summary>
        /// The player's tap during a tantrum's warning: the Bibopzis take cover (false when it is not the time). In time (the
        /// warning) it counts for a mission that asks it.
        /// </summary>
        public bool Protect()
        {
            bool inTime = crew.Phase == TantrumPhase.Warning;
            if (!crew.Protect())
            {
                return false;
            }

            if (inTime)
            {
                Report(MissionKind.Protect, -1, 1d);
            }

            return true;
        }

        /// <summary>
        /// The player's tap on a piece of junk in the air (D19): knocked aside, it pays the calm line's money for
        /// <see cref="LineTuning.DeflectMoneySeconds"/>. Returns the money (0 out of a throw or past its pieces).
        /// </summary>
        public double Deflect()
        {
            if (!crew.Deflect())
            {
                return 0d;
            }

            double money = Pay(tuning.DeflectMoneySeconds * Rates.MoneyPerSecond);
            Report(MissionKind.Deflect, -1, 1d);
            return money;
        }

        /// <summary>
        /// The player's tap on the find showing (D19): money (the calm line's for <see cref="LineTuning.FindMoneySeconds"/>)
        /// or the short boost. False when none shows; <paramref name="money"/> is what it paid (0 for a boost).
        /// </summary>
        public bool TapFind(out FindKind kind, out double money)
        {
            money = 0d;
            if (!finds.Take(out kind))
            {
                return false;
            }

            if (kind == FindKind.Boost)
            {
                findBoost.Activate();
            }
            else
            {
                money = Pay(tuning.FindMoneySeconds * Rates.MoneyPerSecond);
            }

            Report(MissionKind.Find, -1, 1d);
            return true;
        }

        /// <summary>Model index of a machine (0 before its first marked level); the helpers have none.</summary>
        public int Tier(LineUpgrade upgrade) => upgrade == LineUpgrade.Helpers ? 0 : LineModel.Tier(tuning, Level(upgrade));

        public double Price(LineUpgrade upgrade) => economy.CostToBuy((int)upgrade);
        public bool IsMaxed(LineUpgrade upgrade) => economy.IsMaxed((int)upgrade);
        public bool CanBuy(LineUpgrade upgrade) => Sells(upgrade) && economy.CanBuy((int)upgrade);

        /// <summary>True when this world sells <paramref name="upgrade"/>: all but the world's machine, which only a world that has one sells.</summary>
        public bool Sells(LineUpgrade upgrade) => upgrade != LineUpgrade.WorldMachine || Run.HasMachine;

        public bool TryBuy(LineUpgrade upgrade) => TryBuy(upgrade, 1);

        /// <summary>
        /// Buys <paramref name="count"/> levels of <paramref name="upgrade"/> at once (false, and nothing bought, when the money does not
        /// pay them all). A purchase counts for a mission that asks it, and a machine's new model is a win (D19: the first tantrum).
        /// </summary>
        public bool TryBuy(LineUpgrade upgrade, int count)
        {
            int tier = Tier(upgrade);
            if (count < 1 || !Sells(upgrade) || !economy.TryBuy((int)upgrade, count))
            {
                return false;
            }

            Report(MissionKind.Buy, (int)upgrade, count);
            int newTier = Tier(upgrade);
            if (newTier > tier)
            {
                crew.Win();
                Report(MissionKind.ModelChange, -1, newTier - tier);
            }

            return true;
        }

        /// <summary>Buys a level of <paramref name="item"/> in the seed shop (D18) with the seeds to spend.</summary>
        public bool TryBuySeedItem(SeedItem item) => loop.TryBuy(item);

        /// <summary>The world is clean: the park waits for the player to reveal it, and the line no longer cleans.</summary>
        public bool IsParkReady => terrain.IsGoalReached;

        /// <summary>
        /// Items the line sold: pays <c>items × value × boost</c> and cleans <paramref name="items"/> of the world (nothing
        /// past its goal). Returns the money earned (0 for a count that is not finite and above 0).
        /// </summary>
        public double Deliver(double items, double boost = 1d)
        {
            if (!(items > 0d) || double.IsInfinity(items) || !(boost >= 1d) || double.IsInfinity(boost))
            {
                return 0d;
            }

            double money = Math.Min(double.MaxValue, items * Rates.ValuePerItem * boost * crew.ValueFactor); // gold junk (D13)
            economy.Earn(LineTuning.MoneyCurrency, money);
            terrain.Add(items);
            ObservePaintings();
            int areas = AreasCleaned();
            if (areas > areasCleaned)
            {
                int cleanedNow = areas - areasCleaned;
                areasCleaned = areas;
                crew.Win();
                Report(MissionKind.CleanArea, -1, cleanedNow);
            }

            return money;
        }

        // The layers of the pile cleaned on this visit give the pieces of the painting of this world and visit (IR.15c).
        private void ObservePaintings()
        {
            int world = loop.World;
            paintings.Observe(world, loop.Cycle, PileLayers.Done(terrain.Fraction, tuning.WorldLayers(world)),
                tuning.PaintingLayersPerPiece(world));
        }

        // Areas of the lot all clean (the trips' areas, in cleaning order).
        private int AreasCleaned()
        {
            double fraction = terrain.Fraction;
            return fraction >= 1d ? tuning.TripAreaCount : (int)(fraction * tuning.TripAreaCount);
        }

        // Money paid by a hook (a mission, a find, a knocked-aside piece): what the calm line makes, never negative.
        private double Pay(double money)
        {
            money = double.IsNaN(money) ? 0d : Math.Min(double.MaxValue, Math.Max(0d, money));
            economy.Earn(LineTuning.MoneyCurrency, money);
            return money;
        }

        // The player did something a mission may count; a mission done pays at once: seeds every few, money otherwise.
        private void Report(MissionKind kind, int upgrade, double amount)
        {
            MissionChain missions = loop.Missions;
            if (!missions.Report(kind, upgrade, amount))
            {
                return;
            }

            int done = missions.Number - 1;
            lastMissionMoney = 0d;
            lastMissionSeeds = 0d;
            if (MissionChain.PaysSeedsAt(tuning, done))
            {
                lastMissionSeeds = tuning.MissionSeeds;
                loop.EarnSeeds(lastMissionSeeds);
            }
            else
            {
                lastMissionMoney = Pay(Math.Max(tuning.MissionMinReward, tuning.MissionRewardSeconds * Rates.MoneyPerSecond));
            }

            missionsPaid++;
        }

        /// <summary>The park's ad was watched (D18): this park's seeds count twice (false when not ready or already doubled).</summary>
        public bool DoubleParkSeeds() => IsParkReady && loop.DoubleParkSeeds();

        /// <summary>
        /// Once the park was revealed (the goal reached): the seeds of this park are earned, the gallery gets its postcard and the
        /// factory starts anew (D18: money, levels and Bibopzis back to zero) in the next world among the first
        /// <paramref name="openWorlds"/> (the ones the game can show), or the first one again on the next cycle. Returns the
        /// seeds earned (0, and nothing changes, when the park is not ready).
        /// </summary>
        public double FinishWorld(int openWorlds)
        {
            if (!IsParkReady)
            {
                return 0d;
            }

            double seeds = loop.Finish(openWorlds);
            snapshot.Clear();
            economy.TryReadFrom(snapshot); // all at zero: the factory starts anew
            StartWorld(0d);
            return seeds;
        }

        // The cleaning of the loop's current visit, with progress items already cleaned.
        private void StartWorld(double progress)
        {
            terrainCarry += terrain.Revision + 1; // the revision keeps growing across the replaced stage
            terrain = new StageProgress(tuning.CreateWorldGoal(loop.World, loop.Cycle)); // once per world, never per frame
            terrain.TryRestore(0, progress);
            ObservePaintings();
            areasCleaned = AreasCleaned();
            StartCalm();
        }

        /// <summary>True once the player won something on this visit (an area clean, a machine's new model): the tantrums run.</summary>
        public bool HasWon => AreasCleaned() > 0 || Tier(LineUpgrade.Hopper) > 0 || Tier(LineUpgrade.Belt) > 0 || Tier(LineUpgrade.Crusher) > 0
            || Tier(LineUpgrade.WorldMachine) > 0 || Tier(LineUpgrade.Press) > 0;

        /// <summary>True right after a park (or for a new player): nothing played on this visit yet, so the worlds' menu may change it (D19).</summary>
        public bool CanChooseWorld
        {
            get
            {
                if (!(terrain.Progress <= 0d))
                {
                    return false;
                }

                for (int i = 0; i < LineTuning.UpgradeCount; i++)
                {
                    if (economy.Level(i) > 0)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        /// <summary>
        /// The worlds' menu (D19 item 2): the factory, fresh after a park, starts in <paramref name="world"/> instead (a world already
        /// cleaned is played again on its cycle, for less seeds). False, and nothing changes, when the visit was already played or
        /// the world cannot be played.
        /// </summary>
        /// <summary>
        /// A development build's look at <paramref name="world"/>: its first visit, nothing earned in the loop, the line's levels
        /// and money as they were. The caller never saves the result. False, and nothing changes, for a world out of range.
        /// </summary>
        public bool TryJumpTo(int world)
        {
            if (!loop.TryStartAt(world, 0, 0d, 0))
            {
                return false;
            }

            StartWorld(0d);
            return true;
        }

        public bool ChooseWorld(int world, int openWorlds)
        {
            if (!CanChooseWorld || !loop.TryChoose(world, openWorlds))
            {
                return false;
            }

            StartWorld(0d);
            return true;
        }

        /// <summary>
        /// The line starts calm (a load, a new world, a new session of the economy simulation): the tantrum from its calm, waiting
        /// for a first win when there was none yet on this visit (D19), and the finds a whole interval away.
        /// </summary>
        public void StartCalm()
        {
            crew.Reset(waitForWin: !HasWon);
            finds.Reset();
        }

        /// <summary>
        /// The casual player of the economy simulation (docs/economia.md): buys the cheapest upgrade it can afford, again
        /// and again, until nothing fits. Returns how many levels it bought.
        /// </summary>
        public int BuyCheapest()
        {
            int bought = 0;
            while (true)
            {
                int cheapest = -1;
                double price = double.MaxValue;
                for (int i = 0; i < LineTuning.UpgradeCount; i++)
                {
                    if (CanBuy((LineUpgrade)i) && economy.CostToBuy(i) < price)
                    {
                        price = economy.CostToBuy(i);
                        cheapest = i;
                    }
                }

                if (cheapest < 0 || !TryBuy((LineUpgrade)cheapest))
                {
                    return bought;
                }

                bought++;
            }
        }

        /// <summary>The save text at <paramref name="nowUtcTicks"/>: <see cref="SaveVersion"/>, ':', the loop, '/', the kit's codec text, '~' and the paintings' pieces (<see cref="PaintingProgress.Write"/>).</summary>
        public string Save(long nowUtcTicks)
        {
            economy.WriteTo(snapshot);
            snapshot.Stage = 0;
            snapshot.StageProgress = terrain.Progress;
            snapshot.SavedAtUtcTicks = Math.Max(0L, nowUtcTicks);
            return SaveVersion + VersionSeparator + loop.Write() + PartSeparator + IncrementalSaveCodec.Write(snapshot)
                + PaintingSeparator + paintings.Write();
        }

        /// <summary>
        /// Restores a save written by <see cref="Save"/>, or migrates an <see cref="LegacySaveVersion"/> one (<see cref="Migrate"/>).
        /// False, and the line keeps its state, for a missing or unknown version, a refused part (size, format, values) or
        /// levels and money the economy refuses. Returns the save time in <paramref name="savedAtUtcTicks"/> (0 on false).
        /// </summary>
        public bool TryLoad(string text, out long savedAtUtcTicks)
        {
            savedAtUtcTicks = 0L;
            int lineMaxLength = IncrementalSaveCodec.MaxTextLength + WorldLoop.MaxTextLength + SaveVersion.Length + 2;
            if (text == null || text.Length > lineMaxLength + PaintingTextSlack)
            {
                return false;
            }

            // The pieces ride after the line's text (IR.15c, '~' is in neither the loop's nor the codec's alphabet); a save
            // without them (an older one) starts the album empty and gets the pieces its layers already give. A damaged
            // pieces part (malformed, truncated, too long, a bad byte or background) only empties or defaults the album: the
            // line's own fields stay intact (IR.18, T56); only the line's text decides whether the save is refused.
            string paintingText = null;
            int paintingAt = text.IndexOf(PaintingSeparator);
            if (paintingAt >= 0)
            {
                paintingText = text.Substring(paintingAt + 1);
                text = text.Substring(0, paintingAt);
            }

            if (text.Length > lineMaxLength || !TryLoadLine(text, out savedAtUtcTicks))
            {
                return false;
            }

            paintings.TryRead(paintingText);
            ObservePaintings();
            return true;
        }

        private bool TryLoadLine(string text, out long savedAtUtcTicks)
        {
            savedAtUtcTicks = 0L;

            if (HasVersion(text, LegacySaveVersion))
            {
                return Migrate(text.Substring(LegacySaveVersion.Length + 1), out savedAtUtcTicks);
            }

            if (!HasVersion(text, SaveVersion))
            {
                return false;
            }

            int start = SaveVersion.Length + 1;
            int split = text.IndexOf(PartSeparator, start);
            if (split < 0 || !IncrementalSaveCodec.TryRead(text.Substring(split + 1), snapshot) || snapshot.Stage != 0)
            {
                return false;
            }

            string loopText = text.Substring(start, split - start);
            string before = loop.Write();
            if (!loop.TryRead(loopText))
            {
                return false;
            }

            return Restore(snapshot.StageProgress, before, out savedAtUtcTicks);
        }

        /// <summary>
        /// The save of the terrains before D18 (<c>IR2:</c> and the kit's codec text): the terrains were the Lixão's map again
        /// and again with bigger goals and more value, as the cycle is now. The rule (T23): the player is in the Lixão on visit
        /// <c>terrain</c> (terrain 2 = the Lixão's second visit), keeping money, levels and the share of the terrain cleaned; every
        /// terrain cleaned before counts as a Lixão park in the gallery and gives its seeds (without the ad), so nothing is lost
        /// and the next park starts the new loop.
        /// </summary>
        private bool Migrate(string codecText, out long savedAtUtcTicks)
        {
            savedAtUtcTicks = 0L;
            if (!IncrementalSaveCodec.TryRead(codecText, snapshot) || snapshot.Stage < 0 || snapshot.Stage > WorldLoop.MostCycles)
            {
                return false;
            }

            int cleanedTerrains = snapshot.Stage;
            double legacyGoal = Math.Ceiling(LegacyFirstGoal * Math.Pow(LegacyGoalGrowth, cleanedTerrains));
            double share = Math.Min(1d, snapshot.StageProgress / legacyGoal);
            double seeds = 0d;
            for (int visit = 0; visit < cleanedTerrains; visit++)
            {
                seeds += tuning.WorldSeeds(0, visit);
            }

            string before = loop.Write();
            if (!loop.TryStartAt(0, cleanedTerrains, seeds, cleanedTerrains))
            {
                return false;
            }

            return Restore(share * tuning.WorldGoal(0, cleanedTerrains), before, out savedAtUtcTicks);
        }

        // The loop was read: the snapshot's money and levels go into the economy and the world's cleaning restarts at progress.
        // When the economy refuses them, the loop goes back to what it was (before) and the line keeps all of its state.
        private bool Restore(double progress, string loopBefore, out long savedAtUtcTicks)
        {
            savedAtUtcTicks = 0L;
            long savedAt = snapshot.SavedAtUtcTicks;
            if (!(progress >= 0d) || double.IsInfinity(progress) || !economy.TryReadFrom(snapshot))
            {
                loop.TryRead(loopBefore);
                return false;
            }

            StartWorld(progress);
            savedAtUtcTicks = savedAt;
            return true;
        }

        private static bool HasVersion(string text, string version)
        {
            return text.Length > version.Length + 1 && string.CompareOrdinal(text, 0, version, 0, version.Length) == 0
                && text[version.Length] == VersionSeparator;
        }
    }
}
