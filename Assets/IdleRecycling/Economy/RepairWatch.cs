namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>
    /// What a view needs to show the Bibopzis away being repaired (D25, IR.11): per Bibopzi whether it is in repair, the seconds
    /// left, the share of its repair left, and whether it was hit since the last <see cref="Refresh"/> (the moment the view
    /// highlights). It only reads <see cref="LineCrew"/>; nothing of it is saved, and it allocates nothing after construction.
    /// </summary>
    public sealed class RepairWatch
    {
        private readonly bool[] inRepair;
        private readonly bool[] fresh;
        private readonly float[] left;
        private readonly float[] share;
        private int active;

        public RepairWatch(int capacity)
        {
            inRepair = new bool[capacity];
            fresh = new bool[capacity];
            left = new float[capacity];
            share = new float[capacity];
        }

        /// <summary>Most Bibopzis it watches.</summary>
        public int Capacity => inRepair.Length;

        /// <summary>How many Bibopzis are in repair now.</summary>
        public int Active => active;

        public bool InRepair(int index) => index >= 0 && index < inRepair.Length && inRepair[index];

        /// <summary>True only on the <see cref="Refresh"/> that found Bibopzi <paramref name="index"/> newly hit.</summary>
        public bool Fresh(int index) => index >= 0 && index < fresh.Length && fresh[index];

        /// <summary>Seconds left of Bibopzi <paramref name="index"/>'s repair (0 when it works).</summary>
        public float SecondsLeft(int index) => index >= 0 && index < left.Length ? left[index] : 0f;

        /// <summary>The share (1 at the hit, 0 at the end) of Bibopzi <paramref name="index"/>'s repair that is left.</summary>
        public float Share(int index) => index >= 0 && index < share.Length ? share[index] : 0f;

        /// <summary>Reads the first <paramref name="count"/> Bibopzis of <paramref name="crew"/> (the shown ones; 0 clears all).</summary>
        public void Refresh(LineCrew crew, int count)
        {
            int watched = count < 0 ? 0 : count > inRepair.Length ? inRepair.Length : count;
            active = 0;
            for (int i = 0; i < inRepair.Length; i++)
            {
                bool now = i < watched && crew.InRepair(i);
                fresh[i] = now && !inRepair[i];
                inRepair[i] = now;
                double length = now ? crew.RepairLength(i) : 0d;
                left[i] = now ? (float)crew.RepairLeft(i) : 0f;
                share[i] = now && length > 0d ? (float)System.Math.Min(1d, crew.RepairLeft(i) / length) : 0f;
                active += now ? 1 : 0;
            }
        }
    }
}
