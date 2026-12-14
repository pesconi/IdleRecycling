using System;
using System.IO;
using JungleDegree.StudioKit.Editor;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// Project settings, what the phone build needs (<see cref="AndroidSetup"/>) and the stage scene (<see cref="StageScene"/>):
    /// URP with one renderer, Android, portrait, Input System only, the development identity. Batchmode (Editor
    /// closed), from the repository root:
    ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.ProjectSetup.ConfigureAndQuit
    ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.ProjectSetup.BuildAndroidDevAndQuit
    ///     [-idleRecyclingApk C:\temp\idlerecycling\IdleRecyclingDev.apk]
    ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.ProjectSetup.BuildAndroidMeasurementAndQuit
    ///     [-idleRecyclingApk C:\temp\idlerecycling\IdleRecyclingMeasure.apk]
    /// Exit code 0 on PASS, 1 on FAIL. Running the configuration again rewrites the same assets.
    /// </summary>
    public static class ProjectSetup
    {
        public const string ScenePath = "Assets/IdleRecycling/Scenes/Main.unity";

        private const string LogPrefix = "[IdleRecycling] ";
        private const string SettingsFolder = "Assets/IdleRecycling/Settings";
        private const string PipelinePath = SettingsFolder + "/IdleRecyclingURP.asset";
        private const string RendererPath = SettingsFolder + "/IdleRecyclingURP_Renderer.asset";
        /// <summary>The launcher icon (IR.7): a square of a frame the game drew, made by Tools/store/store_graphics.py.</summary>
        public const string LauncherIconPath = "Assets/IdleRecycling/Store/LauncherIcon.png";

        /// <summary>The Android adaptive icon's two layers (Android 8+), made from the launcher icon by the same script.</summary>
        public const string LauncherBackPath = "Assets/IdleRecycling/Store/LauncherIconBack.png";
        public const string LauncherFrontPath = "Assets/IdleRecycling/Store/LauncherIconFront.png";
        private const int MinAndroidSdk = 26;
        private const int InputSystemOnly = 1;

        /// <summary>Multisampling of the stage (decision T10): the gate on the reference phone sets it.</summary>
        public const int Msaa = 2;

        /// <summary>Share of the screen's resolution the camera draws at, the HUD's camera canvas included (decision T10).</summary>
        public const float RenderScale = 1f;

        [MenuItem("Tools/IdleRecycling/Configure Project")]
        public static void Configure()
        {
            ConfigurePipeline();
            ConfigurePlayer();
            AndroidSetup.Configure();
            StageScene.Build();
            CheckTexts();
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        /// <summary>
        /// The language files (D3, T30) checked by the kit's <see cref="TextTableCheck"/>: each file valid, every language with
        /// the English keys and placeholders, every character drawn by the game's font. Any problem fails the configuration.
        /// </summary>
        public static void CheckTexts()
        {
            TextAsset[] files = Resources.LoadAll<TextAsset>(GameTexts.Folder);
            var font = AssetDatabase.LoadAssetAtPath<TMPro.TMP_FontAsset>(StageFonts.SdfPath);
            System.Collections.Generic.List<string> problems = TextTableCheck.Problems(files, GameTexts.Fallback, font, out _);
            if (problems.Count > 0)
            {
                throw new InvalidOperationException("texts: " + string.Join("; ", problems));
            }
        }

        private static Texture2D LoadIcon(string path)
        {
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path)
                ?? throw new InvalidOperationException("missing launcher icon " + path + " (Tools/store/store_graphics.py makes it)");
        }

        public static void ConfigureAndQuit()
        {
            RunAndQuit("configure", Configure);
        }

        public static void BuildAndroidDevAndQuit()
        {
            RunAndQuit("android build", () =>
            {
                Configure();
                AndroidSetup.BuildDevelopmentApk(Environment.GetCommandLineArgs());
            });
        }

        /// <summary>The measurement APK: a release build (no DEVELOPMENT_BUILD) as a second app (<see cref="AndroidSetup"/>).</summary>
        public static void BuildAndroidMeasurementAndQuit()
        {
            RunAndQuit("android measurement build", () =>
            {
                Configure();
                AndroidSetup.BuildMeasurementApk(Environment.GetCommandLineArgs());
            });
        }

        // URP like the kit's other consumers: one renderer, used by every quality level; no shadow maps (the lot's
        // shadows are drawn as meshes), no HDR, multisampled.
        private static void ConfigurePipeline()
        {
            EnsureFolder(SettingsFolder);
            var pipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PipelinePath);
            if (pipeline == null)
            {
                var rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, RendererPath);
                pipeline = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(pipeline, PipelinePath);
            }

            pipeline.msaaSampleCount = Msaa;
            pipeline.renderScale = RenderScale;
            pipeline.supportsHDR = false;
            pipeline.shadowDistance = 0f;
            EditorUtility.SetDirty(pipeline);
            GraphicsSettings.defaultRenderPipeline = pipeline;
            int currentQuality = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }

            QualitySettings.SetQualityLevel(currentQuality, false);
        }

        // Android portrait (no autorotation to landscape), Input System only, the development identity, frame
        // timing stats on, the launcher icon.
        private static void ConfigurePlayer()
        {
            PlayerSettings.companyName = GameIdentity.CompanyName;
            PlayerSettings.productName = GameIdentity.ProductName;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, GameIdentity.ApplicationId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)MinAndroidSdk;
            // The adaptive quality reads the GPU's time in every build, the store's included (decision T16).
            PlayerSettings.enableFrameTimingStats = true;
            // No hardware statistics to Unity: the privacy policy says what leaves the phone, and this is not in it.
            SetPlayerSetting("submitAnalytics", setting => setting.boolValue = false);
            SetPlayerSetting("activeInputHandler", setting => setting.intValue = InputSystemOnly);
            Texture2D icon = LoadIcon(LauncherIconPath), back = LoadIcon(LauncherBackPath), front = LoadIcon(LauncherFrontPath);
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
            // Android draws its own (Unity 6.6 keeps only the adaptive kind; the default above is not used there).
            PlatformIcon[] icons = PlayerSettings.GetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive);
            foreach (PlatformIcon slot in icons)
            {
                slot.SetTextures(back, front);
            }

            PlayerSettings.SetPlatformIcons(NamedBuildTarget.Android, AndroidPlatformIconKind.Adaptive, icons);
        }

        private static void SetPlayerSetting(string property, Action<SerializedProperty> write)
        {
            UnityEngine.Object[] playerSettings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            var serialized = new SerializedObject(playerSettings[0]);
            SerializedProperty found = serialized.FindProperty(property)
                ?? throw new InvalidOperationException("Player setting not found: " + property);
            write(found);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        internal static void RunAndQuit(string what, Action action)
        {
            try
            {
                action();
                Debug.Log(LogPrefix + "PASS " + what);
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError(LogPrefix + "FAIL " + what);
                EditorApplication.Exit(1);
            }
        }
    }
}
