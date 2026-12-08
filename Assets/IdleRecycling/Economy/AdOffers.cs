using System;
using System.Globalization;

namespace JungleDegree.IdleRecycling.Economy
{
    /// <summary>
    /// When the "2× ganho" rewarded ad may be offered (IR.6, T22): at most <see cref="DailyLimit"/> a day (UTC days) and at
    /// least <see cref="SpacingSeconds"/> between two, counted on the real clock from the last one watched, so closing the
    /// app does not bring the offer back sooner. A clock set backward never locks the offer (the next one is allowed and the
    /// day starts anew). Pure: the caller passes the time (UTC ticks). Saved apart from the line (<see cref="Write"/>) as
    /// short validated text; a missing or unreadable text is a player who never watched one.
    /// </summary>
    public sealed class AdOffers
    {
        /// <summary>Version of the save text (<c>A1:last ticks;day;count</c>).</summary>
        public const string SaveVersion = "A1";
        public const int MaxTextLength = 64;

        private readonly int dailyLimit;
        private readonly double spacingSeconds;
        private long lastWatchedTicks;
        private long day = -1L;
        private int watchedToday;

        public AdOffers(int dailyLimit, double spacingSeconds)
        {
            if (dailyLimit < 1 || !(spacingSeconds >= 0d) || double.IsInfinity(spacingSeconds))
            {
                throw new ArgumentException("ad offers need a daily limit of at least 1 and a finite spacing");
            }

            this.dailyLimit = dailyLimit;
            this.spacingSeconds = spacingSeconds;
        }

        public int DailyLimit => dailyLimit;
        public double SpacingSeconds => spacingSeconds;
        public long LastWatchedTicks => lastWatchedTicks;

        /// <summary>Ads watched on the UTC day of <paramref name="nowUtcTicks"/>.</summary>
        public int WatchedOn(long nowUtcTicks) => DayOf(nowUtcTicks) == day ? watchedToday : 0;

        /// <summary>True when the offer may show at <paramref name="nowUtcTicks"/>.</summary>
        public bool CanOffer(long nowUtcTicks) => SecondsUntilOffer(nowUtcTicks) <= 0d;

        /// <summary>
        /// Seconds until the next offer (0 when it may show now); <see cref="double.PositiveInfinity"/> when today's limit is
        /// reached (it comes back the next UTC day).
        /// </summary>
        public double SecondsUntilOffer(long nowUtcTicks)
        {
            if (nowUtcTicks <= 0L)
            {
                return double.PositiveInfinity;
            }

            if (lastWatchedTicks <= 0L || nowUtcTicks < lastWatchedTicks)
            {
                return 0d; // never watched, or the clock went backward: never locked out
            }

            if (WatchedOn(nowUtcTicks) >= dailyLimit)
            {
                return double.PositiveInfinity;
            }

            double since = (nowUtcTicks - lastWatchedTicks) / (double)TimeSpan.TicksPerSecond;
            return Math.Max(0d, spacingSeconds - since);
        }

        /// <summary>An ad was watched to the end at <paramref name="nowUtcTicks"/> (the reward was given).</summary>
        public void RecordWatched(long nowUtcTicks)
        {
            if (nowUtcTicks <= 0L)
            {
                return;
            }

            long today = DayOf(nowUtcTicks);
            if (nowUtcTicks < lastWatchedTicks || today != day)
            {
                day = today;
                watchedToday = 0;
            }

            watchedToday++;
            lastWatchedTicks = nowUtcTicks;
        }

        /// <summary>The save text: <see cref="SaveVersion"/>, ':' and the last ticks, the day and today's count.</summary>
        public string Write()
        {
            return SaveVersion + ":" + lastWatchedTicks.ToString(CultureInfo.InvariantCulture) + ";"
                   + day.ToString(CultureInfo.InvariantCulture) + ";" + watchedToday.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Restores <see cref="Write"/>'s text. False, and nothing changes, for a missing, too long, unknown or inconsistent
        /// text (negative ticks, a day that is not the last ad's, a count out of 0..limit for a day it never had).
        /// </summary>
        public bool TryRead(string text)
        {
            int prefix = SaveVersion.Length + 1;
            if (text == null || text.Length <= prefix || text.Length > MaxTextLength
                || string.CompareOrdinal(text, 0, SaveVersion, 0, SaveVersion.Length) != 0 || text[SaveVersion.Length] != ':')
            {
                return false;
            }

            string[] parts = text.Substring(prefix).Split(';');
            if (parts.Length != 3
                || !long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out long last)
                || !long.TryParse(parts[1], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long savedDay)
                || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out int count))
            {
                return false;
            }

            bool never = last == 0L && savedDay == -1L && count == 0;
            bool watched = last > 0L && last <= DateTime.MaxValue.Ticks && savedDay == DayOf(last) && count >= 1;
            if (!never && !watched)
            {
                return false;
            }

            lastWatchedTicks = last;
            day = savedDay;
            watchedToday = Math.Min(count, dailyLimit);
            return true;
        }

        private static long DayOf(long utcTicks) => utcTicks / TimeSpan.TicksPerDay;
    }
}
