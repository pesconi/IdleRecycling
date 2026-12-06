using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// Project settings and the empty entry scene, the same platform setup as the studio's other games on the kit:
    /// URP with one renderer, Android, portrait, Input System only, the provisional development identity.
    /// Batchmode (Editor closed), from the repository root:
    ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.ProjectSetup.ConfigureAndQuit
    /// Exit code 0 on PASS, 1 on FAIL. Running it again changes nothing.
    /// </summary>
    public static class ProjectSetup
    {
        public const string ScenePath = "Assets/IdleRecycling/Scenes/Main.unity";

        private const string LogPrefix = "[IdleRecycling] ";
        private const string SettingsFolder = "Assets/IdleRecycling/Settings";
        private const string PipelinePath = SettingsFolder + "/IdleRecyclingURP.asset";
        private const string RendererPath = SettingsFolder + "/IdleRecyclingURP_Renderer.asset";
        private const int MinAndroidSdk = 26;
        private const int InputSystemOnly = 1;

        [MenuItem("Tools/IdleRecycling/Configure Project")]
        public static void Configure()
        {
            ConfigurePipeline();
            ConfigurePlayer();
            EnsureEntryScene();
            AssetDatabase.SaveAssets();
        }

        public static void ConfigureAndQuit()
        {
            try
            {
                Configure();
                Debug.Log(LogPrefix + "PASS configure");
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError(LogPrefix + "FAIL configure");
                EditorApplication.Exit(1);
            }
        }

        // URP like the kit's other consumers: one renderer, used by every quality level.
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

            GraphicsSettings.defaultRenderPipeline = pipeline;
            int currentQuality = QualitySettings.GetQualityLevel();
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = pipeline;
            }

            QualitySettings.SetQualityLevel(currentQuality, false);
        }

        // Android portrait (no autorotation to landscape), Input System only, the provisional development identity.
        private static void ConfigurePlayer()
        {
            PlayerSettings.companyName = GameIdentity.CompanyName;
            PlayerSettings.productName = GameIdentity.ProductName;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, GameIdentity.ApplicationId);
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)MinAndroidSdk;
            SetPlayerSetting("activeInputHandler", InputSystemOnly);
        }

        // The entry scene: the default camera and light only. The stage scene (IR.3) builds on it.
        private static void EnsureEntryScene()
        {
            if (!File.Exists(ScenePath))
            {
                EnsureFolder(Path.GetDirectoryName(ScenePath).Replace('\\', '/'));
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static void SetPlayerSetting(string property, int value)
        {
            UnityEngine.Object[] playerSettings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            var serialized = new SerializedObject(playerSettings[0]);
            SerializedProperty found = serialized.FindProperty(property)
                ?? throw new InvalidOperationException("Player setting not found: " + property);
            found.intValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
