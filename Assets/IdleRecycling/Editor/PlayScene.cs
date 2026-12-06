using System;
using System.Collections.Generic;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioCast;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Core;
using JungleDegree.StudioKit.ItemFlow;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The playable lot (IR.4) over the stage of IR.3, built into the same scene as data: the three machines in their four
    /// models (body, ink and shadow each, one shown), the villain in its three moods, the crew of Bibopzis that carry the
    /// junk to the funnel and the junk the villain throws in a tantrum (D4, IR.4c), the lot's areas with their loose junk,
    /// the line's path for the kit's item flow, the bursts, the sounds and the <see cref="LineGame"/> that drives them. Every number of the layout is here, in Unity metres on the
    /// lot of <see cref="StageScene.Lot"/>.
    /// </summary>
    public static class PlayScene
    {
        /// <summary>Where each machine stands (funnel, belt, crusher) and its yaw: the placements of IR.3's level-1 line.</summary>
        public static readonly (Vector3 position, float yaw)[] MachinePlaces =
        {
            (new Vector3(0f, 0f, -2.2f), 0f),
            (new Vector3(0f, 0f, -0.45f), -90f),
            (new Vector3(0f, 0f, 1.35f), 0f),
        };

        /// <summary>
        /// How much higher each model carries the junk than the first (the sheet scales a model by 1, 1.15, 1.32 and 1.5): the
        /// funnel's mouth (its top), the belt's surface (0.49 m on the first model) and half the crusher's growth (its chute).
        /// </summary>
        public static readonly float[][] MachineLifts =
        {
            new[] { 0f, 0.25f, 0.69f, 0.99f },
            new[] { 0f, 0.074f, 0.157f, 0.245f },
            new[] { 0f, 0.065f, 0.26f, 0.5f },
        };

        public static readonly Vector3 VillainPosition = new Vector3(0f, 0f, -6.2f);
        public const float VillainScale = 1.05f;

        /// <summary>
        /// The line's path (tier-0 heights), with the machine that lifts each segment: tipped into the funnel's mouth by the
        /// Bibopzis (D4), falling through it, along the belt, through the crusher (a station), tossed into the press (a
        /// station), onto the pile.
        /// </summary>
        public static readonly (ItemSegment segment, int machine)[] Path =
        {
            (new ItemSegment(ItemSegmentKind.Fall, new Vector3(0f, 1.95f, -2.3f), new Vector3(0f, 1.55f, -2.25f), 3f), 0),
            (new ItemSegment(ItemSegmentKind.Fall, new Vector3(0f, 1.55f, -2.25f), new Vector3(0f, 0.75f, -2.2f), 2.5f), 0),
            (new ItemSegment(ItemSegmentKind.Conveyor, new Vector3(0f, 0.5f, -1.45f), new Vector3(0f, 0.5f, 0.85f), 0.75f), 1),
            (new ItemSegment(ItemSegmentKind.Station, new Vector3(0f, 0.5f, 0.95f), new Vector3(0f, 0.35f, 1.7f), 0.8f, 1d), 2),
            (new ItemSegment(ItemSegmentKind.Conveyor, new Vector3(0f, 0.55f, 1.75f), new Vector3(0f, 1.85f, 2.45f), 2.2f), 2),
            (new ItemSegment(ItemSegmentKind.Fall, new Vector3(0f, 1.85f, 2.45f), new Vector3(0f, 1.3f, 3.05f), 3f), -1),
            (new ItemSegment(ItemSegmentKind.Station, new Vector3(0f, 1.2f, 3.05f), new Vector3(0f, 0.25f, 3.05f), 0.9f, 1d), -1),
            (new ItemSegment(ItemSegmentKind.Conveyor, new Vector3(-0.35f, 0.02f, 3.25f), new Vector3(-0.72f, 0.02f, 3.32f), 0.6f), -1),
        };

        /// <summary>The line's looks: the four kinds of junk, the crushed block (a small bale) and the bale, with their sizes.</summary>
        public static readonly (string model, float scale)[] FlowLooks =
        {
            ("item_bottle", 0.75f), ("item_can", 0.8f), ("item_box", 0.8f), ("item_bag", 0.75f), ("bale", 0.42f), ("bale", 0.85f),
        };

        /// <summary>
        /// Around the funnel, where the Bibopzis tip their loads in: one per Bibopzi shown (no two stand on one spot), clear
        /// of the funnel's widest model, the nearest first.
        /// </summary>
        public static readonly Vector3[] DropSpots =
        {
            new Vector3(-1.05f, 0f, -2.95f), new Vector3(1.05f, 0f, -2.95f), new Vector3(-1.25f, 0f, -2.2f), new Vector3(1.25f, 0f, -2.2f),
            new Vector3(-1.55f, 0f, -3.45f), new Vector3(1.55f, 0f, -3.45f), new Vector3(-1.7f, 0f, -2.65f), new Vector3(1.7f, 0f, -2.65f),
        };

        /// <summary>The foot of the heap, where the Bibopzis fetch junk once the lot is clean (each side's own, off the line).</summary>
        public static readonly Vector3[] HeapSpots =
        {
            new Vector3(-1.9f, 0f, -5.0f), new Vector3(1.9f, 0f, -5.0f), new Vector3(-1.2f, 0f, -4.35f), new Vector3(1.2f, 0f, -4.35f),
        };

        /// <summary>Where the junk of a tantrum lands when it hits nobody: around the funnel and the belt (D4).</summary>
        public static readonly Vector3[] LandingSpots =
        {
            new Vector3(-1.6f, 0f, -3.6f), new Vector3(1.7f, 0f, -3.3f), new Vector3(-2.1f, 0f, -1.6f), new Vector3(2.0f, 0f, -1.2f),
            new Vector3(-1.7f, 0f, 0.2f), new Vector3(1.8f, 0f, 0.6f), new Vector3(-2.4f, 0f, -2.6f), new Vector3(2.5f, 0f, -2.4f),
            new Vector3(-0.9f, 0f, -3.95f), new Vector3(1.0f, 0f, -4.0f),
        };

        /// <summary>Where the villain's fists let the junk go.</summary>
        public static readonly Vector3 ThrowFrom = new Vector3(0f, 2.4f, -5.4f);

        /// <summary>The junk that flies in a tantrum: the line's four kinds.</summary>
        public static readonly (string model, float scale)[] ThrownLooks =
        {
            ("item_bottle", 0.8f), ("item_can", 0.85f), ("item_box", 0.85f), ("item_bag", 0.8f),
        };

        /// <summary>The load a Bibopzi carries over its head.</summary>
        public const string LoadModel = "item_bag";
        public const float LoadScale = 0.9f;

        /// <summary>The lot's areas in the order they are cleaned (the line's corridor stays clear).</summary>
        public static readonly TerrainAreas.Area[] Areas =
        {
            new TerrainAreas.Area { center = new Vector3(-2.3f, 0f, 3.0f), radius = 1.0f },
            new TerrainAreas.Area { center = new Vector3(2.3f, 0f, 2.6f), radius = 1.1f },
            new TerrainAreas.Area { center = new Vector3(-2.6f, 0f, 0.3f), radius = 1.2f },
            new TerrainAreas.Area { center = new Vector3(2.7f, 0f, -0.4f), radius = 1.2f },
            new TerrainAreas.Area { center = new Vector3(-3.0f, 0f, -3.0f), radius = 1.3f },
            new TerrainAreas.Area { center = new Vector3(3.1f, 0f, -3.4f), radius = 1.3f },
        };

        /// <summary>The loose junk's looks (bottle, can, box, bag, tire, plank): how it lies, how high and its shadow.</summary>
        public static readonly (string model, Vector3 lie, float lift, float shadow)[] JunkLooks =
        {
            ("item_bottle", new Vector3(0f, 0f, 90f), 0.11f, 0.4f),
            ("item_can", new Vector3(0f, 0f, 90f), 0.12f, 0.34f),
            ("item_box", Vector3.zero, 0.02f, 0.42f),
            ("item_bag", Vector3.zero, 0.0f, 0.46f),
            ("item_tire", Vector3.zero, 0.04f, 0.62f),
            ("item_plank", Vector3.zero, 0.03f, 0.5f),
        };

        public const int JunkPerArea = 10;
        public const int JunkSeed = 4242;
        public const float LineCorridor = 1.35f;

        public const string ParticlesFolder = StageLook.Folder;

        public sealed class Built
        {
            public LineGame Game;
            public LineFlow Flow;
            public LineMachines Machines;
            public MontaoView Villain;
            public HelperCrew Crew;
            public TantrumView Tantrum;
            public TerrainAreas Areas;
            public LineAudio Audio;
        }

        /// <summary>Builds the lot's playable pieces under <paramref name="lot"/>; the HUD is bound afterwards.</summary>
        public static Built Build(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look, Cast cast)
        {
            InstancedLook disc = ShadowDisc(look);
            var built = new Built
            {
                Machines = BuildMachines(lot, meshes, look),
                Villain = BuildVillain(lot, meshes, look),
                Areas = BuildAreas(lot, meshes, look, disc),
                Flow = BuildFlow(lot, meshes, look),
                Tantrum = BuildTantrum(lot, meshes, look, disc),
            };
            built.Crew = BuildCrew(lot, cast, meshes, look, disc, built.Areas, built.Tantrum);

            var gameObject = new GameObject("Game", typeof(GameAudio), typeof(LineAudio), typeof(LineGame));
            built.Audio = gameObject.GetComponent<LineAudio>();
            StageAudio.Configure(built.Audio);
            built.Game = gameObject.GetComponent<LineGame>();
            ParticleSystem confetti = Burst("Confetti", gameObject.transform, look.Particles, true);
            ParticleSystem puff = Burst("Puff", gameObject.transform, look.Particles, false);

            var game = new SerializedObject(built.Game);
            game.FindProperty("flow").objectReferenceValue = built.Flow;
            game.FindProperty("machines").objectReferenceValue = built.Machines;
            game.FindProperty("villain").objectReferenceValue = built.Villain;
            game.FindProperty("crew").objectReferenceValue = built.Crew;
            game.FindProperty("tantrum").objectReferenceValue = built.Tantrum;
            game.FindProperty("areas").objectReferenceValue = built.Areas;
            game.FindProperty("sound").objectReferenceValue = built.Audio;
            game.FindProperty("confetti").objectReferenceValue = confetti;
            game.FindProperty("puff").objectReferenceValue = puff;
            game.FindProperty("confettiPoint").vector3Value = VillainPosition + new Vector3(0f, 2.2f, 0.6f);
            game.ApplyModifiedPropertiesWithoutUndo();
            return built;
        }

        /// <summary>A body with its ink at a placement, and its own ground shadow (projected in the world, kept level).</summary>
        private static GameObject Model(string name, Transform parent, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            Matrix4x4 world, string shadowPath)
        {
            StageModels.Model model = StageModels.Find(name);
            (Mesh body, Mesh outline) = meshes[name];
            GameObject piece = StageScene.Renderer(name, parent, body, look.Bodies[model.Finish]);
            piece.transform.SetPositionAndRotation(world.GetColumn(3), world.rotation);
            piece.transform.localScale = world.lossyScale;
            if (outline != null)
            {
                StageScene.Renderer("Outline", piece.transform, outline, look.Outlines[model.Outline]);
            }

            Mesh shadow = StageAssets.SaveMesh(PlanarShadow.Build(new[] { new PlanarShadow.Caster(body, world) }, StageLook.SunTravel,
                StageLook.ShadowHeight, name + " Shadow"), shadowPath);
            GameObject shade = StageScene.Renderer("Shadow", piece.transform, shadow, look.Shadow);
            // The shadow mesh is in world space: undo the model's placement.
            Matrix4x4 local = piece.transform.worldToLocalMatrix;
            shade.transform.localPosition = local.GetColumn(3);
            shade.transform.localRotation = local.rotation;
            shade.transform.localScale = local.lossyScale;
            return piece;
        }

        private static LineMachines BuildMachines(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look)
        {
            var root = new GameObject("Machines", typeof(LineMachines));
            root.transform.SetParent(lot, false);
            var machines = new SerializedObject(root.GetComponent<LineMachines>());
            SerializedProperty list = machines.FindProperty("machines");
            list.arraySize = LineMachines.Count;
            for (int m = 0; m < LineMachines.Count; m++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(m);
                SerializedProperty models = entry.FindPropertyRelative("models");
                SerializedProperty lifts = entry.FindPropertyRelative("lifts");
                string[] names = StageModels.MachineModels[m];
                models.arraySize = names.Length;
                lifts.arraySize = names.Length;
                Matrix4x4 world = Matrix4x4.TRS(MachinePlaces[m].position, Quaternion.Euler(0f, MachinePlaces[m].yaw, 0f), Vector3.one);
                for (int t = 0; t < names.Length; t++)
                {
                    GameObject model = Model(names[t], root.transform, meshes, look, world, $"{StageModels.MeshFolder}/{names[t]} Shadow.asset");
                    model.SetActive(t == 0);
                    models.GetArrayElementAtIndex(t).objectReferenceValue = model;
                    lifts.GetArrayElementAtIndex(t).floatValue = MachineLifts[m][t];
                }
            }

            machines.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<LineMachines>();
        }

        private static MontaoView BuildVillain(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look)
        {
            var root = new GameObject("Montao", typeof(MontaoView));
            root.transform.SetParent(lot, false);
            root.transform.localPosition = VillainPosition;
            root.transform.localScale = Vector3.one * VillainScale;
            var villain = new SerializedObject(root.GetComponent<MontaoView>());
            SerializedProperty moods = villain.FindProperty("moods");
            moods.arraySize = StageModels.VillainModels.Length;
            Matrix4x4 world = Matrix4x4.TRS(VillainPosition, Quaternion.identity, Vector3.one * VillainScale);
            for (int i = 0; i < StageModels.VillainModels.Length; i++)
            {
                string name = StageModels.VillainModels[i];
                GameObject mood = Model(name, root.transform, meshes, look, world, $"{StageModels.MeshFolder}/{name} Shadow.asset");
                mood.SetActive(i == 0);
                moods.GetArrayElementAtIndex(i).objectReferenceValue = mood;
            }

            villain.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<MontaoView>();
        }

        /// <summary>The crew (D4): the cast's sticker figures, their shadows, their loads and where they go.</summary>
        private static HelperCrew BuildCrew(Transform lot, Cast cast, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            InstancedLook disc, TerrainAreas areas, TantrumView tantrum)
        {
            var root = new GameObject("Crew", typeof(HelperCrew));
            root.transform.SetParent(lot, false);
            CastShape shape = cast.Shapes[0];
            var figures = new GameObject("Crew Figures", typeof(BibopziStage));
            figures.transform.SetParent(root.transform, false);
            var stage = new SerializedObject(figures.GetComponent<BibopziStage>());
            stage.FindProperty("figureMesh").objectReferenceValue = shape.MovesQuad;
            stage.FindProperty("figureMaterial").objectReferenceValue = shape.Moves;
            stage.FindProperty("extra").intValue = VisibleBibopzis; // no figure placed by hand: the crew places them all
            stage.ApplyModifiedPropertiesWithoutUndo();

            var crew = new SerializedObject(root.GetComponent<HelperCrew>());
            crew.FindProperty("stage").objectReferenceValue = figures.GetComponent<BibopziStage>();
            crew.FindProperty("figureSize").floatValue = StageScene.BibopziHeight / Mathf.Max(0.01f, shape.MovesHeight);
            crew.FindProperty("paint").colorValue = StageScene.PaintBody;
            crew.FindProperty("most").intValue = VisibleBibopzis;
            SetLook(crew.FindProperty("shadow"), disc);
            crew.FindProperty("shadowHeight").floatValue = StageLook.ShadowHeight + 0.002f;
            crew.FindProperty("shadowSize").floatValue = StageScene.BibopziShadowSize.x;
            SetLook(crew.FindProperty("load"), Look(LoadModel, LoadScale, meshes, look));
            SetPoints(crew.FindProperty("dropSpots"), DropSpots);
            SetPoints(crew.FindProperty("heapSpots"), HeapSpots);
            crew.FindProperty("feetHeight").floatValue = StageLook.ShadowHeight + 0.005f;
            crew.FindProperty("areas").objectReferenceValue = areas;
            crew.FindProperty("tantrum").objectReferenceValue = tantrum;
            crew.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<HelperCrew>();
        }

        /// <summary>Bibopzis shown at once (D4: the rest are a number on the HUD).</summary>
        public const int VisibleBibopzis = 8;

        /// <summary>The junk of the tantrums (D4): its looks, its shadows, where it leaves the fists and lands.</summary>
        private static TantrumView BuildTantrum(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            InstancedLook disc)
        {
            var root = new GameObject("Tantrum", typeof(TantrumView));
            root.transform.SetParent(lot, false);
            var tantrum = new SerializedObject(root.GetComponent<TantrumView>());
            SerializedProperty looks = tantrum.FindProperty("looks");
            looks.arraySize = ThrownLooks.Length;
            for (int i = 0; i < ThrownLooks.Length; i++)
            {
                SetLook(looks.GetArrayElementAtIndex(i), Look(ThrownLooks[i].model, ThrownLooks[i].scale, meshes, look));
            }

            SetLook(tantrum.FindProperty("shadow"), disc);
            tantrum.FindProperty("shadowHeight").floatValue = StageLook.ShadowHeight + 0.001f;
            tantrum.FindProperty("throwFrom").vector3Value = ThrowFrom;
            SetPoints(tantrum.FindProperty("landingSpots"), LandingSpots);
            tantrum.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<TantrumView>();
        }

        private static void SetPoints(SerializedProperty list, Vector3[] points)
        {
            list.arraySize = points.Length;
            for (int i = 0; i < points.Length; i++)
            {
                list.GetArrayElementAtIndex(i).vector3Value = points[i];
            }
        }

        /// <summary>A flat disc of radius 0.5 in the lot's shadow colour (the kit's blob shadows): an instance's scale is its width.</summary>
        private static InstancedLook ShadowDisc(StageLook.Set look)
        {
            Mesh disc = StageAssets.SaveMesh(new LowPolyMeshBuilder().AddDisc(LowPolyMeshBuilder.Place(Vector3.zero, new Vector3(0.5f, 1f, 0.35f)), 18,
                new Color32(255, 255, 255, 255)).ToMesh("Junk Shadow"), StageLook.Folder + "/Junk Shadow.asset");
            return new InstancedLook { body = disc, bodyMaterial = look.InstancedShadow, scale = 1f };
        }

        private static InstancedLook Look(string model, float scale, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look)
        {
            StageModels.Model data = StageModels.Find(model);
            (Mesh body, Mesh outline) = meshes[model];
            return new InstancedLook
            {
                body = body,
                bodyMaterial = look.InstancedBodies[data.Finish],
                outline = outline,
                outlineMaterial = outline != null ? look.InstancedOutlines[data.Outline] : null,
                scale = scale,
            };
        }

        private static void SetLook(SerializedProperty property, InstancedLook value)
        {
            property.FindPropertyRelative("body").objectReferenceValue = value.body;
            property.FindPropertyRelative("bodyMaterial").objectReferenceValue = value.bodyMaterial;
            property.FindPropertyRelative("outline").objectReferenceValue = value.outline;
            property.FindPropertyRelative("outlineMaterial").objectReferenceValue = value.outlineMaterial;
            property.FindPropertyRelative("scale").floatValue = value.scale;
        }

        private static LineFlow BuildFlow(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look)
        {
            var root = new GameObject("Line", typeof(LineFlow));
            root.transform.SetParent(lot, false);
            var flow = new SerializedObject(root.GetComponent<LineFlow>());
            SerializedProperty segments = flow.FindProperty("segments");
            SerializedProperty machines = flow.FindProperty("segmentMachine");
            segments.arraySize = Path.Length;
            machines.arraySize = Path.Length;
            for (int i = 0; i < Path.Length; i++)
            {
                SerializedProperty segment = segments.GetArrayElementAtIndex(i);
                ItemSegment data = Path[i].segment;
                segment.FindPropertyRelative("Kind").enumValueIndex = (int)data.Kind;
                segment.FindPropertyRelative("Start").vector3Value = data.Start;
                segment.FindPropertyRelative("End").vector3Value = data.End;
                segment.FindPropertyRelative("Speed").floatValue = data.Speed;
                segment.FindPropertyRelative("Multiplier").doubleValue = data.Multiplier;
                machines.GetArrayElementAtIndex(i).intValue = Path[i].machine;
            }

            SerializedProperty looks = flow.FindProperty("looks");
            looks.arraySize = FlowLooks.Length;
            for (int i = 0; i < FlowLooks.Length; i++)
            {
                SetLook(looks.GetArrayElementAtIndex(i), Look(FlowLooks[i].model, FlowLooks[i].scale, meshes, look));
            }

            flow.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<LineFlow>();
        }

        /// <summary>The loose junk of every area: <see cref="JunkPerArea"/> pieces each, from a fixed seed, off the line's corridor.</summary>
        public static List<TerrainAreas.Piece> Junk()
        {
            var random = new System.Random(JunkSeed);
            var pieces = new List<TerrainAreas.Piece>();
            for (int area = 0; area < Areas.Length; area++)
            {
                TerrainAreas.Area at = Areas[area];
                var orders = new List<float>();
                for (int j = 0; j < JunkPerArea; j++)
                {
                    orders.Add((j + 0.5f) / JunkPerArea);
                }

                for (int j = 0; j < JunkPerArea; j++)
                {
                    int lookIndex = (j + area) % JunkLooks.Length;
                    Vector3 place = Vector3.zero;
                    for (int tries = 0; tries < 20; tries++)
                    {
                        double angle = random.NextDouble() * Math.PI * 2d;
                        double reach = Math.Sqrt(random.NextDouble()) * at.radius;
                        place = at.center + new Vector3((float)(Math.Cos(angle) * reach), 0f, (float)(Math.Sin(angle) * reach));
                        if (Mathf.Abs(place.x) > LineCorridor)
                        {
                            break;
                        }
                    }

                    int pick = random.Next(orders.Count);
                    float order = orders[pick];
                    orders.RemoveAt(pick);
                    float scale = 1f + (float)random.NextDouble() * 0.4f;
                    (string _, Vector3 lie, float lift, float shadow) = JunkLooks[lookIndex];
                    float yaw = (float)random.NextDouble() * 360f;
                    pieces.Add(new TerrainAreas.Piece
                    {
                        look = lookIndex,
                        area = area,
                        order = order,
                        position = new Vector3(place.x, 0.05f + lift * scale, place.z),
                        rotation = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(lie),
                        scale = scale,
                        shadow = shadow,
                    });
                }
            }

            return pieces;
        }

        private static TerrainAreas BuildAreas(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            InstancedLook disc)
        {
            var root = new GameObject("Areas", typeof(TerrainAreas));
            root.transform.SetParent(lot, false);
            var areas = new SerializedObject(root.GetComponent<TerrainAreas>());
            SerializedProperty areaList = areas.FindProperty("areas");
            areaList.arraySize = Areas.Length;
            for (int i = 0; i < Areas.Length; i++)
            {
                areaList.GetArrayElementAtIndex(i).FindPropertyRelative("center").vector3Value = Areas[i].center;
                areaList.GetArrayElementAtIndex(i).FindPropertyRelative("radius").floatValue = Areas[i].radius;
            }

            SerializedProperty looks = areas.FindProperty("looks");
            looks.arraySize = JunkLooks.Length;
            for (int i = 0; i < JunkLooks.Length; i++)
            {
                SetLook(looks.GetArrayElementAtIndex(i), Look(JunkLooks[i].model, 1f, meshes, look));
            }

            List<TerrainAreas.Piece> junk = Junk();
            SerializedProperty pieces = areas.FindProperty("pieces");
            pieces.arraySize = junk.Count;
            for (int i = 0; i < junk.Count; i++)
            {
                SerializedProperty piece = pieces.GetArrayElementAtIndex(i);
                piece.FindPropertyRelative("look").intValue = junk[i].look;
                piece.FindPropertyRelative("area").intValue = junk[i].area;
                piece.FindPropertyRelative("order").floatValue = junk[i].order;
                piece.FindPropertyRelative("position").vector3Value = junk[i].position;
                piece.FindPropertyRelative("rotation").quaternionValue = junk[i].rotation;
                piece.FindPropertyRelative("scale").floatValue = junk[i].scale;
                piece.FindPropertyRelative("shadow").floatValue = junk[i].shadow;
            }

            // A piece's shadow value is its width in metres (the kit's blob shadows, flat on the ground).
            SetLook(areas.FindProperty("shadow"), disc);
            areas.FindProperty("shadowHeight").floatValue = StageLook.ShadowHeight + 0.001f;
            areas.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<TerrainAreas>();
        }

        /// <summary>
        /// A burst emitted by code (never playing on its own): bevelled chips of confetti in the sheet's colours, or round
        /// puffs of dust; lit, falling, fading. Meshes from the kit's low-poly builder.
        /// </summary>
        private static ParticleSystem Burst(string name, Transform parent, Material material, bool confetti)
        {
            var holder = new GameObject(name, typeof(ParticleSystem));
            holder.transform.SetParent(parent, false);
            var particles = holder.GetComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ParticleSystem.MainModule main = particles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 1f;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = confetti ? 200 : 96;
            main.startLifetime = confetti ? new ParticleSystem.MinMaxCurve(1.6f, 2.4f) : new ParticleSystem.MinMaxCurve(0.45f, 0.7f);
            main.startSpeed = confetti ? new ParticleSystem.MinMaxCurve(4f, 8f) : new ParticleSystem.MinMaxCurve(0.8f, 1.8f);
            main.startSize = confetti ? new ParticleSystem.MinMaxCurve(0.9f, 1.4f) : new ParticleSystem.MinMaxCurve(0.6f, 1.1f);
            main.startRotation3D = confetti;
            main.gravityModifier = confetti ? 0.9f : -0.05f;
            main.startColor = Palette(confetti);
            ParticleSystem.EmissionModule emission = particles.emission;
            emission.enabled = false;
            ParticleSystem.ShapeModule shape = particles.shape;
            shape.enabled = true;
            shape.shapeType = confetti ? ParticleSystemShapeType.Cone : ParticleSystemShapeType.Sphere;
            shape.angle = 35f;
            shape.radius = confetti ? 0.6f : 0.15f;
            shape.rotation = confetti ? new Vector3(-90f, 0f, 0f) : Vector3.zero;
            ParticleSystem.RotationOverLifetimeModule spin = particles.rotationOverLifetime;
            spin.enabled = confetti;
            spin.separateAxes = true;
            spin.x = new ParticleSystem.MinMaxCurve(-6f, 6f);
            spin.y = new ParticleSystem.MinMaxCurve(-6f, 6f);
            spin.z = new ParticleSystem.MinMaxCurve(-6f, 6f);
            ParticleSystem.SizeOverLifetimeModule size = particles.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, confetti ? AnimationCurve.Linear(0f, 1f, 1f, 0.6f) : AnimationCurve.EaseInOut(0f, 0.5f, 1f, 1.4f));
            ParticleSystem.ColorOverLifetimeModule fade = particles.colorOverLifetime;
            fade.enabled = true;
            var alpha = new Gradient();
            alpha.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, confetti ? 0.75f : 0.3f), new GradientAlphaKey(0f, 1f) });
            fade.color = alpha;

            var renderer = holder.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = StageAssets.SaveMesh(ParticleMesh(confetti), $"{ParticlesFolder}/{name} Particle.asset");
            renderer.sharedMaterial = material;
            renderer.alignment = ParticleSystemRenderSpace.World;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return particles;
        }

        private static Mesh ParticleMesh(bool confetti)
        {
            var white = new Color32(255, 255, 255, 255);
            var builder = new LowPolyMeshBuilder();
            return confetti
                ? builder.AddBox(LowPolyMeshBuilder.Place(Vector3.zero, new Vector3(0.13f, 0.025f, 0.08f)), white).ToMesh("Confetti")
                : builder.AddIcosahedron(LowPolyMeshBuilder.Place(Vector3.zero, new Vector3(0.22f, 0.2f, 0.22f)), white, 1).ToMesh("Puff");
        }

        // The sheet's colours (D1): the Bibopzi paints, the cone, the park's green; the puffs in the lot's dust.
        private static ParticleSystem.MinMaxGradient Palette(bool confetti)
        {
            Color[] colors = confetti
                ? new[] { StageScene.PaintBody, StageScene.PaintParts, new Color(0.24f, 0.75f, 0.42f), new Color(1f, 0.83f, 0.35f),
                    new Color(0.97f, 0.95f, 0.92f), new Color(0.37f, 0.72f, 0.88f) }
                : new[] { new Color(0.91f, 0.81f, 0.64f), new Color(0.85f, 0.75f, 0.6f), new Color(0.96f, 0.9f, 0.78f) };
            var keys = new GradientColorKey[Mathf.Min(8, colors.Length)];
            for (int i = 0; i < keys.Length; i++)
            {
                keys[i] = new GradientColorKey(colors[i], keys.Length == 1 ? 0f : (float)i / (keys.Length - 1));
            }

            var gradient = new Gradient { mode = GradientMode.Fixed };
            gradient.SetKeys(keys, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return new ParticleSystem.MinMaxGradient(gradient) { mode = ParticleSystemGradientMode.RandomColor };
        }
    }
}
