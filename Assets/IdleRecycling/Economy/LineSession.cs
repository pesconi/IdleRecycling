using System;
using JungleDegree.StudioKit.Incremental;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>
    /// One player's line: the kit's economy (money and the four upgrades' levels), the terrain being cleaned and the
    /// Bibopzis with the villain's tantrum (<see cref="LineCrew"/>, decision D4), with the rates of <see cref="LineModel"/>
    /// cached by revision. The game ticks it (<see cref="Tick"/>), runs the line at <see cref="ItemsPerSecond"/> and delivers
    /// items here as the line sells them (money and cleaning move together, as in the economy simulation:
    /// <c>money = items × value × boost</c>, <c>terrain += items</c>), buys upgrades and opens the next terrain once the park
    /// is revealed. Saved as versioned text (<see cref="Save"/>): <c>IR2:</c> and the kit's validated
    /// <see cref="IncrementalSaveCodec"/> text (the tantrum is not saved). No allocation per frame.
    /// </summary>
    public sealed class LineSession
    {
        /// <summary>
        /// Version of the game's save text. IR2 (D4): the Bibopzis' level counts the ones bought beyond the first; the IR1
        /// saves of the old line (no real players had them) are refused and the line starts anew.
        /// </summary>
        public const string SaveVersion = "IR2";

        private const char VersionSeparator = ':';

        private readonly LineTuning tuning;
        private readonly IncrementalEconomy economy;
        private readonly StageProgress terrain;
        private readonly IncrementalSnapshot snapshot;
        private readonly LineCrew crew;
        private readonly TimedMultiplier boost;
        private readonly OfflineEarnings offline;
        private LineRates rates;
        private int ratesEconomyRevision = -1;
        private int ratesTerrainStage = -1;
        private int ratesArea = -1;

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
            terrain = new StageProgress(tuning.CreateTerrainGoals());
            snapshot = new IncrementalSnapshot(LineTuning.CurrencyCount, LineTuning.UpgradeCount);
            crew = new LineCrew(tuning);
            boost = tuning.CreateAdBoost();
            offline = tuning.CreateOffline();
        }

        public LineTuning Tuning => tuning;
        public IncrementalEconomy Economy => economy;
        public StageProgress Terrain => terrain;
        public LineCrew Crew => crew;

        /// <summary>
        /// The rewarded ad's "2× ganho" (T7: money, not cleaning), run on play time by the game (<see cref="TickBoost"/>). Not
        /// saved: a boost does not run while away, as in the economy simulation.
        /// </summary>
        public TimedMultiplier Boost => boost;

        /// <summary>Money multiplier now: the ad's while it runs, 1 otherwise.</summary>
        public double BoostFactor => boost.Current;
        public double Money => economy.Balance(LineTuning.MoneyCurrency);

        /// <summary>Grows on every change of money, levels or terrain (the HUD and the views redraw on it).</summary>
        public int Revision => economy.Revision + terrain.Revision;

        /// <summary>What the line does now (recomputed when a level, the terrain or the area being cleaned changed).</summary>
        public LineRates Rates
        {
            get
            {
                int area = tuning.TripArea(terrain.Fraction);
                if (ratesEconomyRevision != economy.Revision || ratesTerrainStage != terrain.Stage || ratesArea != area)
                {
                    rates = LineModel.Compute(tuning, economy, terrain.Stage, terrain.Fraction);
                    ratesEconomyRevision = economy.Revision;
                    ratesTerrainStage = terrain.Stage;
                    ratesArea = area;
                }

                return rates;
            }
        }

        public int Level(LineUpgrade upgrade) => economy.Level((int)upgrade);

        /// <summary>Bibopzis on the lot (the starting ones plus the ones bought).</summary>
        public int Helpers => Rates.Helpers;

        /// <summary>Items per second through the line now: what the Bibopzis bring as the tantrum leaves them, up to the machines.</summary>
        public double ItemsPerSecond => LineModel.Flow(Rates, crew.WorkFactor(Rates.Helpers), MachineCapacity);

        /// <summary>Items per second the machines take now (a buried machine takes less, D13).</summary>
        public double MachineCapacity => crew.MachineCapacity(Rates);

        /// <summary>Money a second one more level of <paramref name="upgrade"/> adds now (D12, <see cref="LineModel.Gain"/>).</summary>
        public double Gain(LineUpgrade upgrade) => LineModel.Gain(tuning, economy, upgrade, terrain.Stage, terrain.Fraction);

        /// <summary>The rewarded ad was watched: "2× ganho" for its seconds more (false when at its cap).</summary>
        public bool ActivateBoost() => boost.Activate();

        /// <summary>Runs the boost's clock <paramref name="seconds"/> of play.</summary>
        public void TickBoost(double seconds) => boost.Tick(seconds);

        /// <summary>
        /// The player is back after the line was saved at <paramref name="savedAtUtcTicks"/> (T6, IR.6): the kit's
        /// <see cref="OfflineEarnings"/> credit the time away (capped; nothing under its minimum or with the clock set back) at
        /// its share of the calm line's money a second (no tantrum while away, D13), paid now, money only (the terrain is cleaned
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

        /// <summary>The player's tap on the buried machine: dug out at once (false when none is buried).</summary>
        public bool Unbury() => crew.Unbury();

        /// <summary>Runs the Bibopzis and the tantrum <paramref name="seconds"/> (the line itself is run by the caller).</summary>
        public void Tick(double seconds) => crew.Tick(seconds, Rates.Helpers);

        /// <summary>The player's tap during a tantrum's warning: the Bibopzis take cover (false when it is not the time).</summary>
        public bool Protect() => crew.Protect();

        /// <summary>Model index of a machine (0 before its first marked level); the helpers have none.</summary>
        public int Tier(LineUpgrade upgrade) => upgrade == LineUpgrade.Helpers ? 0 : LineModel.Tier(tuning, Level(upgrade));

        public double Price(LineUpgrade upgrade) => economy.CostToBuy((int)upgrade);
        public bool IsMaxed(LineUpgrade upgrade) => economy.IsMaxed((int)upgrade);
        public bool CanBuy(LineUpgrade upgrade) => economy.CanBuy((int)upgrade);

        public bool TryBuy(LineUpgrade upgrade) => economy.TryBuy((int)upgrade);

        /// <summary>The terrain is clean: the park waits for the player to reveal it, and the line no longer cleans.</summary>
        public bool IsParkReady => terrain.IsGoalReached;

        /// <summary>
        /// Items the line sold: pays <c>items × value × boost</c> and cleans <paramref name="items"/> of the terrain (nothing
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
            return money;
        }

        /// <summary>Opens the next terrain once the park was revealed (the goal reached); false otherwise.</summary>
        public bool TryOpenNextTerrain()
        {
            if (!terrain.TryAdvance())
            {
                return false;
            }

            crew.Reset();
            return true;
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
                    if (economy.CanBuy(i) && economy.CostToBuy(i) < price)
                    {
                        price = economy.CostToBuy(i);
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

        /// <summary>The save text at <paramref name="nowUtcTicks"/>: <see cref="SaveVersion"/>, ':' and the kit's codec text.</summary>
        public string Save(long nowUtcTicks)
        {
            economy.WriteTo(snapshot);
            snapshot.Stage = terrain.Stage;
            snapshot.StageProgress = terrain.Progress;
            snapshot.SavedAtUtcTicks = Math.Max(0L, nowUtcTicks);
            return SaveVersion + VersionSeparator + IncrementalSaveCodec.Write(snapshot);
        }

        /// <summary>
        /// Restores a save written by <see cref="Save"/>. False, and the line keeps its state, for a missing or unknown
        /// version, a codec refusal (size, format, values) or levels and money the economy refuses. Returns the save time
        /// in <paramref name="savedAtUtcTicks"/> (0 on false).
        /// </summary>
        public bool TryLoad(string text, out long savedAtUtcTicks)
        {
            savedAtUtcTicks = 0L;
            int prefix = SaveVersion.Length + 1;
            if (text == null || text.Length <= prefix || text.Length > IncrementalSaveCodec.MaxTextLength + prefix
                || string.CompareOrdinal(text, 0, SaveVersion, 0, SaveVersion.Length) != 0 || text[SaveVersion.Length] != VersionSeparator)
            {
                return false;
            }

            if (!IncrementalSaveCodec.TryRead(text.Substring(prefix), snapshot) || snapshot.Stage < 0)
            {
                return false;
            }

            int stage = snapshot.Stage;
            double progress = snapshot.StageProgress;
            long savedAt = snapshot.SavedAtUtcTicks;
            int oldStage = terrain.Stage;
            double oldProgress = terrain.Progress;
            if (!terrain.TryRestore(stage, progress))
            {
                return false;
            }

            if (!economy.TryReadFrom(snapshot))
            {
                terrain.TryRestore(oldStage, oldProgress); // the economy refused: the line keeps all of its state
                return false;
            }

            savedAtUtcTicks = savedAt;
            crew.Reset();
            return true;
        }
    }
}
