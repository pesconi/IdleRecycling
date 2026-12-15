using System;
using System.Collections.Generic;
using System.Linq;
using JungleDegree.StudioCast;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Ads;
using JungleDegree.StudioKit.DeviceRun;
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
        private const string BackdropMaterialPath = StageLook.Folder + "/Painting Backdrop.mat";

        /// <summary>The quad of the chosen painting behind the stage (IR.15d), a child of the camera, off until a painting is chosen.</summary>
        private static StageBackdrop BuildBackdrop(Camera camera)
        {
            Material material = StageAssets.SaveMaterial(BackdropMaterialPath, "JungleDegree/IdleRecycling/PaintingBackdrop", _ => { });
            GameObject quadObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quadObject.name = "Painting Backdrop";
            UnityEngine.Object.DestroyImmediate(quadObject.GetComponent<Collider>());
            quadObject.transform.SetParent(camera.transform, false);
            MeshRenderer quad = quadObject.GetComponent<MeshRenderer>();
            quad.sharedMaterial = material;
            quad.shadowCastingMode = ShadowCastingMode.Off;
            quad.receiveShadows = false;
            quad.enabled = false;
            var backdrop = camera.gameObject.AddComponent<StageBackdrop>();
            var wiring = new SerializedObject(backdrop);
            wiring.FindProperty("view").objectReferenceValue = camera;
            wiring.FindProperty("quad").objectReferenceValue = quad;
            wiring.FindProperty("material").objectReferenceValue = material;
            wiring.ApplyModifiedPropertiesWithoutUndo();
            return backdrop;
        }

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

        /// <summary>The object holding a world's own scenery (D18): "World Lot1", "World Lot2".</summary>
        public static string WorldRootName(LotWorld world) => "World " + world.Tag;

        /// <summary>The far hills and mountains under the sky (IR.4e, D10 "B+"): scenery, so their ink is a detail the
        /// adaptive quality's lowest steps leave out; they cast no projected shadow. The lot's own props (the dump's stumps
        /// and fence, the park that comes back) are pieces of the revival since IR.4b (<see cref="LotRevival"/>), drawn in
        /// batches whose ink and shadows follow the same steps (<see cref="StageDetail"/>).</summary>
        public static string BackdropModel => LotWorlds.Lixao.Backdrop;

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

            var boot = new GameObject("Boot", typeof(GameBoot), typeof(AdaptiveQuality), typeof(DeviceRunRecorder));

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

            StageBackdrop backdrop = BuildBackdrop(camera);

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
            var worldRoots = new Transform[LotWorlds.All.Length];
            var worldInk = new Renderer[worldRoots.Length][];
            for (int w = 0; w < worldRoots.Length; w++)
            {
                var ink = new List<Renderer>();
                worldRoots[w] = BuildWorldGround(lot, LotWorlds.All[w], meshes, look, ink);
                worldInk[w] = ink.ToArray();
            }

            // The scenery's ink is each world's own now (WorldSet follows the quality's step); nothing of a world is wired here.
            StageQuality.Wire(boot.GetComponent<AdaptiveQuality>(), new Renderer[0], new Renderer[0]);

            PlayScene.Built play = PlayScene.Build(lot, worldRoots, worldInk, meshes, look, cast, lookObject.GetComponent<ToonVinylLookApplier>(),
                lookObject.GetComponent<ToonPaletteApplier>());
            var game = new SerializedObject(play.Game);
            game.FindProperty("view").objectReferenceValue = camera; // the balloon and the dig-out button stand over what it shows
            game.FindProperty("backdrop").objectReferenceValue = backdrop;
            game.FindProperty("deviceRun").objectReferenceValue = boot.GetComponent<DeviceRunRecorder>();
            game.ApplyModifiedPropertiesWithoutUndo();
            var bootWiring = new SerializedObject(boot.GetComponent<GameBoot>());
            bootWiring.FindProperty("deviceRun").objectReferenceValue = boot.GetComponent<DeviceRunRecorder>();
            bootWiring.FindProperty("ads").objectReferenceValue = play.Game.GetComponent<RewardedAdService>();
            bootWiring.ApplyModifiedPropertiesWithoutUndo();
            var qualityWiring = new SerializedObject(boot.GetComponent<AdaptiveQuality>());
            qualityWiring.FindProperty("deviceRun").objectReferenceValue = boot.GetComponent<DeviceRunRecorder>();
            qualityWiring.ApplyModifiedPropertiesWithoutUndo();
            Canvas hud = StageHud.Build(fonts, play.Game);
            StageQuality.WireVeils(boot.GetComponent<AdaptiveQuality>(), new Behaviour[] { StageHud.ParkCardVeil(hud) });
            PlayScene.SaveWorlds(worldRoots); // the worlds leave the scene as prefabs, loaded one at a time (IR.5c)
            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ProjectSetup.ScenePath);
            return ProjectSetup.ScenePath;
        }

        /// <summary>
        /// The order to the studio cast: the base's sticker and the moves sheets of the base and the shop's hats (K.26, K.27: ~3,9 MB each on Android),
        /// written into the game's folder.
        /// </summary>
        public static CastOrder Order => new CastOrder { Hats = Hats, StickerFolder = CastFolder, Moves = true };

        /// <summary>The base and the shop's four work hats (K.27, IR.5b): one moves sheet each.</summary>
        public static string[] Hats => new[] { Hat }.Concat(ShopLooks.HatIds).ToArray();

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
        /// A flat sheet of the dump's earth around the slab (<see cref="StageLook.Dirt"/>; the slab's own top is the revival's grid since IR.4b,
        /// <see cref="LotRevival"/>): a frame from the slab's edges out to <see cref="ApronReach"/> in
        /// front of it (towards the camera), on both sides and behind it out to <see cref="FarGroundEnd"/>, under the far
        /// hills of <see cref="BackdropModel"/> (IR.4e: past them, the sky).
        /// </summary>
        public const string ApronName = "Apron";

        public static Mesh Apron(Mesh ground, LotWorld world)
        {
            Color32 dirt = world.Dirt;
            dirt.a = 0; // no tint
            Bounds slab = ground.bounds;
            slab.Expand(new Vector3(-2f * ApronInset, 0f, -2f * ApronInset));
            Rect[] pieces =
            {
                Rect.MinMaxRect(-ApronReach, slab.max.z, ApronReach, ApronReach), // in front
                Rect.MinMaxRect(-ApronReach, slab.min.z, slab.min.x, slab.max.z), // left
                Rect.MinMaxRect(slab.max.x, slab.min.z, ApronReach, slab.max.z), // right
                Rect.MinMaxRect(-ApronReach, FarGroundEnd, ApronReach, slab.min.z), // behind, under the far hills (IR.4e)
            };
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
            var park = new List<Vector4>();
            Color grass = world.Clean;
            foreach (Vector3 _ in corners)
            {
                ups.Add(Vector3.up);
                tints.Add(dirt);
                marksOut.Add(Vector4.zero);
                park.Add(new Vector4(grass.r, grass.g, grass.b, 0f)); // the park's grass (IR.4b: it greens with the world, D11)
            }

            var mesh = new Mesh { name = world.Tag + " Apron" };
            mesh.SetVertices(corners);
            mesh.SetNormals(ups);
            mesh.SetColors(tints);
            mesh.SetUVs(1, marksOut);
            mesh.SetUVs(TerrainRevival.CleanChannel, park);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>
        /// A world's own ground (D18): under its root, its slab, its far backdrop (whose ink the quality's lowest steps leave
        /// out: added to <paramref name="sceneryInk"/>) and the apron of its earth around the slab. Only the shown world's root
        /// is on (<see cref="WorldScenery"/>); the first world's is on in the saved scene.
        /// </summary>
        public static Transform BuildWorldGround(Transform lot, LotWorld world, Dictionary<string, (Mesh body, Mesh outline)> meshes,
            StageLook.Set look, List<Renderer> sceneryInk)
        {
            ProjectSetup.EnsureFolder(world.Folder);
            var root = new GameObject(WorldRootName(world)).transform;
            root.SetParent(lot, false);
            (Mesh ground, _) = meshes[world.Ground];
            Renderer(world.Ground, root, ground, look.Ground);
            StageModels.Model backdrop = StageModels.Find(world.Backdrop);
            (Mesh hills, Mesh ink) = meshes[world.Backdrop];
            GameObject far = Renderer(world.Backdrop, root, hills, look.Bodies[backdrop.Finish]);
            if (ink != null)
            {
                sceneryInk.Add(Renderer("Outline", far.transform, ink, look.Outlines[backdrop.Outline]).GetComponent<Renderer>());
            }

            Renderer(ApronName, root, StageAssets.SaveMesh(Apron(ground, world), world.Folder + "/" + world.Tag + " Apron.asset", readable: true), look.Ground);
            root.gameObject.SetActive(world == LotWorlds.All[0]);
            return root;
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
