using System;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The pile of junk of a world as layers (D26 C, IR.13): the world's cleaning fraction (0 to 1, already data in
    /// <see cref="LineTuning"/>) is divided into equal layers, cleaned from the top of the pile down. Pure math, no
    /// Unity types: the HUD reads the current layer and its cleaned share, the pile's view reads the same numbers.
    /// Nothing here changes the economy: the layers only cut the existing goal into equal parts.
    /// </summary>
    public static class PileLayers
    {
        /// <summary>Most layers a world's pile may have (validated in the tuning).</summary>
        public const int MostLayers = 48;

        /// <summary>The layer being cleaned (0 is the top of the pile); the last one once everything is clean.</summary>
        public static int Index(double fraction, int layers)
        {
            if (layers <= 0)
            {
                return 0;
            }

            return Math.Min(layers - 1, (int)(Clamp(fraction) * layers));
        }

        /// <summary>How much of the layer <see cref="Index"/> is clean (0 to 1; 1 when the whole pile is clean).</summary>
        public static double Within(double fraction, int layers)
        {
            if (layers <= 0)
            {
                return 1d;
            }

            double clean = Clamp(fraction);
            if (clean >= 1d)
            {
                return 1d;
            }

            double scaled = clean * layers;
            return scaled - Math.Floor(scaled);
        }

        /// <summary>Whole percent (0 to 100) of the current layer that is clean; never shows 100 before the layer is done.</summary>
        public static int Percent(double fraction, int layers)
        {
            double within = Within(fraction, layers);
            return Clamp(fraction) >= 1d ? 100 : Math.Min(99, (int)(within * 100d));
        }

        /// <summary>Layers fully clean so far.</summary>
        public static int Done(double fraction, int layers)
        {
            if (layers <= 0)
            {
                return 0;
            }

            return Clamp(fraction) >= 1d ? layers : (int)(Clamp(fraction) * layers);
        }

        private static double Clamp(double fraction) => double.IsNaN(fraction) ? 0d : Math.Max(0d, Math.Min(1d, fraction));
    }
}
