using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using JungleDegree.StudioCast;
using JungleDegree.StudioKit.Toon;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The stage's captures at fixed framings (IR.3 acceptance), drawn by the scene's own camera in the Editor: the whole
    /// screen on the four portrait shapes of the art standard (<see cref="ScreenFit"/>) with the fit checks, the sheet of the
    /// four side by side, and two crops of a double-size frame, the line and the lot (with the villain), for the
    /// "low-cost" list. Batchmode (Editor closed), from the repository root:
    ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StageShots.CaptureAndQuit
    ///     [-idleRecyclingShots C:\temp\idlerecycling\shots]
    /// Exit code 0 when every shape passes the fit checks, 1 otherwise. Nothing in the project changes.
    /// </summary>
    public static class StageShots
    {
        public const string FolderArgument = "-idleRecyclingShots";
        public const string DefaultFolder = @"C:\temp\idlerecycling\shots";

        /// <summary>The shape of the crops (19.5:9, the commonest phone) and how much bigger than the screen they are drawn.</summary>
        public const int CropShape = 1;
        public const int CropScale = 2;

        /// <summary>The crops, as fractions of the screen from its bottom-left corner: the line and the lot with the villain.</summary>
        public static readonly (string name, Rect area)[] Crops =
        {
            ("crop-line", new Rect(0.12f, 0.34f, 0.76f, 0.36f)),
            ("crop-lot", new Rect(0.04f, 0.56f, 0.92f, 0.36f)),
        };

        private const int SheetGap = 24;

        public static void CaptureAndQuit()
        {
            try
            {
                List<string> problems = Capture(ReadFolder(Environment.GetCommandLineArgs()));
                foreach (string problem in problems)
                {
                    Debug.LogError("[IdleRecycling] shots: " + problem);
                }

                Debug.Log("[IdleRecycling] " + (problems.Count == 0 ? "PASS" : "FAIL") + " shots");
                EditorApplication.Exit(problems.Count == 0 ? 0 : 1);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL shots");
                EditorApplication.Exit(1);
            }
        }

        /// <summary>Writes every capture into <paramref name="folder"/>; returns the fit problems (none passes).</summary>
        public static List<string> Capture(string folder)
        {
            Directory.CreateDirectory(folder);
            var problems = new List<string>();
            using (var stage = new Stage())
            {
                Texture2D sheet = ScreenFit.NewSheet(SheetGap);
                for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
                {
                    int height = ScreenFit.Heights[shape];
                    RenderTexture target = stage.Draw(ScreenFit.Width, height);
                    string where = "shape " + ScreenFit.ShapeNames[shape];
                    ScreenFit.CheckButtons(stage.CanvasRect, where, problems);
                    ScreenFit.CheckGrid(stage.CanvasRect, where, problems);
                    ScreenFit.CheckTexts(stage.CanvasRect, where, problems);
                    Save(Read(target, new RectInt(0, 0, target.width, target.height)), Path.Combine(folder, "screen-" + ScreenFit.ShapeNames[shape] + ".png"));
                    ScreenFit.Paste(target, sheet, shape, SheetGap);
                    stage.Release(target);
                }

                Save(sheet, Path.Combine(folder, "screens-4-shapes.png"));
                RenderTexture big = stage.Draw(ScreenFit.Width * CropScale, ScreenFit.Heights[CropShape] * CropScale);
                foreach ((string name, Rect area) in Crops)
                {
                    var pixels = new RectInt(Mathf.RoundToInt(area.x * big.width), Mathf.RoundToInt(area.y * big.height),
                        Mathf.RoundToInt(area.width * big.width), Mathf.RoundToInt(area.height * big.height));
                    Save(Read(big, pixels), Path.Combine(folder, name + ".png"));
                }

                stage.Release(big);
            }

            return problems;
        }

        /// <summary>The folder after <see cref="FolderArgument"/>: absolute and outside the project.</summary>
        public static string ReadFolder(string[] arguments)
        {
            string path = DefaultFolder;
            for (int i = 0; i < arguments.Length - 1; i++)
            {
                if (arguments[i] == FolderArgument)
                {
                    path = arguments[i + 1];
                }
            }

            if (!Path.IsPathRooted(path))
            {
                throw new ArgumentException(FolderArgument + " must be an absolute path: " + path);
            }

            string full = Path.GetFullPath(path);
            string project = Path.GetFullPath(Directory.GetCurrentDirectory()).TrimEnd(Path.DirectorySeparatorChar);
            if (full.StartsWith(project + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
                || string.Equals(full, project, StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(FolderArgument + " must be outside the project: " + path);
            }

            return full;
        }

        /// <summary>The saved scene opened for drawing: the look applied, the cast enabled, shaders compiled before use.</summary>
        public sealed class Stage : IDisposable
        {
            private readonly bool asyncShaders;
            private readonly BibopziStage cast;
            private readonly Action disableCast;

            public Stage()
            {
                asyncShaders = ShaderUtil.allowAsyncCompilation;
                ShaderUtil.allowAsyncCompilation = false;
                EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
                Camera = UnityEngine.Object.FindAnyObjectByType<Camera>() ?? throw new InvalidOperationException("the stage has no camera");
                Framing = Camera.GetComponent<PortraitFraming>();
                Canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>() ?? throw new InvalidOperationException("the stage has no HUD");
                CanvasRect = (RectTransform)Canvas.transform;
                var look = UnityEngine.Object.FindAnyObjectByType<ToonVinylLookApplier>();
                var palette = UnityEngine.Object.FindAnyObjectByType<ToonPaletteApplier>();
                StageLook.Set set = StageLook.Ensure();
                Light sun = UnityEngine.Object.FindAnyObjectByType<Light>();
                if (look == null || palette == null || sun == null)
                {
                    throw new InvalidOperationException("the stage has no look (rebuild the scene)");
                }

                ToonVinylLookApplier.ApplyGlobally(set.Look, sun);
                ToonPaletteApplier.ApplyGlobally(set.Palette, set.Sky);
                cast = UnityEngine.Object.FindAnyObjectByType<BibopziStage>() ?? throw new InvalidOperationException("the stage has no cast");
                string error = cast.Validate();
                if (error != null)
                {
                    throw new InvalidOperationException("the cast: " + error);
                }

                // The cast draws from OnEnable on; in edit mode nothing calls it, so the capture does (as the cast's own test).
                Message(cast, "OnEnable")();
                disableCast = Message(cast, "OnDisable");
            }

            public Camera Camera { get; }
            public PortraitFraming Framing { get; }
            public Canvas Canvas { get; }
            public RectTransform CanvasRect { get; }

            /// <summary>One frame at <paramref name="width"/> × <paramref name="height"/>: framed, laid out, drawn.</summary>
            public RenderTexture Draw(int width, int height)
            {
                var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
                {
                    antiAliasing = ProjectSetup.Msaa,
                };
                Camera.targetTexture = target;
                Framing.Frame((float)width / height);
                // A first render sizes the camera canvas to the target; the scaler and the captions follow it.
                Camera.Render();
                Message(Canvas.GetComponent<CanvasScaler>(), "Handle")();
                Canvas.ForceUpdateCanvases();
                foreach (TMP_Text text in Canvas.GetComponentsInChildren<TMP_Text>(false))
                {
                    text.ForceMeshUpdate();
                }

                Canvas.ForceUpdateCanvases();
                cast.Frame(0.4f, Camera);
                Camera.Render();
                return target;
            }

            public void Release(RenderTexture target)
            {
                Camera.targetTexture = null;
                target.Release();
                UnityEngine.Object.DestroyImmediate(target);
            }

            /// <summary>Releases the cast, puts the shader setting back and reopens the scene as saved.</summary>
            public void Dispose()
            {
                disableCast();
                ShaderUtil.allowAsyncCompilation = asyncShaders;
                EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
            }
        }

        private static Texture2D Read(RenderTexture target, RectInt area)
        {
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var image = new Texture2D(area.width, area.height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(area.x, area.y, area.width, area.height), 0, 0);
            image.Apply();
            RenderTexture.active = previous;
            return image;
        }

        private static void Save(Texture2D image, string path)
        {
            File.WriteAllBytes(path, image.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(image);
        }

        private static Action Message(object target, string name)
        {
            MethodInfo method = null;
            for (Type type = target.GetType(); method == null && type != null; type = type.BaseType)
            {
                method = type.GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly,
                    null, Type.EmptyTypes, null);
            }

            return method == null
                ? throw new MissingMethodException(target.GetType().Name, name)
                : (Action)Delegate.CreateDelegate(typeof(Action), target, method);
        }
    }
}
