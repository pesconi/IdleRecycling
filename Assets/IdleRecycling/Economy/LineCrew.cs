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
    /// The Bibopzis at work and the villain's tantrum (decisions D4 and D13), as pure state with fixed arrays: a calm, a
    /// warning, a throw, and again. During the warning the player may send the Bibopzis to cover (<see cref="Protect"/>):
    /// covered ones stop working until the throw ends but are never hit, and the junk thrown turns to gold: for
    /// <see cref="LineTuning.GoldSeconds"/> every item sold is worth <see cref="LineTuning.GoldValue"/> times as much
    /// (<see cref="ValueFactor"/>). Out in the open, one in <see cref="LineTuning.HitOneIn"/> is hit (which ones is fixed by
    /// their place and the tantrum's number, no randomness), dented, and goes to be repaired for
    /// <see cref="LineTuning.RepairMinSeconds"/> to <see cref="LineTuning.RepairMaxSeconds"/> (it comes back by itself; at
    /// least <see cref="LineTuning.MinWorkingHelpers"/> keep working), and one machine is buried for
    /// <see cref="LineTuning.BuriedSeconds"/> (it takes <see cref="LineTuning.BuriedRate"/> of its items; the player digs it
    /// out with the repair minigame, <see cref="Repair"/>, D22). Nothing is ever lost: no level, no Bibopzi. After every throw the junk lies near the line and
    /// every trip is shorter for <see cref="LineTuning.NearSeconds"/>. <see cref="WorkFactor"/> is what all of that does to the
    /// Bibopzis' supply and <see cref="MachineCapacity"/> to the machines (<see cref="LineModel.Flow"/>). The game and the economy
    /// simulation run the same class. Not saved: a loaded line starts calm, with everybody back and nothing buried (with the
    /// app closed there is no tantrum). No allocation after construction.
    /// </summary>
    public sealed class LineCrew
    {
        /// <summary>No machine buried.</summary>
        public const int NoMachine = -1;

        /// <summary>Machines a throw can bury (funnel, belt, crusher, as <see cref="LineUpgrade"/>).</summary>
        public const int Machines = 3;

        private readonly LineTuning tuning;
        private readonly RepairGame repair;
        private readonly double[] repairLeft;
        private readonly double[] repairLength;
        private TantrumPhase phase;
        private double phaseLeft;
        private double nearLeft;
        private double goldLeft;
        private double buriedLeft;
        private int buried = NoMachine;
        private bool covering;
        private int tantrums;
        private int lastHits;
        private bool lastCovered;
        private bool waitingForWin;
        private int tough = -1;
        private int deflected;
        private int revision;

        public LineCrew(LineTuning tuning)
        {
            this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
            repairLeft = new double[Math.Max(1, tuning.MaxHelpers)];
            repairLength = new double[repairLeft.Length];
            repair = new RepairGame(tuning);
            Reset();
        }

        public TantrumPhase Phase => phase;

        /// <summary>Seconds left in the current phase.</summary>
        public double PhaseLeft => phaseLeft;

        /// <summary>True while the Bibopzis are in cover (from the player's tap to the end of the throw).</summary>
        public bool Covering => covering;

        /// <summary>Seconds the thrown junk still lies near the line (shorter trips).</summary>
        public double NearLeft => nearLeft;

        /// <summary>Seconds the junk is still gold (the reward for a throw the Bibopzis hid from).</summary>
        public double GoldLeft => goldLeft;

        /// <summary>Times the value of every item sold now: <see cref="LineTuning.GoldValue"/> while the junk is gold, else 1.</summary>
        public double ValueFactor => goldLeft > 0d ? tuning.GoldValue : 1d;

        /// <summary>The machine buried now (<see cref="LineUpgrade"/> index), or <see cref="NoMachine"/>.</summary>
        public int Buried => buried;

        /// <summary>Seconds the buried machine stays buried unless dug out.</summary>
        public double BuriedLeft => buriedLeft;

        /// <summary>Tantrums thrown so far (also picks who is hit and the machine buried).</summary>
        public int Tantrums => tantrums;

        /// <summary>Bibopzis hit by the last throw (sent to be repaired).</summary>
        public int LastHits => lastHits;

        /// <summary>True when the last throw found the Bibopzis in cover (its junk is gold).</summary>
        public bool LastCovered => lastCovered;

        /// <summary>Grows at every change of phase, cover, hits, repairs, burial, repair minigame's opening or gold (views redraw on it).</summary>
        public int Revision => revision;

        /// <summary>Most Bibopzis it tracks.</summary>
        public int Tracked => repairLeft.Length;

        /// <summary>True while Bibopzi <paramref name="index"/> is away being repaired.</summary>
        public bool InRepair(int index) => index >= 0 && index < repairLeft.Length && repairLeft[index] > 0d;

        /// <summary>Seconds Bibopzi <paramref name="index"/> is still away being repaired (0 when working).</summary>
        public double RepairLeft(int index) => index >= 0 && index < repairLeft.Length ? repairLeft[index] : 0d;

        /// <summary>Seconds Bibopzi <paramref name="index"/>'s repair lasts in all (0 when working).</summary>
        public double RepairLength(int index) => InRepair(index) ? repairLength[index] : 0d;

        /// <summary>
        /// Calm from the start, everybody working, nothing buried, no junk near and none gold (a new line, a load, a new world).
        /// With <paramref name="waitForWin"/> the first tantrum waits for <see cref="Win"/> (D19: a new world's first tantrum comes
        /// only after the player won something).
        /// </summary>
        public void Reset(bool waitForWin = false)
        {
            phase = TantrumPhase.Calm;
            phaseLeft = tuning.TantrumCalmSeconds;
            waitingForWin = waitForWin;
            deflected = 0;
            nearLeft = 0d;
            goldLeft = 0d;
            buriedLeft = 0d;
            buried = NoMachine;
            repair.Close();
            covering = false;
            lastHits = 0;
            lastCovered = false;
            Array.Clear(repairLeft, 0, repairLeft.Length);
            Array.Clear(repairLength, 0, repairLength.Length);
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

        /// <summary>True while a new world's first tantrum waits for the player to win something (D19).</summary>
        public bool WaitingForWin => waitingForWin;

        /// <summary>
        /// The player won something (an area clean, a machine's new model): a first tantrum that waited for it comes after
        /// <see cref="LineTuning.FirstTantrumAfterWin"/> seconds of calm at the least (false when nothing waited).
        /// </summary>
        public bool Win()
        {
            if (!waitingForWin)
            {
                return false;
            }

            waitingForWin = false;
            if (phase == TantrumPhase.Calm)
            {
                phaseLeft = Math.Max(phaseLeft, tuning.FirstTantrumAfterWin);
            }

            revision++;
            return true;
        }

        /// <summary>The crew's place of the tough Bibopzi (D19: back from repairs sooner), or -1 when it is not in the crew.</summary>
        public int Tough => tough;

        /// <summary>Sets the tough Bibopzi's place (<see cref="LineModel.SlotOf"/>); -1 for none.</summary>
        public void SetTough(int slot)
        {
            tough = slot >= 0 && slot < repairLeft.Length ? slot : -1;
        }

        /// <summary>Pieces of this throw knocked aside so far (D19).</summary>
        public int Deflected => deflected;

        /// <summary>
        /// The player's tap on a piece in the air while the villain throws (D19): it is knocked aside (the caller pays its
        /// coins). False out of a throw or past the throw's pieces.
        /// </summary>
        public bool Deflect()
        {
            if (phase != TantrumPhase.Throwing || deflected >= tuning.DeflectsPerThrow)
            {
                return false;
            }

            deflected++;
            revision++;
            return true;
        }

        /// <summary>The repair minigame over the buried machine (D22); closed unless the player opened it.</summary>
        public RepairGame Repair => repair;

        /// <summary>
        /// The player's tap on "desentupir!": the repair minigame opens over the buried machine. False when none is buried,
        /// during a tantrum, or when it is open already. The machine still frees itself in <see cref="BuriedLeft"/> seconds.
        /// </summary>
        public bool StartRepair()
        {
            if (buried == NoMachine || phase != TantrumPhase.Calm || repair.Open)
            {
                return false;
            }

            repair.Start(tantrums * Machines + buried);
            revision++;
            return true;
        }

        /// <summary>A tap on the open repair <paramref name="at"/> seconds after its start; the last hit frees the machine.</summary>
        public RepairTap TapRepair(double at)
        {
            RepairTap tap = repair.Tap(at);
            if (tap == RepairTap.Cleared)
            {
                buried = NoMachine;
                buriedLeft = 0d;
                revision++;
            }

            return tap;
        }

        /// <summary>
        /// Sets what a tantrum leaves, all at once, for a measure or a capture (never in play): machine
        /// <paramref name="machine"/> buried for <see cref="LineTuning.BuriedSeconds"/>, the junk gold for
        /// <paramref name="goldSeconds"/> (and the last throw counted as dodged, so its junk is drawn gold), and a calm cut to at
        /// most <paramref name="calmLeft"/> seconds so the next tantrum comes soon.
        /// </summary>
        public void Stage(int machine, double goldSeconds, double calmLeft)
        {
            if (machine >= 0 && machine < Machines)
            {
                buried = machine;
                buriedLeft = tuning.BuriedSeconds;
            }

            goldLeft = Math.Max(0d, goldSeconds);
            lastCovered = true;
            if (phase == TantrumPhase.Calm && calmLeft > 0d)
            {
                phaseLeft = Math.Min(phaseLeft, calmLeft);
            }

            revision++;
        }

        /// <summary>
        /// The fraction of their full-speed supply the first <paramref name="helpers"/> Bibopzis bring now: 0 in cover; the
        /// share of them working (the ones being repaired bring nothing); divided by <see cref="LineTuning.NearTripFraction"/>
        /// while junk lies near.
        /// </summary>
        public double WorkFactor(int helpers)
        {
            helpers = Math.Min(helpers, repairLeft.Length);
            if (helpers <= 0 || covering)
            {
                return 0d;
            }

            double working = Working(helpers);
            working /= helpers;
            return nearLeft > 0d ? working / tuning.NearTripFraction : working;
        }

        /// <summary>Items per second the machines of <paramref name="rates"/> take now: the slowest, the buried one at <see cref="LineTuning.BuriedRate"/>.</summary>
        public double MachineCapacity(in LineRates rates)
        {
            if (buried == NoMachine)
            {
                return rates.Capacity;
            }

            double hopper = rates.HopperRate;
            double belt = rates.BeltRate;
            double crusher = rates.CrusherRate;
            switch (buried)
            {
                case (int)LineUpgrade.Hopper:
                    hopper *= tuning.BuriedRate;
                    break;
                case (int)LineUpgrade.Belt:
                    belt *= tuning.BuriedRate;
                    break;
                default:
                    crusher *= tuning.BuriedRate;
                    break;
            }

            return Math.Min(hopper, Math.Min(belt, crusher));
        }

        /// <summary>Runs <paramref name="seconds"/> with <paramref name="helpers"/> Bibopzis on the lot.</summary>
        public void Tick(double seconds, int helpers)
        {
            if (!(seconds > 0d) || double.IsInfinity(seconds))
            {
                return;
            }

            helpers = Math.Max(0, Math.Min(helpers, repairLeft.Length));
            for (int i = 0; i < repairLeft.Length; i++)
            {
                if (repairLeft[i] > 0d)
                {
                    repairLeft[i] = Math.Max(0d, repairLeft[i] - seconds);
                    if (repairLeft[i] <= 0d)
                    {
                        repairLength[i] = 0d;
                        revision++; // back from the repair
                    }
                }
            }

            if (goldLeft > 0d)
            {
                goldLeft = Math.Max(0d, goldLeft - seconds);
                if (goldLeft <= 0d)
                {
                    revision++;
                }
            }

            if (buried != NoMachine)
            {
                buriedLeft = Math.Max(0d, buriedLeft - seconds);
                if (buriedLeft <= 0d)
                {
                    buried = NoMachine;
                    revision++;
                }
            }

            nearLeft = Math.Max(0d, nearLeft - seconds);
            phaseLeft -= seconds;
            while (phaseLeft <= 0d)
            {
                if (phase == TantrumPhase.Calm && waitingForWin)
                {
                    phaseLeft = 0d; // the calm holds until the player wins something (D19)
                    break;
                }

                Advance(helpers);
            }

            if (repair.Open)
            {
                if (buried == NoMachine || phase != TantrumPhase.Calm)
                {
                    repair.Close(); // it freed itself, or the next tantrum came
                    revision++;
                }
                else
                {
                    repair.Tick(seconds);
                }
            }
        }

        private int Working(int helpers)
        {
            int working = 0;
            for (int i = 0; i < helpers; i++)
            {
                working += repairLeft[i] > 0d ? 0 : 1;
            }

            return working;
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
                    deflected = 0;
                    lastCovered = covering;
                    if (!covering)
                    {
                        Strike(helpers);
                        buried = BuriedBy(tantrums);
                        buriedLeft = tuning.BuriedSeconds;
                        if (!(buriedLeft > 0d))
                        {
                            buried = NoMachine;
                        }
                    }

                    break;
                default:
                    phase = TantrumPhase.Calm;
                    phaseLeft += tuning.TantrumCalmSeconds;
                    if (lastCovered)
                    {
                        goldLeft = tuning.GoldSeconds; // the junk they hid from in time lies there in gold
                    }

                    covering = false;
                    nearLeft = tuning.NearSeconds;
                    tantrums++;
                    break;
            }

            revision++;
        }

        // The ones out in the open that the throw strikes go to be repaired, from the last one down, while more than the
        // fewest that always keep working are at work.
        private void Strike(int helpers)
        {
            int working = Working(helpers);
            for (int i = helpers - 1; i >= 0 && working > tuning.MinWorkingHelpers; i--)
            {
                if (repairLeft[i] > 0d || !IsStruck(i, tantrums, tuning.HitOneIn))
                {
                    continue;
                }

                repairLength[i] = RepairSeconds(tuning, i, tantrums) * (i == tough ? tuning.ToughRepair : 1d);
                repairLeft[i] = repairLength[i];
                working--;
                lastHits++;
            }
        }

        /// <summary>Whether Bibopzi <paramref name="index"/>, out in the open, is hit by tantrum number <paramref name="tantrum"/>.</summary>
        public static bool IsStruck(int index, int tantrum, int oneIn)
        {
            return oneIn <= 1 || (index + tantrum) % oneIn == 0;
        }

        /// <summary>
        /// Seconds Bibopzi <paramref name="index"/> hit by tantrum <paramref name="tantrum"/> is away: spread evenly from
        /// <see cref="LineTuning.RepairMinSeconds"/> to <see cref="LineTuning.RepairMaxSeconds"/> by its place and the tantrum (no randomness).
        /// </summary>
        public static double RepairSeconds(LineTuning tuning, int index, int tantrum)
        {
            const int Steps = 7;
            int step = (int)(((uint)(index * 5 + tantrum * 3)) % Steps);
            return tuning.RepairMinSeconds + (tuning.RepairMaxSeconds - tuning.RepairMinSeconds) * step / (Steps - 1);
        }

        /// <summary>The machine tantrum number <paramref name="tantrum"/> buries when nobody hid: funnel, belt and crusher in turn.</summary>
        public static int BuriedBy(int tantrum) => (int)((uint)tantrum % Machines);
    }
}
