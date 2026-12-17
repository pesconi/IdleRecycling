using System;
using System.Collections.Generic;
using JungleDegree.StudioKit.Toon;
using JungleDegree.StudioKit.UI;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The first lot as it was before the dump, as data (IR.4b, decision D6 item 3): what each of the eight areas brings back
    /// as it is cleaned (the art sheet's park, D1, laid out for the U line of D5 and the deeper field of T17), the dump's
    /// props that go away, the pond that comes where the villain stood, and the ground's grid with the dump's and the park's
    /// colours per vertex. <see cref="Build"/> writes it into the scene's <see cref="TerrainRevival"/>; the next lots (IR.5)
    /// are more tables like this one.
    /// <para>Places are given as the screen sees the lot: <c>S(right, depth)</c>, metres to the screen's right of the lot's
    /// middle and away from the line (the camera looks at the lot turned 180°: the screen's right is Unity's -x, depth is
    /// Unity's -z).</para>
    /// </summary>
    public static class LotRevival
    {
        /// <summary>A place on the lot as the screen sees it (see the class).</summary>
        public static Vector3 S(float right, float depth) => new Vector3(-right, 0f, -depth);

        /// <summary>The pieces' looks: the model and whether it casts a projected shadow (the small ones on the grass do not).</summary>
        public static readonly (string model, bool shadow)[] Looks =
        {
            ("lot1_stump", true), // 0
            ("lot1_fence_post", true), // 1
            ("lot1_fence_wire", true), // 2
            ("park_tree_round", true), // 3
            ("park_tree_tall", true), // 4
            ("park_bush_pink", true), // 5
            ("park_bush_yellow", true), // 6
            ("park_tuft", false), // 7
            ("park_flowers_warm", false), // 8
            ("park_flowers_cool", false), // 9
            ("park_pond", false), // 10
            ("park_bench", true), // 11
            ("park_lamp", true), // 12
            ("park_fence", true), // 13
            ("park_stone", false), // 14
        };

        private const int Stump = 0, FencePost = 1, FenceWire = 2, TreeRound = 3, TreeTall = 4, BushPink = 5, BushYellow = 6,
            Tuft = 7, FlowersWarm = 8, FlowersCool = 9, Pond = 10, Bench = 11, Lamp = 12, Fence = 13, PathStone = 14;

        /// <summary>
        /// The park's main pieces, area by area in the order they are cleaned (PlayScene.Areas; -1 the park's reveal):
        /// near the funnel the first grass and flowers; the big tree and a bench in the middle; trees along both sides; at
        /// the back the painted fence; the pond where the villain stood, at the end. Look, place, scale, the area.
        /// </summary>
        public static readonly (int look, Vector3 place, float scale, int area)[] Pieces =
        {
            (BushPink, S(0.9f, 0.85f), 0.9f, 0),
            (FlowersWarm, S(-0.9f, 0.9f), 1.1f, 0),
            (BushYellow, S(-2.5f, 1.5f), 1f, 1),
            (BushPink, S(-1.7f, 2.45f), 0.95f, 1),
            (Lamp, S(-3.75f, 0.9f), 1f, 1),
            (TreeRound, S(3.95f, 2.15f), 1.35f, 2),
            (Bench, S(0.55f, 1.95f), 1f, 2),
            (TreeTall, S(-4.05f, 2.8f), 1f, 3),
            (TreeRound, S(-3.95f, 4.65f), 1.1f, 3),
            (BushYellow, S(-3.5f, 3.95f), 0.85f, 3),
            (BushYellow, S(2.0f, 1.6f), 1f, 4),
            (FlowersCool, S(1.35f, 1.35f), 1.1f, 4),
            (Lamp, S(-3.8f, 5.9f), 1f, 5),
            (BushYellow, S(-1.55f, 4.95f), 0.95f, 5),
            (TreeTall, S(4.0f, 3.95f), 1.1f, 6),
            (Bench, S(2.35f, 4.35f), 1f, 6),
            (BushPink, S(3.0f, 4.9f), 0.9f, 6),
            (TreeRound, S(3.2f, 6.4f), 1.2f, 7),
            (TreeTall, S(-3.1f, 6.7f), 1.15f, 7),
            (BushPink, S(1.25f, 6.0f), 0.9f, 7),
            (BushYellow, S(-1.9f, 7.6f), 0.9f, TerrainRevival.ParkArea),
            (BushPink, S(2.05f, 7.9f), 0.95f, TerrainRevival.ParkArea),
        };

        /// <summary>The place of the revival's <paramref name="n"/>th bench (the pieces' order, the nearest first), or null if there is none.</summary>
        public static Vector3? BenchPlace(int n)
        {
            foreach (var piece in Pieces)
            {
                if (piece.look == Bench && n-- == 0)
                {
                    return piece.place;
                }
            }

            return null;
        }

        /// <summary>
        /// The small pond that comes with the fifth area, in the middle of the cleaning (D11 "A+"): at the front on the right,
        /// out of every walk the Bibopzis make once that area is clean; its size and the ground it keeps clear of tufts.
        /// </summary>
        public static readonly Vector3 SmallPondPlace = S(2.9f, 0.75f);
        public const int SmallPondArea = 4;
        public const float SmallPondScale = 0.42f;
        public const float SmallPondClear = 0.15f;

        /// <summary>Half the small pond's footprint across and in depth, its stones included (park_pond: 2.05 × 1.4 m at size 1).</summary>
        public static readonly Vector2 SmallPondHalfSize = new Vector2(2.05f, 1.4f) * SmallPondScale;

        /// <summary>
        /// Trees and lamps stand at least this far from the Bibopzis' walks (from any area's middle to any drop spot by the
        /// funnel, and from the drop spots to the heap), so they never hide a Bibopzi at work (D11, legibility).
        /// </summary>
        public const float WalkClearance = 0.6f;

        /// <summary>Where the villain stood and the pond comes (PlayScene.VillainPosition, a little nearer the line).</summary>
        public static readonly Vector3 PondPlace = S(0f, 8.35f);

        /// <summary>Ground around the villain's place that stays earth until the park is revealed (it greens with the pond).</summary>
        public const float ParkReach = 2.3f;

        /// <summary>The path of stepping stones from beside the funnel to the pond (the sheet's path), one every <see cref="StoneStep"/>.</summary>
        public static readonly Vector3[] PathPoints =
        {
            S(-1.35f, 0.55f), S(-0.75f, 1.45f), S(0.05f, 2.45f), S(-0.25f, 3.65f), S(-0.05f, 4.85f), S(0.35f, 5.95f), S(0.05f, 6.95f),
        };

        public const float StoneStep = 0.52f;

        /// <summary>The fence's posts across the back (the sheet's, behind the deeper field): the dump's broken one goes, the painted one comes.</summary>
        public const float FenceDepth = 7.0f + PlayScene.FieldBack;
        public const int FencePosts = 9;

        /// <summary>The dump's stumps (the sheet's "before", the far ones moved back with the field).</summary>
        public static readonly Vector3[] Stumps = { S(-3.4f, 3.0f + PlayScene.FieldBack), S(-3.6f, -2.8f), S(3.5f, 5.5f + PlayScene.FieldBack) };

        /// <summary>Small things scattered over each area: tufts of grass and patches of flowers, from a fixed seed.</summary>
        public const int ScatterSeed = 4711;

        /// <summary>
        /// The ground's top: a grid over the slab's top (ficha_models.ground: 12.3 m across, from 7.35 m in front of the
        /// lot's middle to 9.85 m behind it with the deeper field), one vertex every <see cref="GridStep"/>.
        /// </summary>
        public const float GridStep = 0.25f;
        public const float GridHalfWidth = 6.15f;
        public const float GridFront = 7.35f;
        public const float GridBack = -7.35f - PlayScene.FieldBack;
        public const float GridHeight = 0.02f;

        /// <summary>How high a butterfly sits on a flower bed or a tuft of size 1 (their models are 0.22 m tall).</summary>
        public const float PerchHeight = 0.2f;

        /// <summary>How far a perch keeps from trees and lamps, so the butterfly on it is seen.</summary>
        public const float PerchClearance = 1.1f;

        /// <summary>How far an area's patch of grass reaches from its middle (and how much its edge wanders).</summary>
        public const float AreaReach = 2.4f;
        public const float EdgeNoise = 0.35f;

        // The dump's earth and puddles (the sheet's "before" ground) and the park's grass in two greens (its "after").
        public static readonly Color32 Puddle = UiRoleColors.Hex(0x6f7368);
        public static readonly Color32 Grass = UiRoleColors.Hex(0x7db462);
        public static readonly Color32 GrassLight = UiRoleColors.Hex(0x8bc26b);
        public static readonly Color32 GrassDark = UiRoleColors.Hex(0x6ea856);

        /// <summary>The sheet's puddles: centre (screen right, depth), radius; each an ellipse 1.4 times as wide as deep.</summary>
        public static readonly (float right, float depth, float radius)[] Puddles = { (-2.6f, -1.5f, 0.6f), (2.8f, 2.5f, 0.8f), (-2.9f, 4.6f, 0.5f) };

        public sealed class Ground
        {
            public Mesh Mesh;
            public Color32[] Dirty;
            public Color32[] Clean;
        }

        /// <summary>Where <paramref name="point"/> stands in area <paramref name="area"/>'s patch (TerrainRevival.Order with this lot's numbers).</summary>
        public static float Order(Vector3 point, int area) =>
            TerrainRevival.Order(point, PlayScene.Areas[area].center, area, AreaReach, EdgeNoise);

        /// <summary>
        /// The patch a point greens with first (the area whose grass reaches it earliest in the cleaning) and where it stands
        /// in it; the villain's place belongs to the park.
        /// </summary>
        public static (int area, float order) Place(Vector3 point)
        {
            if (TerrainRevival.ParkMask(point, PlayScene.VillainPosition, ParkReach, EdgeNoise) > 0.5f)
            {
                return (TerrainRevival.ParkArea, 0f);
            }

            int best = PlayScene.Areas.Length - 1;
            float first = float.MaxValue;
            for (int i = 0; i < PlayScene.Areas.Length; i++)
            {
                float order = Order(point, i);
                float when = (i + TerrainRevival.Start(order)) / PlayScene.Areas.Length;
                if (order <= 1f && when < first)
                {
                    first = when;
                    best = i;
                }
            }

            return (best, Mathf.Min(1f, Order(point, best)));
        }

        /// <summary>The dump's ground (IR.4b).</summary>
        public static Ground BuildGround() => BuildGround(LotWorlds.Lixao);

        /// <summary>The ground's grid with <paramref name="world"/>'s colours before (its colours) and after (UV channel 4).</summary>
        public static Ground BuildGround(LotWorld world)
        {
            int columns = Mathf.CeilToInt(2f * GridHalfWidth / GridStep);
            int rows = Mathf.CeilToInt((GridFront - GridBack) / GridStep);
            int count = (columns + 1) * (rows + 1);
            var vertices = new Vector3[count];
            var ground = new Ground { Dirty = new Color32[count], Clean = new Color32[count] };
            Color32 dirt = world.Dirt;
            dirt.a = 0;
            for (int r = 0; r <= rows; r++)
            {
                for (int c = 0; c <= columns; c++)
                {
                    int i = r * (columns + 1) + c;
                    var point = new Vector3(-GridHalfWidth + 2f * GridHalfWidth * c / columns, GridHeight, GridBack + (GridFront - GridBack) * r / rows);
                    vertices[i] = point;
                    ground.Dirty[i] = WithoutTint(Color32.Lerp(dirt, world.Puddle, PuddleWeight(point)));
                    float tone = TerrainRevival.Noise(point, 0.55f);
                    ground.Clean[i] = WithoutTint(tone < 0f ? Color32.Lerp(world.Clean, world.CleanDark, -tone * 1.6f) : Color32.Lerp(world.Clean, world.CleanLight, tone * 1.6f));
                }
            }

            var triangles = new int[columns * rows * 6];
            int t = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    int a = r * (columns + 1) + c, b = a + 1, d = a + columns + 1, e = d + 1;
                    // Unity's front faces are clockwise seen from above (+y).
                    triangles[t++] = a;
                    triangles[t++] = d;
                    triangles[t++] = b;
                    triangles[t++] = b;
                    triangles[t++] = d;
                    triangles[t++] = e;
                }
            }

            var normals = new Vector3[count];
            var uv = new Vector2[count];
            var marks = new List<Vector4>(count);
            var park = new List<Vector4>(count);
            for (int i = 0; i < count; i++)
            {
                normals[i] = Vector3.up;
                marks.Add(Vector4.zero);
                Color clean = ground.Clean[i];
                park.Add(new Vector4(clean.r, clean.g, clean.b, clean.a));
            }

            ground.Mesh = new Mesh { name = world.Tag + " Ground Top" };
            ground.Mesh.vertices = vertices;
            ground.Mesh.normals = normals;
            ground.Mesh.uv = uv;
            ground.Mesh.SetUVs(1, marks);
            ground.Mesh.colors32 = ground.Dirty;
            ground.Mesh.SetUVs(TerrainRevival.CleanChannel, park);
            ground.Mesh.SetTriangles(triangles, 0);
            ground.Mesh.RecalculateBounds();
            return ground;
        }

        /// <summary>Every piece: the park's main ones, the path, the scattered tufts and flowers, the fence, the stumps and the pond.</summary>
        public static List<TerrainRevival.Bloom> Blooms() => Blooms(LotWorlds.Lixao);

        /// <summary><paramref name="world"/>'s pieces: the same places, its own density of scattered tufts and flowers.</summary>
        public static List<TerrainRevival.Bloom> Blooms(LotWorld world)
        {
            var blooms = new List<TerrainRevival.Bloom>();
            var taken = new List<Vector3>();
            foreach ((int look, Vector3 place, float scale, int area) in Pieces)
            {
                blooms.Add(Piece(look, place, scale, area, area < 0 ? 0f : Mathf.Min(0.85f, Order(place, area)), 0f));
                taken.Add(place);
            }

            blooms.Add(Piece(Pond, PondPlace, 1.05f, TerrainRevival.ParkArea, 0f, 0f));
            blooms.Add(Piece(Pond, SmallPondPlace, SmallPondScale, SmallPondArea, Mathf.Min(0.85f, Order(SmallPondPlace, SmallPondArea)), -8f));

            // The path: stones along the points, each turning with the grass under it.
            int stone = 0;
            for (int p = 0; p + 1 < PathPoints.Length; p++)
            {
                Vector3 from = PathPoints[p], to = PathPoints[p + 1];
                int steps = Mathf.Max(1, Mathf.RoundToInt(Flat(to - from) / StoneStep));
                for (int s = 0; s < steps; s++)
                {
                    Vector3 at = Vector3.Lerp(from, to, (s + 0.5f) / steps);
                    (int area, float order) = Place(at);
                    float yaw = Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg + 12f * (stone % 3 - 1);
                    blooms.Add(Piece(PathStone, at + Vector3.up * GridHeight, 1f, area, order, yaw));
                    taken.Add(at);
                    stone++;
                }
            }

            var random = new System.Random(ScatterSeed);
            for (int area = 0; area < PlayScene.Areas.Length; area++)
            {
                TerrainAreas.Area at = PlayScene.Areas[area];
                for (int k = 0; k < world.TuftsPerArea + world.FlowersPerArea; k++)
                {
                    bool flower = k >= world.TuftsPerArea;
                    for (int tries = 0; tries < 30; tries++)
                    {
                        double angle = random.NextDouble() * Math.PI * 2d;
                        double reach = (0.2d + 0.8d * Math.Sqrt(random.NextDouble())) * (at.radius + 0.5f);
                        Vector3 place = at.center + new Vector3((float)(Math.Cos(angle) * reach), 0f, (float)(Math.Sin(angle) * reach));
                        if (place.z > -PlayScene.FieldEdge || Near(place, taken, flower ? 0.6f : 0.45f) || Place(place).area != area
                            || InSmallPond(place, SmallPondClear))
                        {
                            continue;
                        }

                        int look = flower ? (k % 2 == 0 ? FlowersWarm : FlowersCool) : Tuft;
                        float scale = flower ? 1f : 0.9f + 0.5f * (float)random.NextDouble();
                        blooms.Add(Piece(look, place, scale, area, Place(place).order, (float)random.NextDouble() * 360f));
                        taken.Add(place);
                        break;
                    }
                }
            }

            // The fence at the back: the dump's broken posts go and the painted ones come, bay by bay from the middle out.
            var tilt = new System.Random(7);
            for (int i = 0; i < FencePosts; i++)
            {
                float right = -4.2f + i * 1.05f;
                Vector3 place = S(right, FenceDepth);
                float order = 0.55f + 0.04f * Mathf.Abs(i - FencePosts / 2);
                float lean = (float)(tilt.NextDouble() * 28d - 14d);
                blooms.Add(new TerrainRevival.Bloom
                {
                    look = i % 3 != 2 ? FenceWire : FencePost,
                    area = PlayScene.Areas.Length - 1,
                    order = order,
                    position = place,
                    rotation = Quaternion.Euler(lean, 0f, lean * 0.5f),
                    scale = 1f,
                    leaves = true,
                });
                blooms.Add(Piece(Fence, place, 1f, PlayScene.Areas.Length - 1, order + 0.05f, 0f));
            }

            foreach (Vector3 place in Stumps)
            {
                (int area, float order) = Place(place);
                if (area == TerrainRevival.ParkArea)
                {
                    area = PlayScene.Areas.Length - 1;
                }

                TerrainRevival.Bloom stump = Piece(Stump, place, 1f, area, Mathf.Min(order, 0.7f), 0f);
                stump.leaves = true;
                blooms.Add(stump);
            }

            return blooms;
        }

        /// <summary>
        /// Writes <paramref name="world"/>'s revival under its own objects (<paramref name="root"/>, where its ground, backdrop and
        /// apron are): the ground's top (a renderer of its own in the ground's material),
        /// the pieces' looks with their projected shadows (made once here from each model at its own foot) and the data.
        /// </summary>
        public static TerrainRevival Build(Transform root, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            Func<string, InstancedLook> lookOf, LotWorld world, ToonPalette palette)
        {
            var holder = new GameObject("Revival", typeof(TerrainRevival));
            holder.transform.SetParent(root, false);
            Ground ground = BuildGround(world);
            Mesh top = StageAssets.SaveMesh(ground.Mesh, GroundTopPathOf(world), readable: true);
            GameObject topObject = StageScene.Renderer(GroundTopName, root, top, look.Ground);

            var revival = new SerializedObject(holder.GetComponent<TerrainRevival>());
            SerializedProperty looks = revival.FindProperty("looks");
            SerializedProperty shadowOf = revival.FindProperty("shadowOf");
            SerializedProperty shadows = revival.FindProperty("shadows");
            looks.arraySize = world.Revival.Length;
            shadowOf.arraySize = world.Revival.Length;
            var shadowLooks = new List<InstancedLook>();
            for (int i = 0; i < world.Revival.Length; i++)
            {
                (string model, bool shadow) = world.Revival[i];
                PlayScene.SetLook(looks.GetArrayElementAtIndex(i), lookOf(model));
                int index = -1;
                if (shadow)
                {
                    Mesh cast = PlanarShadow.Build(new[] { new PlanarShadow.Caster(meshes[model].body, Matrix4x4.identity) }, StageLook.SunTravel,
                        StageLook.ShadowHeight, model + " Shadow");
                    index = shadowLooks.Count;
                    shadowLooks.Add(new InstancedLook
                    {
                        body = StageAssets.SaveMesh(cast, world.Folder + "/" + model + " Shadow.asset"),
                        bodyMaterial = look.InstancedShadow,
                        scale = 1f,
                    });
                }

                shadowOf.GetArrayElementAtIndex(i).intValue = index;
            }

            shadows.arraySize = shadowLooks.Count;
            for (int i = 0; i < shadowLooks.Count; i++)
            {
                PlayScene.SetLook(shadows.GetArrayElementAtIndex(i), shadowLooks[i]);
            }

            List<TerrainRevival.Bloom> blooms = Blooms(world);
            SerializedProperty list = revival.FindProperty("blooms");
            list.arraySize = blooms.Count;
            for (int i = 0; i < blooms.Count; i++)
            {
                SerializedProperty bloom = list.GetArrayElementAtIndex(i);
                bloom.FindPropertyRelative("look").intValue = blooms[i].look;
                bloom.FindPropertyRelative("area").intValue = blooms[i].area;
                bloom.FindPropertyRelative("order").floatValue = blooms[i].order;
                bloom.FindPropertyRelative("position").vector3Value = blooms[i].position;
                bloom.FindPropertyRelative("rotation").quaternionValue = blooms[i].rotation;
                bloom.FindPropertyRelative("scale").floatValue = blooms[i].scale;
                bloom.FindPropertyRelative("leaves").boolValue = blooms[i].leaves;
            }

            SerializedProperty centers = revival.FindProperty("areaCenters");
            centers.arraySize = PlayScene.Areas.Length;
            for (int i = 0; i < PlayScene.Areas.Length; i++)
            {
                centers.GetArrayElementAtIndex(i).vector3Value = PlayScene.Areas[i].center;
            }

            Vector3[] perchPoints = Perches(blooms);
            SerializedProperty perches = revival.FindProperty("perches");
            perches.arraySize = perchPoints.Length;
            for (int i = 0; i < perchPoints.Length; i++)
            {
                perches.GetArrayElementAtIndex(i).vector3Value = perchPoints[i];
            }

            revival.FindProperty("reach").floatValue = AreaReach;
            revival.FindProperty("edgeNoise").floatValue = EdgeNoise;
            revival.FindProperty("parkCenter").vector3Value = PlayScene.VillainPosition;
            revival.FindProperty("parkReach").floatValue = ParkReach;
            revival.FindProperty("ground").objectReferenceValue = topObject.GetComponent<MeshFilter>();

            SerializedProperty cover = revival.FindProperty("groundCover");
            cover.arraySize = GroundCover.Length;
            for (int i = 0; i < GroundCover.Length; i++)
            {
                cover.GetArrayElementAtIndex(i).intValue = GroundCover[i];
            }

            SerializedProperty wings = revival.FindProperty("butterflies");
            wings.arraySize = world.Fliers.Length;
            for (int i = 0; i < world.Fliers.Length; i++)
            {
                PlayScene.SetLook(wings.GetArrayElementAtIndex(i), lookOf(world.Fliers[i]));
            }

            // The world round the lot (D11 "A+"): the far hills get the park's colours in UV4 (the apron has them from
            // StageScene.Apron), and the sky turns from the dump's palette to the park's.
            // The beach's backdrop is modelled clean: its before is the same seen through the dirt (LotWorlds.Murk).
            MeshFilter hills = root.Find(world.Backdrop).GetComponent<MeshFilter>();
            hills.sharedMesh = StageAssets.SaveMesh(world.BackdropPark != null ? WithParkColours(hills.sharedMesh, world.BackdropPark)
                : WithMurk(hills.sharedMesh), BackdropPathOf(world), readable: true);
            SerializedProperty scenery = revival.FindProperty("scenery");
            scenery.arraySize = 2;
            scenery.GetArrayElementAtIndex(0).objectReferenceValue = hills;
            scenery.GetArrayElementAtIndex(1).objectReferenceValue = root.Find(StageScene.ApronName).GetComponent<MeshFilter>();
            SetSky(revival.FindProperty("dumpSky"), palette.SkyTop, palette.SkyBottom, palette.Fog);
            SetSky(revival.FindProperty("parkSky"), world.ParkSkyTop, world.ParkSkyBottom, world.ParkFog);

            revival.ApplyModifiedPropertiesWithoutUndo();
            return holder.GetComponent<TerrainRevival>();
        }

        public const string GroundTopName = "Ground Top";

        /// <summary>The looks the quality's last step leaves out (the density step, T19): the grass tufts and the flower beds.</summary>
        public static readonly int[] GroundCover = { Tuft, FlowersWarm, FlowersCool };

        /// <summary>The butterflies of an area's party (D11), one wing model each.</summary>
        public static readonly string[] Butterflies = { "park_butterfly_orange", "park_butterfly_blue" };

        public static string BackdropPathOf(LotWorld world) => world.Folder + "/" + world.Tag + " Backdrop.asset";

        public static string GroundTopPathOf(LotWorld world) => world.Folder + "/" + world.Tag + " Ground Top.asset";

        /// <summary>The park's sky (D1 "céu azul", D11): a clear blue top over a pale horizon, and a light haze in the distance.</summary>
        public static readonly Color ParkSkyTop = UiRoleColors.Hex(0x5aa6e0);
        public static readonly Color ParkSkyBottom = UiRoleColors.Hex(0xcfe6ee);
        public static readonly Color ParkFog = UiRoleColors.Hex(0xd4e5e2);

        /// <summary>The far hills and mountains in the park (stage_models.backdrop's colours → the park's): the hills green, the
        /// mountains a cooler grey-blue with pale caps.</summary>
        public static Color32 BackdropPark(Color32 dump)
        {
            (Color32 from, Color32 to)[] map =
            {
                (UiRoleColors.Hex(0x94806a), UiRoleColors.Hex(0x76a157)),
                (UiRoleColors.Hex(0xa99377), UiRoleColors.Hex(0x8db868)),
                (UiRoleColors.Hex(0x8e8aa3), UiRoleColors.Hex(0x8496b2)),
                (UiRoleColors.Hex(0xa7a3b8), UiRoleColors.Hex(0xc3d1e0)),
            };
            Color32 best = dump;
            int nearest = 40; // a colour farther than this from all of them is not the backdrop's: kept
            foreach ((Color32 from, Color32 to) in map)
            {
                int d = Mathf.Abs(dump.r - from.r) + Mathf.Abs(dump.g - from.g) + Mathf.Abs(dump.b - from.b);
                if (d < nearest)
                {
                    nearest = d;
                    best = new Color32(to.r, to.g, to.b, dump.a);
                }
            }

            return best;
        }

        /// <summary>A copy of <paramref name="mesh"/> modelled clean: its own colours go to UV channel
        /// <see cref="TerrainRevival.CleanChannel"/> (after) and its vertex colours become them seen through the dirt (before).</summary>
        public static Mesh WithMurk(Mesh mesh)
        {
            Mesh copy = WithParkColours(mesh, colour => colour);
            Color32[] own = mesh.colors32;
            var murky = new Color32[own.Length];
            for (int i = 0; i < own.Length; i++)
            {
                murky[i] = LotWorlds.Murk(own[i]);
            }

            copy.colors32 = murky;
            return copy;
        }

        /// <summary>A copy of <paramref name="mesh"/> with the park's colour of each vertex in UV channel
        /// <see cref="TerrainRevival.CleanChannel"/> (<paramref name="park"/> of its dump colour).</summary>
        public static Mesh WithParkColours(Mesh mesh, Func<Color32, Color32> park)
        {
            Mesh copy = UnityEngine.Object.Instantiate(mesh);
            copy.name = mesh.name + " (park)";
            Color32[] dump = mesh.colors32;
            var clean = new List<Vector4>(dump.Length);
            foreach (Color32 colour in dump)
            {
                Color c = park(colour);
                clean.Add(new Vector4(c.r, c.g, c.b, c.a));
            }

            copy.SetUVs(TerrainRevival.CleanChannel, clean);
            return copy;
        }

        private static void SetSky(SerializedProperty sky, Color top, Color bottom, Color fog)
        {
            sky.FindPropertyRelative("top").colorValue = top;
            sky.FindPropertyRelative("bottom").colorValue = bottom;
            sky.FindPropertyRelative("fog").colorValue = fog;
        }

        private static TerrainRevival.Bloom Piece(int look, Vector3 place, float scale, int area, float order, float yaw)
        {
            return new TerrainRevival.Bloom
            {
                look = look,
                area = area,
                order = order,
                position = place,
                // The models face the screen as built (their front towards Blender -y is Unity +z, the camera's side).
                rotation = Quaternion.Euler(0f, yaw, 0f),
                scale = scale,
            };
        }

        /// <summary>How much of a puddle a point is (1 inside, 0 outside, a soft rim of about one grid step).</summary>
        private static float PuddleWeight(Vector3 point)
        {
            float most = 0f;
            foreach ((float right, float depth, float radius) in Puddles)
            {
                Vector3 centre = S(right, depth);
                float dx = (point.x - centre.x) / (1.4f * radius), dz = (point.z - centre.z) / radius;
                float edge = (Mathf.Sqrt(dx * dx + dz * dz) - 1f) * radius - 0.08f * TerrainRevival.Noise(point, 2.5f);
                float t = Mathf.Clamp01((edge + GridStep * 0.6f) / (GridStep * 1.2f));
                most = Mathf.Max(most, 1f - t * t * (3f - 2f * t));
            }

            return most;
        }

        /// <summary>
        /// Where each area's butterflies land (D15): on the flower beds on its own grass first, then on its tufts, then on free
        /// grass of the area (off the small pond, the line and the bigger pieces), nearest its middle; never by a tree or a lamp; <see cref="TerrainRevival.ButterfliesPerParty"/> per area, in area order, on top of what they sit on.
        /// </summary>
        public static Vector3[] Perches(List<TerrainRevival.Bloom> blooms)
        {
            int each = TerrainRevival.ButterfliesPerParty;
            var perches = new Vector3[PlayScene.Areas.Length * each];
            for (int area = 0; area < PlayScene.Areas.Length; area++)
            {
                int found = 0;
                foreach (int look in new[] { FlowersWarm, FlowersCool, Tuft })
                {
                    foreach (TerrainRevival.Bloom bloom in blooms)
                    {
                        if (found < each && bloom.area == area && bloom.look == look && !bloom.leaves && OwnGrass(bloom.position, area)
                            && !NearTall(bloom.position, blooms))
                        {
                            perches[area * each + found++] = bloom.position + Vector3.up * (PerchHeight * bloom.scale);
                        }
                    }
                }

                // Not enough on its own grass (the small pond fills area 4): free grass of the area, nearest its middle first.
                for (int ring = 1; ring <= 12 && found < each; ring++)
                {
                    for (int step = 0; step < 8 * ring && found < each; step++)
                    {
                        float angle = (step + 0.5f) * Mathf.PI * 2f / (8 * ring);
                        Vector3 place = PlayScene.Areas[area].center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * (0.2f * ring);
                        if (OwnGrass(place, area) && !Near(place, perches, area * each, area * each + found, 0.5f)
                            && !NearPiece(place, blooms, 0.45f) && !NearTall(place, blooms))
                        {
                            perches[area * each + found++] = place + Vector3.up * GridHeight;
                        }
                    }
                }
            }

            return perches;
        }

        private static bool OwnGrass(Vector3 place, int area) =>
            Place(place).area == area && !InSmallPond(place, 0.1f) && place.z < -PlayScene.FieldEdge - 0.2f;

        private static bool Near(Vector3 place, Vector3[] points, int from, int to, float distance)
        {
            for (int i = from; i < to; i++)
            {
                if (Flat(points[i] - place) < distance)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Whether a tree or a lamp stands within <see cref="PerchClearance"/> of <paramref name="place"/> (it would hide a butterfly there).</summary>
        private static bool NearTall(Vector3 place, List<TerrainRevival.Bloom> blooms)
        {
            foreach (TerrainRevival.Bloom bloom in blooms)
            {
                string model = Looks[bloom.look].model;
                if (!bloom.leaves && (model.StartsWith("park_tree") || model == "park_lamp") && Flat(bloom.position - place) < PerchClearance)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool NearPiece(Vector3 place, List<TerrainRevival.Bloom> blooms, float distance)
        {
            foreach (TerrainRevival.Bloom bloom in blooms)
            {
                if (!bloom.leaves && Looks[bloom.look].model != "park_tuft" && Flat(bloom.position - place) < distance)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Whether <paramref name="place"/> is on the small pond or within <paramref name="margin"/> metres of its rim.</summary>
        public static bool InSmallPond(Vector3 place, float margin)
        {
            float x = (place.x - SmallPondPlace.x) / (SmallPondHalfSize.x + margin);
            float z = (place.z - SmallPondPlace.z) / (SmallPondHalfSize.y + margin);
            return x * x + z * z < 1f;
        }

        private static bool Near(Vector3 place, List<Vector3> taken, float gap)
        {
            foreach (Vector3 other in taken)
            {
                if (Flat(place - other) < gap)
                {
                    return true;
                }
            }

            return false;
        }

        private static Color32 WithoutTint(Color32 color)
        {
            color.a = 0;
            return color;
        }

        private static float Flat(Vector3 v) => Mathf.Sqrt(v.x * v.x + v.z * v.z);
    }
}
