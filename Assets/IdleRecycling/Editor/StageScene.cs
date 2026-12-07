using System;
using System.Collections.Generic;
using JungleDegree.StudioCast;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Toon;
using JungleDegree.StudioKit.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The stage scene (IR.3): the whole portrait screen, still, no game yet. The first lot as the art sheet drew it (D1,
    /// "terreno-antes"): the Montão full and angry at the top, the line in its level-1 models down the middle (funnel, belt,
    /// crusher, press, a bale beside it), items on the way, the lot's props, the warm dusty light with long violet shadows;
    /// one Bibopzi of the studio cast working beside the crusher in the sheet's "Obra" paint; the HUD at the bottom. Built
    /// by script into <see cref="ProjectSetup.ScenePath"/>; rebuilding rewrites the same assets in place.
    /// </summary>
    public static class StageScene
    {
        public const string CastFolder = "Assets/IdleRecycling/Art/Cast";

        /// <summary>
        /// The cast's hat: the base until the kit has the sheet's hats (decision T9; the sheet's default is the hard hat).
        /// </summary>
        public const string Hat = "base";

        /// <summary>The sheet's "Obra" paint: orange body, navy parts (D1, section 3).</summary>
        public static readonly Color PaintBody = UiRoleColors.Hex(0xff8a2b);
        public static readonly Color PaintParts = UiRoleColors.Hex(0x2e4a7a);

        /// <summary>Height of the Bibopzi on the lot, metres (the machines stand about 1 m).</summary>
        public const float BibopziHeight = 0.95f;

        /// <summary>
        /// The camera of the sheet's lot picture: high behind the press, looking up the line at the villain. Its pitch comes
        /// from the screen (IR.4e, <see cref="PortraitFraming"/>): the line's lowest edge sits just over the HUD and the
        /// field fills the rest; on 16:9 the camera also moves back until the villain's top clears the tantrum's banner.
        /// </summary>
        public static readonly Vector3 CameraPosition = new Vector3(0f, 15.05f, 14.04f);

        /// <summary>Canvas units kept clear between the line and the HUD's top, and between the villain and the banner.</summary>
        public const float FramingMargin = 12f;
        public const float CameraYaw = 180f;
        public const float HorizontalFov = 22f;

        /// <summary>The earth around the lot's slab, out to where the camera stops seeing (the slab's edge never shows).</summary>
        public const float ApronReach = 40f;
        /// <summary>The apron lies over the slab's border (its last <see cref="ApronInset"/> metres bevel down in the darker
        /// side colour), just above the earth's bumps (0.02) and under the shadow sheet.</summary>
        public const float ApronHeight = 0.03f;
        public const float ApronInset = 0.2f;

        /// <summary>Where the far ground behind the lot ends: under the hills of <see cref="BackdropModel"/> (stage_models.py
        /// HILLS_Z), which hide its edge; past it the kit's sky shows above the mountains (IR.4e, D10).</summary>
        public const float FarGroundEnd = -14f;

        /// <summary>A model on the lot: Unity metres, yaw in degrees about +Y (the sheet's Blender layout, converted).</summary>
        public readonly struct Placement
        {
            public Placement(string model, Vector3 position, float yaw, float scale = 1f)
            {
                Model = model;
                Position = position;
                Yaw = yaw;
                Scale = scale;
            }

            public string Model { get; }
            public Vector3 Position { get; }
            public float Yaw { get; }
            public float Scale { get; }
            public Matrix4x4 Matrix => Matrix4x4.TRS(Position, Quaternion.Euler(0f, Yaw, 0f), Vector3.one * Scale);
        }

        /// <summary>
        /// The lot's still part (IR.4): the ground, the props and the press (D5: on the line's lower row; the bales go onto the truck). The machines, the villain, the
        /// crew, the junk and the items on the line change while playing and are built by <see cref="PlayScene"/>.
        /// </summary>
        public static readonly Placement[] Lot =
        {
            new Placement("ground_lot1", Vector3.zero, 0f),
            new Placement(BackdropModel, Vector3.zero, 0f),
            new Placement(SceneryModel, Vector3.zero, 0f),
            new Placement("press_1", PlayScene.PressPlace, 0f, PlayScene.LineScale),
        };

        public static readonly string[] Unshadowed = { "ground_lot1", BackdropModel };

        /// <summary>The fence and the props: their ink and projected shadows are the details the adaptive quality's lowest
        /// steps leave out (decision T16), so their shadows are a sheet of their own.</summary>
        public const string SceneryModel = "scenery_lot1";

        /// <summary>The far hills and mountains under the sky (IR.4e, D10 "B+"): scenery, so their ink is a detail the
        /// adaptive quality's lowest steps leave out; they cast no projected shadow.</summary>
        public const string BackdropModel = "backdrop_lot1";

        [MenuItem("Tools/IdleRecycling/Build Stage Scene")]
        public static void BuildMenu()
        {
            Build();
            EditorSceneManager.OpenScene(ProjectSetup.ScenePath);
        }

        /// <summary>Builds every asset of the stage and the scene; returns the scene's path.</summary>
        public static string Build()
        {
            // The new scene first: opening a scene in single mode unloads the assets nothing references, and a
            // ScriptableObject loaded before it (the lot's light and palette) would be saved into the scene as a missing
            // reference, leaving the device without light or colour (IR.4 defect).
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Dictionary<string, (Mesh body, Mesh outline)> meshes = StageModels.Ensure();
            StageLook.Set look = StageLook.Ensure();
            StageFonts.Set fonts = StageFonts.Ensure();
            Cast cast = BuildCast();

            var boot = new GameObject("Boot", typeof(GameBoot), typeof(AdaptiveQuality));

            var cameraObject = new GameObject("Camera", typeof(Camera), typeof(PortraitFraming), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.Skybox;
            camera.nearClipPlane = 0.3f;
            camera.farClipPlane = 60f;
            camera.transform.position = CameraPosition;
            var framing = new SerializedObject(cameraObject.GetComponent<PortraitFraming>());
            framing.FindProperty("horizontalFov").floatValue = HorizontalFov;
            framing.FindProperty("basePosition").vector3Value = CameraPosition;
            framing.FindProperty("lineBottom").vector3Value = PlayScene.LineBottom;
            framing.FindProperty("hudTop").floatValue = StageHud.Top + FramingMargin;
            framing.FindProperty("villainTop").vector3Value = PlayScene.VillainTop;
            framing.FindProperty("bannerBottom").floatValue = StageHud.BannerBottom + FramingMargin;
            framing.FindProperty("canvasWidth").floatValue = ScreenFit.Width;
            framing.FindProperty("yaw").floatValue = CameraYaw;
            framing.ApplyModifiedPropertiesWithoutUndo();
            cameraObject.GetComponent<PortraitFraming>().Frame(1080f / 2340f);

            var sunObject = new GameObject("Sun", typeof(Light));
            Light sun = sunObject.GetComponent<Light>();
            sun.type = LightType.Directional;
            sun.shadows = LightShadows.None;
            sunObject.transform.rotation = Quaternion.LookRotation(StageLook.SunTravel);

            var lookObject = new GameObject("Look", typeof(ToonVinylLookApplier), typeof(ToonPaletteApplier));
            var vinyl = new SerializedObject(lookObject.GetComponent<ToonVinylLookApplier>());
            vinyl.FindProperty("look").objectReferenceValue = look.Look;
            vinyl.FindProperty("keyLight").objectReferenceValue = sun;
            vinyl.ApplyModifiedPropertiesWithoutUndo();
            var palette = new SerializedObject(lookObject.GetComponent<ToonPaletteApplier>());
            palette.FindProperty("palette").objectReferenceValue = look.Palette;
            palette.FindProperty("skyMaterial").objectReferenceValue = look.Sky;
            palette.ApplyModifiedPropertiesWithoutUndo();
            if (vinyl.FindProperty("look").objectReferenceValue == null || palette.FindProperty("palette").objectReferenceValue == null)
            {
                throw new InvalidOperationException("the scene's look lost its light or palette asset");
            }
            // The scene keeps the same sky and fog the appliers set at run time (and captures see them in the Editor).
            ToonVinylLookApplier.ApplyGlobally(look.Look, sun);
            ToonPaletteApplier.ApplyGlobally(look.Palette, look.Sky);
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Color.white;

            var lot = new GameObject("Lot").transform;
            var casters = new List<PlanarShadow.Caster>();
            var sceneryCasters = new List<PlanarShadow.Caster>();
            var sceneryInk = new List<Renderer>();
            foreach (Placement placement in Lot)
            {
                StageModels.Model model = StageModels.Find(placement.Model);
                (Mesh body, Mesh outline) = meshes[model.Name];
                Material material = placement.Model == Lot[0].Model ? look.Ground : look.Bodies[model.Finish];
                GameObject piece = Renderer(model.Name, lot, body, material);
                piece.transform.SetPositionAndRotation(placement.Position, Quaternion.Euler(0f, placement.Yaw, 0f));
                piece.transform.localScale = Vector3.one * placement.Scale;
                bool scenery = model.Name == SceneryModel || model.Name == BackdropModel;
                if (outline != null)
                {
                    GameObject ink = Renderer("Outline", piece.transform, outline, look.Outlines[model.Outline]);
                    if (scenery)
                    {
                        sceneryInk.Add(ink.GetComponent<Renderer>());
                    }
                }

                if (Array.IndexOf(Unshadowed, model.Name) < 0)
                {
                    (scenery ? sceneryCasters : casters).Add(new PlanarShadow.Caster(body, placement.Matrix));
                }
            }

            (Mesh ground, _) = meshes[Lot[0].Model];
            Renderer("Apron", lot, StageAssets.SaveMesh(Apron(ground), StageLook.ApronMeshPath), look.Ground);
            Mesh shadows = StageAssets.SaveMesh(PlanarShadow.Build(casters, StageLook.SunTravel, StageLook.ShadowHeight, "Lot1 Shadows"),
                StageLook.ShadowMeshPath);
            Renderer("Shadows", lot, shadows, look.Shadow);
            Mesh sceneryShadows = StageAssets.SaveMesh(PlanarShadow.Build(sceneryCasters, StageLook.SunTravel, StageLook.ShadowHeight,
                "Lot1 Scenery Shadows"), StageLook.SceneryShadowMeshPath);
            GameObject sceneryShade = Renderer("Scenery Shadows", lot, sceneryShadows, look.Shadow);
            StageQuality.Wire(boot.GetComponent<AdaptiveQuality>(), sceneryInk.ToArray(), new[] { sceneryShade.GetComponent<Renderer>() });

            PlayScene.Built play = PlayScene.Build(lot, meshes, look, cast);
            StageHud.Build(fonts, play.Game);
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ProjectSetup.ScenePath);
            return ProjectSetup.ScenePath;
        }

        /// <summary>
        /// The order to the studio cast: the base hat's sticker and its moves sheet (K.26: one hat only, ~3,9 MB on Android),
        /// written into the game's folder.
        /// </summary>
        public static CastOrder Order => new CastOrder { Hats = new[] { Hat }, StickerFolder = CastFolder, Moves = true };

        private static Cast BuildCast()
        {
            ProjectSetup.EnsureFolder(CastFolder);
            string orderProblem = BibopziCast.OrderProblem(Order);
            if (orderProblem != null)
            {
                throw new InvalidOperationException("studio cast order: " + orderProblem);
            }

            Cast cast = BibopziCast.Build(Order);
            List<string> problems = BibopziCast.Problems(Order);
            if (problems.Count > 0)
            {
                throw new InvalidOperationException("studio cast: " + string.Join("; ", problems));
            }

            cast.Sticker.SetColor("_AccentColor", PaintParts);
            EditorUtility.SetDirty(cast.Sticker);
            Material moves = cast.Shapes[0].Moves ?? throw new InvalidOperationException("studio cast: no moves sheet");
            moves.SetColor("_AccentColor", PaintParts);
            EditorUtility.SetDirty(moves);
            return cast;
        }

        /// <summary>The Bibopzi's contact shadow: an ellipse in the lot's shadow colour under its feet, pushed a little
        /// along the sun (the sticker casts no projected shadow).</summary>
        public static readonly Vector3 BibopziShadowSize = new Vector3(0.34f, 1f, 0.2f);

        /// <summary>
        /// A flat sheet of the ground's own earth around the slab (colour and marks copied from a top vertex of the slab in the
        /// dirt's colour, <see cref="StageLook.Dirt"/>): a frame from the slab's edges out to <see cref="ApronReach"/> in
        /// front of it (towards the camera), on both sides and behind it out to <see cref="FarGroundEnd"/>, under the far
        /// hills of <see cref="BackdropModel"/> (IR.4e: past them, the sky).
        /// </summary>
        public static Mesh Apron(Mesh ground)
        {
            Vector3[] vertices = ground.vertices;
            Vector3[] normals = ground.normals;
            Color32[] colors = ground.colors32;
            var marks = new List<Vector4>();
            ground.GetUVs(1, marks);
            Color32 dirt = StageLook.Dirt;
            int pick = -1;
            for (int i = 0; i < vertices.Length && pick < 0; i++)
            {
                if (normals[i].y > 0.9f && colors[i].r == dirt.r && colors[i].g == dirt.g && colors[i].b == dirt.b)
                {
                    pick = i;
                }
            }

            if (pick < 0)
            {
                throw new InvalidOperationException("the ground has no top in the dirt's colour to copy");
            }

            Bounds slab = ground.bounds;
            slab.Expand(new Vector3(-2f * ApronInset, 0f, -2f * ApronInset));
            Rect[] pieces =
            {
                Rect.MinMaxRect(-ApronReach, slab.max.z, ApronReach, ApronReach), // in front
                Rect.MinMaxRect(-ApronReach, slab.min.z, slab.min.x, slab.max.z), // left
                Rect.MinMaxRect(slab.max.x, slab.min.z, ApronReach, slab.max.z), // right
                Rect.MinMaxRect(-ApronReach, FarGroundEnd, ApronReach, slab.min.z), // behind, under the far hills (IR.4e)
            };
            Vector4 mark = marks.Count > pick ? marks[pick] : Vector4.zero;
            var corners = new List<Vector3>();
            var triangles = new List<int>();
            foreach (Rect piece in pieces)
            {
                int first = corners.Count;
                corners.Add(new Vector3(piece.xMin, ApronHeight, piece.yMin));
                corners.Add(new Vector3(piece.xMax, ApronHeight, piece.yMin));
                corners.Add(new Vector3(piece.xMin, ApronHeight, piece.yMax));
                corners.Add(new Vector3(piece.xMax, ApronHeight, piece.yMax));
                triangles.AddRange(new[] { first, first + 2, first + 1, first + 1, first + 2, first + 3 });
            }

            var ups = new List<Vector3>();
            var tints = new List<Color32>();
            var marksOut = new List<Vector4>();
            foreach (Vector3 _ in corners)
            {
                ups.Add(Vector3.up);
                tints.Add(colors[pick]);
                marksOut.Add(mark);
            }

            var mesh = new Mesh { name = "Lot1 Apron" };
            mesh.SetVertices(corners);
            mesh.SetNormals(ups);
            mesh.SetColors(tints);
            mesh.SetUVs(1, marksOut);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        internal static GameObject Renderer(string name, Transform parent, Mesh mesh, Material material)
        {
            var go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(parent, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return go;
        }
    }
}
