using System;
using System.IO;
using JungleDegree.StudioKit.Ads;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The store's bundle (AAB, decision D2): the release code under the store's name and application ID, from the assets as
    /// committed (nothing is regenerated). Two kinds:
    /// the user's, signed with the upload key and carrying the game's AdMob IDs (<see cref="AdIds"/>), run only by
    /// Tools/store/build-signed-aab.ps1, which hands the key over in the environment;
    /// and with <see cref="CheckArgument"/> the check one, with the debug key and Google's sample ads, to measure on the
    /// phone and never to upload. The identity, key and IDs last one build: the project gets its own back.
    ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StoreBuild.BuildAndQuit
    ///     -idleRecyclingAab C:\temp\idlerecycling\JunkToPark.aab [-idleRecyclingCheckAab]
    /// </summary>
    public static class StoreBuild
    {
        public const string AabArgument = "-idleRecyclingAab";
        public const string CheckArgument = "-idleRecyclingCheckAab";
        public const string EnvironmentPrefix = "JUNKTOPARK";

        /// <summary>Where the AdMob IDs file is, when not in the default place.</summary>
        public const string AdIdsVariable = EnvironmentPrefix + "_ADMOB_IDS";

        /// <summary>The default place of the AdMob IDs file: beside the repositories, outside all of them.</summary>
        public const string DefaultAdIdsPath = "../_privado/junktopark/admob-ids.json";

        public static void BuildAndQuit()
        {
            ProjectSetup.RunAndQuit("store bundle", () => Build(Environment.GetCommandLineArgs()));
        }

        public static string Build(string[] arguments)
        {
            bool check = Array.IndexOf(arguments, CheckArgument) >= 0;
            string output = AndroidSetup.ReadOutputPath(arguments, AabArgument, ".aab", null);
            AdIds ads = check ? AdIds.Samples : AdIds.Load(AdIdsPath());
            UploadKey key = check ? null : UploadKey.FromEnvironment();

            bool appBundle = EditorUserBuildSettings.buildAppBundle;
            try
            {
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, GameIdentity.StoreApplicationId);
                PlayerSettings.productName = GameIdentity.StoreProductName;
                EditorUserBuildSettings.buildAppBundle = true;
                key?.Apply();
                ApplyAds(ads);
                return AndroidSetup.Build(output, BuildOptions.None, null, check ? "store bundle (CHECK ONLY, not for upload)" : "store bundle");
            }
            finally
            {
                UploadKey.Clear();
                ApplyAds(AdIds.Samples);
                EditorUserBuildSettings.buildAppBundle = appBundle;
                PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, GameIdentity.ApplicationId);
                PlayerSettings.productName = GameIdentity.ProductName;
                AssetDatabase.SaveAssets();
            }
        }

        private static string AdIdsPath()
        {
            string set = Environment.GetEnvironmentVariable(AdIdsVariable);
            string path = Path.GetFullPath(string.IsNullOrWhiteSpace(set) ? DefaultAdIdsPath : set);
            if (AndroidSetup.IsInsideProject(path))
            {
                throw new ArgumentException("the AdMob IDs file must live outside the repository");
            }

            return path;
        }

        private static void ApplyAds(AdIds ads)
        {
            AndroidSetup.SetAdsAppId(ads.AppId);
            AdUnitSettings units = PlayScene.EnsureAdUnits();
            var serialized = new SerializedObject(units);
            SerializedProperty rewarded = serialized.FindProperty("androidRewardedUnitId")
                ?? throw new InvalidOperationException("the ad units have no rewarded field");
            rewarded.stringValue = ads.RewardedUnitId;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(units);
            AssetDatabase.SaveAssets();
        }

        /// <summary>The user's upload key, handed over in the environment by the kit's signed-aab.ps1 for one build.</summary>
        private sealed class UploadKey
        {
            private string store, storePassword, alias, aliasPassword;

            public static UploadKey FromEnvironment()
            {
                var key = new UploadKey
                {
                    store = Read("_KEYSTORE"),
                    storePassword = Read("_KEYSTORE_PASS"),
                    alias = Read("_KEY_ALIAS"),
                    aliasPassword = Read("_KEY_PASS"),
                };
                if (!File.Exists(key.store) || AndroidSetup.IsInsideProject(Path.GetFullPath(key.store)))
                {
                    throw new ArgumentException("the upload key must be a file outside the repository");
                }

                return key;
            }

            public void Apply()
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = store;
                PlayerSettings.Android.keystorePass = storePassword;
                PlayerSettings.Android.keyaliasName = alias;
                PlayerSettings.Android.keyaliasPass = aliasPassword;
            }

            public static void Clear()
            {
                PlayerSettings.Android.keystorePass = string.Empty;
                PlayerSettings.Android.keyaliasPass = string.Empty;
                PlayerSettings.Android.keystoreName = string.Empty;
                PlayerSettings.Android.keyaliasName = string.Empty;
                PlayerSettings.Android.useCustomKeystore = false;
            }

            private static string Read(string name)
            {
                string value = Environment.GetEnvironmentVariable(EnvironmentPrefix + name);
                return string.IsNullOrEmpty(value)
                    ? throw new InvalidOperationException(EnvironmentPrefix + name
                        + " is not set: the user's build runs through Tools/store/build-signed-aab.ps1")
                    : value;
            }
        }
    }
}
