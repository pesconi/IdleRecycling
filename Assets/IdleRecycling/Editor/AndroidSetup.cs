using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// What the game needs to run on the phone (IR.3): the ads SDK's settings with Google's public sample App ID (no account,
    /// no real id: the production ids are the user's, D2 and the ads delivery), the Gradle templates the dependency
    /// resolver writes the SDK's libraries into, TextMesh Pro's essential resources, and the development APK.
    /// </summary>
    public static class AndroidSetup
    {
        /// <summary>Google's public sample AdMob App ID for Android (developers.google.com/admob/android/test-ads).</summary>
        public const string SampleAndroidAppId = "ca-app-pub-3940256099942544~3347511713";

        public const string AdsSettingsPath = "Assets/GoogleMobileAds/Resources/GoogleMobileAdsSettings.asset";
        public const string TemplatesFolder = "Assets/Plugins/Android";
        public static readonly string[] Templates = { "mainTemplate.gradle", "settingsTemplate.gradle", "gradleTemplate.properties" };
        public const string TmpFolder = "Assets/TextMesh Pro";
        public const string TmpSettingsPath = TmpFolder + "/Resources/TMP Settings.asset";

        public const string ApkArgument = "-idleRecyclingApk";
        public const string DefaultApkPath = @"C:\temp\idlerecycling\IdleRecyclingDev.apk";

        /// <summary>Everything above but the build; running it again changes nothing.</summary>
        public static void Configure()
        {
            EnsureTmpEssentials();
            EnsureAdsSettings();
            EnsureGradleTemplates();
            ResolveDependencies();
        }

        /// <summary>The ads SDK's settings asset, holding the sample App ID (every build but the user's store bundle).</summary>
        public static void EnsureAdsSettings()
        {
            SetAdsAppId(SampleAndroidAppId);
        }

        /// <summary>Writes the App ID in the ads SDK's settings asset (its type is internal to the SDK), made when missing.</summary>
        public static void SetAdsAppId(string androidAppId)
        {
            Type type = Type.GetType("GoogleMobileAds.Editor.GoogleMobileAdsSettings, GoogleMobileAds.Editor")
                ?? throw new InvalidOperationException("the Google Mobile Ads SDK (com.google.ads.mobile) is missing");
            var settings = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AdsSettingsPath);
            if (settings == null)
            {
                ProjectSetup.EnsureFolder(Path.GetDirectoryName(AdsSettingsPath).Replace('\\', '/'));
                settings = ScriptableObject.CreateInstance(type);
                AssetDatabase.CreateAsset(settings, AdsSettingsPath);
            }

            var serialized = new SerializedObject(settings);
            SerializedProperty appId = serialized.FindProperty("adMobAndroidAppId")
                ?? throw new InvalidOperationException("the ads settings have no Android App ID field");
            if (appId.stringValue != androidAppId)
            {
                appId.stringValue = androidAppId;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(settings);
            }
        }

        /// <summary>The Editor's own Gradle templates, copied once into the project (the resolver then writes into them).</summary>
        public static void EnsureGradleTemplates()
        {
            string source = Path.Combine(EditorApplication.applicationContentsPath, "PlaybackEngines", "AndroidPlayer", "Tools",
                "GradleTemplates");
            ProjectSetup.EnsureFolder(TemplatesFolder);
            foreach (string template in Templates)
            {
                string target = TemplatesFolder + "/" + template;
                if (!File.Exists(target))
                {
                    File.Copy(Path.Combine(source, template), target);
                    AssetDatabase.ImportAsset(target);
                }
            }
        }

        /// <summary>The dependency resolver (External Dependency Manager) writes the SDK's Android libraries into the templates.</summary>
        public static void ResolveDependencies()
        {
            Type resolver = Type.GetType("GooglePlayServices.PlayServicesResolver, Google.JarResolver")
                ?? throw new InvalidOperationException("the External Dependency Manager is missing");
            MethodInfo resolve = resolver.GetMethod("ResolveSync", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(bool) }, null)
                ?? throw new InvalidOperationException("the resolver has no ResolveSync(bool)");
            if (!(bool)resolve.Invoke(null, new object[] { true }))
            {
                throw new InvalidOperationException("the Android dependency resolution failed");
            }
        }

        /// <summary>TextMesh Pro's essential resources (settings, shaders), imported once from the uGUI package.</summary>
        public static void EnsureTmpEssentials()
        {
            if (File.Exists(TmpSettingsPath))
            {
                return;
            }

            UnityEditor.PackageManager.PackageInfo ugui = UnityEditor.PackageManager.PackageInfo.FindForAssetPath("Packages/com.unity.ugui")
                ?? throw new InvalidOperationException("com.unity.ugui is missing");
            string package = Path.Combine(ugui.resolvedPath, "Package Resources", "TMP Essential Resources.unitypackage");
            UnityPackageFiles.Extract(package, TmpFolder);
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            if (!File.Exists(TmpSettingsPath))
            {
                throw new InvalidOperationException("TextMesh Pro's essential resources did not import");
            }
        }

        /// <summary>The measurement APK's application ID: a second app beside the development one, removed after the gate.</summary>
        public const string MeasurementApplicationId = GameIdentity.StoreApplicationId + ".measure";
        public const string MeasurementProductName = GameIdentity.StoreProductName + " M";
        public const string MeasurementDefine = "RELEASE_MEASUREMENT";
        public const string DefaultMeasurementApkPath = @"C:\temp\idlerecycling\IdleRecyclingMeasure.apk";

        /// <summary>The development APK (the gate's arguments, the autoplay and the kit's probe), written outside the project.</summary>
        public static string BuildDevelopmentApk(string[] arguments)
        {
            return Build(ReadApkPath(arguments, DefaultApkPath), BuildOptions.Development, null, "development");
        }

        /// <summary>
        /// A release APK, without DEVELOPMENT_BUILD, that shows the adaptive quality runs as in the store's build (decision
        /// T16): only <see cref="MeasurementDefine"/> on top, which adds the kit's probe and the gate's arguments. It installs
        /// as a second app (<see cref="MeasurementApplicationId"/>, signed like the development one); the project's identity
        /// is put back after the build.
        /// </summary>
        public static string BuildMeasurementApk(string[] arguments)
        {
            string output = ReadApkPath(arguments, DefaultMeasurementApkPath);
            string id = PlayerSettings.GetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android);
            string name = PlayerSettings.productName;
            try
            {
                PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, MeasurementApplicationId);
                PlayerSettings.productName = MeasurementProductName;
                return Build(output, BuildOptions.None, new[] { MeasurementDefine }, "measurement (release)");
            }
            finally
            {
                PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, id);
                PlayerSettings.productName = name;
                AssetDatabase.SaveAssets();
            }
        }

        public static string Build(string output, BuildOptions options, string[] defines, string label)
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                throw new InvalidOperationException("run with -buildTarget Android");
            }

            if (!PlayerSettings.enableFrameTimingStats)
            {
                throw new InvalidOperationException("frame timing stats are off: run the configuration first");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(output));
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ProjectSetup.ScenePath },
                locationPathName = output,
                target = BuildTarget.Android,
                options = options,
                extraScriptingDefines = defines,
            });
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException("Android build " + report.summary.result);
            }

            Debug.Log($"[IdleRecycling] Android {label} build: {output} ({report.summary.totalSize} bytes)");
            return output;
        }

        /// <summary>The APK path after <see cref="ApkArgument"/>: absolute, ending in .apk, outside the project.</summary>
        public static string ReadApkPath(string[] arguments, string fallback = DefaultApkPath)
        {
            return ReadOutputPath(arguments, ApkArgument, ".apk", fallback);
        }

        /// <summary>True for an absolute path inside this project, where no build, key or ID file may be.</summary>
        public static bool IsInsideProject(string fullPath)
        {
            string project = Path.GetFullPath(Directory.GetCurrentDirectory()) + Path.DirectorySeparatorChar;
            return fullPath.StartsWith(project, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>The path after <paramref name="argument"/>: absolute, with this extension, outside the project.</summary>
        public static string ReadOutputPath(string[] arguments, string argument, string extension, string fallback)
        {
            string path = fallback;
            for (int i = 0; i < arguments.Length - 1; i++)
            {
                if (arguments[i] == argument)
                {
                    path = arguments[i + 1];
                }
            }

            if (path == null || !Path.IsPathRooted(path))
            {
                throw new ArgumentException(argument + " must be an absolute path: " + path);
            }

            string full = Path.GetFullPath(path);
            if (!full.EndsWith(extension, StringComparison.OrdinalIgnoreCase) || IsInsideProject(full))
            {
                throw new ArgumentException(argument + " must be an " + extension + " path outside the project: " + path);
            }

            return full;
        }
    }
}
