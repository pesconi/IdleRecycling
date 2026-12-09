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
        /// <summary>The runner (D19): a Bibopzi of the crew that walks faster, in the crew from the start of every world.</summary>
        Runner = 3,
        /// <summary>The carrier (D19): a Bibopzi of the crew that carries more.</summary>
        Carrier = 4,
        /// <summary>The tough one (D19): a Bibopzi of the crew back from repairs sooner.</summary>
        Tough = 5,
        /// <summary>The first paint of the machines on sale (looks only); paint <c>k</c> is this plus <c>k</c>.</summary>
        FirstPaint = 6,
    }

    /// <summary>
    /// What one visit to a world gives the line (D18): how much an item is worth over a Lixão item on its first visit (the
    /// world, the cycle, every seed ever earned and the shop's multiplier), how long the trips take over the Lixão's, and the
    /// Bibopzis the shop adds from the start. <see cref="Plain"/> is the Lixão's first visit with nothing earned.
    /// </summary>
    public readonly struct WorldRun
    {
        public WorldRun(double valueMultiplier, double tripScale, int extraHelpers, int specials = 0)
        {
            ValueMultiplier = valueMultiplier;
            TripScale = tripScale;
            ExtraHelpers = extraHelpers;
            Specials = specials;
        }

        public static WorldRun Plain => new WorldRun(1d, 1d, 0);

        public double ValueMultiplier { get; }
        public double TripScale { get; }
        public int ExtraHelpers { get; }

        /// <summary>The special Bibopzis owned (D19): bit <c>i</c> for <see cref="SeedItem.Runner"/> + <c>i</c>.</summary>
        public int Specials { get; }

        /// <summary>True when the special <paramref name="item"/> (runner, carrier, tough) is in the crew.</summary>
        public bool Has(SeedItem item) => (Specials & (1 << ((int)item - (int)SeedItem.Runner))) != 0;
    }


    /// <summary>
    /// The loop of D18 above the line: which world the factory works in and on which visit (the cycle: after the last world
    /// they come back with bigger goals and more seeds), the seeds (earned when a world becomes a park, doubled by the park's
    /// ad, and moderately by missions; every seed ever earned adds money for ever, and the unspent ones buy in the shop), the
    /// shop's levels (D19: the specials and the machines' paints besides the extra Bibopzi, the multiplier and the hats), the
    /// paint the machines wear, the mission chain (<see cref="MissionChain"/>) and the parks of the gallery (how many times each
    /// world became a park). Pure and allocation-free after construction; the kit's <see cref="IncrementalEconomy"/> keeps the
    /// seeds (two currencies: to spend, and ever earned) and the shop's levels. Saved as validated text (<see cref="Write"/>):
    /// <c>W2;world;cycle;seeds;earned;doubled;paint;mission;counted;items;shop levels...;parks...</c>; a <c>W1</c> text (IR.5a:
    /// three shop items, no paint, no mission) is read as the first mission with nothing else bought.
    /// </summary>
    public sealed class WorldLoop
    {
        public const string SaveVersion = "W2";
        public const string LegacySaveVersion = "W1";
        public const int SeedCurrency = 0;
        /// <summary>Every seed ever earned (the money bonus counts these: spending keeps it).</summary>
        public const int EarnedCurrency = 1;
        /// <summary>The shop's items of a <see cref="LegacySaveVersion"/> text (extra Bibopzi, multiplier, hats).</summary>
        public const int LegacyShopItemCount = 3;
        /// <summary>Most worlds a save holds (the tuning has at most as many).</summary>
        public const int MostWorlds = 8;
        /// <summary>Most paints of the machines the tuning may sell.</summary>
        public const int MostPaints = 16;
        /// <summary>Highest cycle a save may hold (far beyond play; refuses absurd text).</summary>
        public const int MostCycles = 1000;
        public const int MaxTextLength = 1024;

        private const char Separator = ';';

        private readonly LineTuning tuning;
        private readonly IncrementalEconomy shop;
        private readonly MissionChain missions;
        private readonly int[] parks;
        private int world;
        private int cycle;
        private bool doubled;
        private int paint;
        private int ownRevision;

        public WorldLoop(LineTuning tuning)
        {
            this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
            shop = new IncrementalEconomy(2, tuning.CreateSeedShop());
            missions = new MissionChain(tuning);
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

        /// <summary>The chain of missions (D19).</summary>
        public MissionChain Missions => missions;

        /// <summary>The shop's items (<see cref="LineTuning.SeedShopCount"/>).</summary>
        public int ShopItemCount => shop.UpgradeCount;

        /// <summary>The worlds of the game (the gallery has a postcard for each).</summary>
        public int WorldCount => parks.Length;

        /// <summary>What a level of the shop's multiplier adds (0.25 = +25%).</summary>
        public double ShopMultiplierStep => tuning.ShopMultiplierStep;

        /// <summary>Grows on every change (world, seeds, shop, paint, missions, gallery).</summary>
        public int Revision => shop.Revision + ownRevision + missions.Revision;

        /// <summary>How many times <paramref name="worldIndex"/> became a park (the gallery's postcards).</summary>
        public int Parks(int worldIndex) => parks[worldIndex];

        public int Level(SeedItem item) => shop.Level((int)item);
        public double Price(SeedItem item) => shop.CostToBuy((int)item);
        public bool IsMaxed(SeedItem item) => shop.IsMaxed((int)item);
        public bool CanBuy(SeedItem item) => shop.CanBuy((int)item);
        public bool TryBuy(SeedItem item) => (int)item >= 0 && (int)item < shop.UpgradeCount && shop.TryBuy((int)item);

        /// <summary>The special Bibopzis owned (bit <c>i</c> for <see cref="SeedItem.Runner"/> + <c>i</c>, <see cref="WorldRun.Specials"/>).</summary>
        public int Specials
        {
            get
            {
                int mask = 0;
                for (int i = 0; i < LineTuning.SpecialCount; i++)
                {
                    mask |= shop.Level((int)SeedItem.Runner + i) > 0 ? 1 << i : 0;
                }

                return mask;
            }
        }

        /// <summary>The paint the machines wear: 0 their own, <c>k</c> the shop's paint <c>k - 1</c> (D19, looks only).</summary>
        public int Paint => paint;

        /// <summary>True when the machines can wear paint <paramref name="choice"/> (0 always; the others once bought).</summary>
        public bool OwnsPaint(int choice) => choice == 0
            || (choice > 0 && choice <= tuning.PaintCount && shop.Level((int)SeedItem.FirstPaint + choice - 1) > 0);

        /// <summary>The machines wear paint <paramref name="choice"/> (false when it is not owned or already worn).</summary>
        public bool TryWear(int choice)
        {
            if (choice == paint || !OwnsPaint(choice))
            {
                return false;
            }

            paint = choice;
            ownRevision++;
            return true;
        }

        /// <summary>Seeds earned outside a park (a mission, D19): to spend, and counted in the money bonus for ever.</summary>
        public void EarnSeeds(double seeds)
        {
            if (!(seeds > 0d) || double.IsInfinity(seeds))
            {
                return;
            }

            shop.Earn(SeedCurrency, seeds);
            shop.Earn(EarnedCurrency, seeds);
        }

        /// <summary>The money multiplier of the seeds ever earned and the shop: <c>(1 + perSeed × earned) × shop</c>.</summary>
        public double MoneyMultiplier =>
            (1d + tuning.MoneyPerSeed * SeedsEarned) * shop.Effect((int)SeedItem.Multiplier);

        /// <summary>The line on this visit (<see cref="WorldRun"/>).</summary>
        public WorldRun Run => new WorldRun(
            Math.Min(double.MaxValue, tuning.WorldValue(world, cycle) * MoneyMultiplier),
            tuning.WorldTripScale(world),
            (int)shop.Effect((int)SeedItem.ExtraHelper),
            Specials);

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

        /// <summary>A new player: the Lixão's first visit, no seeds, nothing bought, the machines' own paint, the first mission, an empty gallery.</summary>
        public void Clear()
        {
            world = 0;
            cycle = 0;
            doubled = false;
            paint = 0;
            Array.Clear(parks, 0, parks.Length);
            missions.Clear();
            shop.TryReadFrom(new IncrementalSnapshot(2, shop.UpgradeCount)); // all at zero (only on a new game or a refused load)
            ownRevision++;
        }

        /// <summary>The save text (culture invariant, round-trip doubles).</summary>
        public string Write()
        {
            CultureInfo invariant = CultureInfo.InvariantCulture;
            var text = new System.Text.StringBuilder(96 + 4 * shop.UpgradeCount + 12 * parks.Length);
            text.Append(SaveVersion).Append(Separator).Append(world.ToString(invariant)).Append(Separator)
                .Append(cycle.ToString(invariant)).Append(Separator)
                .Append(Seeds.ToString("R", invariant)).Append(Separator)
                .Append(SeedsEarned.ToString("R", invariant)).Append(Separator)
                .Append(doubled ? '1' : '0').Append(Separator)
                .Append(paint.ToString(invariant)).Append(Separator)
                .Append(missions.Number.ToString(invariant)).Append(Separator)
                .Append(missions.Count.ToString("R", invariant)).Append(Separator)
                .Append(shop.UpgradeCount.ToString(invariant));
            for (int i = 0; i < shop.UpgradeCount; i++)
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
        /// Reads a text of <see cref="Write"/>, or of IR.5a (<see cref="LegacySaveVersion"/>). Everything from storage is checked:
        /// size, version, counts, a world of this game, a cycle in range, finite seeds no more than the ever earned, shop levels
        /// the shop accepts (a save with fewer items than the tuning loads with the new ones not bought), a paint owned, a mission
        /// in range, parks not negative. A save with fewer worlds than the tuning loads with the new ones at no park. False, and
        /// the loop keeps its state, otherwise.
        /// </summary>
        public bool TryRead(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length > MaxTextLength)
            {
                return false;
            }

            string[] fields = text.Split(Separator);
            bool legacy = fields[0] == LegacySaveVersion;
            if (!legacy && fields[0] != SaveVersion)
            {
                return false;
            }

            CultureInfo invariant = CultureInfo.InvariantCulture;
            if (fields.Length < 6
                || !int.TryParse(fields[1], NumberStyles.None, invariant, out int savedWorld) || savedWorld >= parks.Length
                || !int.TryParse(fields[2], NumberStyles.None, invariant, out int savedCycle) || savedCycle > MostCycles
                || !TryAmount(fields[3], out double seeds) || !TryAmount(fields[4], out double earned) || seeds > earned
                || (fields[5] != "0" && fields[5] != "1"))
            {
                return false;
            }

            int savedPaint = 0;
            int mission = 0;
            double counted = 0d;
            int items = LegacyShopItemCount;
            int levelsAt = 6;
            if (!legacy)
            {
                if (fields.Length < 10
                    || !int.TryParse(fields[6], NumberStyles.None, invariant, out savedPaint)
                    || !int.TryParse(fields[7], NumberStyles.None, invariant, out mission)
                    || !TryAmount(fields[8], out counted)
                    || !int.TryParse(fields[9], NumberStyles.None, invariant, out items) || items < 1 || items > shop.UpgradeCount)
                {
                    return false;
                }

                levelsAt = 10;
            }

            int parksAt = levelsAt + items;
            if (fields.Length < parksAt + 1 || fields.Length > parksAt + parks.Length)
            {
                return false;
            }

            var snapshot = new IncrementalSnapshot(2, shop.UpgradeCount);
            snapshot.Balances[SeedCurrency] = seeds;
            snapshot.Balances[EarnedCurrency] = earned;
            for (int i = 0; i < items; i++)
            {
                if (!int.TryParse(fields[levelsAt + i], NumberStyles.None, invariant, out snapshot.Levels[i]))
                {
                    return false;
                }
            }

            var savedParks = new int[parks.Length];
            for (int i = parksAt; i < fields.Length; i++)
            {
                if (!int.TryParse(fields[i], NumberStyles.None, invariant, out savedParks[i - parksAt]))
                {
                    return false;
                }
            }

            bool paintOwned = savedPaint == 0 || (savedPaint <= tuning.PaintCount && (int)SeedItem.FirstPaint + savedPaint - 1 < items
                && snapshot.Levels[(int)SeedItem.FirstPaint + savedPaint - 1] > 0);
            if (!paintOwned || mission > MissionChain.MostMissions || counted >= MissionChain.TargetOf(tuning, mission)
                || !shop.TryReadFrom(snapshot))
            {
                return false;
            }

            missions.TrySet(mission, counted); // checked above: always takes it
            world = savedWorld;
            cycle = savedCycle;
            doubled = fields[5] == "1";
            paint = savedPaint;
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
