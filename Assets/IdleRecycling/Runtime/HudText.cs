using JungleDegree.StudioKit.Incremental;
using TMPro;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// A line of HUD text built in a fixed buffer (words, whole numbers and the kit's short numbers) and handed to a
    /// TextMeshPro label only when it changed: nothing is allocated per frame.
    /// </summary>
    public sealed class HudText
    {
        private readonly char[] buffer;
        private readonly char[] shown;
        private readonly char[] number = new char[IncrementalNumberFormat.MaxLength];
        private int length;
        private int shownLength = -1;

        public HudText(int capacity = 96)
        {
            buffer = new char[capacity];
            shown = new char[capacity];
        }

        public int Length => length;

        public HudText Clear()
        {
            length = 0;
            return this;
        }

        public HudText Append(string text)
        {
            for (int i = 0; i < text.Length && length < buffer.Length; i++)
            {
                buffer[length++] = text[i];
            }

            return this;
        }

        public HudText Append(char c)
        {
            if (length < buffer.Length)
            {
                buffer[length++] = c;
            }

            return this;
        }

        /// <summary>A whole number (no sign for 0 and up).</summary>
        public HudText Append(int value)
        {
            long rest = value;
            if (rest < 0)
            {
                Append('-');
                rest = -rest;
            }

            int start = length;
            do
            {
                Append((char)('0' + rest % 10));
                rest /= 10;
            }
            while (rest > 0);

            for (int a = start, b = length - 1; a < b; a++, b--)
            {
                char swap = buffer[a];
                buffer[a] = buffer[b];
                buffer[b] = swap;
            }

            return this;
        }

        /// <summary>A number with at most one decimal and the Portuguese comma ("2,5"; "3" when whole).</summary>
        public HudText AppendDecimal(double value)
        {
            int tenths = (int)System.Math.Round(System.Math.Max(0d, System.Math.Min(value, 1e8)) * 10d);
            Append(tenths / 10);
            if (tenths % 10 != 0)
            {
                Append(',').Append(tenths % 10);
            }

            return this;
        }

        /// <summary>The kit's short number (1.2K, 3.4M...).</summary>
        public HudText AppendShort(double value)
        {
            int count = IncrementalNumberFormat.Format(value, number);
            for (int i = 0; i < count; i++)
            {
                Append(number[i]);
            }

            return this;
        }

        /// <summary>Seconds of play as m:ss (h:mm:ss past an hour; past a year, a year); none (0 or less): a dash.</summary>
        public HudText AppendTime(double seconds)
        {
            if (!(seconds > 0d))
            {
                return Append('-');
            }

            int whole = (int)System.Math.Round(System.Math.Min(seconds, 365d * 24d * 3600d));
            int hours = whole / 3600, minutes = whole / 60 % 60, rest = whole % 60;
            if (hours > 0)
            {
                Append(hours).Append(':').Append(minutes < 10 ? "0" : "");
            }

            return Append(minutes).Append(':').Append(rest < 10 ? "0" : "").Append(rest);
        }

        /// <summary>The characters built so far (for labels that take a buffer).</summary>
        public char[] Buffer => buffer;

        /// <summary>Writes the text into <paramref name="label"/> when it differs from what this line last wrote; true when written.</summary>
        public bool WriteTo(TMP_Text label)
        {
            if (length == shownLength)
            {
                bool same = true;
                for (int i = 0; i < length && same; i++)
                {
                    same = shown[i] == buffer[i];
                }

                if (same)
                {
                    return false;
                }
            }

            System.Array.Copy(buffer, shown, length);
            shownLength = length;
            label.SetCharArray(buffer, 0, length);
            return true;
        }

        public override string ToString() => new string(buffer, 0, length);
    }
}
