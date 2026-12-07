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
        /// last one doubles its rollers) and the moving junk. The device gate decides.
        /// </summary>
        public const int StageBudget = 90000;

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
            new Model("press_1", 4000, Finish.Metal, 0.02f),
            new Model("bale", 1200, Finish.Matte, 0.014f),
            new Model("truck", 7000, Finish.Metal, 0.018f),
            new Model("ground_lot1", 2000, Finish.Matte, 0f),
            new Model("scenery_lot1", 12000, Finish.Matte, 0.025f),
            new Model("backdrop_lot1", 8000, Finish.Matte, 0.05f),
            new Model("item_bottle", 600, Finish.Plastic, 0.012f),
            new Model("item_can", 600, Finish.Plastic, 0.012f),
            new Model("item_box", 600, Finish.Matte, 0.012f),
            new Model("item_bag", 800, Finish.Plastic, 0.012f),
            new Model("item_tire", 800, Finish.Plastic, 0.012f),
            new Model("item_plank", 300, Finish.Matte, 0.012f),
        };

        /// <summary>The machines' models in order (funnel, belt, crusher; tiers 0 to 3 of the sheet).</summary>
        public static readonly string[][] MachineModels =
        {
            new[] { "funnel_1", "funnel_2", "funnel_3", "funnel_4" },
            new[] { "belt_1", "belt_2", "belt_3", "belt_4" },
            new[] { "crusher_1", "crusher_2", "crusher_3", "crusher_4" },
        };

        /// <summary>
        /// The U belt (D5) in the straight belt's four models: shown with the belt's model of the same tier (a child of it),
        /// modelled at the line's scale already (<c>stage_models.py</c>, LINE_SCALE).
        /// </summary>
        public static readonly string[] CurveModels = { "belt_curve_1", "belt_curve_2", "belt_curve_3", "belt_curve_4" };

        /// <summary>The truck that takes the bales away (D5, only a look).</summary>
        public const string TruckModel = "truck";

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
