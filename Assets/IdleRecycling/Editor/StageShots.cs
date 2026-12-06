using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using JungleDegree.IdleRecycling.Economy;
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
    /// The stage's captures at fixed framings, drawn by the scene's own camera in the Editor, in the poses of a terrain
    /// being played (IR.4: before, halfway, clean, the park and a late line with every model): the whole screen on the four
    /// portrait shapes of the art standard (<see cref="ScreenFit"/>) with the fit checks, the sheet of the four side by side,
    /// and two crops of a double-size frame, the line and the lot (with the villain), for the "low-cost" list. Batchmode
    /// (Editor closed), from the repository root:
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

        /// <summary>A moment of play to capture: the upgrade levels, how clean the lot is and whether the park is on.</summary>
        public readonly struct Pose
        {
            public Pose(string name, int hopper, int belt, int crusher, int helpers, float cleaned, bool park = false)
            {
                Name = name;
                Levels = new[] { hopper, belt, crusher, helpers };
                Cleaned = cleaned;
                Park = park;
            }

            public string Name { get; }
            public int[] Levels { get; }
            public float Cleaned { get; }
            public bool Park { get; }
        }

        /// <summary>
        /// The poses: the lot as it starts, halfway and clean at the levels the economy's casual player reaches (docs/economia.md),
        /// the park's card, and a late line with every last model and the whole crew (the heaviest screen).
        /// </summary>
        public static readonly Pose[] Poses =
        {
            new Pose("antes", 0, 0, 0, 0, 0f),
            new Pose("meio", 14, 12, 11, 1, 0.5f),
            new Pose("fim", 26, 22, 19, 2, 1f),
            new Pose("parque", 26, 22, 19, 2, 1f, true),
            new Pose("tarde", 100, 100, 100, 8, 0.3f),
        };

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
                foreach (Pose pose in Poses)
                {
                    stage.Show(pose);
                    Texture2D sheet = ScreenFit.NewSheet(SheetGap);
                    for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
                    {
                        int height = ScreenFit.Heights[shape];
                        RenderTexture target = stage.Draw(ScreenFit.Width, height);
                        string where = pose.Name + ", shape " + ScreenFit.ShapeNames[shape];
                        ScreenFit.CheckButtons(stage.CanvasRect, where, problems);
                        ScreenFit.CheckGrid(stage.CanvasRect, where, problems);
                        ScreenFit.CheckTexts(stage.CanvasRect, where, problems);
                        if (shape == CropShape)
                        {
                            Save(Read(target, new RectInt(0, 0, target.width, target.height)), Path.Combine(folder, pose.Name + ".png"));
                        }

                        ScreenFit.Paste(target, sheet, shape, SheetGap);
                        stage.Release(target);
                    }

                    Save(sheet, Path.Combine(folder, pose.Name + "-4-shapes.png"));
                    RenderTexture big = stage.Draw(ScreenFit.Width * CropScale, ScreenFit.Heights[CropShape] * CropScale);
                    foreach ((string name, Rect area) in Crops)
                    {
                        var pixels = new RectInt(Mathf.RoundToInt(area.x * big.width), Mathf.RoundToInt(area.y * big.height),
                            Mathf.RoundToInt(area.width * big.width), Mathf.RoundToInt(area.height * big.height));
                        Save(Read(big, pixels), Path.Combine(folder, pose.Name + "-" + name + ".png"));
                    }

                    stage.Release(big);
                }
            }

            return problems;
        }

        /// <summary>
        /// A line in <paramref name="pose"/>: the levels bought, the lot cleaned so far and a little money left (enough for
        /// the cheapest upgrade, so the HUD shows both faces of its buttons).
        /// </summary>
        public static LineSession Session(Pose pose)
        {
            var session = new LineSession(new LineTuning());
            for (int upgrade = 0; upgrade < LineTuning.UpgradeCount; upgrade++)
            {
                var which = (LineUpgrade)upgrade;
                while (session.Level(which) < pose.Levels[upgrade] && !session.IsMaxed(which))
                {
                    session.Economy.Earn(LineTuning.MoneyCurrency, session.Price(which));
                    session.TryBuy(which);
                }
            }

            session.Terrain.Add(session.Terrain.Goal * pose.Cleaned);
            double cheapest = double.MaxValue;
            for (int upgrade = 0; upgrade < LineTuning.UpgradeCount; upgrade++)
            {
                if (!session.IsMaxed((LineUpgrade)upgrade))
                {
                    cheapest = Math.Min(cheapest, session.Price((LineUpgrade)upgrade));
                }
            }

            session.Economy.Earn(LineTuning.MoneyCurrency, cheapest < double.MaxValue ? cheapest * 1.1d : 100d);
            return session;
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

        /// <summary>
        /// The saved scene opened for drawing: the look applied, shaders compiled before use, and the play's views posed by
        /// hand (in edit mode nothing runs: the line is stepped, the shown crew enabled and every batch drawn for the camera).
        /// </summary>
        public sealed class Stage : IDisposable
        {
            /// <summary>Seconds of play run before a capture, so the line is full.</summary>
            public const float WarmSeconds = 14f;

            private readonly bool asyncShaders;
            private readonly LineFlow flow;
            private readonly LineMachines machines;
            private readonly MontaoView villain;
            private readonly HelperCrew crew;
            private readonly TerrainAreas areas;
            private readonly LineHud hud;
            private readonly ParticleSystem confetti;
            private readonly Vector3 confettiPoint;
            private readonly List<BibopziStage> enabledCrews = new List<BibopziStage>();
            private BibopziStage shownCrew;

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
                LineGame game = UnityEngine.Object.FindAnyObjectByType<LineGame>() ?? throw new InvalidOperationException("the stage has no game");
                string error = game.Validate();
                if (error != null)
                {
                    throw new InvalidOperationException("the game: " + error);
                }

                var wiring = new SerializedObject(game);
                flow = (LineFlow)wiring.FindProperty("flow").objectReferenceValue;
                machines = (LineMachines)wiring.FindProperty("machines").objectReferenceValue;
                villain = (MontaoView)wiring.FindProperty("villain").objectReferenceValue;
                crew = (HelperCrew)wiring.FindProperty("crew").objectReferenceValue;
                areas = (TerrainAreas)wiring.FindProperty("areas").objectReferenceValue;
                hud = (LineHud)wiring.FindProperty("hud").objectReferenceValue;
                confetti = (ParticleSystem)wiring.FindProperty("confetti").objectReferenceValue;
                confettiPoint = wiring.FindProperty("confettiPoint").vector3Value;
                Message(hud, "Awake")();
            }

            public Camera Camera { get; }
            public PortraitFraming Framing { get; }
            public Canvas Canvas { get; }
            public RectTransform CanvasRect { get; }

            /// <summary>Poses every view as the game would show <paramref name="pose"/>.</summary>
            public void Show(Pose pose)
            {
                LineSession session = Session(pose);
                for (int machine = 0; machine < LineMachines.Count; machine++)
                {
                    machines.SetTier(machine, session.Tier((LineUpgrade)machine));
                }

                for (int segment = 0; segment < flow.SegmentCount; segment++)
                {
                    flow.SetLift(segment, machines.Lift(flow.MachineOf(segment)));
                }

                crew.SetCount(session.Level(LineUpgrade.Helpers));
                shownCrew = crew.Shown > 0 ? crew.GetComponentInChildren<BibopziStage>(false) : null;
                if (shownCrew != null && !enabledCrews.Contains(shownCrew))
                {
                    string error = shownCrew.Validate();
                    if (error != null)
                    {
                        throw new InvalidOperationException("the crew: " + error);
                    }

                    // The cast draws from OnEnable on; in edit mode nothing calls it, so the capture does (as the cast's own test).
                    Message(shownCrew, "OnEnable")();
                    enabledCrews.Add(shownCrew);
                }

                areas.SetCleaned(session.Terrain.Fraction);
                villain.Return();
                villain.SetCleaned(session.Terrain.Fraction);
                villain.gameObject.SetActive(!pose.Park);

                flow.Clear();
                float speed = 1f + 0.2f * machines.Shown(1);
                for (float t = 0f; t < WarmSeconds; t += 0.05f)
                {
                    flow.Run(0.05f, session.Rates.ItemsPerSecond, speed);
                }

                if (pose.Park)
                {
                    for (float t = 0f; t < 1.5f; t += 0.05f)
                    {
                        flow.Run(0.05f, 0d, speed); // the villain left: the line empties
                    }
                }

                hud.HideCard();
                hud.Show(session, false);
                confetti.Clear();
                if (pose.Park)
                {
                    hud.ShowCard(session.Terrain.Stage + 1, session.Terrain.Goal);
                    confetti.transform.position = confettiPoint;
                    confetti.Emit(140);
                    confetti.Simulate(0.55f, true, false, false);
                }
            }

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
                shownCrew?.Frame(0.4f, Camera);
                areas.Frame(Camera);
                flow.Frame(0.4f, Camera);
                Camera.Render();
                return target;
            }

            public void Release(RenderTexture target)
            {
                Camera.targetTexture = null;
                target.Release();
                UnityEngine.Object.DestroyImmediate(target);
            }

            /// <summary>Releases the crews, puts the shader setting back and reopens the scene as saved.</summary>
            public void Dispose()
            {
                foreach (BibopziStage stage in enabledCrews)
                {
                    Message(stage, "OnDisable")();
                }

                Message(flow, "OnDestroy")();
                Message(areas, "OnDestroy")();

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
