using System;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>What a find gives when tapped (D19): never seeds.</summary>
    public enum FindKind
    {
        /// <summary>Money: the calm line's for <see cref="LineTuning.FindMoneySeconds"/>.</summary>
        Money = 0,
        /// <summary>A short boost of the money (<see cref="LineTuning.CreateFindBoost"/>).</summary>
        Boost = 1,
    }

    /// <summary>
    /// When the rare finds of D19 show: one every <see cref="LineTuning.FindMinSeconds"/> to <see cref="LineTuning.FindMaxSeconds"/>
    /// of play (spread by the golden ratio, no randomness), each for <see cref="LineTuning.FindShownSeconds"/>, alternately on the
    /// belt and on the lot; every <see cref="LineTuning.FindBoostEvery"/>th is a boost, the others money. A tap while one shows
    /// takes it (<see cref="Take"/>). Pure, no allocation, not saved (a loaded game waits a whole interval for its first find).
    /// </summary>
    public sealed class FindClock
    {
        private const double Golden = 0.6180339887498949d;

        private readonly LineTuning tuning;
        private double untilNext;
        private double shownLeft;
        private int number;
        private int revision;

        public FindClock(LineTuning tuning)
        {
            this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
            Reset();
        }

        /// <summary>True while a find waits to be tapped.</summary>
        public bool Showing => shownLeft > 0d;

        /// <summary>Seconds the find showing stays (0 when none).</summary>
        public double ShownLeft => shownLeft;

        /// <summary>Finds shown so far; the one showing is number <see cref="Number"/> - 1.</summary>
        public int Number => number;

        /// <summary>What the find showing gives.</summary>
        public FindKind Kind => KindOf(tuning, Math.Max(0, number - 1));

        /// <summary>True when the find showing lies on the belt, false on the lot.</summary>
        public bool OnBelt => (Math.Max(0, number - 1) & 1) == 0;

        /// <summary>Grows when a find shows, is taken or goes.</summary>
        public int Revision => revision;

        /// <summary>Seconds of play from find <paramref name="index"/>'s end to the next one's start.</summary>
        public static double Interval(LineTuning tuning, int index)
        {
            double spread = (index * Golden + 0.25d) % 1d;
            return tuning.FindMinSeconds + (tuning.FindMaxSeconds - tuning.FindMinSeconds) * spread;
        }

        public static FindKind KindOf(LineTuning tuning, int index) => (index + 1) % tuning.FindBoostEvery == 0 ? FindKind.Boost : FindKind.Money;

        /// <summary>No find showing, the first one a whole interval away (a new game, a load, a new world keeps the count).</summary>
        public void Reset()
        {
            shownLeft = 0d;
            untilNext = Interval(tuning, number);
            revision++;
        }

        /// <summary>Runs <paramref name="seconds"/> of play: a find shows when its time comes and goes untaken when its time ends.</summary>
        public void Tick(double seconds)
        {
            if (!(seconds > 0d) || double.IsInfinity(seconds))
            {
                return;
            }

            if (shownLeft > 0d)
            {
                shownLeft = Math.Max(0d, shownLeft - seconds);
                if (shownLeft <= 0d)
                {
                    untilNext = Interval(tuning, number);
                    revision++;
                }

                return;
            }

            untilNext -= seconds;
            if (untilNext <= 0d)
            {
                shownLeft = tuning.FindShownSeconds;
                number = number == int.MaxValue ? number : number + 1;
                revision++;
            }
        }

        /// <summary>The player tapped the find: true, with what it gives, while one shows; it is gone either way after.</summary>
        public bool Take(out FindKind kind)
        {
            kind = Kind;
            if (!Showing)
            {
                return false;
            }

            shownLeft = 0d;
            untilNext = Interval(tuning, number);
            revision++;
            return true;
        }
    }
}
