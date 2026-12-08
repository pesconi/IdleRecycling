using System;
using System.Globalization;
using JungleDegree.StudioKit.Incremental;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>What the seed shop sells (D18), in the order of <see cref="LineTuning.CreateSeedShop"/>.</summary>
    public enum SeedItem
    {
        /// <summary>One more Bibopzi from the start of every world, per level.</summary>
        ExtraHelper = 0,
        /// <summary>The money multiplier, +<see cref="LineTuning.ShopMultiplierStep"/> per level.</summary>
        Multiplier = 1,
        /// <summary>A hat for the Bibopzis, per level: looks only (the hats come from the kit, K.27).</summary>
        Hat = 2,
    }

    /// <summary>
    /// What one visit to a world gives the line (D18): how much an item is worth over a Lixão item on its first visit (the
    /// world, the cycle, every seed ever earned and the shop's multiplier), how long the trips take over the Lixão's, and the
    /// Bibopzis the shop adds from the start. <see cref="Plain"/> is the Lixão's first visit with nothing earned.
    /// </summary>
    public readonly struct WorldRun
    {
        public WorldRun(double valueMultiplier, double tripScale, int extraHelpers)
        {
            ValueMultiplier = valueMultiplier;
            TripScale = tripScale;
            ExtraHelpers = extraHelpers;
        }

        public static WorldRun Plain => new WorldRun(1d, 1d, 0);

        public double ValueMultiplier { get; }
        public double TripScale { get; }
        public int ExtraHelpers { get; }
    }

    /// <summary>
    /// The loop of D18 above the line: which world the factory works in and on which visit (the cycle: after the last world
    /// they come back with bigger goals and more seeds), the seeds (earned when a world becomes a park, doubled by the park's
    /// ad; every seed ever earned adds money for ever, and the unspent ones buy in the shop), the shop's levels and the parks
    /// of the gallery (how many times each world became a park). Pure and allocation-free after construction; the kit's
    /// <see cref="IncrementalEconomy"/> keeps the seeds (two currencies: to spend, and ever earned) and the shop's levels.
    /// Saved as validated text (<see cref="Write"/>): <c>W1;world;cycle;seeds;earned;doubled;shop levels...;parks...</c>.
    /// </summary>
    public sealed class WorldLoop
    {
        public const string SaveVersion = "W1";
        public const int SeedCurrency = 0;
        /// <summary>Every seed ever earned (the money bonus counts these: spending keeps it).</summary>
        public const int EarnedCurrency = 1;
        public const int ShopItemCount = 3;
        /// <summary>Most worlds a save holds (the tuning has at most as many).</summary>
        public const int MostWorlds = 8;
        /// <summary>Highest cycle a save may hold (far beyond play; refuses absurd text).</summary>
        public const int MostCycles = 1000;
        public const int MaxTextLength = 1024;

        private const char Separator = ';';

        private readonly LineTuning tuning;
        private readonly IncrementalEconomy shop;
        private readonly int[] parks;
        private int world;
        private int cycle;
        private bool doubled;
        private int ownRevision;

        public WorldLoop(LineTuning tuning)
        {
            this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
            shop = new IncrementalEconomy(2, tuning.CreateSeedShop());
            parks = new int[tuning.WorldCount];
        }

        /// <summary>The world the factory works in (0 = Lixão).</summary>
        public int World => world;

        /// <summary>The visit to the worlds: 0 the first time through, then one more each time they come back (D18).</summary>
        public int Cycle => cycle;

        /// <summary>Seeds to spend in the shop.</summary>
        public double Seeds => shop.Balance(SeedCurrency);

        /// <summary>Every seed ever earned.</summary>
        public double SeedsEarned => shop.Balance(EarnedCurrency);

        /// <summary>True once this visit's park ad was watched: its seeds count twice when the world is finished.</summary>
        public bool SeedsDoubled => doubled;

        public IncrementalEconomy Shop => shop;

        /// <summary>The worlds of the game (the gallery has a postcard for each).</summary>
        public int WorldCount => parks.Length;

        /// <summary>What a level of the shop's multiplier adds (0.25 = +25%).</summary>
        public double ShopMultiplierStep => tuning.ShopMultiplierStep;

        /// <summary>Grows on every change (world, seeds, shop, gallery).</summary>
        public int Revision => shop.Revision + ownRevision;

        /// <summary>How many times <paramref name="worldIndex"/> became a park (the gallery's postcards).</summary>
        public int Parks(int worldIndex) => parks[worldIndex];

        public int Level(SeedItem item) => shop.Level((int)item);
        public double Price(SeedItem item) => shop.CostToBuy((int)item);
        public bool IsMaxed(SeedItem item) => shop.IsMaxed((int)item);
        public bool CanBuy(SeedItem item) => shop.CanBuy((int)item);
        public bool TryBuy(SeedItem item) => shop.TryBuy((int)item);

        /// <summary>The money multiplier of the seeds ever earned and the shop: <c>(1 + perSeed × earned) × shop</c>.</summary>
        public double MoneyMultiplier =>
            (1d + tuning.MoneyPerSeed * SeedsEarned) * shop.Effect((int)SeedItem.Multiplier);

        /// <summary>The line on this visit (<see cref="WorldRun"/>).</summary>
        public WorldRun Run => new WorldRun(
            Math.Min(double.MaxValue, tuning.WorldValue(world, cycle) * MoneyMultiplier),
            tuning.WorldTripScale(world),
            (int)shop.Effect((int)SeedItem.ExtraHelper));

        /// <summary>Items to clean on this visit.</summary>
        public double Goal => tuning.WorldGoal(world, cycle);

        /// <summary>Seeds this visit's park gives (doubled once its ad was watched).</summary>
        public double ParkSeeds => tuning.WorldSeeds(world, cycle) * (doubled ? tuning.SeedAdMultiplier : 1d);

        /// <summary>The park's ad was watched: its seeds count twice (false when they already did).</summary>
        public bool DoubleParkSeeds()
        {
            if (doubled)
            {
                return false;
            }

            doubled = true;
            ownRevision++;
            return true;
        }

        /// <summary>
        /// The world became a park: its seeds are earned (<see cref="ParkSeeds"/>), the gallery gets its postcard, and the loop
        /// moves on to the next world among the first <paramref name="openWorlds"/> (the ones the game can show), back to the
        /// first one on the next cycle after the last. Returns the seeds earned.
        /// </summary>
        public double Finish(int openWorlds)
        {
            double seeds = ParkSeeds;
            shop.Earn(SeedCurrency, seeds);
            shop.Earn(EarnedCurrency, seeds);
            parks[world] = parks[world] == int.MaxValue ? int.MaxValue : parks[world] + 1;
            int open = Math.Max(1, Math.Min(openWorlds, parks.Length));
            if (world + 1 < open)
            {
                world++;
            }
            else
            {
                world = 0;
                cycle = Math.Min(MostCycles, cycle + 1);
            }

            doubled = false;
            ownRevision++;
            return seeds;
        }

        /// <summary>
        /// Puts the loop at <paramref name="worldIndex"/> on visit <paramref name="cycleIndex"/> with <paramref name="earned"/>
        /// seeds earned (all of them unspent) and <paramref name="parksOfWorld"/> parks of that world in the gallery: a migrated save
        /// (<see cref="LineSession"/>). False, and nothing changes, for values out of range.
        /// </summary>
        public bool TryStartAt(int worldIndex, int cycleIndex, double earned, int parksOfWorld)
        {
            if (worldIndex < 0 || worldIndex >= parks.Length || cycleIndex < 0 || cycleIndex > MostCycles
                || !(earned >= 0d) || double.IsInfinity(earned) || parksOfWorld < 0)
            {
                return false;
            }

            Clear();
            world = worldIndex;
            cycle = cycleIndex;
            parks[worldIndex] = parksOfWorld;
            shop.Earn(SeedCurrency, earned);
            shop.Earn(EarnedCurrency, earned);
            ownRevision++;
            return true;
        }

        /// <summary>A new player: the Lixão's first visit, no seeds, nothing bought, an empty gallery.</summary>
        public void Clear()
        {
            world = 0;
            cycle = 0;
            doubled = false;
            Array.Clear(parks, 0, parks.Length);
            shop.TryReadFrom(new IncrementalSnapshot(2, ShopItemCount)); // all at zero (only on a new game or a refused load)
            ownRevision++;
        }

        /// <summary>The save text (culture invariant, round-trip doubles).</summary>
        public string Write()
        {
            CultureInfo invariant = CultureInfo.InvariantCulture;
            var text = new System.Text.StringBuilder(64 + 12 * parks.Length);
            text.Append(SaveVersion).Append(Separator).Append(world.ToString(invariant)).Append(Separator)
                .Append(cycle.ToString(invariant)).Append(Separator)
                .Append(Seeds.ToString("R", invariant)).Append(Separator)
                .Append(SeedsEarned.ToString("R", invariant)).Append(Separator)
                .Append(doubled ? '1' : '0');
            for (int i = 0; i < ShopItemCount; i++)
            {
                text.Append(Separator).Append(shop.Level(i).ToString(invariant));
            }

            for (int i = 0; i < parks.Length; i++)
            {
                text.Append(Separator).Append(parks[i].ToString(invariant));
            }

            return text.ToString();
        }

        /// <summary>
        /// Reads a text of <see cref="Write"/>. Everything from storage is checked: size, version, counts, a world of this game,
        /// a cycle in range, finite seeds no more than the ever earned, shop levels the shop accepts, parks not negative. A save
        /// with fewer worlds than the tuning loads with the new ones at no park. False, and the loop keeps its state, otherwise.
        /// </summary>
        public bool TryRead(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length > MaxTextLength)
            {
                return false;
            }

            string[] fields = text.Split(Separator);
            int fixedFields = 6 + ShopItemCount;
            if (fields.Length < fixedFields + 1 || fields.Length > fixedFields + parks.Length || fields[0] != SaveVersion)
            {
                return false;
            }

            CultureInfo invariant = CultureInfo.InvariantCulture;
            var snapshot = new IncrementalSnapshot(2, ShopItemCount);
            if (!int.TryParse(fields[1], NumberStyles.None, invariant, out int savedWorld) || savedWorld >= parks.Length
                || !int.TryParse(fields[2], NumberStyles.None, invariant, out int savedCycle) || savedCycle > MostCycles
                || !TryAmount(fields[3], out double seeds) || !TryAmount(fields[4], out double earned) || seeds > earned
                || (fields[5] != "0" && fields[5] != "1"))
            {
                return false;
            }

            snapshot.Balances[SeedCurrency] = seeds;
            snapshot.Balances[EarnedCurrency] = earned;
            for (int i = 0; i < ShopItemCount; i++)
            {
                if (!int.TryParse(fields[6 + i], NumberStyles.None, invariant, out snapshot.Levels[i]))
                {
                    return false;
                }
            }

            var savedParks = new int[parks.Length];
            for (int i = fixedFields; i < fields.Length; i++)
            {
                if (!int.TryParse(fields[i], NumberStyles.None, invariant, out savedParks[i - fixedFields]))
                {
                    return false;
                }
            }

            if (!shop.TryReadFrom(snapshot))
            {
                return false;
            }

            world = savedWorld;
            cycle = savedCycle;
            doubled = fields[5] == "1";
            Array.Copy(savedParks, parks, parks.Length);
            ownRevision++;
            return true;
        }

        private static bool TryAmount(string field, out double value)
        {
            return double.TryParse(field, NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out value)
                && value >= 0d && !double.IsInfinity(value);
        }
    }
}
