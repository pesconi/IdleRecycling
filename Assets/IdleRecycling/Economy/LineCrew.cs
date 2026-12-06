using System;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>Where the villain's tantrum is (decision D4).</summary>
    public enum TantrumPhase
    {
        /// <summary>The villain sulks; the Bibopzis work.</summary>
        Calm = 0,
        /// <summary>It is about to blow: the player can send the Bibopzis to cover.</summary>
        Warning = 1,
        /// <summary>Junk flies over the lot; the Bibopzis out in the open may be hit.</summary>
        Throwing = 2,
    }

    /// <summary>
    /// The Bibopzis at work and the villain's tantrum (decision D4), as pure state with fixed arrays: a calm, a warning, a
    /// throw, and again. During the warning the player may send the Bibopzis to cover (<see cref="Protect"/>): covered ones
    /// stop working until the throw ends but are never hit. When the throw starts, one in <see cref="LineTuning.HitOneIn"/>
    /// of those out in the open is hit (which ones is fixed by their place and the tantrum's number, no randomness) and works
    /// at <see cref="LineTuning.HitSpeed"/> for <see cref="LineTuning.HitSeconds"/>. After the throw the junk lies near the
    /// line and every trip is shorter for <see cref="LineTuning.NearSeconds"/>. <see cref="WorkFactor"/> is what all of that
    /// does to the Bibopzis' supply (<see cref="LineModel.Flow"/>). The game and the economy simulation run the same class.
    /// Not saved: a loaded line starts calm. No allocation after construction.
    /// </summary>
    public sealed class LineCrew
    {
        private readonly LineTuning tuning;
        private readonly double[] slowLeft;
        private TantrumPhase phase;
        private double phaseLeft;
        private double nearLeft;
        private bool covering;
        private int tantrums;
        private int lastHits;
        private int revision;

        public LineCrew(LineTuning tuning)
        {
            this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
            slowLeft = new double[Math.Max(1, tuning.MaxHelpers)];
            Reset();
        }

        public TantrumPhase Phase => phase;

        /// <summary>Seconds left in the current phase.</summary>
        public double PhaseLeft => phaseLeft;

        /// <summary>True while the Bibopzis are in cover (from the player's tap to the end of the throw).</summary>
        public bool Covering => covering;

        /// <summary>Seconds the thrown junk still lies near the line (shorter trips).</summary>
        public double NearLeft => nearLeft;

        /// <summary>Tantrums thrown so far (also picks who is hit).</summary>
        public int Tantrums => tantrums;

        /// <summary>Bibopzis hit by the last throw.</summary>
        public int LastHits => lastHits;

        /// <summary>Grows at every change of phase, cover or hits (views redraw on it).</summary>
        public int Revision => revision;

        /// <summary>Most Bibopzis it tracks.</summary>
        public int Capacity => slowLeft.Length;

        /// <summary>True while Bibopzi <paramref name="index"/> is slowed by a hit.</summary>
        public bool IsHit(int index) => index >= 0 && index < slowLeft.Length && slowLeft[index] > 0d;

        public double SlowLeft(int index) => index >= 0 && index < slowLeft.Length ? slowLeft[index] : 0d;

        /// <summary>Calm from the start, nobody hit, no junk near (a new line, a load, a new terrain).</summary>
        public void Reset()
        {
            phase = TantrumPhase.Calm;
            phaseLeft = tuning.TantrumCalmSeconds;
            nearLeft = 0d;
            covering = false;
            lastHits = 0;
            Array.Clear(slowLeft, 0, slowLeft.Length);
            revision++;
        }

        /// <summary>
        /// The player's tap: the Bibopzis take cover until the throw ends. Only during a warning or a throw (false otherwise,
        /// or when they already are).
        /// </summary>
        public bool Protect()
        {
            if (phase == TantrumPhase.Calm || covering)
            {
                return false;
            }

            covering = true;
            revision++;
            return true;
        }

        /// <summary>
        /// The fraction of their full-speed supply the first <paramref name="helpers"/> Bibopzis bring now: 0 in cover; the
        /// mean of their speeds (hit ones slower); divided by <see cref="LineTuning.NearTripFraction"/> while junk lies near.
        /// </summary>
        public double WorkFactor(int helpers)
        {
            helpers = Math.Min(helpers, slowLeft.Length);
            if (helpers <= 0 || covering)
            {
                return 0d;
            }

            double speed = 0d;
            for (int i = 0; i < helpers; i++)
            {
                speed += slowLeft[i] > 0d ? tuning.HitSpeed : 1d;
            }

            speed /= helpers;
            return nearLeft > 0d ? speed / tuning.NearTripFraction : speed;
        }

        /// <summary>Runs <paramref name="seconds"/> with <paramref name="helpers"/> Bibopzis on the lot.</summary>
        public void Tick(double seconds, int helpers)
        {
            if (!(seconds > 0d) || double.IsInfinity(seconds))
            {
                return;
            }

            helpers = Math.Max(0, Math.Min(helpers, slowLeft.Length));
            for (int i = 0; i < slowLeft.Length; i++)
            {
                if (slowLeft[i] > 0d)
                {
                    slowLeft[i] = Math.Max(0d, slowLeft[i] - seconds);
                    if (slowLeft[i] <= 0d)
                    {
                        revision++;
                    }
                }
            }

            nearLeft = Math.Max(0d, nearLeft - seconds);
            phaseLeft -= seconds;
            while (phaseLeft <= 0d)
            {
                Advance(helpers);
            }
        }

        private void Advance(int helpers)
        {
            switch (phase)
            {
                case TantrumPhase.Calm:
                    phase = TantrumPhase.Warning;
                    phaseLeft += tuning.TantrumWarningSeconds;
                    break;
                case TantrumPhase.Warning:
                    phase = TantrumPhase.Throwing;
                    phaseLeft += tuning.TantrumThrowSeconds;
                    lastHits = 0;
                    if (!covering)
                    {
                        for (int i = 0; i < helpers; i++)
                        {
                            if (IsStruck(i, tantrums, tuning.HitOneIn))
                            {
                                slowLeft[i] = tuning.HitSeconds;
                                lastHits++;
                            }
                        }
                    }

                    break;
                default:
                    phase = TantrumPhase.Calm;
                    phaseLeft += tuning.TantrumCalmSeconds;
                    covering = false;
                    nearLeft = tuning.NearSeconds;
                    tantrums++;
                    break;
            }

            revision++;
        }

        /// <summary>Whether Bibopzi <paramref name="index"/>, out in the open, is hit by tantrum number <paramref name="tantrum"/>.</summary>
        public static bool IsStruck(int index, int tantrum, int oneIn)
        {
            return oneIn <= 1 || (index + tantrum) % oneIn == 0;
        }
    }
}
