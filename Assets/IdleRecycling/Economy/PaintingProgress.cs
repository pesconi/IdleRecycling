using System;
using System.Text;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>
    /// The pieces of the album's paintings the player earned (IR.15c), pure and without Unity types. A painting is a
    /// (world, light) pair of <see cref="PaintingCatalog"/>; its pieces come from the layers of the pile cleaned on a visit
    /// of that world: <c>done layers ÷ layers per piece</c> (<see cref="LineTuning.PaintingLayersPerPiece"/>). The light is the
    /// visit: the first visit of a world paints the morning, the second the dusk, the third the night (<see cref="VariantOf"/>).
    /// Decision (T52): from the fourth visit on no new piece is earned, the nine paintings are the album and what comes after is IR.14.
    /// Pieces are bits, only ever set: a replay of a cleaned world, a lower count or a damaged save never takes one away.
    /// Saved as <c>P1:chosen:hex</c> (<see cref="Write"/>); every field read from outside is validated (<see cref="TryRead"/>).
    /// </summary>
    public sealed class PaintingProgress
    {
        /// <summary>Version tag of the saved text.</summary>
        public const string SaveVersion = "P1";

        /// <summary>Longest text <see cref="TryRead"/> takes (version, chosen, 9 bytes in hex and the separators).</summary>
        public const int MaxTextLength = 48;

        private const char Separator = ':';
        /// <summary>The value of <see cref="Chosen"/> with no painting chosen: no background.</summary>
        public const int NoChoice = -1;

        // The order the pieces of a painting show up in the puzzle, so the picture does not fill from one corner:
        // earned piece n takes the slot Slots[n] of the 4×2 grid.
        private static readonly int[] Slots = { 5, 2, 6, 1, 4, 7, 0, 3 };

        private readonly byte[] pieces = new byte[PaintingCatalog.Count];
        private int chosen = NoChoice;

        /// <summary>How many pieces were earned in this run (the game shows one modal per change); grows by one per new piece.</summary>
        public int Earned { get; private set; }

        /// <summary>The painting of the last piece earned, and how many pieces it has since (0 before any).</summary>
        public int LastIndex { get; private set; } = NoChoice;

        public int LastCount { get; private set; }

        /// <summary>Changes with every piece earned and every background chosen (the HUD redraws on it).</summary>
        public int Revision { get; private set; }

        /// <summary>The painting used as the home panel's background, or -1 for the cover.</summary>
        public int Chosen => chosen;

        /// <summary>The painting of <paramref name="world"/> on visit <paramref name="cycle"/> (0 = first), or -1 past the third visit.</summary>
        public static int IndexOf(int world, int cycle)
        {
            int variant = VariantOf(cycle);
            return variant < 0 ? -1 : PaintingCatalog.Index(world, (PaintingLight)variant);
        }

        /// <summary>The light of a visit: 0 morning, 1 dusk, 2 night; -1 for a visit past the third or a negative one.</summary>
        public static int VariantOf(int cycle) => cycle >= 0 && cycle < PaintingCatalog.Lights ? cycle : -1;

        /// <summary>Pieces <paramref name="doneLayers"/> clean layers give when a piece takes <paramref name="layersPerPiece"/> (0..8).</summary>
        public static int PiecesFor(int doneLayers, int layersPerPiece)
        {
            if (doneLayers <= 0 || layersPerPiece <= 0)
            {
                return 0;
            }

            return Math.Min(PaintingCatalog.PiecesPerPainting, doneLayers / layersPerPiece);
        }

        /// <summary>The slot (0..7) of the painting's grid the <paramref name="piece"/>-th earned piece (0..7) fills.</summary>
        public static int SlotOf(int piece) => Slots[piece];

        /// <summary>The piece (0..7, in the order they are earned) that fills <paramref name="slot"/> of the grid.</summary>
        public static int PieceInSlot(int slot)
        {
            for (int piece = 0; piece < Slots.Length; piece++)
            {
                if (Slots[piece] == slot)
                {
                    return piece;
                }
            }

            return 0;
        }

        /// <summary>Pieces earned of the painting at <paramref name="index"/> (0 for an index outside the album).</summary>
        public int Count(int index)
        {
            if (index < 0 || index >= PaintingCatalog.Count)
            {
                return 0;
            }

            int bits = pieces[index];
            int count = 0;
            while (bits != 0)
            {
                count += bits & 1;
                bits >>= 1;
            }

            return count;
        }

        /// <summary>True when the <paramref name="piece"/> (0..7, in earning order) of the painting at <paramref name="index"/> is earned.</summary>
        public bool Has(int index, int piece)
        {
            return index >= 0 && index < PaintingCatalog.Count && piece >= 0 && piece < PaintingCatalog.PiecesPerPainting
                && (pieces[index] & (1 << piece)) != 0;
        }

        public bool IsComplete(int index) => Count(index) == PaintingCatalog.PiecesPerPainting;

        /// <summary>Paintings completed.</summary>
        public int CompleteCount
        {
            get
            {
                int total = 0;
                for (int i = 0; i < PaintingCatalog.Count; i++)
                {
                    total += IsComplete(i) ? 1 : 0;
                }

                return total;
            }
        }

        /// <summary>
        /// The player is on visit <paramref name="cycle"/> of <paramref name="world"/> with <paramref name="doneLayers"/> layers
        /// clean of <paramref name="layersPerPiece"/> per piece: sets the pieces that count and are not set yet. Returns how many
        /// are new (they raise <see cref="Earned"/> and set <see cref="LastIndex"/>, <see cref="LastCount"/>).
        /// </summary>
        public int Observe(int world, int cycle, int doneLayers, int layersPerPiece)
        {
            int index = IndexOf(world, cycle);
            if (index < 0)
            {
                return 0;
            }

            int target = PiecesFor(doneLayers, layersPerPiece);
            int added = 0;
            for (int piece = 0; piece < target; piece++)
            {
                if ((pieces[index] & (1 << piece)) != 0)
                {
                    continue;
                }

                pieces[index] |= (byte)(1 << piece);
                added++;
                Earned++;
                LastIndex = index;
                LastCount = Count(index);
                Revision++;
            }

            return added;
        }

        /// <summary>
        /// Sets the painting at <paramref name="index"/> to its first <paramref name="count"/> pieces (a test command; nothing is
        /// saved from it). With <paramref name="announce"/> the last one counts as just earned, as if its layer had been cleaned.
        /// </summary>
        public bool TrySet(int index, int count, bool announce = false)
        {
            if (index < 0 || index >= PaintingCatalog.Count || count < 0 || count > PaintingCatalog.PiecesPerPainting)
            {
                return false;
            }

            pieces[index] = (byte)((1 << count) - 1);
            if (announce && count > 0)
            {
                Earned++;
                LastIndex = index;
                LastCount = count;
            }

            Revision++;
            return true;
        }

        /// <summary>Uses the painting at <paramref name="index"/> as the home background (only a complete one; -1 goes back to the cover).</summary>
        public bool TryChoose(int index)
        {
            if (index != NoChoice && !(index >= 0 && index < PaintingCatalog.Count && IsComplete(index)))
            {
                return false;
            }

            chosen = index;
            Revision++;
            return true;
        }

        /// <summary>The saved text: <c>P1:chosen:</c> and the 9 paintings' piece bits as two hex digits each.</summary>
        public string Write()
        {
            var text = new StringBuilder(MaxTextLength);
            text.Append(SaveVersion).Append(Separator).Append(chosen).Append(Separator);
            for (int i = 0; i < pieces.Length; i++)
            {
                text.Append(pieces[i].ToString("x2"));
            }

            return text.ToString();
        }

        /// <summary>True when <paramref name="text"/> has the shape <see cref="Write"/> gives (version, a number, nine hex bytes).</summary>
        public static bool IsWellFormed(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length > MaxTextLength)
            {
                return false;
            }

            string[] parts = text.Split(Separator);
            if (parts.Length != 3 || parts[0] != SaveVersion || parts[2].Length != PaintingCatalog.Count * 2)
            {
                return false;
            }

            foreach (char c in parts[2])
            {
                if (!Uri.IsHexDigit(c))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// Reads a text written by <see cref="Write"/>. A missing or unknown text leaves nothing earned; a field out of range
        /// (a background that is not a complete painting, a byte that is not hex) becomes its default. Never throws.
        /// </summary>
        public void TryRead(string text)
        {
            Array.Clear(pieces, 0, pieces.Length);
            chosen = NoChoice;
            Revision++;
            if (string.IsNullOrEmpty(text) || text.Length > MaxTextLength)
            {
                return;
            }

            string[] parts = text.Split(Separator);
            if (parts.Length != 3 || parts[0] != SaveVersion)
            {
                return;
            }

            string hex = parts[2];
            for (int i = 0; i < pieces.Length && hex.Length >= i * 2 + 2; i++)
            {
                if (byte.TryParse(hex.Substring(i * 2, 2), System.Globalization.NumberStyles.AllowHexSpecifier,
                        System.Globalization.CultureInfo.InvariantCulture, out byte bits))
                {
                    pieces[i] = bits;
                }
            }

            if (int.TryParse(parts[1], System.Globalization.NumberStyles.AllowLeadingSign,
                    System.Globalization.CultureInfo.InvariantCulture, out int choice) && (choice == NoChoice || IsComplete(choice)))
            {
                chosen = choice;
            }
        }
    }
}
