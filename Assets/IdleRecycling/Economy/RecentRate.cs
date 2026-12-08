using System;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>
    /// The money actually earned a second, averaged over the last <see cref="WindowSeconds"/> (decision D12: the number at the
    /// top of the screen, which drops in a tantrum because it counts what was really sold). Whole seconds in a fixed ring:
    /// <see cref="Add"/> what was earned, <see cref="Tick"/> the time; <see cref="PerSecond"/> is the ring's sum over the time it
    /// covers (at least one second, so the first sale does not read as a huge rate). Pure, no allocation after construction.
    /// </summary>
    public sealed class RecentRate
    {
        private readonly double[] seconds;
        private int current;
        private double into;
        private double covered;
        private double sum;
        private int revision;

        public RecentRate(int windowSeconds = 10)
        {
            seconds = new double[Math.Max(2, windowSeconds)];
        }

        public int WindowSeconds => seconds.Length;

        /// <summary>Money a second over the window (or the part of it run so far).</summary>
        public double PerSecond => sum / Math.Max(1d, Math.Min(covered, seconds.Length));

        /// <summary>Grows once a second (a HUD rewrites its number on it, not per frame).</summary>
        public int Revision => revision;

        /// <summary>Money earned now (ignored when it is not finite or not above 0).</summary>
        public void Add(double amount)
        {
            if (!(amount > 0d) || double.IsInfinity(amount))
            {
                return;
            }

            seconds[current] += amount;
            sum += amount;
        }

        /// <summary>Runs <paramref name="deltaSeconds"/>: each whole second passed starts an empty one and drops the oldest.</summary>
        public void Tick(double deltaSeconds)
        {
            if (!(deltaSeconds > 0d) || double.IsInfinity(deltaSeconds))
            {
                return;
            }

            covered = Math.Min(covered + deltaSeconds, seconds.Length);
            into += deltaSeconds;
            int steps = 0;
            while (into >= 1d && steps <= seconds.Length)
            {
                into -= 1d;
                steps++;
                current = (current + 1) % seconds.Length;
                sum -= seconds[current];
                seconds[current] = 0d;
            }

            if (into >= 1d)
            {
                into %= 1d; // a long pause emptied the whole window
            }

            if (steps > 0)
            {
                sum = Math.Max(0d, sum);
                revision++;
            }
        }

        /// <summary>Empty again (a load, a new terrain).</summary>
        public void Reset()
        {
            Array.Clear(seconds, 0, seconds.Length);
            current = 0;
            into = 0d;
            covered = 0d;
            sum = 0d;
            revision++;
        }
    }
}
