using System;
using JungleDegree.StudioKit.Incremental;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The money a second an upgrade adds, as the button shows it (D12, IR.17). The kit's short number floors under 1000 to a
    /// whole number, so a gain of 0,4/s read "+0/s" on a buy that helps. Here a gain under 1 has two decimals ("0,39"), under 10
    /// one decimal ("2,4"), and from 10 on the kit's number as before ("12", "1,5K"). Rounded down, like the kit, so the player
    /// never sees more than the buy gives; the least gain a button shows is <c>LineModel.SmallestGain</c> (0,01), under it the
    /// button says "não ajuda". Pure and without allocation: it writes into the caller's buffer.
    /// </summary>
    public static class GainNumber
    {
        /// <summary>Longest text written (the kit's).</summary>
        public const int MaxLength = IncrementalNumberFormat.MaxLength;

        /// <summary>Writes <paramref name="value"/> (0 or more) into <paramref name="buffer"/> with <paramref name="decimalMark"/> and returns the length.</summary>
        public static int Format(double value, char[] buffer, char decimalMark)
        {
            if (!(value < 10d))
            {
                return IncrementalNumberFormat.Format(value, buffer, decimalMark);
            }

            if (buffer == null || buffer.Length < MaxLength)
            {
                throw new ArgumentException("The buffer needs at least " + MaxLength + " characters.", nameof(buffer));
            }

            bool small = value < 1d;
            long scale = small ? 100L : 10L;
            long fixedPoint = value > 0d ? (long)Math.Floor(value * scale + 1e-7) : 0L; // the 1e-7 keeps 0,29 from reading 0,28
            fixedPoint = Math.Min(fixedPoint, 10L * scale - 1L); // the nudge must not carry 9,99999999 over to a ten, which is no digit
            long whole = fixedPoint / scale;
            long fraction = fixedPoint % scale;
            int length = 0;
            buffer[length++] = (char)('0' + whole);
            if (fraction == 0L)
            {
                return length;
            }

            buffer[length++] = decimalMark;
            if (small)
            {
                buffer[length++] = (char)('0' + fraction / 10L);
                if (fraction % 10L != 0L)
                {
                    buffer[length++] = (char)('0' + fraction % 10L); // "0,5" for 0,50: the zero is dropped, as the kit does
                }
            }
            else
            {
                buffer[length++] = (char)('0' + fraction);
            }

            return length;
        }
    }
}
