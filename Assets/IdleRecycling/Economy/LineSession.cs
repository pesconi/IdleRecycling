using System;
using JungleDegree.StudioKit.Incremental;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>
    /// One player's line: the kit's economy (money and the four upgrades' levels) and the terrain being cleaned, with the
    /// rates of <see cref="LineModel"/> cached by revision. The game delivers items here as the line sells them (money and
    /// cleaning move together, as in the economy simulation: <c>money = items × value × boost</c>, <c>terrain += items</c>),
    /// buys upgrades and opens the next terrain once the park is revealed. Saved as versioned text (<see cref="Save"/>):
    /// <c>IR1:</c> and the kit's validated <see cref="IncrementalSaveCodec"/> text. No allocation per frame.
    /// </summary>
    public sealed class LineSession
    {
        /// <summary>Version of the game's save text; a new version keeps reading the old ones (decision T11).</summary>
        public const string SaveVersion = "IR1";

        private const char VersionSeparator = ':';

        private readonly LineTuning tuning;
        private readonly IncrementalEconomy economy;
        private readonly StageProgress terrain;
        private readonly IncrementalSnapshot snapshot;
        private LineRates rates;
        private int ratesEconomyRevision = -1;
        private int ratesTerrainStage = -1;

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
        }

        public LineTuning Tuning => tuning;
        public IncrementalEconomy Economy => economy;
        public StageProgress Terrain => terrain;
        public double Money => economy.Balance(LineTuning.MoneyCurrency);

        /// <summary>Grows on every change of money, levels or terrain (the HUD and the views redraw on it).</summary>
        public int Revision => economy.Revision + terrain.Revision;

        /// <summary>What the line does now (recomputed when a level or the terrain changed).</summary>
        public LineRates Rates
        {
            get
            {
                if (ratesEconomyRevision != economy.Revision || ratesTerrainStage != terrain.Stage)
                {
                    rates = LineModel.Compute(tuning, economy, terrain.Stage);
                    ratesEconomyRevision = economy.Revision;
                    ratesTerrainStage = terrain.Stage;
                }

                return rates;
            }
        }

        public int Level(LineUpgrade upgrade) => economy.Level((int)upgrade);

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

            double money = Math.Min(double.MaxValue, items * Rates.ValuePerItem * boost);
            economy.Earn(LineTuning.MoneyCurrency, money);
            terrain.Add(items);
            return money;
        }

        /// <summary>Opens the next terrain once the park was revealed (the goal reached); false otherwise.</summary>
        public bool TryOpenNextTerrain() => terrain.TryAdvance();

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
            return true;
        }
    }
}
