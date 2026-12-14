using System;
using System.IO;
using System.Text.RegularExpressions;
using JungleDegree.StudioKit.Ads;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The game's own AdMob IDs (rule 1: never in the repository), read for one store build from a JSON file of the user's
    /// outside the project: {"appId": "ca-app-pub-…~…", "rewardedUnitId": "ca-app-pub-…/…"}. Both must be well formed, of the
    /// same publisher and not Google's samples. A problem names the field, never its value.
    /// </summary>
    public sealed class AdIds
    {
        private static readonly Regex AppIdPattern = new Regex(@"^ca-app-pub-\d{16}~\d{10}$", RegexOptions.CultureInvariant);
        private const int PublisherLength = 27; // "ca-app-pub-" and 16 digits
        private const int MaxBytes = 4096;

        public string AppId { get; }
        public string RewardedUnitId { get; }

        private AdIds(string appId, string rewardedUnitId)
        {
            AppId = appId;
            RewardedUnitId = rewardedUnitId;
        }

        /// <summary>Google's public samples: the ads of every build that is not for the store.</summary>
        public static AdIds Samples => new AdIds(AndroidSetup.SampleAndroidAppId, string.Empty);

        public static AdIds Load(string path)
        {
            var file = new FileInfo(path);
            if (!file.Exists)
            {
                throw new FileNotFoundException("the AdMob IDs file was not found (docs/loja/passo-a-passo.md): " + path);
            }

            if (file.Length > MaxBytes)
            {
                throw new InvalidDataException("the AdMob IDs file is too big to be one: " + path);
            }

            return Parse(File.ReadAllText(path));
        }

        public static AdIds Parse(string json)
        {
            Fields fields;
            try
            {
                fields = JsonUtility.FromJson<Fields>(json);
            }
            catch (ArgumentException)
            {
                fields = null;
            }

            if (fields == null)
            {
                throw new InvalidDataException("the AdMob IDs file is not valid JSON");
            }

            string appId = (fields.appId ?? string.Empty).Trim(), unit = (fields.rewardedUnitId ?? string.Empty).Trim();
            if (!AppIdPattern.IsMatch(appId))
            {
                throw new InvalidDataException("appId is missing or not in AdMob's format (ca-app-pub-16 digits~10 digits)");
            }

            if (!AdUnitSettings.IsWellFormedUnitId(unit))
            {
                throw new InvalidDataException("rewardedUnitId is missing or not in AdMob's format (ca-app-pub-16 digits/10 digits)");
            }

            if (appId.StartsWith(AdUnitSettings.GoogleSamplePublisher, StringComparison.Ordinal) || AdUnitSettings.IsGoogleTestUnit(unit))
            {
                throw new InvalidDataException("the AdMob IDs are Google's samples: the store build needs the game's own");
            }

            if (string.CompareOrdinal(appId, 0, unit, 0, PublisherLength) != 0)
            {
                throw new InvalidDataException("appId and rewardedUnitId belong to different AdMob accounts");
            }

            return new AdIds(appId, unit);
        }

        [Serializable]
        private sealed class Fields
        {
            public string appId;
            public string rewardedUnitId;
        }
    }
}
