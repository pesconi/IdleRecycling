using System;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>What a tap on the repair's bar did.</summary>
    public enum RepairTap
    {
        /// <summary>Nothing: no repair open, or the bar still blinking from a miss.</summary>
        None = 0,
        /// <summary>The marker was out of the green: it only blinks.</summary>
        Miss = 1,
        /// <summary>A piece torn off; the green zone moves and shrinks.</summary>
        Hit = 2,
        /// <summary>The last hit: the machine is free.</summary>
        Cleared = 3,
    }

    /// <summary>
    /// The repair minigame over a buried machine (decision D22), as pure state: a marker goes back and forth along a bar
    /// (positions 0 to 1) and a tap while it is in the green zone is a hit. Every hit moves the zone to the far side of the
    /// bar and makes it narrower; <see cref="LineTuning.RepairHits"/> hits clear the machine. A miss only locks the bar for
    /// <see cref="LineTuning.RepairMissSeconds"/>. Deterministic: where the zone stands comes from the repair's seed and the
    /// hit's number. The game, its captures and the economy simulation run the same class. No allocation after construction.
    /// </summary>
    public sealed class RepairGame
    {
        /// <summary>Places the zone takes on its side of the bar.</summary>
        private const int Places = 5;

        private readonly LineTuning tuning;
        private int seed;
        private double lockedUntil;

        public RepairGame(LineTuning tuning)
        {
            this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
        }

        /// <summary>True from the start to the last hit (or until the repair is closed).</summary>
        public bool Open { get; private set; }

        /// <summary>Seconds since the repair started.</summary>
        public double Elapsed { get; private set; }

        public int Hits { get; private set; }

        /// <summary>Hits that clear the machine.</summary>
        public int Needed => tuning.RepairHits;

        /// <summary>The middle of the green zone on the bar (0 to 1).</summary>
        public double ZoneCentre { get; private set; }

        /// <summary>The green zone's width on the bar: narrower with every hit.</summary>
        public double ZoneWidth => tuning.RepairZone - tuning.RepairZoneShrink * Math.Min(Hits, tuning.RepairHits - 1);

        /// <summary>The marker's place on the bar now (0 to 1).</summary>
        public double Marker => MarkerAt(Elapsed, tuning.RepairMarkerSpeed);

        /// <summary>Seconds the bar still blinks from a miss (taps wait).</summary>
        public double MissLeft => Math.Max(0d, lockedUntil - Elapsed);

        /// <summary>The marker <paramref name="seconds"/> after the start: from 0 to 1 and back, <paramref name="speed"/> bars a second.</summary>
        public static double MarkerAt(double seconds, double speed)
        {
            double travelled = Math.Max(0d, seconds) * speed % 2d;
            return travelled <= 1d ? travelled : 2d - travelled;
        }

        /// <summary>Starts a repair; <paramref name="repairSeed"/> fixes where the zones stand.</summary>
        public void Start(int repairSeed)
        {
            seed = repairSeed & int.MaxValue;
            Elapsed = 0d;
            lockedUntil = 0d;
            Hits = 0;
            Open = true;
            PlaceZone(0d);
        }

        public void Tick(double seconds)
        {
            if (Open && seconds > 0d && !double.IsInfinity(seconds))
            {
                Elapsed += seconds;
            }
        }

        public void Close()
        {
            Open = false;
        }

        /// <summary>A tap <paramref name="at"/> seconds after the start (the game: <see cref="Elapsed"/>, what the player sees).</summary>
        public RepairTap Tap(double at)
        {
            if (!Open || !(at >= lockedUntil) || double.IsInfinity(at))
            {
                return RepairTap.None;
            }

            double marker = MarkerAt(at, tuning.RepairMarkerSpeed);
            if (Math.Abs(marker - ZoneCentre) > ZoneWidth * 0.5d + 1e-9)
            {
                lockedUntil = at + tuning.RepairMissSeconds;
                return RepairTap.Miss;
            }

            Hits++;
            if (Hits >= tuning.RepairHits)
            {
                Open = false;
                return RepairTap.Cleared;
            }

            PlaceZone(marker);
            return RepairTap.Hit;
        }

        /// <summary>
        /// The first moment from <paramref name="earliest"/> on at which the marker crosses the middle of the zone: what the
        /// scripted players (the simulation, the autoplay) aim at.
        /// </summary>
        public double NextCentre(double earliest)
        {
            double speed = tuning.RepairMarkerSpeed;
            double period = 2d / speed;
            double first = ZoneCentre / speed;
            return Math.Min(Next(first, period, earliest), Next(period - first, period, earliest));
        }

        private static double Next(double first, double period, double earliest) =>
            first + Math.Max(0d, Math.Ceiling((earliest - first) / period)) * period;

        // The zone on the side of the bar away from the marker, so that a hit is never followed by a free one.
        private void PlaceZone(double marker)
        {
            double half = ZoneWidth * 0.5d;
            double low = marker < 0.5d ? Math.Min(0.55d, 1d - half) : half;
            double high = marker < 0.5d ? 1d - half : Math.Max(0.45d, half);
            int place = (int)((seed % Places * 2L + Hits * 3L) % Places);
            ZoneCentre = low + (high - low) * place / (Places - 1);
        }
    }
}
