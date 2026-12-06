using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// How the lot shows its cleaning, as pure math over the terrain's cleaned fraction (0 to 1): the areas clean one after
    /// another (area k from k/n to (k+1)/n of the terrain), each piece of junk of an area leaves at its own moment of the
    /// area's cleaning with a short shrink, and the villain's mood follows the whole terrain. The views read these states;
    /// the art of a clean area (grass, flowers, the pond: the IR.4b delivery) reads the same <see cref="AreaState"/>.
    /// </summary>
    public static class TerrainCleanup
    {
        /// <summary>Share of an area's cleaning a piece takes to shrink away.</summary>
        public const float PieceWindow = 0.18f;

        /// <summary>How clean area <paramref name="area"/> of <paramref name="areaCount"/> is (0 dirty, 1 clean).</summary>
        public static float AreaState(float cleaned, int area, int areaCount)
        {
            if (areaCount <= 0)
            {
                return 1f;
            }

            return Mathf.Clamp01(Clean(cleaned) * areaCount - area);
        }

        /// <summary>
        /// Size (1 whole, 0 gone) of a piece that leaves at <paramref name="order"/> (0 to 1) of its area's cleaning: it shrinks
        /// over <see cref="PieceWindow"/> ending at its moment, so the last piece is gone when the area is clean.
        /// </summary>
        public static float PieceScale(float areaState, float order)
        {
            float end = PieceWindow + Mathf.Clamp01(order) * (1f - PieceWindow);
            float t = Mathf.Clamp01((end - areaState) / PieceWindow);
            return t * t * (3f - 2f * t);
        }

        /// <summary>The villain's mood: 0 angry, 1 worried from <paramref name="worriedAt"/>, 2 defeated from <paramref name="defeatedAt"/>.</summary>
        public static int Mood(float cleaned, float worriedAt, float defeatedAt)
        {
            cleaned = Clean(cleaned);
            return cleaned >= defeatedAt ? 2 : cleaned >= worriedAt ? 1 : 0;
        }

        /// <summary>The villain's size: from 1 dirty down to <paramref name="smallest"/> when the terrain is clean.</summary>
        public static float VillainScale(float cleaned, float smallest)
        {
            return Mathf.Lerp(1f, smallest, Clean(cleaned));
        }

        private static float Clean(float cleaned) => float.IsNaN(cleaned) ? 0f : Mathf.Clamp01(cleaned);
    }
}
