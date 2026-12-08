using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using JungleDegree.IdleRecycling.Economy;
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
    /// being played (IR.4: before, halfway, clean, the park and a late line with every model; IR.4c: a tantrum's warning
    /// and its throw, decision D4): the whole screen on the four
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
            ("crop-line", new Rect(0.04f, 0.24f, 0.92f, 0.3f)), // the U line since IR.4e, with the press, the table and the truck
            ("crop-lot", new Rect(0.04f, 0.56f, 0.92f, 0.36f)),
        };

        private const int SheetGap = 24;

        /// <summary>
        /// A moment of play to capture: the upgrade levels (the Bibopzis bought past the first), how clean the lot is,
        /// whether the park is on, and how many seconds into a tantrum (from its warning; 0: none).
        /// </summary>
        /// <summary>How far into an area's party the "festa" capture shows it (seconds).</summary>
        public const float PartyShownAt = 0.7f;

        public readonly struct Pose
        {
            public Pose(string name, int hopper, int belt, int crusher, int helpers, float cleaned, bool park = false, float tantrum = 0f,
                bool card = true, int party = -1)
            {
                Name = name;
                Levels = new[] { hopper, belt, crusher, helpers };
                Cleaned = cleaned;
                Park = park;
                Tantrum = tantrum;
                Card = card;
                Party = party;
            }

            public string Name { get; }
            public int[] Levels { get; }
            public float Cleaned { get; }
            public bool Park { get; }
            public float Tantrum { get; }

            /// <summary>With the park on: whether its card is up (off: the park itself, after the card).</summary>
            public bool Card { get; }

            /// <summary>The area whose party is in the air (D11: butterflies 0.7 s in), or -1.</summary>
            public int Party { get; }
        }

        /// <summary>
        /// The poses: the lot as it starts, halfway and clean at the levels the economy's casual player reaches
        /// (docs/economia/linha-do-tempo.csv), the park's card, a late line with every last model and every Bibopzi (the
        /// heaviest screen), and a tantrum (D4) as it warns (the banner and "proteger") and as the junk flies. IR.4b: the lot
        /// coming back to life a quarter and three quarters of the way, and the park revealed without its card.
        /// </summary>
        public static readonly Pose[] Poses =
        {
            new Pose("antes", 0, 0, 0, 0, 0f),
            new Pose("quarto", 24, 21, 18, 4, 0.25f),
            new Pose("meio", 31, 27, 24, 6, 0.5f),
            new Pose("tres-quartos", 33, 30, 26, 7, 0.75f),
            new Pose("fim", 35, 32, 28, 7, 1f),
            new Pose("parque", 35, 32, 28, 7, 1f, true),
            new Pose("revelado", 35, 32, 28, 7, 1f, true, 0f, false),
            new Pose("festa", 31, 27, 24, 6, 0.5f, false, 0f, true, 3),
            new Pose("tarde", 100, 100, 100, 39, 0.3f),
            new Pose("aviso", 9, 6, 4, 1, 0.05f, false, 1.6f),
            new Pose("birra", 25, 22, 19, 4, 0.2f, false, 4.4f),
        };

        /// <summary>
        /// The machines moving (IR.4f): frames of the line's crop at <see cref="MotionStep"/> seconds apart in a pose with every
        /// machine working, written as numbered JPEGs into a "movimento" folder (the acceptance page plays them).
        /// </summary>
        public static readonly Pose MotionPose = new Pose("movimento", 31, 27, 24, 6, 0.5f);
        public const int MotionFrames = 30;
        public const float MotionStep = 0.1f;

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

                string motion = Path.Combine(folder, MotionPose.Name);
                Directory.CreateDirectory(motion);
                stage.Show(MotionPose);
                (string _, Rect line) = Crops[0];
                for (int frame = 0; frame < MotionFrames; frame++)
                {
                    RenderTexture target = stage.Draw(ScreenFit.Width, ScreenFit.Heights[CropShape]);
                    var pixels = new RectInt(Mathf.RoundToInt(line.x * target.width), Mathf.RoundToInt(line.y * target.height),
                        Mathf.RoundToInt(line.width * target.width), Mathf.RoundToInt(line.height * target.height));
                    Texture2D image = Read(target, pixels);
                    File.WriteAllBytes(Path.Combine(motion, frame.ToString("00") + ".jpg"), image.EncodeToJPG(82));
                    UnityEngine.Object.DestroyImmediate(image);
                    stage.Release(target);
                    stage.Advance(MotionStep);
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
        /// hand (in edit mode nothing runs: the line, the crew and the tantrum are stepped and every batch drawn for the camera).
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
            private readonly TantrumView tantrum;
            private readonly TerrainAreas areas;
            private readonly TerrainRevival revival;
            private readonly TruckView truck;
            private readonly LineGame game;
            private readonly LineHud hud;
            private readonly ParticleSystem confetti;
            private readonly Vector3 confettiPoint;

            public Stage()
            {
                asyncShaders = ShaderUtil.allowAsyncCompilation;
                ShaderUtil.allowAsyncCompilation = false;
                EditorSceneManager.OpenScene(ProjectSetup.ScenePath, OpenSceneMode.Single);
                Camera = UnityEngine.Object.FindAnyObjectByType<Camera>() ?? throw new InvalidOperationException("the stage has no camera");
                Framing = Camera.GetComponent<PortraitFraming>();
                Canvas = UnityEngine.Object.FindAnyObjectByType<Canvas>() ?? throw new InvalidOperationException("the stage has no HUD");
                CanvasRect = (RectTransform)Canvas.transform;
                StageHud.UseCamera(Canvas, Camera);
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
                game = UnityEngine.Object.FindAnyObjectByType<LineGame>() ?? throw new InvalidOperationException("the stage has no game");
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
                tantrum = (TantrumView)wiring.FindProperty("tantrum").objectReferenceValue;
                // In edit mode nothing enables the cast's stage; the capture does (as the cast's own sample test does).
                Message(crew.Figures, "OnEnable")();
                areas = (TerrainAreas)wiring.FindProperty("areas").objectReferenceValue;
                revival = (TerrainRevival)wiring.FindProperty("revival").objectReferenceValue;
                truck = (TruckView)wiring.FindProperty("truck").objectReferenceValue;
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
                posed = session;
                clock = Clock;
                for (int machine = 0; machine < LineMachines.Count; machine++)
                {
                    machines.SetTier(machine, session.Tier((LineUpgrade)machine));
                }

                LineGame.ShowLifts(machines, flow, crew);

                areas.SetCleaned(session.Terrain.Fraction);
                revival.SetCleaned(session.Terrain.Fraction, pose.Park, false);
                if (pose.Party >= 0)
                {
                    revival.Celebrate(pose.Party);
                    revival.Advance(PartyShownAt);
                }
                villain.Return();
                villain.SetCleaned(session.Terrain.Fraction);
                villain.gameObject.SetActive(!pose.Park);

                crew.SetParty(false);
                crew.SetCount(session.Helpers);
                crew.Scatter();
                tantrum.Clear();
                flow.Clear();
                truck.Clear();
                machines.Clear();
                float speed = game.BeltSpeed(machines.Shown(1));
                posedSpeed = speed;
                for (float t = 0f; t < WarmSeconds; t += Step)
                {
                    Play(session, speed, false);
                }

                if (pose.Tantrum > 0f)
                {
                    // On to the next tantrum's warning (the calm is the economy's), then into it.
                    for (int guard = 0; session.Crew.Phase == TantrumPhase.Calm && guard < 100000; guard++)
                    {
                        Play(session, speed, false);
                    }

                    for (float t = 0f; t < pose.Tantrum; t += Step)
                    {
                        Play(session, speed, false);
                    }
                }

                if (pose.Park)
                {
                    crew.SetParty(true);
                    for (float t = 0f; t < 1.5f; t += Step)
                    {
                        Play(session, speed, true); // the villain left: the line empties, the Bibopzis cheer
                    }
                }

                LineCrew bibopzis = session.Crew;
                TantrumPhase phase = pose.Park ? TantrumPhase.Calm : bibopzis.Phase;
                float length = (float)(phase == TantrumPhase.Warning ? session.Tuning.TantrumWarningSeconds : session.Tuning.TantrumThrowSeconds);
                villain.SetTantrum(phase, (float)bibopzis.PhaseLeft, length);
                hud.ShowTantrum(phase, bibopzis.Covering);
                hud.HideCard();
                hud.Show(session, false);
                confetti.Clear();
                if (pose.Park && pose.Card)
                {
                    hud.ShowCard(session.Terrain.Stage + 1, session.Terrain.Goal);
                    confetti.transform.position = confettiPoint;
                    confetti.Emit(140);
                    confetti.Simulate(0.55f, true, false, false);
                }
            }

            private const float Step = 0.05f;

            // The cast's clock in the capture: each clip has run a while, the figures out of step (the stage offsets them).
            private const float Clock = 0.4f;
            private float clock = Clock;
            private LineSession posed;
            private float posedSpeed = 1f;

            /// <summary>Plays the shown pose on for <paramref name="seconds"/> (the figures' clips too): the next frame of a motion.</summary>
            public void Advance(float seconds)
            {
                for (float t = 0f; t < seconds - 1e-4f; t += Step)
                {
                    Play(posed, posedSpeed, false);
                }

                clock += seconds;
            }

            // One step of play, as the game's Update runs it (the sales are not counted: a capture shows a session as posed).
            private void Play(LineSession session, float speed, bool party)
            {
                LinePlay.Step(Step, session, party, speed, crew, tantrum, flow, machines, truck);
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
                crew.Figures.Frame(clock, Camera);
                crew.Frame(Camera);
                tantrum.Frame(Camera);
                revival.Frame(Camera);
                areas.Frame(Camera);
                flow.Frame(0.4f, Camera);
                machines.Frame(Camera);
                truck.Frame(Camera);
                Camera.Render();
                return target;
            }

            public void Release(RenderTexture target)
            {
                Camera.targetTexture = null;
                target.Release();
                UnityEngine.Object.DestroyImmediate(target);
            }

            /// <summary>Releases the batches, puts the shader setting back and reopens the scene as saved.</summary>
            public void Dispose()
            {
                Message(crew.Figures, "OnDisable")();
                Message(crew, "OnDestroy")();
                Message(tantrum, "OnDestroy")();
                Message(flow, "OnDestroy")();
                Message(areas, "OnDestroy")();
                revival.Release();
                Message(truck, "OnDestroy")();
                Message(machines, "OnDestroy")();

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
