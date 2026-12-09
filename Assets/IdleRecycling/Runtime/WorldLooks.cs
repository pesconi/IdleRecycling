using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The looks of a view grouped by world (D18, IR.5b): the first world's looks, then the second's, each group the same
    /// size and in the same order (the Lixão's bottle, can, box and bag; the Praia's flip-flop, bottle, buoy and pail). A view
    /// keeps one batch over every group and draws the shown world's group: a world change allocates nothing.
    /// </summary>
    public static class WorldLooks
    {
        /// <summary>Null when <paramref name="lookCount"/> looks split evenly into <paramref name="worlds"/> groups.</summary>
        public static string Validate(int lookCount, int worlds)
        {
            return worlds >= 1 && lookCount >= worlds && lookCount % worlds == 0 ? null : "the looks split evenly into the worlds";
        }

        /// <summary>The looks of one world.</summary>
        public static int PerWorld(int lookCount, int worlds) => lookCount / Mathf.Max(1, worlds);

        /// <summary>The first look of <paramref name="world"/>'s group (a world past the last shows the last's).</summary>
        public static int Offset(int world, int lookCount, int worlds) =>
            Mathf.Clamp(world, 0, Mathf.Max(1, worlds) - 1) * PerWorld(lookCount, worlds);
    }
}
