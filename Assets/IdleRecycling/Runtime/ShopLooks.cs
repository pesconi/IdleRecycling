using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioCast;
using JungleDegree.StudioKit.Toon;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// How the seed shop's looks show (D19, IR.5d): the machines' paints (a name and the colour their bodies take, the kit's
    /// vinyl accent) and the special Bibopzis (a name, what they do, and their body paint from the studio cast's set). Prices
    /// and effects are the economy's (<see cref="LineTuning"/>); these are only how they look. No gold among the paints: gold is
    /// the prizes' colour (the gold junk, the rewards).
    /// </summary>
    public static class ShopLooks
    {
        /// <summary>The paints in the shop's order (paint <c>k</c> of <see cref="WorldLoop.Paint"/> is entry <c>k - 1</c>).</summary>
        public static readonly string[] PaintNames = { "MENTA", "TELHA", "UVA", "NOITE" };

        public static readonly Color[] PaintColors =
        {
            new Color32(0x4E, 0x9C, 0x86, 0xFF),
            new Color32(0xB5, 0x61, 0x4C, 0xFF),
            new Color32(0x74, 0x62, 0xB0, 0xFF),
            new Color32(0x3A, 0x4B, 0x6E, 0xFF),
        };

        /// <summary>The machines' own colours (paint 0): their wood and their steel.</summary>
        public const string OwnPaintName = "CORES DA FÁBRICA";
        public static readonly Color OwnPaintColor = new Color32(0xA9, 0x82, 0x5A, 0xFF);

        /// <summary>The specials in the shop's order (<see cref="SeedItem.Runner"/>, carrier, tough).</summary>
        public static readonly string[] SpecialNames = { "CORREDOR", "CARREGADOR", "RESISTENTE" };
        public static readonly string[] SpecialDeeds = { "+30% VELOCIDADE", "CARGA ×2", "CONSERTO NA METADE" };

        /// <summary>The studio cast's body paints of the specials (their own look among the orange crew).</summary>
        public static readonly string[] SpecialPaintIds = { "blueprint", "banana", "mint-chip" };

        private static Color[] specialColors;

        /// <summary>The specials' body colours, read once from the cast's paints.</summary>
        public static Color[] SpecialColors
        {
            get
            {
                if (specialColors == null)
                {
                    specialColors = new Color[SpecialPaintIds.Length];
                    for (int i = 0; i < specialColors.Length; i++)
                    {
                        specialColors[i] = BibopziPaints.Of(SpecialPaintIds[i]).Body;
                    }
                }

                return specialColors;
            }
        }

        /// <summary>The machines wear paint <paramref name="paint"/> (0 their own colours): one global for every machine body (cheap; on a change only).</summary>
        public static void Wear(int paint)
        {
            if (paint > 0 && paint <= PaintColors.Length)
            {
                ToonVinylAccent.Wear(PaintColors[paint - 1]);
            }
            else
            {
                ToonVinylAccent.Clear();
            }
        }

        /// <summary>Null when the looks match the tuning's shop (a paint and a name per paint, one per special).</summary>
        public static string Validate(LineTuning tuning)
        {
            if (PaintNames.Length != tuning.PaintCount || PaintColors.Length != tuning.PaintCount)
            {
                return "the shop needs a name and a colour per paint of the tuning";
            }

            return SpecialNames.Length == LineTuning.SpecialCount && SpecialDeeds.Length == LineTuning.SpecialCount
                && SpecialPaintIds.Length == LineTuning.SpecialCount
                ? null
                : "the shop needs a name, a deed and a paint per special Bibopzi";
        }
    }
}
