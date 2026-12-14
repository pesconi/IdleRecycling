using System;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>What a mission asks (D19), as the game reports it to <see cref="MissionChain.Report"/>.</summary>
    public enum MissionKind
    {
        /// <summary>Levels of one upgrade bought (its <see cref="LineUpgrade"/> index), or of any machine of the line (-1: the funnel,
        /// belt, crusher or press).</summary>
        Buy = 0,
        /// <summary>A machine changed model.</summary>
        ModelChange = 1,
        /// <summary>An area of the lot all clean.</summary>
        CleanArea = 2,
        /// <summary>The Bibopzis hid from a tantrum in time.</summary>
        Protect = 3,
        /// <summary>A shiny find tapped.</summary>
        Find = 4,
        /// <summary>A piece of a tantrum's junk knocked aside in the air.</summary>
        Deflect = 5,
    }

    /// <summary>
    /// The missions of D19: one at a time, each the next of a chain (<see cref="LineTuning"/>'s lists), counted from what the
    /// player does after it showed (<see cref="Report"/>). After the last one the chain goes on from
    /// <see cref="LineTuning.MissionRepeatFrom"/>, asking a little more each round. A done mission pays the calm line's money
    /// for <see cref="LineTuning.MissionRewardSeconds"/> (at least <see cref="LineTuning.MissionMinReward"/>), or, every
    /// <see cref="LineTuning.MissionSeedEvery"/> missions, <see cref="LineTuning.MissionSeeds"/> seeds; the session pays it. Pure,
    /// no allocation; saved by the loop as the mission's number and its count so far.
    /// </summary>
    public sealed class MissionChain
    {
        /// <summary>Highest mission number a save may hold (far beyond play).</summary>
        public const int MostMissions = 1000000;

        private readonly LineTuning tuning;
        private int number;
        private double count;
        private int revision;

        public MissionChain(LineTuning tuning)
        {
            this.tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
        }

        /// <summary>Missions done so far (the current one is this number, from 0).</summary>
        public int Number => number;

        /// <summary>What the current mission counted so far.</summary>
        public double Count => count;

        /// <summary>Grows when the count or the mission changes (the strip redraws on it).</summary>
        public int Revision => revision;

        /// <summary>The current mission's place in the tuning's lists.</summary>
        public int Index => IndexOf(tuning, number);

        public MissionKind Kind => tuning.MissionKindAt(Index);

        /// <summary>The upgrade a <see cref="MissionKind.Buy"/> mission names (-1 = any machine).</summary>
        public int Arg => tuning.MissionArgAt(Index);

        /// <summary>How many the current mission asks.</summary>
        public double Target => TargetOf(tuning, number);

        /// <summary>True when the current mission pays seeds rather than money.</summary>
        public bool PaysSeeds => PaysSeedsAt(tuning, number);

        /// <summary>The place in the tuning's lists of mission <paramref name="missionNumber"/>.</summary>
        public static int IndexOf(LineTuning tuning, int missionNumber)
        {
            int count = tuning.MissionCount;
            if (missionNumber < count)
            {
                return Math.Max(0, missionNumber);
            }

            int loop = count - tuning.MissionRepeatFrom;
            return tuning.MissionRepeatFrom + (missionNumber - count) % loop;
        }

        /// <summary>How many mission <paramref name="missionNumber"/> asks: its target, grown each round after the first.</summary>
        public static double TargetOf(LineTuning tuning, int missionNumber)
        {
            int count = tuning.MissionCount;
            int round = missionNumber < count ? 0 : 1 + (missionNumber - count) / (count - tuning.MissionRepeatFrom);
            return Math.Ceiling(tuning.MissionTargetAt(IndexOf(tuning, missionNumber)) * (1d + tuning.MissionRoundGrowth * round));
        }

        /// <summary>True when mission <paramref name="missionNumber"/> pays seeds (every <see cref="LineTuning.MissionSeedEvery"/>th).</summary>
        public static bool PaysSeedsAt(LineTuning tuning, int missionNumber) => (missionNumber + 1) % tuning.MissionSeedEvery == 0;

        /// <summary>
        /// The player did <paramref name="amount"/> of <paramref name="kind"/> (for <see cref="MissionKind.Buy"/>, of upgrade
        /// <paramref name="upgrade"/>). True when that finished the current mission: the chain moved on to the next one (the
        /// caller pays the finished one, whose number is <see cref="Number"/> - 1).
        /// </summary>
        public bool Report(MissionKind kind, int upgrade, double amount)
        {
            if (!(amount > 0d) || double.IsInfinity(amount) || kind != Kind || !Counts(kind, upgrade))
            {
                return false;
            }

            count = Math.Min(Target, count + amount);
            revision++;
            if (count < Target)
            {
                return false;
            }

            number = Math.Min(MostMissions, number + 1);
            count = 0d;
            return true;
        }

        private bool Counts(MissionKind kind, int upgrade)
        {
            if (kind != MissionKind.Buy)
            {
                return true;
            }

            int arg = Arg;
            bool machine = (upgrade >= 0 && upgrade < (int)LineUpgrade.Helpers) || upgrade == (int)LineUpgrade.Press;
            return arg == upgrade || (arg < 0 && machine);
        }

        /// <summary>Puts the chain at mission <paramref name="missionNumber"/> with <paramref name="counted"/> done; false for values out of range.</summary>
        public bool TrySet(int missionNumber, double counted)
        {
            if (missionNumber < 0 || missionNumber > MostMissions || !(counted >= 0d) || double.IsInfinity(counted)
                || counted >= TargetOf(tuning, missionNumber))
            {
                return false;
            }

            number = missionNumber;
            count = counted;
            revision++;
            return true;
        }

        /// <summary>The first mission, nothing counted (a new player).</summary>
        public void Clear()
        {
            number = 0;
            count = 0d;
            revision++;
        }
    }
}
