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
        public WorldRun(double valueMultiplier, double tripScale, int extraHelpers, int specials = 0,
            WorldMachineKind machine = WorldMachineKind.None)
        {
            ValueMultiplier = valueMultiplier;
            TripScale = tripScale;
            ExtraHelpers = extraHelpers;
            Specials = specials;
            Machine = machine;
        }

        /// <summary>The world's own machine on the line (D18), or none.</summary>
        public WorldMachineKind Machine { get; }

        /// <summary>True when the world sells its machine (<see cref="LineUpgrade.WorldMachine"/>).</summary>
        public bool HasMachine => Machine != WorldMachineKind.None;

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
    /// paint the machines wear and the hat the Bibopzis wear, the mission chain (<see cref="MissionChain"/>) and, per world, the
    /// parks of the gallery (how many times it became a park), its record in active play and the record bands it already paid.
    /// <para>The worlds' menu (D19 item 2, IR.5b): the loop keeps its <b>frontier</b> (the next world and cycle of the way
    /// forward, D18); right after a park the player may instead play again a world already cleaned (<see cref="TryChoose"/>), on
    /// the cycle it was last cleaned, for <see cref="LineTuning.ReplaySeedShare"/> of its seeds; the frontier waits. Finishing a
    /// visit faster than a record band not reached before pays that band's seeds once (<see cref="RecordBonus"/>).</para>
    /// Pure and allocation-free after construction; the kit's <see cref="IncrementalEconomy"/> keeps the seeds (two currencies:
    /// to spend, and ever earned) and the shop's levels. Saved as validated text (<see cref="Write"/>):
    /// <c>W3;world;cycle;seeds;earned;doubled;paint;mission;counted;frontierWorld;frontierCycle;hat;visitSeconds;items;shop
    /// levels...;worlds;(parks;best;bands)...</c>; a <c>W2</c> text (IR.5d) or a <c>W1</c> text (IR.5a: three shop items, no paint,
    /// no mission) is read with its world as the frontier, the base hat, and no record yet.
    /// </summary>
    public sealed class WorldLoop
    {
        public const string SaveVersion = "W3";
        /// <summary>The save of IR.5d: no frontier, hat, play time nor records; the parks at its end.</summary>
        public const string PreviousSaveVersion = "W2";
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
        /// <summary>Most record bands the tuning may have.</summary>
        public const int MostBands = 8;
        /// <summary>Highest cycle a save may hold (far beyond play; refuses absurd text).</summary>
        public const int MostCycles = 1000;
        /// <summary>Most active seconds a save may hold for a visit or a record (a year: refuses absurd text).</summary>
        public const double MostSeconds = 365d * 24d * 3600d;
        public const int MaxTextLength = 1024;

        private const char Separator = ';';

        private readonly LineTuning tuning;
        private readonly IncrementalEconomy shop;
        private readonly MissionChain missions;
        private readonly int[] parks;
        private readonly double[] best;
        private readonly int[] bands;
        private int world;
        private int cycle;
        private int frontierWorld;
        private int frontierCycle;
        private bool doubled;
        private int paint;
        private int hat;
        private double visitSeconds;
        private int ownRevision;
        private double lastRecordBonus;
        private bool lastRecord;

        public WorldLoop(LineTuning tuning)
        {
            this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
            shop = new IncrementalEconomy(2, tuning.CreateSeedShop());
            missions = new MissionChain(tuning);
            parks = new int[tuning.WorldCount];
            best = new double[tuning.WorldCount];
            bands = new int[tuning.WorldCount];
        }

        /// <summary>The world the factory works in (0 = Lixão).</summary>
        public int World => world;

        /// <summary>The visit to the worlds: 0 the first time through, then one more each time they come back (D18).</summary>
        public int Cycle => cycle;

        /// <summary>The next world of the way forward and its cycle (what a park leads to unless the player plays one again).</summary>
        public int FrontierWorld => frontierWorld;
        public int FrontierCycle => frontierCycle;

        /// <summary>True when this visit plays again a world already cleaned (D19: it pays less), not the way forward.</summary>
        public bool IsReplay => world != frontierWorld || cycle != frontierCycle;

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

        /// <summary>Grows on every change (world, seeds, shop, paint, hat, missions, gallery); never with the play clock.</summary>
        public int Revision => shop.Revision + ownRevision + missions.Revision;

        /// <summary>How many times <paramref name="worldIndex"/> became a park (the gallery's postcards).</summary>
        public int Parks(int worldIndex) => parks[worldIndex];

        /// <summary>The fewest active seconds a visit of <paramref name="worldIndex"/> took to its park (0 = never cleaned since IR.5b).</summary>
        public double Record(int worldIndex) => best[worldIndex];

        /// <summary>Record bands of <paramref name="worldIndex"/> already paid (0 to <see cref="LineTuning.RecordBandCount"/>).</summary>
        public int RecordBands(int worldIndex) => bands[worldIndex];

        /// <summary>
        /// Active seconds played on this visit (the record's clock; not while the park waits), or <see cref="Untimed"/> for a visit
        /// begun before the clock existed (a save of IR.5d or older, a migrated one): it sets no record and pays no band.
        /// </summary>
        public double VisitSeconds => visitSeconds;

        public const double Untimed = -1d;

        /// <summary>What the last <see cref="Finish"/> paid for record bands, and whether it beat the world's record.</summary>
        public double LastRecordBonus => lastRecordBonus;
        public bool LastWasRecord => lastRecord;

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

        /// <summary>The hat the Bibopzis wear: 0 none (the base), <c>k</c> the kit's work hat <c>k - 1</c> (K.27, looks only).</summary>
        public int Hat => hat;

        /// <summary>True when the Bibopzis can wear hat <paramref name="choice"/>: 0 always; the others in order, as many as bought.</summary>
        public bool OwnsHat(int choice) => choice == 0 || (choice > 0 && choice <= tuning.HatCount && shop.Level((int)SeedItem.Hat) >= choice);

        /// <summary>The Bibopzis wear hat <paramref name="choice"/> (false when it is not owned or already worn).</summary>
        public bool TryWearHat(int choice)
        {
            if (choice == hat || !OwnsHat(choice))
            {
                return false;
            }

            hat = choice;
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

        /// <summary>Runs the visit's play clock (the record's, D19): active play only, never while the park waits.</summary>
        public void AddPlaySeconds(double seconds)
        {
            if (seconds > 0d && !double.IsInfinity(seconds) && visitSeconds >= 0d)
            {
                visitSeconds = Math.Min(MostSeconds, visitSeconds + seconds);
            }
        }

        /// <summary>The money multiplier of the seeds ever earned and the shop: <c>(1 + perSeed × earned) × shop</c>.</summary>
        public double MoneyMultiplier =>
            (1d + tuning.MoneyPerSeed * SeedsEarned) * shop.Effect((int)SeedItem.Multiplier);

        /// <summary>The line on this visit (<see cref="WorldRun"/>).</summary>
        public WorldRun Run => new WorldRun(
            Math.Min(double.MaxValue, tuning.WorldValue(world, cycle) * MoneyMultiplier),
            tuning.WorldTripScale(world),
            (int)shop.Effect((int)SeedItem.ExtraHelper),
            Specials,
            tuning.WorldMachineOf(world));

        /// <summary>Items to clean on this visit.</summary>
        public double Goal => tuning.WorldGoal(world, cycle);

        /// <summary>Seeds this visit's park gives (a replay its share; doubled once its ad was watched), before the record's bonus.</summary>
        public double ParkSeeds => VisitSeeds(world, cycle, IsReplay) * (doubled ? tuning.SeedAdMultiplier : 1d);

        /// <summary>Seeds a park of <paramref name="worldIndex"/> on <paramref name="cycleIndex"/> pays, played again or not (before the ad).</summary>
        public double VisitSeeds(int worldIndex, int cycleIndex, bool replay)
        {
            double seeds = tuning.WorldSeeds(worldIndex, cycleIndex);
            return replay ? Math.Max(1d, Math.Round(seeds * tuning.ReplaySeedShare)) : seeds;
        }

        /// <summary>
        /// Seeds the record bands pay if this visit ended now (D19: "bater o recorde dá bônus uma vez por faixa de tempo"): each
        /// band of the world whose time the visit is under and that was not paid before pays <see cref="LineTuning.RecordBandSeeds"/>.
        /// </summary>
        public double RecordBonus => NewBands() * tuning.RecordBandSeeds(world);

        /// <summary>True when ending the visit now beats the world's record (or sets its first).</summary>
        public bool BeatsRecord => visitSeconds > 0d && (best[world] <= 0d || visitSeconds < best[world]);

        // Bands this visit reaches past the ones already paid.
        private int NewBands()
        {
            if (!(visitSeconds > 0d))
            {
                return 0; // an untimed visit (or none played) reaches no band
            }

            int reached = 0;
            while (reached < tuning.RecordBandCount && visitSeconds <= tuning.RecordBandSeconds(world, reached))
            {
                reached++;
            }

            return Math.Max(0, reached - bands[world]);
        }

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
        /// The world became a park: its seeds are earned (<see cref="ParkSeeds"/> and the <see cref="RecordBonus"/>), the record and
        /// the gallery are kept, and the loop moves on: after a visit of the way forward, the frontier goes to the next world among
        /// the first <paramref name="openWorlds"/> (back to the first one on the next cycle after the last); the next visit is the
        /// frontier's (the player may still choose another, <see cref="TryChoose"/>). Returns the seeds earned.
        /// </summary>
        public double Finish(int openWorlds)
        {
            lastRecordBonus = RecordBonus;
            lastRecord = BeatsRecord;
            double seeds = ParkSeeds + lastRecordBonus;
            shop.Earn(SeedCurrency, seeds);
            shop.Earn(EarnedCurrency, seeds);
            parks[world] = parks[world] == int.MaxValue ? int.MaxValue : parks[world] + 1;
            bands[world] += NewBands();
            if (lastRecord)
            {
                best[world] = Math.Max(1d, visitSeconds);
            }

            if (!IsReplay)
            {
                int open = Math.Max(1, Math.Min(openWorlds, parks.Length));
                if (frontierWorld + 1 < open)
                {
                    frontierWorld++;
                }
                else
                {
                    frontierWorld = 0;
                    frontierCycle = Math.Min(MostCycles, frontierCycle + 1);
                }
            }

            world = frontierWorld;
            cycle = frontierCycle;
            doubled = false;
            visitSeconds = 0d;
            ownRevision++;
            return seeds;
        }

        /// <summary>
        /// The cycle <paramref name="worldIndex"/> is played on when chosen in the menu: the frontier's when it is the frontier's
        /// world, otherwise the last cycle it was cleaned on (-1 when it was never cleaned).
        /// </summary>
        public int CycleOf(int worldIndex)
        {
            if (worldIndex == frontierWorld)
            {
                return frontierCycle;
            }

            int last = worldIndex < frontierWorld ? frontierCycle : frontierCycle - 1;
            return worldIndex >= 0 && worldIndex < parks.Length && parks[worldIndex] > 0 && last >= 0 ? last : -1;
        }

        /// <summary>True when the menu may start <paramref name="worldIndex"/>: open, and the way forward or a world already cleaned.</summary>
        public bool CanPlay(int worldIndex, int openWorlds) =>
            worldIndex >= 0 && worldIndex < Math.Min(openWorlds, parks.Length) && CycleOf(worldIndex) >= 0;

        /// <summary>
        /// The worlds' menu (D19): this visit becomes <paramref name="worldIndex"/> on <see cref="CycleOf"/> (the caller starts the
        /// factory anew there; only before anything was played on the visit). False, and nothing changes, when it cannot be played.
        /// </summary>
        public bool TryChoose(int worldIndex, int openWorlds)
        {
            if (!CanPlay(worldIndex, openWorlds))
            {
                return false;
            }

            if (worldIndex == world && CycleOf(worldIndex) == cycle)
            {
                return true;
            }

            world = worldIndex;
            cycle = CycleOf(worldIndex);
            doubled = false;
            visitSeconds = 0d;
            ownRevision++;
            return true;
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
            world = frontierWorld = worldIndex;
            cycle = frontierCycle = cycleIndex;
            visitSeconds = Untimed; // a migrated visit began before the clock
            parks[worldIndex] = parksOfWorld;
            shop.Earn(SeedCurrency, earned);
            shop.Earn(EarnedCurrency, earned);
            ownRevision++;
            return true;
        }

        /// <summary>A new player: the Lixão's first visit, no seeds, nothing bought, the machines' own paint, no hat, the first mission, an empty gallery.</summary>
        public void Clear()
        {
            world = cycle = frontierWorld = frontierCycle = 0;
            doubled = false;
            paint = 0;
            hat = 0;
            visitSeconds = 0d;
            Array.Clear(parks, 0, parks.Length);
            Array.Clear(best, 0, best.Length);
            Array.Clear(bands, 0, bands.Length);
            missions.Clear();
            shop.TryReadFrom(new IncrementalSnapshot(2, shop.UpgradeCount)); // all at zero (only on a new game or a refused load)
            ownRevision++;
        }

        /// <summary>The save text (culture invariant, round-trip doubles).</summary>
        public string Write()
        {
            CultureInfo invariant = CultureInfo.InvariantCulture;
            var text = new System.Text.StringBuilder(160 + 4 * shop.UpgradeCount + 32 * parks.Length);
            text.Append(SaveVersion).Append(Separator).Append(world.ToString(invariant)).Append(Separator)
                .Append(cycle.ToString(invariant)).Append(Separator)
                .Append(Seeds.ToString("R", invariant)).Append(Separator)
                .Append(SeedsEarned.ToString("R", invariant)).Append(Separator)
                .Append(doubled ? '1' : '0').Append(Separator)
                .Append(paint.ToString(invariant)).Append(Separator)
                .Append(missions.Number.ToString(invariant)).Append(Separator)
                .Append(missions.Count.ToString("R", invariant)).Append(Separator)
                .Append(frontierWorld.ToString(invariant)).Append(Separator)
                .Append(frontierCycle.ToString(invariant)).Append(Separator)
                .Append(hat.ToString(invariant)).Append(Separator)
                .Append(visitSeconds.ToString("R", invariant)).Append(Separator)
                .Append(shop.UpgradeCount.ToString(invariant));
            for (int i = 0; i < shop.UpgradeCount; i++)
            {
                text.Append(Separator).Append(shop.Level(i).ToString(invariant));
            }

            text.Append(Separator).Append(parks.Length.ToString(invariant));
            for (int i = 0; i < parks.Length; i++)
            {
                text.Append(Separator).Append(parks[i].ToString(invariant))
                    .Append(Separator).Append(best[i].ToString("R", invariant))
                    .Append(Separator).Append(bands[i].ToString(invariant));
            }

            return text.ToString();
        }

        /// <summary>
        /// Reads a text of <see cref="Write"/>, of IR.5d (<see cref="PreviousSaveVersion"/>) or of IR.5a (<see cref="LegacySaveVersion"/>).
        /// Everything from storage is checked: size, version, counts, a world of this game, a cycle in range, finite seeds no more
        /// than the ever earned, shop levels the shop accepts (a save with fewer items than the tuning loads with the new ones not
        /// bought), a paint and a hat owned, a mission in range, parks not negative, records and play time finite and in range,
        /// record bands within the tuning's, and a visit that is the frontier's or a world cleaned before on its cycle. A save with
        /// fewer worlds than the tuning loads with the new ones at no park. False, and the loop keeps its state, otherwise.
        /// </summary>
        public bool TryRead(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length > MaxTextLength)
            {
                return false;
            }

            string[] fields = text.Split(Separator);
            bool legacy = fields[0] == LegacySaveVersion;
            bool previous = fields[0] == PreviousSaveVersion;
            if (!legacy && !previous && fields[0] != SaveVersion)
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
            int savedFrontierWorld = savedWorld;
            int savedFrontierCycle = savedCycle;
            int savedHat = 0;
            double savedVisit = Untimed; // older saves: their visit began before the clock
            if (!legacy)
            {
                if (fields.Length < 10
                    || !int.TryParse(fields[6], NumberStyles.None, invariant, out savedPaint)
                    || !int.TryParse(fields[7], NumberStyles.None, invariant, out mission)
                    || !TryAmount(fields[8], out counted))
                {
                    return false;
                }

                int itemsAt = 9;
                if (!previous)
                {
                    if (fields.Length < 14
                        || !int.TryParse(fields[9], NumberStyles.None, invariant, out savedFrontierWorld) || savedFrontierWorld >= parks.Length
                        || !int.TryParse(fields[10], NumberStyles.None, invariant, out savedFrontierCycle) || savedFrontierCycle > MostCycles
                        || !int.TryParse(fields[11], NumberStyles.None, invariant, out savedHat)
                        || !TryVisit(fields[12], out savedVisit))
                    {
                        return false;
                    }

                    itemsAt = 13;
                }

                if (!int.TryParse(fields[itemsAt], NumberStyles.None, invariant, out items) || items < 1 || items > shop.UpgradeCount)
                {
                    return false;
                }

                levelsAt = itemsAt + 1;
            }

            var snapshot = new IncrementalSnapshot(2, shop.UpgradeCount);
            snapshot.Balances[SeedCurrency] = seeds;
            snapshot.Balances[EarnedCurrency] = earned;
            if (fields.Length < levelsAt + items)
            {
                return false;
            }

            for (int i = 0; i < items; i++)
            {
                if (!int.TryParse(fields[levelsAt + i], NumberStyles.None, invariant, out snapshot.Levels[i]))
                {
                    return false;
                }
            }

            var savedParks = new int[parks.Length];
            var savedBest = new double[parks.Length];
            var savedBands = new int[parks.Length];
            int worldsAt = levelsAt + items;
            if (legacy || previous)
            {
                // IR.5a and IR.5d: the parks at the end, one per world, no record.
                if (fields.Length < worldsAt + 1 || fields.Length > worldsAt + parks.Length)
                {
                    return false;
                }

                for (int i = worldsAt; i < fields.Length; i++)
                {
                    if (!int.TryParse(fields[i], NumberStyles.None, invariant, out savedParks[i - worldsAt]))
                    {
                        return false;
                    }
                }
            }
            else
            {
                if (fields.Length < worldsAt + 1 || !int.TryParse(fields[worldsAt], NumberStyles.None, invariant, out int worlds)
                    || worlds < 1 || worlds > parks.Length || fields.Length != worldsAt + 1 + 3 * worlds)
                {
                    return false;
                }

                for (int i = 0; i < worlds; i++)
                {
                    int at = worldsAt + 1 + 3 * i;
                    if (!int.TryParse(fields[at], NumberStyles.None, invariant, out savedParks[i])
                        || !TryAmount(fields[at + 1], out savedBest[i]) || savedBest[i] > MostSeconds
                        || !int.TryParse(fields[at + 2], NumberStyles.None, invariant, out savedBands[i]) || savedBands[i] > tuning.RecordBandCount)
                    {
                        return false;
                    }
                }
            }

            bool paintOwned = savedPaint == 0 || (savedPaint <= tuning.PaintCount && (int)SeedItem.FirstPaint + savedPaint - 1 < items
                && snapshot.Levels[(int)SeedItem.FirstPaint + savedPaint - 1] > 0);
            bool hatOwned = savedHat == 0 || (savedHat <= tuning.HatCount && (int)SeedItem.Hat < items && snapshot.Levels[(int)SeedItem.Hat] >= savedHat);
            if (!paintOwned || !hatOwned || mission > MissionChain.MostMissions || counted >= MissionChain.TargetOf(tuning, mission)
                || !IsVisitOf(savedWorld, savedCycle, savedFrontierWorld, savedFrontierCycle, savedParks)
                || !shop.TryReadFrom(snapshot))
            {
                return false;
            }

            missions.TrySet(mission, counted); // checked above: always takes it
            world = savedWorld;
            cycle = savedCycle;
            frontierWorld = savedFrontierWorld;
            frontierCycle = savedFrontierCycle;
            doubled = fields[5] == "1";
            paint = savedPaint;
            hat = savedHat;
            visitSeconds = savedVisit;
            Array.Copy(savedParks, parks, parks.Length);
            Array.Copy(savedBest, best, best.Length);
            Array.Copy(savedBands, bands, bands.Length);
            ownRevision++;
            return true;
        }

        // A visit a save may hold: the frontier's, or a world cleaned before on the cycle the menu gives it (CycleOf).
        private static bool IsVisitOf(int visitWorld, int visitCycle, int aheadWorld, int aheadCycle, int[] cleaned)
        {
            if (visitWorld == aheadWorld)
            {
                return visitCycle == aheadCycle;
            }

            int last = visitWorld < aheadWorld ? aheadCycle : aheadCycle - 1;
            return cleaned[visitWorld] > 0 && last >= 0 && visitCycle == last;
        }

        // The visit's clock: seconds in range, or "-1", untimed.
        private static bool TryVisit(string field, out double value)
        {
            if (field == "-1")
            {
                value = Untimed;
                return true;
            }

            return TryAmount(field, out value) && value <= MostSeconds;
        }

        private static bool TryAmount(string field, out double value)
        {
            return double.TryParse(field, NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out value)
                && value >= 0d && !double.IsInfinity(value);
        }
    }
}
