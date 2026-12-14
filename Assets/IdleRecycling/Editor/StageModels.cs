using System;
using System.Collections.Generic;
using JungleDegree.StudioKit.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The game's models (IR.3) as data: each model of <c>Tools/blender/stage_models.py</c> (the approved models of the art
    /// sheet, D1) with its triangle budget for the reference phone, its finish (which of the three materials draws it) and
    /// the width of its ink outline. The Editor reads the simple-mesh data with the kit's <see cref="SimpleMeshData"/>,
    /// refuses data that no longer matches the scripts (their hash) and writes three meshes per model: the body, the outline
    /// shell (positions welded, normals smoothed, so the inverted hull never cracks at a hard edge) and nothing else; the
    /// ground shadows are made by <see cref="PlanarShadow"/> from the placed bodies.
    /// </summary>
    public static class StageModels
    {
        public const string DataFolder = "Tools/blender/out";
        public const string ScriptFolder = "Tools/blender";
        public const string MeshFolder = "Assets/IdleRecycling/Art/Meshes";

        /// <summary>
        /// Triangles of the bodies on the lot at once in the heaviest case (the outlines draw them once more, the shadows
        /// about half): the fixed lot, the heaviest model of each machine and the heaviest mood of the villain, the junk and
        /// the items. IR.3 had 60 000 for the still stage; the playable lot adds the machines' bigger models (the crusher's
        /// last one doubles its rollers) and the moving junk. IR.4b (D11) adds the whole park at once with its ink (trees,
        /// bushes, benches, lamps, tufts, flower beds, the path, the fence, both ponds) and one party of butterflies: about
        /// 63 000 more, measured on the OPPO in its worst moment (T19). The device gate decides.
        /// </summary>
        public const int StageBudget = 140000;

        /// <summary>Which of the art standard's three materials draws a model (plus the flat ground).</summary>
        public enum Finish
        {
            /// <summary>Paper, wood and earth: no highlight.</summary>
            Matte,
            /// <summary>The machines: a small hard highlight.</summary>
            Metal,
            /// <summary>The villain and the items: plastic with a broader highlight.</summary>
            Plastic,
        }

        public readonly struct Model
        {
            public Model(string name, int budget, Finish finish, float outline)
            {
                Name = name;
                Budget = budget;
                Finish = finish;
                Outline = outline;
            }

            /// <summary>The model's name in stage_models.py and of its data file.</summary>
            public string Name { get; }

            /// <summary>Most triangles the body may have.</summary>
            public int Budget { get; }

            public Finish Finish { get; }

            /// <summary>Ink outline width in metres (0 = none).</summary>
            public float Outline { get; }

            public string DataPath => DataFolder + "/" + Name + ".json";
            public string BodyPath => MeshFolder + "/" + Name + ".asset";
            public string OutlinePath => MeshFolder + "/" + Name + " Outline.asset";
        }

        // Widths as the sheet drew them: the villain thickest, the machines and props in the middle, the items thin. The
        // machines come in the sheet's four models (the game's levels 0, 10, 25 and 50: LineTuning's tier levels); only one
        // model of each machine and one mood of the villain is on the lot at a time (VisibleWorstCase).
        public static readonly Model[] All =
        {
            new Model("montao_angry", 18000, Finish.Plastic, 0.03f),
            new Model("montao_worried", 18000, Finish.Plastic, 0.03f),
            new Model("montao_defeated", 18000, Finish.Plastic, 0.03f),
            new Model("funnel_1", 4000, Finish.Metal, 0.02f),
            new Model("funnel_2", 4000, Finish.Metal, 0.02f),
            new Model("funnel_3", 6000, Finish.Metal, 0.02f),
            new Model("funnel_4", 6000, Finish.Metal, 0.02f),
            new Model("belt_1", 4000, Finish.Metal, 0.02f),
            new Model("belt_2", 4000, Finish.Metal, 0.02f),
            new Model("belt_3", 5000, Finish.Metal, 0.02f),
            new Model("belt_4", 5000, Finish.Metal, 0.02f),
            new Model("belt_curve_1", 6000, Finish.Metal, 0.016f),
            new Model("belt_curve_2", 6000, Finish.Metal, 0.016f),
            new Model("belt_curve_3", 7000, Finish.Metal, 0.016f),
            new Model("belt_curve_4", 7000, Finish.Metal, 0.016f),
            new Model("crusher_1", 12000, Finish.Metal, 0.02f),
            new Model("crusher_2", 12000, Finish.Metal, 0.02f),
            new Model("crusher_3", 12000, Finish.Metal, 0.02f),
            new Model("crusher_4", 24000, Finish.Metal, 0.02f),
            // The press's four models (D22).
            new Model("press_1", 4000, Finish.Metal, 0.02f),
            new Model("press_2", 2000, Finish.Metal, 0.02f),
            new Model("press_3", 2500, Finish.Metal, 0.02f),
            new Model("press_4", 4000, Finish.Metal, 0.02f),
            // The moving pieces (IR.4f), apart from the bodies: the crusher's rollers per model and the last one's gears, the
            // press's plate and screw or rams per model, a belt's cleat (wood, steel; drawn in a batch), and the bale table.
            new Model("crusher_1_roller", 5000, Finish.Metal, 0.016f),
            new Model("crusher_2_roller", 5000, Finish.Metal, 0.016f),
            new Model("crusher_3_roller", 5000, Finish.Metal, 0.016f),
            new Model("crusher_4_roller", 5000, Finish.Metal, 0.016f),
            new Model("crusher_4_gear", 1600, Finish.Metal, 0.016f),
            new Model("press_1_plate", 300, Finish.Metal, 0.02f),
            new Model("press_2_plate", 300, Finish.Metal, 0.02f),
            new Model("press_3_plate", 300, Finish.Metal, 0.02f),
            new Model("press_4_plate", 300, Finish.Metal, 0.02f),
            new Model("press_1_screw", 1000, Finish.Metal, 0.016f),
            new Model("press_2_ram", 200, Finish.Metal, 0.016f),
            new Model("press_3_ram", 200, Finish.Metal, 0.016f),
            new Model("press_4_ram", 300, Finish.Metal, 0.016f),
            new Model("belt_cleat_wood", 200, Finish.Matte, 0.012f),
            new Model("belt_cleat_steel", 200, Finish.Metal, 0.012f),
            new Model("bale_table", 2200, Finish.Matte, 0.018f),
            // The bale and the truck of each of the press's models (D22).
            new Model("bale", 1200, Finish.Matte, 0.014f),
            new Model("bale_2", 1200, Finish.Matte, 0.014f),
            new Model("bale_3", 1400, Finish.Matte, 0.014f),
            new Model("bale_4", 1200, Finish.Matte, 0.014f),
            new Model("truck_1", 3500, Finish.Metal, 0.018f),
            new Model("truck_2", 3500, Finish.Metal, 0.018f),
            new Model("truck_3", 3500, Finish.Metal, 0.018f),
            new Model("truck_4", 4200, Finish.Metal, 0.018f),
            new Model("ground_lot1", 2000, Finish.Matte, 0f),
            new Model("backdrop_lot1", 8000, Finish.Matte, 0.05f),
            // The lot revived (IR.4b): the dump's props that go away and the park's pieces that come back, drawn in batches
            // per area (TerrainRevival). The small ones on the grass go without ink.
            new Model("lot1_stump", 400, Finish.Matte, 0.025f),
            new Model("lot1_fence_post", 200, Finish.Matte, 0.025f),
            new Model("lot1_fence_wire", 500, Finish.Matte, 0.025f),
            new Model("park_tree_round", 2200, Finish.Matte, 0.025f),
            new Model("park_tree_tall", 2400, Finish.Matte, 0.025f),
            new Model("park_bush_pink", 1400, Finish.Matte, 0.02f),
            new Model("park_bush_yellow", 1400, Finish.Matte, 0.02f),
            new Model("park_tuft", 200, Finish.Matte, 0f),
            new Model("park_flowers_warm", 1000, Finish.Matte, 0f),
            new Model("park_flowers_cool", 1000, Finish.Matte, 0f),
            new Model("park_pond", 3000, Finish.Matte, 0.025f),
            new Model("park_bench", 800, Finish.Matte, 0.02f),
            new Model("park_lamp", 500, Finish.Metal, 0.02f),
            new Model("park_fence", 600, Finish.Matte, 0.02f),
            new Model("park_stone", 200, Finish.Matte, 0f),
            new Model("park_butterfly_orange", 400, Finish.Matte, 0f),
            new Model("park_butterfly_blue", 400, Finish.Matte, 0f),
            new Model("item_bottle", 600, Finish.Plastic, 0.012f),
            new Model("item_can", 600, Finish.Plastic, 0.012f),
            new Model("item_box", 600, Finish.Matte, 0.012f),
            new Model("item_bag", 800, Finish.Plastic, 0.012f),
            new Model("item_tire", 800, Finish.Plastic, 0.012f),
            new Model("item_plank", 300, Finish.Matte, 0.012f),
            // What a tantrum leaves (IR.4h, D13, D14): the junk in gold (a metal shine), the Bibopzis' workshop and the villain
            // turned into a flower bed of the park.
            new Model("item_bottle_gold", 600, Finish.Metal, 0.012f),
            new Model("item_can_gold", 600, Finish.Metal, 0.012f),
            new Model("item_box_gold", 600, Finish.Metal, 0.012f),
            new Model("item_bag_gold", 800, Finish.Metal, 0.012f),
            new Model("workshop", 5000, Finish.Matte, 0.02f),
            new Model("montao_bed", 7000, Finish.Plastic, 0.025f),
            new Model("crew_backpack", 1200, Finish.Plastic, 0.012f),
            new Model("crew_shoes", 2400, Finish.Plastic, 0.01f),
            // The Praia (IR.5b, D18): the washer on the line in its four models and its brush, the Marolão (the Montão's frame,
            // its own shape and colours) in its three moods and its bed, the beach's ground and backdrop, the props that go away
            // and the beach that comes back, its junk (with gold), the wave and what it leaves on a soaked machine.
            new Model("washer_1", 6000, Finish.Metal, 0.02f),
            new Model("washer_2", 6000, Finish.Metal, 0.02f),
            new Model("washer_3", 9000, Finish.Metal, 0.02f),
            new Model("washer_4", 12000, Finish.Metal, 0.02f),
            new Model("washer_brush", 1800, Finish.Plastic, 0.016f),
            new Model("marolao_angry", 16500, Finish.Plastic, 0.03f),
            new Model("marolao_worried", 16500, Finish.Plastic, 0.03f),
            new Model("marolao_defeated", 16500, Finish.Plastic, 0.03f),
            new Model("marolao_bed", 8500, Finish.Plastic, 0.025f),
            new Model("ground_lot2", 2000, Finish.Matte, 0f),
            new Model("backdrop_lot2", 8500, Finish.Matte, 0.05f),
            new Model("lot2_driftwood", 700, Finish.Matte, 0.025f),
            new Model("lot2_post", 400, Finish.Matte, 0.025f),
            new Model("lot2_post_rope", 500, Finish.Matte, 0.025f),
            new Model("beach_palm_round", 1000, Finish.Matte, 0.025f),
            new Model("beach_palm_tall", 1150, Finish.Matte, 0.025f),
            new Model("beach_umbrella_red", 650, Finish.Plastic, 0.02f),
            new Model("beach_umbrella_blue", 650, Finish.Plastic, 0.02f),
            new Model("beach_grass", 160, Finish.Matte, 0f),
            new Model("beach_shells_warm", 550, Finish.Matte, 0f),
            new Model("beach_shells_cool", 550, Finish.Matte, 0f),
            new Model("beach_tidepool", 2000, Finish.Matte, 0.025f),
            new Model("beach_chair", 1000, Finish.Matte, 0.02f),
            new Model("beach_flag", 600, Finish.Matte, 0.02f),
            new Model("beach_fence", 400, Finish.Matte, 0.02f),
            new Model("beach_plank", 120, Finish.Matte, 0f),
            new Model("beach_gull_a", 500, Finish.Matte, 0f),
            new Model("beach_gull_b", 500, Finish.Matte, 0f),
            new Model("item_flipflop", 600, Finish.Plastic, 0.012f),
            new Model("item_buoy", 800, Finish.Plastic, 0.012f),
            new Model("item_pail", 800, Finish.Plastic, 0.012f),
            new Model("item_flipflop_gold", 700, Finish.Metal, 0.012f),
            new Model("item_buoy_gold", 800, Finish.Metal, 0.012f),
            new Model("item_pail_gold", 900, Finish.Metal, 0.012f),
            new Model("wave_crest", 8000, Finish.Plastic, 0.03f),
            new Model("soak_puddle", 900, Finish.Plastic, 0f),
            new Model("soak_seaweed", 1400, Finish.Matte, 0.012f),
            // The Ferro-velho (IR.5c, D18): the magnet in its four models and its drum, the Ferrugão (the Montão's frame, his own
            // silhouette and colours) and his bed, the yard that comes back, its junk (with gold) and the scrap he rolls.
            new Model("magnet_1", 6000, Finish.Metal, 0.02f),
            new Model("magnet_2", 6000, Finish.Metal, 0.02f),
            new Model("magnet_3", 9000, Finish.Metal, 0.02f),
            new Model("magnet_4", 12000, Finish.Metal, 0.02f),
            new Model("magnet_drum", 1800, Finish.Metal, 0.016f),
            new Model("ferrugao_angry", 16500, Finish.Plastic, 0.03f),
            new Model("ferrugao_worried", 16500, Finish.Plastic, 0.03f),
            new Model("ferrugao_defeated", 16500, Finish.Plastic, 0.03f),
            new Model("ferrugao_bed", 8500, Finish.Plastic, 0.025f),
            new Model("ground_lot3", 2000, Finish.Matte, 0f),
            new Model("backdrop_lot3", 8500, Finish.Matte, 0.05f),
            new Model("lot3_drum", 700, Finish.Matte, 0.02f),
            new Model("lot3_post", 400, Finish.Matte, 0.025f),
            new Model("lot3_post_chain", 500, Finish.Matte, 0.025f),
            new Model("yard_tree_round", 1150, Finish.Matte, 0.02f),
            new Model("yard_tree_tall", 1150, Finish.Matte, 0.02f),
            new Model("yard_sunflowers", 700, Finish.Matte, 0.02f),
            new Model("yard_tire_planter", 700, Finish.Plastic, 0.02f),
            new Model("yard_clover", 160, Finish.Matte, 0f),
            new Model("yard_flowers_warm", 550, Finish.Matte, 0f),
            new Model("yard_flowers_cool", 550, Finish.Matte, 0f),
            new Model("yard_pond", 2000, Finish.Matte, 0.025f),
            new Model("yard_bench", 1000, Finish.Matte, 0.02f),
            new Model("yard_windmill", 600, Finish.Metal, 0.02f),
            new Model("yard_fence", 450, Finish.Metal, 0.02f),
            new Model("yard_plate", 120, Finish.Metal, 0f),
            new Model("yard_dragonfly_a", 500, Finish.Matte, 0f),
            new Model("yard_dragonfly_b", 500, Finish.Matte, 0f),
            new Model("item_gear", 650, Finish.Plastic, 0.012f),
            new Model("item_hubcap", 800, Finish.Plastic, 0.012f),
            new Model("item_pipe", 900, Finish.Plastic, 0.012f),
            new Model("scrap_sheet", 400, Finish.Plastic, 0.012f),
            new Model("item_gear_gold", 700, Finish.Metal, 0.012f),
            new Model("item_hubcap_gold", 850, Finish.Metal, 0.012f),
            new Model("item_pipe_gold", 950, Finish.Metal, 0.012f),
            new Model("rubble_tire", 1200, Finish.Plastic, 0.02f),
            new Model("rubble_barrel", 1200, Finish.Metal, 0.02f),
            new Model("rubble_wheel", 1300, Finish.Metal, 0.02f),
        };

        /// <summary>The machines' models in order (funnel, belt, crusher, then the worlds' own: the washer, the magnet; tiers 0 to 3 of the sheet).</summary>
        public static readonly string[][] MachineModels =
        {
            new[] { "funnel_1", "funnel_2", "funnel_3", "funnel_4" },
            new[] { "belt_1", "belt_2", "belt_3", "belt_4" },
            new[] { "crusher_1", "crusher_2", "crusher_3", "crusher_4" },
            new[] { "washer_1", "washer_2", "washer_3", "washer_4" },
            new[] { "magnet_1", "magnet_2", "magnet_3", "magnet_4" },
        };

        /// <summary>
        /// The U belt (D5) in the straight belt's four models: shown with the belt's model of the same tier (a child of it),
        /// modelled at the line's scale already (<c>stage_models.py</c>, LINE_SCALE).
        /// </summary>
        public static readonly string[] CurveModels = { "belt_curve_1", "belt_curve_2", "belt_curve_3", "belt_curve_4" };

        /// <summary>The crusher's roller of each model (one pair, two on the last) and the last model's side gear (IR.4f).</summary>
        public static readonly string[] RollerModels = { "crusher_1_roller", "crusher_2_roller", "crusher_3_roller", "crusher_4_roller" };
        public const string GearModel = "crusher_4_gear";

        /// <summary>The press in its four models (D22), on the lower row in every world.</summary>
        public static readonly string[] PressModels = { "press_1", "press_2", "press_3", "press_4" };

        /// <summary>Each press model's plate, and what stands on it and moves with it: the first's screw with the wheel, the
        /// metal ones' hydraulic rams (IR.4f, D22).</summary>
        public static readonly string[] PlateModels = { "press_1_plate", "press_2_plate", "press_3_plate", "press_4_plate" };
        public static readonly string[] RamModels = { "press_1_screw", "press_2_ram", "press_3_ram", "press_4_ram" };

        /// <summary>A belt's cleat, wood (the first model) and steel (the others), drawn moving along the belts (IR.4f).</summary>
        public static readonly string[] CleatModels = { "belt_cleat_wood", "belt_cleat_steel" };

        /// <summary>The table the bales wait on while the truck is away (IR.4f).</summary>
        public const string TableModel = "bale_table";

        /// <summary>The truck that takes the bales away (D5, only a look) and the bale, one a model of the press (D22).</summary>
        public static readonly string[] TruckModels = { "truck_1", "truck_2", "truck_3", "truck_4" };
        public static readonly string[] BaleModels = { "bale", "bale_2", "bale_3", "bale_4" };

        /// <summary>The Bibopzis' workshop (D13) and the villain's flower bed in the park (D14).</summary>
        public const string WorkshopModel = "workshop";
        public const string BedModel = "montao_bed";

        /// <summary>The washer's brush, turning over the junk in every model at the same place (IR.5b).</summary>
        public const string BrushModel = "washer_brush";
        public static readonly Vector3 BrushPivot = new Vector3(0f, 1.1f, 0f);

        /// <summary>The magnet's drum, turning over the junk in every model at the same place (IR.5c, <c>scrap_models.py</c> DRUM_AT).</summary>
        public const string DrumModel = "magnet_drum";
        public static readonly Vector3 DrumPivot = new Vector3(0f, 1.16f, 0f);

        /// <summary>The scrap the Ferrugão rolls (tyre, barrel, wheel): each one's rolling radius, its origin on the axle along x.</summary>
        public static readonly float[] RubbleRadii = { 0.40f, 0.31f, 0.34f };

        /// <summary>The beach's wave (the Marolão's tantrum) and its villain's bed.</summary>
        public const string WaveModel = "wave_crest";

        /// <summary>The villain's moods in order (angry, worried, defeated).</summary>
        public static readonly string[] VillainModels = { "montao_angry", "montao_worried", "montao_defeated" };

        /// <summary>Triangles of a model's body as written by the scripts (read from the data).</summary>
        public static int Triangles(string name) => SimpleMeshData.Read(Find(name).DataPath).TriangleCount;

        public static Model Find(string name)
        {
            foreach (Model model in All)
            {
                if (model.Name == name)
                {
                    return model;
                }
            }

            throw new ArgumentException("no model " + name, nameof(name));
        }

        /// <summary>What is wrong with the data: the kit's checks (format, hash of the scripts) and the budgets.</summary>
        public static List<string> Problems()
        {
            var problems = new List<string>();
            foreach (Model model in All)
            {
                SimpleMeshData data;
                try
                {
                    data = SimpleMeshData.Read(model.DataPath);
                }
                catch (Exception exception)
                {
                    problems.Add(model.Name + ": " + exception.Message);
                    continue;
                }

                foreach (string problem in data.Problems(ScriptFolder))
                {
                    problems.Add(model.Name + ": " + problem);
                }

                if (data.TriangleCount > model.Budget)
                {
                    problems.Add($"{model.Name}: {data.TriangleCount} triangles over its budget of {model.Budget}");
                }
            }

            return problems;
        }

        /// <summary>Writes (in place, keeping GUIDs) the body and outline meshes of every model; returns the bodies by name.</summary>
        public static Dictionary<string, (Mesh body, Mesh outline)> Ensure()
        {
            List<string> problems = Problems();
            if (problems.Count > 0)
            {
                throw new InvalidOperationException("stage model data: " + string.Join("; ", problems));
            }

            ProjectSetup.EnsureFolder(MeshFolder);
            var meshes = new Dictionary<string, (Mesh, Mesh)>();
            foreach (Model model in All)
            {
                Mesh source = SimpleMeshData.Read(model.DataPath).ToMesh();
                source.name = model.Name;
                Mesh body = StageAssets.SaveMesh(source, model.BodyPath);
                Mesh outline = null;
                if (model.Outline > 0f)
                {
                    Mesh shell = OutlineShell(body);
                    shell.name = model.Name + " Outline";
                    outline = StageAssets.SaveMesh(shell, model.OutlinePath);
                }

                meshes[model.Name] = (body, outline);
            }

            return meshes;
        }

        /// <summary>
        /// The ink shell of a body: one vertex per distinct position, its normal the mean of the body's normals there, so the
        /// inverted hull (<c>StudioKit/ToonOutline</c>) swells as one piece instead of opening along hard edges.
        /// </summary>
        public static Mesh OutlineShell(Mesh body)
        {
            Vector3[] positions = body.vertices;
            Vector3[] normals = body.normals;
            int[] triangles = body.triangles;
            var index = new Dictionary<Vector3, int>(positions.Length);
            var welded = new List<Vector3>(positions.Length);
            var summed = new List<Vector3>(positions.Length);
            var remap = new int[positions.Length];
            for (int i = 0; i < positions.Length; i++)
            {
                if (!index.TryGetValue(positions[i], out int at))
                {
                    at = welded.Count;
                    index.Add(positions[i], at);
                    welded.Add(positions[i]);
                    summed.Add(Vector3.zero);
                }

                summed[at] += normals[i];
                remap[i] = at;
            }

            var smooth = new Vector3[welded.Count];
            for (int i = 0; i < smooth.Length; i++)
            {
                smooth[i] = summed[i].sqrMagnitude > 1e-12f ? summed[i].normalized : Vector3.up;
            }

            var shellTriangles = new int[triangles.Length];
            for (int i = 0; i < triangles.Length; i++)
            {
                shellTriangles[i] = remap[triangles[i]];
            }

            var shell = new Mesh { indexFormat = welded.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            shell.SetVertices(welded);
            shell.SetNormals(smooth);
            shell.SetTriangles(shellTriangles, 0);
            Bounds bounds = body.bounds;
            bounds.Expand(0.2f); // the shell swells in the shader: keep it inside the culling box
            shell.bounds = bounds;
            return shell;
        }
    }
}
