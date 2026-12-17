using System;
using System.Collections.Generic;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioCast;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Ads;
using JungleDegree.StudioKit.Core;
using JungleDegree.StudioKit.ItemFlow;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The playable lot (IR.4) over the stage of IR.3, built into the same scene as data: the line's machines in their four
    /// models (body, ink and shadow each, one shown), the villain in its three moods, the crew of Bibopzis that carry the
    /// junk to the funnel and throw it in, the junk the villain throws in a tantrum (D4, IR.4c), the truck that takes the
    /// bales (D5, IR.4d), the lot's areas with their loose junk, the line's path for the kit's item flow, the bursts, the
    /// sounds and the <see cref="LineGame"/> that drives them. Every number of the layout is here, in Unity metres on the
    /// lot of <see cref="StageScene"/>.
    /// </summary>
    public static class PlayScene
    {
        // The layout of D5 (IR.4d): the line lies across the bottom of the lot in two rows joined by a U, the field of junk in
        // the middle, the villain at the top. Unity metres; the camera looks at the lot from +z turned 180 degrees about y,
        // so a bigger z is lower on the screen and the screen's right is -x (ScreenRight).

        /// <summary>Unity's x towards the screen's right.</summary>
        public const float ScreenRight = -1f;

        /// <summary>The machines at this size of the sheet's models, so the last ones ("bigger and doubled", level 50) fit the
        /// width of the screen side by side (the U belt and the truck are modelled at this size already).</summary>
        public const float LineScale = 0.8f;

        /// <summary>The line's two rows: funnel → belt → crusher → the U on top; the press, the bales and the truck below.</summary>
        public const float UpperRow = 1.15f;
        public const float CurveRadius = 0.85f;
        public const float LowerRow = UpperRow + 2f * CurveRadius;

        /// <summary>Where each machine stands (funnel, belt, crusher, left to right) and its yaw (their fronts face the camera).</summary>
        public static readonly (Vector3 position, float yaw)[] MachinePlaces =
        {
            (new Vector3(1.9f, 0f, UpperRow), 0f),
            (new Vector3(0.5f, 0f, UpperRow), 0f),
            (new Vector3(-0.94f, 0f, UpperRow), 0f),
            (new Vector3(0.5f, 0f, UpperRow), 0f), // the Praia's washer straddles the straight belt at its middle (IR.5b)
            (new Vector3(0.5f, 0f, UpperRow), 0f), // the Ferro-velho's magnet, in the same place on its own line (IR.5c)
        };

        /// <summary>Where the U belt starts (beside the crusher): it is a part of the belt's model of the same tier.</summary>
        public static readonly Vector3 CurveStart = new Vector3(-1.3f, 0f, UpperRow);

        /// <summary>stage_models.py's U belt: its straight start, its flat stretch back and how high it lifts the junk.</summary>
        public const float CurveIn = 0.55f;
        public const float CurveOut = 1.15f;
        public const float CurveFlat = 0.25f;
        public const float CurveEndHeight = 1.08f;

        /// <summary>
        /// How much higher each model carries the junk than the first (the sheet scales a model by 1, 1.15, 1.32 and 1.5), at
        /// the line's scale: the funnel's mouth (its top), the belts' surface (0.39 m on the first model) and half the
        /// crusher's growth (its chute).
        /// </summary>
        public static readonly float[][] MachineLifts =
        {
            new[] { 0f, 0.2f, 0.552f, 0.792f },
            new[] { 0f, 0.059f, 0.126f, 0.196f },
            new[] { 0f, 0.052f, 0.208f, 0.4f },
            new[] { 0f, 0f, 0f, 0f }, // the washer: the junk passes under it on the belt
            new[] { 0f, 0f, 0f, 0f }, // the magnet: the same
            new[] { 0f, 0f, 0f, 0f }, // the press (D22): every model presses over the same floor
        };

        /// <summary>The villain at the top of the lot. Its moods are drawn at this scale (until IR.4c they were scaled twice,
        /// 1.05 × 1.05: this keeps the size the player saw).</summary>
        public static readonly Vector3 VillainPosition = new Vector3(0f, 0f, -6.2f - FieldBack);
        public const float VillainScale = 1.1f;

        /// <summary>
        /// How far the field's back (the villain, the fence, the heap, the far areas) moved away from the line in IR.4e (D6,
        /// decision T17), so the Bibopzis' field is ~50% deeper. The ground and the fence of stage_models.py
        /// (<c>FIELD_BACK</c>) carry the same number.
        /// </summary>
        public const float FieldBack = 2.5f;

        /// <summary>The villain's top over the ground (the framing keeps it under the tantrum's banner).</summary>
        public const float VillainHeight = 2.4f;
        public static Vector3 VillainTop => VillainPosition + new Vector3(0f, VillainHeight, 0f);

        /// <summary>The line's lowest edge on the screen: the ground under the bale pile and the truck, nearest the camera
        /// (the framing sets it on the HUD's top).</summary>
        public static readonly Vector3 LineBottom = new Vector3(0f, 0f, LowerRow + 0.5f);

        /// <summary>The press and where the bales slide to the truck, on the lower row.</summary>
        public static readonly Vector3 PressPlace = new Vector3(-0.45f, 0f, LowerRow);

        /// <summary>Where the bales slide to from the press: the back of the parked truck (declared before the path, which uses it).</summary>
        public static readonly Vector3 TruckRamp = new Vector3(0.6f, 0.02f, LowerRow + 0.05f);

        /// <summary>Path speeds of the junk on the straight belt and round the U (the crushed blocks go faster: spaced out); the
        /// belts' cleats run at the same speeds.</summary>
        public const float StraightSpeed = 0.75f;
        public const float RoundSpeed = 1.1f;

        /// <summary>
        /// The press (IR.4f): a block comes in at <see cref="PressIn"/> over the press's floor, under the plate at rest, and is
        /// pressed down to <see cref="PressFloor"/>; the plate's middle rests at <see cref="PlateRest"/> (stage_models.py's
        /// PRESS_PLATE_REST at the line's scale) and lies <see cref="PlateOverBlock"/> over the block's base (the crushed
        /// block's height and half the plate's), never lower than <see cref="PlateLowest"/>.
        /// </summary>
        public const float PressIn = 0.58f;
        public const float PressFloor = 0.2f;
        public const float PlateRest = 0.95f * LineScale;
        public const float PlateOverBlock = 0.46f * 0.3f + 0.035f * LineScale;
        public const float PlateLowest = PressFloor + PlateOverBlock - 0.01f;

        /// <summary>Degrees the press's screw turns for a metre of the plate's stroke (two turns down, two up).</summary>
        public const float ScrewTurn = 720f / (PlateRest - PlateLowest);

        /// <summary>The sheet's sizes of the four models (stage_models.py TIER_K).</summary>
        public static readonly float[] TierK = { 1f, 1.15f, 1.32f, 1.5f };

        /// <summary>
        /// The line's path (tier-0 heights), with the machine that lifts each segment: thrown into the funnel's mouth by the
        /// Bibopzis (D5), out of its chute onto the belt, through the crusher (a station), round the U and up over the press,
        /// into the press (a station) and out to the truck.
        /// </summary>
        public static readonly (ItemSegment segment, int machine)[] Path = BuildPath();

        private static (ItemSegment, int)[] BuildPath()
        {
            const float Funnel = 1.9f;
            const float OnBelt = 0.405f; // the junk lying on a belt of the first model
            var path = new List<(ItemSegment, int)>
            {
                (new ItemSegment(ItemSegmentKind.Fall, new Vector3(Funnel, 1.3f, UpperRow), new Vector3(Funnel, 0.95f, UpperRow), 3f), 0),
                (new ItemSegment(ItemSegmentKind.Fall, new Vector3(Funnel, 0.95f, UpperRow), new Vector3(1.15f, OnBelt + 0.02f, UpperRow), 2.5f), 0),
                (new ItemSegment(ItemSegmentKind.Conveyor, new Vector3(1.1f, OnBelt, UpperRow), new Vector3(-0.65f, OnBelt, UpperRow), StraightSpeed), 1),
                (new ItemSegment(ItemSegmentKind.Station, new Vector3(-0.7f, 0.42f, UpperRow), new Vector3(-1.23f, 0.36f, UpperRow), 0.8f, 1d), 2),
                (new ItemSegment(ItemSegmentKind.Conveyor, new Vector3(CurveStart.x, OnBelt, UpperRow),
                    new Vector3(CurveStart.x + ScreenRight * CurveIn, OnBelt, UpperRow), RoundSpeed), 1),
            };

            // The half turn in chords, then the flat stretch back and the climb over the press.
            const int Chords = 12;
            float centre = CurveStart.x + ScreenRight * CurveIn;
            Vector3 last = new Vector3(centre, OnBelt, UpperRow);
            for (int i = 1; i <= Chords; i++)
            {
                float angle = Mathf.PI * i / Chords;
                var next = new Vector3(centre + ScreenRight * CurveRadius * Mathf.Sin(angle), OnBelt, UpperRow + CurveRadius - CurveRadius * Mathf.Cos(angle));
                path.Add((new ItemSegment(ItemSegmentKind.Conveyor, last, next, RoundSpeed), 1));
                last = next;
            }

            var flat = new Vector3(centre - ScreenRight * CurveFlat, OnBelt, LowerRow);
            var top = new Vector3(centre - ScreenRight * CurveOut, CurveEndHeight + 0.02f, LowerRow);
            path.Add((new ItemSegment(ItemSegmentKind.Conveyor, last, flat, RoundSpeed), 1));
            path.Add((new ItemSegment(ItemSegmentKind.Conveyor, flat, top, RoundSpeed), 1));
            path.Add((new ItemSegment(ItemSegmentKind.Fall, top, PressPlace + new Vector3(-0.05f, PressIn + 0.02f, 0f), 3f), -1));
            path.Add((new ItemSegment(ItemSegmentKind.Station, PressPlace + new Vector3(0f, PressIn, 0f), PressPlace + new Vector3(0f, PressFloor, 0f), 0.55f, 1d), -1));
            path.Add((new ItemSegment(ItemSegmentKind.Conveyor, PressPlace + new Vector3(0.32f, 0.02f, 0.05f), TruckRamp, 0.6f), -1));
            return path.ToArray();
        }

        /// <summary>The line's looks: the four kinds of junk, the crushed block (a small bale) and the bale, with their sizes.</summary>
        public static readonly (string model, float scale)[] FlowLooks =
        {
            ("item_bottle", 0.62f), ("item_can", 0.66f), ("item_box", 0.66f), ("item_bag", 0.62f), ("bale", 0.3f), ("bale", 0.68f),
        };

        /// <summary>The truck (D5, only a look): its row, where it parks, where it comes from, and the bales on its bed (in
        /// its own frame: three along, two across, two high) and on the table while it is away.</summary>
        public const float TruckRow = LowerRow + 0.1f;
        public const float TruckParked = 1.75f;
        public const float TruckAway = 7.2f;
        public const float BaleOnTruck = 0.7f;

        /// <summary>The truck's moving object, its models under it.</summary>
        public const string TruckBodyName = "Truck body";

        /// <summary>The model's cab faces its -x: turned to face the screen's left, it backs in towards the press.</summary>
        public const float TruckYaw = 180f;

        public static readonly Vector3[] BedSlots = Bed();

        /// <summary>
        /// The line shows at most this many items a second (IR.4f): above it each item stands for several real ones (the
        /// economy counts them all), so the belt never crowds (at the belt's slowest a gap of about two items between two)
        /// and the truck carries the bales away as fast as they come (<see cref="TruckDriveSeconds"/>).
        /// </summary>
        public const float ScreenItemsPerSecond = 2f;

        /// <summary>
        /// Seconds the truck takes to back in or drive off, and a bale's hop: quick enough that, with the bed two high, the
        /// table never fills at <see cref="ScreenItemsPerSecond"/> bales a second (IR.4f: nothing vanishes; test).
        /// </summary>
        public const float TruckDriveSeconds = 1.2f;
        public const float BaleHopSeconds = 0.2f;

        // Three along, two across, the bottom layer first; the second on top of it.
        private static Vector3[] Bed()
        {
            float[] along = { 0.79f, 0.42f, 0.05f };
            var slots = new Vector3[12];
            for (int i = 0; i < slots.Length; i++)
            {
                int layer = i / 6;
                slots[i] = new Vector3(along[i % 6 / 2], 0.47f + layer * (BaleHeight + 0.01f), i % 2 == 0 ? -0.2f : 0.2f);
            }

            return slots;
        }

        /// <summary>
        /// The bale table (IR.4f) in the corner between the press and the parked truck, behind the end of the line (so no lower
        /// than the truck's wheels, T17): the middle of its top over <see cref="TablePlace"/>, at <see cref="TableTop"/>
        /// (stage_models.py's TABLE_TOP); the bales wait on it two by two by two, the bottom layer first.
        /// </summary>
        public static readonly Vector3 TablePlace = new Vector3(0.3f, 0f, LowerRow - 0.67f);
        public const float TableTop = 0.2f;
        public const float TablePitch = 0.19f;
        public const float BaleHeight = 0.46f * BaleOnTruck;

        public static Vector3[] TableSlots()
        {
            var slots = new Vector3[8];
            for (int i = 0; i < slots.Length; i++)
            {
                int layer = i / 4;
                float x = (i % 2 == 0 ? -1f : 1f) * TablePitch;
                float z = (i % 4 < 2 ? 1f : -1f) * TablePitch; // the front pair first
                slots[i] = TablePlace + new Vector3(x, TableTop + 0.005f + layer * (BaleHeight + 0.01f), z);
            }

            return slots;
        }

        /// <summary>
        /// Beside and behind the funnel on the field's side, where the Bibopzis throw their loads in: one per Bibopzi shown
        /// (no two stand on one spot), clear of the funnel's widest model and out of its way to the camera, the nearest first.
        /// </summary>
        public static readonly Vector3[] DropSpots =
        {
            new Vector3(1.0f, 0f, 0.45f), new Vector3(2.8f, 0f, 0.5f), new Vector3(0.75f, 0f, -0.05f), new Vector3(3.0f, 0f, 0f),
            new Vector3(1.3f, 0f, -0.35f), new Vector3(2.5f, 0f, -0.35f), new Vector3(0.4f, 0f, 0.35f), new Vector3(1.9f, 0f, -0.6f),
        };

        /// <summary>
        /// Where the Bibopzis play once the lot is clean (IR.32, D44): four points of the stroll (two per pair of walkers), two
        /// places beside the park's benches, and the two sides of the ball toss, all on the field in front of the line.
        /// </summary>
        public static readonly Vector3[] PlaySpots =
        {
            new Vector3(-2.8f, 0f, -3.0f), new Vector3(1.6f, 0f, -2.6f), new Vector3(2.6f, 0f, -4.6f), new Vector3(-1.2f, 0f, -4.0f),
            BenchSeat(0), BenchSeat(1),
            new Vector3(0.9f, 0f, -3.4f), new Vector3(2.3f, 0f, -3.4f),
        };

        /// <summary>
        /// How far from a bench's middle the crew stands by it (IR.33, D45). The figures are camera-facing stickers of one depth,
        /// so one placed on or behind the bench is cut by its backrest or seat and one in front of it stands on the lawn; there
        /// is no seated pose in the kit. So the spot is just beside the bench's end (half its width, 0.55, plus half a figure),
        /// level with it, and the figure is seen whole, next to the bench and never across it.
        /// </summary>
        public const float BesideBench = 0.95f;

        // The spot beside the park's bench number n (the nth bench of the revival's pieces, nearest first), level with its seat.
        private static Vector3 BenchSeat(int n)
        {
            Vector3 bench = LotRevival.BenchPlace(n) ?? throw new InvalidOperationException("The revival has fewer benches than the crew's spots.");
            return new Vector3(bench.x + BesideBench, 0f, bench.z + 0.1f);
        }

        /// <summary>The foot of the heap, where the Bibopzis fetch junk once the lot is clean.</summary>
        public static readonly Vector3[] HeapSpots =
        {
            new Vector3(-1.4f, 0f, -4.5f - FieldBack), new Vector3(1.4f, 0f, -4.5f - FieldBack),
            new Vector3(-0.7f, 0f, -4.1f - FieldBack), new Vector3(0.7f, 0f, -4.1f - FieldBack),
        };

        /// <summary>Where the junk of a tantrum lands when it hits nobody: on the field only (D5: the machines are out of reach).</summary>
        public static readonly Vector3[] LandingSpots =
        {
            new Vector3(1.0f, 0f, -1.2f), new Vector3(-0.5f, 0f, -0.3f), new Vector3(3.3f, 0f, -1.8f), new Vector3(-2.0f, 0f, -1.1f),
            new Vector3(0.2f, 0f, -2.4f), new Vector3(-3.2f, 0f, -2.2f), new Vector3(2.2f, 0f, -3.1f), new Vector3(-1.0f, 0f, -3.9f),
            new Vector3(0.6f, 0f, 0.0f), new Vector3(-2.4f, 0f, -3.5f), new Vector3(1.4f, 0f, -4.6f), new Vector3(-0.2f, 0f, -5.4f),
        };

        /// <summary>Where the villain's fists let the junk go.</summary>
        public static readonly Vector3 ThrowFrom = new Vector3(0f, 2.4f, -5.4f - FieldBack);

        /// <summary>The junk that flies in a tantrum: the line's four kinds.</summary>
        public static readonly (string model, float scale)[] ThrownLooks =
        {
            ("item_bottle", 0.8f), ("item_can", 0.85f), ("item_box", 0.85f), ("item_bag", 0.8f),
        };

        /// <summary>The same junk in gold (D13: what the Bibopzis dodged), in the order of <see cref="ThrownLooks"/>.</summary>
        public static string GoldModel(string model) => model + "_gold";

        /// <summary>
        /// The Bibopzis' workshop (D13): at the screen's right above the U, on the strip between the field and the line where no
        /// junk lies (<see cref="FieldEdge"/>); where a struck Bibopzi waits beside its bench (four places, shared in turn) and
        /// the bench they face.
        /// </summary>
        public static readonly Vector3 WorkshopPlace = new Vector3(-2.68f, 0f, 0.6f);
        public const float WorkshopScale = 0.72f;
        public static readonly Vector3[] WorkshopSpots =
        {
            new Vector3(-2.0f, 0f, 0.62f), new Vector3(-1.68f, 0f, 0.5f), new Vector3(-1.98f, 0f, 0.36f), new Vector3(-1.62f, 0f, 0.72f),
        };

        public static readonly Vector3 WorkshopBench = WorkshopPlace + new Vector3(0f, 0.45f, 0f);

        /// <summary>The villain's flower bed in the park (D14): an island in the pond that comes where it stood.</summary>
        public static readonly Vector3 BedPlace = LotRevival.PondPlace + new Vector3(0f, 0.04f, -0.1f);
        public const float BedScale = 1.2f;

        /// <summary>The load a Bibopzi throws into the funnel: the carry clip's cardboard box (and over the shoulders when
        /// the sheet's own hides behind the body).</summary>
        public const string LoadModel = "item_box";
        public const float LoadScale = 0.9f;

        /// <summary>The field's edge towards the line: no junk lies below it (the line's rows are there).</summary>
        public const float FieldEdge = 0.3f;

        /// <summary>The lot's areas in the order they are cleaned, all on the field, the nearest the funnel first (IR.4e: 8, each
        /// with its trip in <c>LineTuning</c>'s table, checked against this layout by the tests).</summary>
        public static readonly TerrainAreas.Area[] Areas =
        {
            new TerrainAreas.Area { center = new Vector3(0.3f, 0f, -0.5f), radius = 0.9f },
            new TerrainAreas.Area { center = new Vector3(2.0f, 0f, -1.9f), radius = 0.95f },
            new TerrainAreas.Area { center = new Vector3(-0.9f, 0f, -2.2f), radius = 1.0f },
            new TerrainAreas.Area { center = new Vector3(3.0f, 0f, -3.5f), radius = 0.95f },
            new TerrainAreas.Area { center = new Vector3(-2.3f, 0f, -0.4f), radius = 1.0f },
            new TerrainAreas.Area { center = new Vector3(0.9f, 0f, -4.6f), radius = 1.0f },
            new TerrainAreas.Area { center = new Vector3(-2.9f, 0f, -3.3f), radius = 1.0f },
            new TerrainAreas.Area { center = new Vector3(-1.5f, 0f, -5.5f), radius = 1.0f },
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

        /// <summary>The heap of junk (IR.13): its pieces, seed, ground centre, half-axes (x, z), height, how the depth is spread (more near the surface) and height noise (metres).</summary>
        public const int PilePieces = 960;
        public const int JunkSeed = 4242;
        public static readonly Vector3 PileCenter = new Vector3(0.2f, 0f, -3.0f);
        public static readonly Vector2 PileRadius = new Vector2(3.3f, 2.7f);
        public const float PileHeight = 1.8f;
        public const float PileDepthBias = 1.6f;
        public const float PileNoise = 0.3f;

        /// <summary>Which junk look (index into <see cref="JunkLooks"/>) each draw of the heap picks: more bottles, cans and bags than tires.</summary>
        private static readonly int[] PileMix = { 0, 0, 0, 1, 1, 1, 2, 2, 2, 3, 3, 3, 4, 5, 5 };

        public const string ParticlesFolder = StageLook.Folder;

        public sealed class Built
        {
            public LineGame Game;
            public LineFlow Flow;
            public LineMachines Machines;
            public MontaoView[] Villains;
            public HelperCrew Crew;
            public TantrumView Tantrum;
            public BuriedView Buried;
            public TerrainAreas Areas;
            public TerrainRevival[] Revivals;
            public WorldScenery Scenery;
            public LineAudio Audio;
            public TruckView Truck;
            public FindView Finds;
        }

        /// <summary>Builds the lot's playable pieces under <paramref name="lot"/>; the HUD is bound afterwards.</summary>
        public static Built Build(Transform lot, Transform[] worldRoots, Renderer[][] worldInk, Dictionary<string, (Mesh body, Mesh outline)> meshes,
            StageLook.Set look, Cast cast, ToonVinylLookApplier lightApplier, ToonPaletteApplier paletteApplier)
        {
            InstancedLook disc = ShadowDisc(look);
            LotWorld[] worlds = LotWorlds.All;
            var worldMachines = new (GameObject[] models, Transform[] spinners)[worlds.Length];
            var built = new Built
            {
                Machines = BuildMachines(lot, worldRoots, worldMachines, meshes, look),
                Villains = new MontaoView[worlds.Length],
                Revivals = new TerrainRevival[worlds.Length],
                Areas = BuildAreas(lot, meshes, look, disc),
                Flow = BuildFlow(lot, meshes, look),
                Tantrum = BuildTantrum(lot, meshes, look, disc),
                Truck = BuildTruck(lot, meshes, look),
            };
            var sweeps = new (Transform sweep, Transform[] rollers, float[] radii)[worlds.Length];
            for (int w = 0; w < worlds.Length; w++)
            {
                built.Villains[w] = BuildVillain(worldRoots[w], meshes, look, worlds[w]);
                built.Revivals[w] = LotRevival.Build(worldRoots[w], meshes, look, model => Look(model, 1f, meshes, look), worlds[w], look.Palettes[w]);
                sweeps[w] = BuildSweep(worldRoots[w], worlds[w], meshes, look);
            }

            built.Scenery = BuildScenery(lot, worldRoots, built, look, lightApplier, paletteApplier, worldInk, worldMachines, sweeps);
            built.Crew = BuildCrew(lot, cast, meshes, look, disc, built.Areas, built.Tantrum);
            built.Buried = BuildBuried(lot, meshes, look, built.Machines);
            built.Finds = BuildFinds(lot, meshes, look, disc, built.Areas);

            var gameObject = new GameObject("Game", typeof(GameAudio), typeof(LineAudio), typeof(RewardedAdService), typeof(LineGame));
            built.Audio = gameObject.GetComponent<LineAudio>();
            StageAudio.Configure(built.Audio);
            built.Game = gameObject.GetComponent<LineGame>();
            ParticleSystem confetti = Burst("Confetti", gameObject.transform, look.Particles, true);
            ParticleSystem puff = Burst("Puff", gameObject.transform, look.Particles, false);
            var crewWiring = new SerializedObject(built.Crew);
            crewWiring.FindProperty("sparks").objectReferenceValue = puff; // the workshop's sparks: the puff, tinted (D13)
            crewWiring.ApplyModifiedPropertiesWithoutUndo();
            var findWiring = new SerializedObject(built.Finds);
            findWiring.FindProperty("sparks").objectReferenceValue = puff; // the find's shine: the puff, small and warm (D19)
            findWiring.ApplyModifiedPropertiesWithoutUndo();

            var game = new SerializedObject(built.Game);
            game.FindProperty("flow").objectReferenceValue = built.Flow;
            game.FindProperty("machines").objectReferenceValue = built.Machines;
            game.FindProperty("scenery").objectReferenceValue = built.Scenery;
            game.FindProperty("crew").objectReferenceValue = built.Crew;
            game.FindProperty("tantrum").objectReferenceValue = built.Tantrum;
            game.FindProperty("buried").objectReferenceValue = built.Buried;
            game.FindProperty("finds").objectReferenceValue = built.Finds;
            game.FindProperty("areas").objectReferenceValue = built.Areas;
            game.FindProperty("truck").objectReferenceValue = built.Truck;
            game.FindProperty("sound").objectReferenceValue = built.Audio;
            var rewarded = gameObject.GetComponent<RewardedAdService>();
            var adWiring = new SerializedObject(rewarded);
            adWiring.FindProperty("units").objectReferenceValue = EnsureAdUnits(); // never the kit's legacy unit (IR.6)
            adWiring.ApplyModifiedPropertiesWithoutUndo();
            game.FindProperty("ads").objectReferenceValue = rewarded;
            game.FindProperty("confetti").objectReferenceValue = confetti;
            game.FindProperty("puff").objectReferenceValue = puff;
            game.FindProperty("confettiPoint").vector3Value = VillainPosition + new Vector3(0f, 2.2f, 0.6f);
            game.FindProperty("worldsWithArt").intValue = worlds.Length; // the Praia opens after the Lixão (IR.5b)
            game.ApplyModifiedPropertiesWithoutUndo();
            return built;
        }

        /// <summary>
        /// The worlds' own scenery (D18; one world in memory at a time, IR.5c): each world's root gets its <see cref="WorldSet"/>
        /// (villain, revival, light, palette, the backdrop's ink, its music, its machine and its sweep), and the
        /// scene's <see cref="WorldScenery"/> names each world's prefab (the roots become prefabs at the end of the build,
        /// <see cref="SaveWorlds"/>) with the lot and the scene's appliers.
        /// </summary>
        private static WorldScenery BuildScenery(Transform lot, Transform[] worldRoots, Built built, StageLook.Set look,
            ToonVinylLookApplier lightApplier, ToonPaletteApplier paletteApplier, Renderer[][] worldInk,
            (GameObject[] models, Transform[] spinners)[] worldMachines, (Transform sweep, Transform[] rollers, float[] radii)[] sweeps)
        {
            var holder = new GameObject("Worlds", typeof(WorldScenery));
            holder.transform.SetParent(lot, false);
            var scenery = new SerializedObject(holder.GetComponent<WorldScenery>());
            SerializedProperty list = scenery.FindProperty("worlds");
            list.arraySize = worldRoots.Length;
            var tuning = new LineTuning();
            for (int w = 0; w < worldRoots.Length; w++)
            {
                list.GetArrayElementAtIndex(w).stringValue = worldRoots[w].name;
                var set = new SerializedObject(worldRoots[w].gameObject.AddComponent<WorldSet>());
                set.FindProperty("villain").objectReferenceValue = built.Villains[w];
                set.FindProperty("revival").objectReferenceValue = built.Revivals[w];
                set.FindProperty("light").objectReferenceValue = look.Lights[w];
                set.FindProperty("palette").objectReferenceValue = look.Palettes[w];
                SetObjects(set.FindProperty("ink"), worldInk[w]);
                set.FindProperty("music").objectReferenceValue = StageAudio.MusicOf(w);
                set.FindProperty("musicVolume").floatValue = StageAudio.WorldMusicVolume;
                set.FindProperty("machine").intValue = LineMachines.MachineOf(tuning.WorldMachineOf(w));
                SetObjects(set.FindProperty("machineModels"), worldMachines[w].models ?? new GameObject[0]);
                SetObjects(set.FindProperty("spinners"), worldMachines[w].spinners ?? new Transform[0]);
                set.FindProperty("spinAxis").vector3Value = Vector3.forward;
                set.FindProperty("sweep").objectReferenceValue = sweeps[w].sweep;
                SetObjects(set.FindProperty("rollers"), sweeps[w].rollers ?? new Transform[0]);
                SerializedProperty radii = set.FindProperty("rollerRadii");
                float[] r = sweeps[w].radii ?? new float[0];
                radii.arraySize = r.Length;
                for (int i = 0; i < r.Length; i++)
                {
                    radii.GetArrayElementAtIndex(i).floatValue = r[i];
                }

                set.ApplyModifiedPropertiesWithoutUndo();
            }

            scenery.FindProperty("parent").objectReferenceValue = lot;
            scenery.FindProperty("lightApplier").objectReferenceValue = lightApplier;
            scenery.FindProperty("paletteApplier").objectReferenceValue = paletteApplier;
            scenery.ApplyModifiedPropertiesWithoutUndo();
            return holder.GetComponent<WorldScenery>();
        }

        /// <summary>Where the worlds' prefabs are written (Resources, so the game loads one world at a time by name).</summary>
        public const string WorldsFolder = "Assets/IdleRecycling/Resources/" + WorldScenery.Folder;

        /// <summary>
        /// Turns each world's root into its prefab (<see cref="WorldsFolder"/>) and takes it out of the scene (IR.5c: one world
        /// in memory at a time). Before that, checks that nothing outside a world points into it and that nothing in a world
        /// points at another object of the scene (such a link would be lost in the prefab, or keep the world loaded).
        /// </summary>
        public static void SaveWorlds(Transform[] worldRoots)
        {
            string problem = WorldLinkProblem(worldRoots);
            if (problem != null)
            {
                throw new InvalidOperationException("worlds as prefabs: " + problem);
            }

            ProjectSetup.EnsureFolder(WorldsFolder);
            foreach (Transform root in worldRoots)
            {
                root.gameObject.SetActive(true);
                string path = WorldsFolder + "/" + root.name + ".prefab";
                PrefabUtility.SaveAsPrefabAsset(root.gameObject, path, out bool saved);
                if (!saved)
                {
                    throw new InvalidOperationException("could not save " + path);
                }

                UnityEngine.Object.DestroyImmediate(root.gameObject);
            }
        }

        /// <summary>The first link across a world's edge in the open scene (null: none).</summary>
        public static string WorldLinkProblem(Transform[] worldRoots)
        {
            foreach (GameObject top in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (Component component in top.GetComponentsInChildren<Component>(true))
                {
                    if (component == null || component is Transform)
                    {
                        continue;
                    }

                    int home = WorldOf(component.transform, worldRoots);
                    var serialized = new SerializedObject(component);
                    SerializedProperty property = serialized.GetIterator();
                    while (property.Next(true))
                    {
                        if (property.propertyType != SerializedPropertyType.ObjectReference || property.objectReferenceValue == null
                            || EditorUtility.IsPersistent(property.objectReferenceValue))
                        {
                            continue;
                        }

                        Transform target = property.objectReferenceValue is Component c ? c.transform
                            : property.objectReferenceValue is GameObject g ? g.transform : null;
                        if (target == null)
                        {
                            continue;
                        }

                        int there = WorldOf(target, worldRoots);
                        if (there >= 0 && there != home)
                        {
                            return $"{component.GetType().Name} on {component.name} ({property.propertyPath}) points into {worldRoots[there].name}";
                        }

                        if (home >= 0 && there != home)
                        {
                            return $"{component.GetType().Name} on {component.name} in {worldRoots[home].name} ({property.propertyPath}) points out of it";
                        }
                    }
                }
            }

            return null;
        }

        private static int WorldOf(Transform piece, Transform[] worldRoots)
        {
            for (int w = 0; w < worldRoots.Length; w++)
            {
                if (piece == worldRoots[w] || piece.IsChildOf(worldRoots[w]))
                {
                    return w;
                }
            }

            return -1;
        }

        private static void SetObjects(SerializedProperty list, UnityEngine.Object[] objects)
        {
            list.arraySize = objects.Length;
            for (int i = 0; i < objects.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = objects[i];
            }
        }

        /// <summary>The game's ad units (IR.6): an asset with the units empty, so every build loads Google's test units.</summary>
        public const string AdUnitsPath = "Assets/IdleRecycling/Settings/AdUnits.asset";

        /// <summary>
        /// The game's <see cref="AdUnitSettings"/>, made empty when missing. Its units are empty in the repository (rule
        /// 1: no real ID here), so the rewarded ad is Google's public test unit; only the user's store bundle carries the
        /// game's own, for that build (<see cref="StoreBuild"/>).
        /// </summary>
        public static AdUnitSettings EnsureAdUnits()
        {
            var units = AssetDatabase.LoadAssetAtPath<AdUnitSettings>(AdUnitsPath);
            if (units != null)
            {
                return units;
            }

            ProjectSetup.EnsureFolder("Assets/IdleRecycling/Settings");
            units = ScriptableObject.CreateInstance<AdUnitSettings>();
            AssetDatabase.CreateAsset(units, AdUnitsPath);
            AssetDatabase.SaveAssets();
            return units;
        }

        /// <summary>
        /// A body with its ink at a placement in <paramref name="parent"/>'s frame, and its own ground shadow (projected in
        /// the world, kept level).
        /// </summary>
        private static GameObject Model(string name, Transform parent, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            Matrix4x4 local, string shadowPath)
        {
            StageModels.Model model = StageModels.Find(name);
            (Mesh body, Mesh outline) = meshes[name];
            GameObject piece = StageScene.Renderer(name, parent, body, look.Bodies[model.Finish]);
            piece.transform.localPosition = local.GetColumn(3);
            piece.transform.localRotation = local.rotation;
            piece.transform.localScale = local.lossyScale;
            Matrix4x4 world = piece.transform.localToWorldMatrix;
            if (outline != null)
            {
                StageScene.Renderer("Outline", piece.transform, outline, look.Outlines[model.Outline]);
            }

            if (shadowPath == null)
            {
                return piece; // a moving piece: the body's shadow is enough
            }

            Mesh shadow = StageAssets.SaveMesh(PlanarShadow.Build(new[] { new PlanarShadow.Caster(body, world) }, StageLook.SunTravel,
                StageLook.ShadowHeight, name + " Shadow"), shadowPath);
            GameObject shade = StageScene.Renderer("Shadow", piece.transform, shadow, look.Shadow);
            // The shadow mesh is in world space: undo the model's placement.
            Matrix4x4 undo = piece.transform.worldToLocalMatrix;
            shade.transform.localPosition = undo.GetColumn(3);
            shade.transform.localRotation = undo.rotation;
            shade.transform.localScale = undo.lossyScale;
            return piece;
        }

        /// <summary>
        /// The line's machines: the funnel, belt and crusher in the scene; a world's own machine (the washer, the magnet) in its
        /// world's root, its models and spinners handed back in <paramref name="worldMachines"/> for the world's
        /// <see cref="WorldSet"/> (IR.5c: they load and unload with their world).
        /// </summary>
        private static LineMachines BuildMachines(Transform lot, Transform[] worldRoots, (GameObject[] models, Transform[] spinners)[] worldMachines,
            Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look)
        {
            var tuning = new LineTuning();
            var root = new GameObject("Machines", typeof(LineMachines));
            root.transform.SetParent(lot, false);
            var machines = new SerializedObject(root.GetComponent<LineMachines>());
            SerializedProperty machineList = machines.FindProperty("machines");
            machineList.arraySize = LineMachines.Count;
            var parts = new List<(Transform piece, LineMachines.Motion motion, Vector3 axis, float rate)>();
            for (int m = 0; m < LineMachines.Count; m++)
            {
                SerializedProperty entry = machineList.GetArrayElementAtIndex(m);
                SerializedProperty models = entry.FindPropertyRelative("models");
                SerializedProperty lifts = entry.FindPropertyRelative("lifts");
                bool press = m == LineMachines.Press;
                string[] names = press ? StageModels.PressModels : StageModels.MachineModels[m];
                int world = -1;
                for (int w = 0; w < worldRoots.Length && !LineMachines.OfTheLine(m); w++)
                {
                    world = LineMachines.MachineOf(tuning.WorldMachineOf(w)) == m ? w : world;
                }

                if (!LineMachines.OfTheLine(m) && world < 0)
                {
                    throw new InvalidOperationException("machine " + m + " belongs to no world with art");
                }

                Transform holder = world >= 0 ? worldRoots[world] : root.transform;
                models.arraySize = world >= 0 ? 0 : names.Length;
                lifts.arraySize = names.Length;
                if (world >= 0)
                {
                    worldMachines[world] = (new GameObject[names.Length], new Transform[names.Length]);
                }
                // A model shown is a group at the machine's place (its pop squashes it there): the sheet's model at the
                // line's scale and, for the belt, the U belt of the same tier from the crusher round to the press.
                (Vector3 position, float turn) = press ? (PressPlace, 0f) : MachinePlaces[m];
                Quaternion yaw = Quaternion.Euler(0f, turn, 0f);
                Matrix4x4 scaled = Matrix4x4.Scale(Vector3.one * LineScale);
                Matrix4x4 curve = Matrix4x4.TRS(Quaternion.Inverse(yaw) * (CurveStart - position), Quaternion.Inverse(yaw), Vector3.one);
                for (int t = 0; t < names.Length; t++)
                {
                    var group = new GameObject(names[t]);
                    group.transform.SetParent(holder, false);
                    group.transform.SetLocalPositionAndRotation(position, yaw);
                    Model(names[t], group.transform, meshes, look, scaled, $"{StageModels.MeshFolder}/{names[t]} Shadow.asset");
                    if (m == 1)
                    {
                        string bend = StageModels.CurveModels[t];
                        Model(bend, group.transform, meshes, look, curve, $"{StageModels.MeshFolder}/{bend} Shadow.asset");
                    }

                    if (press)
                    {
                        PressParts(t, group.transform, meshes, look, parts);
                    }
                    else if (m == LineMachines.Crusher)
                    {
                        CrusherParts(t, group.transform, meshes, look, parts);
                    }
                    else if (world >= 0)
                    {
                        // The world machine's spinner (the washer's brush, the magnet's drum) over the junk, the same place in
                        // every model, turning while the line runs (LineMachines.AttachWorld).
                        (string spinner, Vector3 pivot) = LotWorlds.All[world].Spinner;
                        Matrix4x4 at = Matrix4x4.TRS(pivot * LineScale, Quaternion.identity, Vector3.one * LineScale);
                        worldMachines[world].spinners[t] = Model(spinner, group.transform, meshes, look, at, null).transform;
                        worldMachines[world].models[t] = group;
                    }

                    group.SetActive(world < 0 && t == 0);
                    if (world < 0)
                    {
                        models.GetArrayElementAtIndex(t).objectReferenceValue = group;
                    }

                    lifts.GetArrayElementAtIndex(t).floatValue = MachineLifts[m][t];
                }
            }

            SerializedProperty list = machines.FindProperty("parts");
            list.arraySize = parts.Count;
            for (int i = 0; i < parts.Count; i++)
            {
                SerializedProperty part = list.GetArrayElementAtIndex(i);
                part.FindPropertyRelative("piece").objectReferenceValue = parts[i].piece;
                part.FindPropertyRelative("motion").enumValueIndex = (int)parts[i].motion;
                part.FindPropertyRelative("axis").vector3Value = parts[i].axis;
                part.FindPropertyRelative("rate").floatValue = parts[i].rate;
            }

            machines.FindProperty("plateRest").floatValue = PlateRest;
            machines.FindProperty("plateLowest").floatValue = PlateLowest;
            machines.FindProperty("plateOverBlock").floatValue = PlateOverBlock;

            List<LineMachines.Track> tracks = CleatTracks();
            SerializedProperty trackList = machines.FindProperty("tracks");
            trackList.arraySize = tracks.Count;
            for (int i = 0; i < tracks.Count; i++)
            {
                SerializedProperty track = trackList.GetArrayElementAtIndex(i);
                track.FindPropertyRelative("model").intValue = tracks[i].model;
                SetPoints(track.FindPropertyRelative("points"), tracks[i].points);
                track.FindPropertyRelative("speed").floatValue = tracks[i].speed;
                track.FindPropertyRelative("spacing").floatValue = tracks[i].spacing;
                track.FindPropertyRelative("look").intValue = tracks[i].look;
                track.FindPropertyRelative("scale").floatValue = tracks[i].scale;
            }

            SerializedProperty cleats = machines.FindProperty("cleats");
            cleats.arraySize = StageModels.CleatModels.Length;
            for (int i = 0; i < StageModels.CleatModels.Length; i++)
            {
                SetLook(cleats.GetArrayElementAtIndex(i), Look(StageModels.CleatModels[i], 1f, meshes, look));
            }

            machines.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<LineMachines>();
        }

        /// <summary>
        /// The crusher's rollers of model <paramref name="tier"/> in its group (ficha_models.crusher_rollers: one pair, two on
        /// the last model), turning towards each other, and the last model's two side gears turning at half their speed.
        /// </summary>
        private static void CrusherParts(int tier, Transform group, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            List<(Transform piece, LineMachines.Motion motion, Vector3 axis, float rate)> parts)
        {
            foreach ((Vector3 pivot, float side) in RollerPivots(tier))
            {
                Matrix4x4 at = Matrix4x4.TRS(pivot * LineScale, Quaternion.identity, Vector3.one * LineScale);
                Transform roller = Model(StageModels.RollerModels[tier], group, meshes, look, at, null).transform;
                parts.Add((roller, LineMachines.Motion.Roll, Vector3.forward, side));
            }

            if (tier != TierK.Length - 1)
            {
                return;
            }

            foreach (Vector3 pivot in GearPivots(tier))
            {
                Matrix4x4 at = Matrix4x4.TRS(pivot * LineScale, Quaternion.identity, Vector3.one * LineScale);
                parts.Add((Model(StageModels.GearModel, group, meshes, look, at, null).transform, LineMachines.Motion.Roll, Vector3.right, 0.5f));
            }
        }

        /// <summary>
        /// ficha_models.crusher_rollers in Unity's frame, at the sheet's size: each roller's middle and which way it turns (+1:
        /// its top towards -x), so the two of a pair pull the junk down between them.
        /// </summary>
        public static List<(Vector3 pivot, float turn)> RollerPivots(int tier)
        {
            float k = TierK[tier];
            float hd = 0.36f * k;
            float top = 2f * 0.32f * k + 0.08f * k;
            int pairs = tier >= 3 ? 2 : 1;
            var pivots = new List<(Vector3, float)>();
            for (int p = 0; p < pairs; p++)
            {
                float across = pairs == 1 ? 0f : (-0.5f + p) * hd * 0.8f;
                foreach (float side in new[] { -1f, 1f })
                {
                    // Blender (x, y, z) is Unity (-x, z, -y); the roller at Unity +x turns its top towards -x.
                    pivots.Add((new Vector3(-side * 0.13f * k, top - 0.02f, -across), -side));
                }
            }

            return pivots;
        }

        /// <summary>ficha_models.crusher_gears in Unity's frame, at the sheet's size.</summary>
        public static Vector3[] GearPivots(int tier)
        {
            float k = TierK[tier];
            float hw = 0.42f * k, hd = 0.36f * k, hh = 0.32f * k;
            return new[] { new Vector3(hw + 0.05f, hh + 0.08f * k, hd * 0.45f), new Vector3(hw + 0.05f, hh + 0.08f * k, -hd * 0.45f) };
        }

        /// <summary>
        /// Where the belts' cleats run, per model of the belt: along the straight belt's surface towards the crusher, and round
        /// the U belt from the crusher to the press (stage_models.py curve_path, on the model's own surface), one every
        /// sheet's spacing at the model's size (the sheet's 1.6 L / 6).
        /// </summary>
        public static List<LineMachines.Track> CleatTracks()
        {
            var tracks = new List<LineMachines.Track>();
            for (int tier = 0; tier < TierK.Length; tier++)
            {
                float k = TierK[tier];
                float scale = k * LineScale;
                float spacing = 1.6f * 0.85f / 6f * scale;
                int cleat = tier == 0 ? 0 : 1;
                float straightTop = (0.42f + 0.07f) * scale;
                float half = 0.85f * scale - 0.03f;
                float beltX = MachinePlaces[LineMachines.Belt].position.x;
                tracks.Add(new LineMachines.Track
                {
                    model = tier,
                    points = new[] { new Vector3(beltX + half, straightTop, UpperRow), new Vector3(beltX - half, straightTop, UpperRow) },
                    speed = StraightSpeed,
                    spacing = spacing,
                    look = cleat,
                    scale = scale,
                });

                float surface = (0.42f + 0.065f) * scale + 0.006f;
                var curve = new List<Vector3>();
                for (int i = 0; i < 6; i++)
                {
                    curve.Add(new Vector3(ScreenRight * CurveIn * i / 5f, surface, 0f));
                }

                for (int i = 1; i < 25; i++)
                {
                    float a = Mathf.PI * i / 24f;
                    curve.Add(new Vector3(ScreenRight * (CurveIn + CurveRadius * Mathf.Sin(a)), surface, CurveRadius - CurveRadius * Mathf.Cos(a)));
                }

                float z = 2f * CurveRadius;
                curve.Add(new Vector3(ScreenRight * (CurveIn - CurveFlat), surface, z));
                for (int i = 1; i < 7; i++)
                {
                    float f = i / 6f;
                    curve.Add(new Vector3(ScreenRight * (CurveIn - CurveFlat - (CurveOut - CurveFlat) * f), surface + (CurveEndHeight + 0.006f - surface) * f, z));
                }

                for (int i = 0; i < curve.Count; i++)
                {
                    curve[i] += CurveStart;
                }

                tracks.Add(new LineMachines.Track { model = tier, points = curve.ToArray(), speed = RoundSpeed, spacing = spacing, look = cleat, scale = scale });
            }

            return tracks;
        }

        /// <summary>The name of a world's villain object ("Montao", "Marolao": its models' prefix, capitalised).</summary>
        public static string VillainName(LotWorld world)
        {
            string prefix = world.Villain[0].Substring(0, world.Villain[0].IndexOf('_'));
            return char.ToUpperInvariant(prefix[0]) + prefix.Substring(1);
        }

        private static MontaoView BuildVillain(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look, LotWorld world)
        {
            var root = new GameObject(VillainName(world), typeof(MontaoView));
            root.transform.SetParent(lot, false);
            root.transform.localPosition = VillainPosition;
            root.transform.localScale = Vector3.one * VillainScale;
            var villain = new SerializedObject(root.GetComponent<MontaoView>());
            SerializedProperty moods = villain.FindProperty("moods");
            moods.arraySize = world.Villain.Length;
            for (int i = 0; i < world.Villain.Length; i++)
            {
                string name = world.Villain[i];
                GameObject mood = Model(name, root.transform, meshes, look, Matrix4x4.identity, $"{StageModels.MeshFolder}/{name} Shadow.asset");
                mood.SetActive(i == 0);
                moods.GetArrayElementAtIndex(i).objectReferenceValue = mood;
            }

            GameObject bed = Model(world.Bed, lot, meshes, look, Matrix4x4.TRS(BedPlace, Quaternion.identity, Vector3.one * BedScale),
                $"{StageModels.MeshFolder}/{world.Bed} Shadow.asset");
            bed.SetActive(false);
            villain.FindProperty("bed").objectReferenceValue = bed.transform;

            villain.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<MontaoView>();
        }

        private static CastShape ShapeOf(Cast cast, string hat) =>
            Array.Find(cast.Shapes, s => s.Hat.Id == hat) ?? throw new InvalidOperationException("the cast has no " + hat + " hat");

        // A cast's stage for the crew on one hat's moves sheet: no figure placed by hand, the crew places them all.
        private static BibopziStage CrewStage(string name, Transform parent, CastShape shape)
        {
            var figures = new GameObject(name, typeof(BibopziStage));
            figures.transform.SetParent(parent, false);
            var stage = new SerializedObject(figures.GetComponent<BibopziStage>());
            stage.FindProperty("figureMesh").objectReferenceValue = shape.MovesQuad;
            stage.FindProperty("figureMaterial").objectReferenceValue = shape.Moves;
            stage.FindProperty("extra").intValue = VisibleBibopzis;
            stage.ApplyModifiedPropertiesWithoutUndo();
            return figures.GetComponent<BibopziStage>();
        }

        /// <summary>The folder of the shop hats' stages as prefabs (IR.5e), loaded by the crew only when worn.</summary>
        public const string HatsFolder = "Assets/IdleRecycling/Resources/" + HelperCrew.HatFolder;

        // The shop's hats (K.27): the same stage on each hat's moves sheet, each saved as a prefab and taken out of the scene,
        // so only the hat worn has its sheet in memory (IR.5e).
        private static void SaveHats(Cast cast, Transform crew)
        {
            ProjectSetup.EnsureFolder(HatsFolder);
            for (int i = 0; i < ShopLooks.HatIds.Length; i++)
            {
                BibopziStage hat = CrewStage(ShopLooks.HatIds[i], crew, ShapeOf(cast, ShopLooks.HatIds[i]));
                string path = HatsFolder + "/" + ShopLooks.HatIds[i] + ".prefab";
                PrefabUtility.SaveAsPrefabAsset(hat.gameObject, path, out bool saved);
                UnityEngine.Object.DestroyImmediate(hat.gameObject);
                if (!saved)
                {
                    throw new InvalidOperationException("could not save " + path);
                }
            }
        }

        /// <summary>The crew (D4): the cast's sticker figures, their shadows, their loads and where they go.</summary>
        private static HelperCrew BuildCrew(Transform lot, Cast cast, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            InstancedLook disc, TerrainAreas areas, TantrumView tantrum)
        {
            var root = new GameObject("Crew", typeof(HelperCrew));
            root.transform.SetParent(lot, false);
            CastShape shape = ShapeOf(cast, StageScene.Hat);
            var crew = new SerializedObject(root.GetComponent<HelperCrew>());
            crew.FindProperty("stage").objectReferenceValue = CrewStage("Crew Figures", root.transform, shape);
            SaveHats(cast, root.transform);

            crew.FindProperty("figureSize").floatValue = StageScene.BibopziHeight / Mathf.Max(0.01f, shape.MovesHeight);
            crew.FindProperty("paint").colorValue = StageScene.PaintBody;
            crew.FindProperty("most").intValue = VisibleBibopzis;
            SetLook(crew.FindProperty("shadow"), disc);
            crew.FindProperty("shadowHeight").floatValue = StageLook.ShadowHeight + 0.002f;
            crew.FindProperty("shadowSize").floatValue = StageScene.BibopziShadowSize.x;
            SetLook(crew.FindProperty("load"), Look(LoadModel, LoadScale, meshes, look));
            SetLook(crew.FindProperty("goldLoad"), Look(GoldModel(LoadModel), LoadScale, meshes, look));
            SetLook(crew.FindProperty("backpack"), Look(BackpackModel, 1f, meshes, look)); // the gear past the 8th (D19)
            SetLook(crew.FindProperty("shoes"), Look(ShoesModel, 1f, meshes, look));
            SetPoints(crew.FindProperty("workshopSpots"), WorkshopSpots);
            crew.FindProperty("workshopBench").vector3Value = WorkshopBench;
            Model(StageModels.WorkshopModel, root.transform, meshes, look, Matrix4x4.TRS(WorkshopPlace, Quaternion.identity, Vector3.one * WorkshopScale),
                $"{StageModels.MeshFolder}/{StageModels.WorkshopModel} Shadow.asset");
            SetPoints(crew.FindProperty("dropSpots"), DropSpots);
            SetPoints(crew.FindProperty("heapSpots"), HeapSpots);
            SetPoints(crew.FindProperty("playSpots"), PlaySpots);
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
            SetWorldLooks(tantrum.FindProperty("looks"), world => world.Thrown, model => model, meshes, look);
            SetWorldLooks(tantrum.FindProperty("goldLooks"), world => world.Thrown, GoldModel, meshes, look);
            tantrum.FindProperty("worlds").intValue = LotWorlds.All.Length;
            // The sweep (the Marolão's wave, the Ferrugão's rolling scrap) is its world's own (BuildSweep); where it stops is here.
            tantrum.FindProperty("waveReach").floatValue = FieldEdge - 0.1f;

            SetLook(tantrum.FindProperty("shadow"), disc);
            tantrum.FindProperty("shadowHeight").floatValue = StageLook.ShadowHeight + 0.001f;
            tantrum.FindProperty("throwFrom").vector3Value = ThrowFrom;
            SetPoints(tantrum.FindProperty("landingSpots"), LandingSpots);
            tantrum.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<TantrumView>();
        }

        /// <summary>The crew's gear past the 8th Bibopzi (D19).</summary>
        public const string BackpackModel = "crew_backpack";
        public const string ShoesModel = "crew_shoes";

        /// <summary>Where a find sticks on the upper belt (D19), on its surface before the machines' lift.</summary>
        public static readonly Vector3[] BeltFindSpots =
        {
            new Vector3(0.55f, 0.44f, UpperRow), new Vector3(0.05f, 0.44f, UpperRow), new Vector3(-0.4f, 0.44f, UpperRow),
        };

        /// <summary>The rare find (D19): the gold junk, its shadow, where it sticks on the belt or lies on the lot.</summary>
        private static FindView BuildFinds(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            InstancedLook disc, TerrainAreas areas)
        {
            var root = new GameObject("Finds", typeof(FindView));
            root.transform.SetParent(lot, false);
            var finds = new SerializedObject(root.GetComponent<FindView>());
            SetWorldLooks(finds.FindProperty("looks"), world => world.Thrown, GoldModel, meshes, look);
            finds.FindProperty("worlds").intValue = LotWorlds.All.Length;

            SetLook(finds.FindProperty("shadow"), disc);
            finds.FindProperty("shadowHeight").floatValue = StageLook.ShadowHeight + 0.0015f;
            SetPoints(finds.FindProperty("beltSpots"), BeltFindSpots);
            SetPoints(finds.FindProperty("lotSpots"), LandingSpots);
            finds.FindProperty("areas").objectReferenceValue = areas;
            finds.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<FindView>();
        }

        /// <summary>The junk heaped over a buried machine (D13): the thrown kinds with a tire and a plank, at the thrown size.</summary>
        public static readonly (string model, float scale)[] BuriedLooks =
        {
            ("item_bottle", 1.05f), ("item_can", 1.1f), ("item_box", 1.1f), ("item_bag", 1.05f), ("item_tire", 0.95f), ("item_plank", 0.9f),
        };

        /// <summary>The heap a tantrum leaves on a machine (D13), drawn in one batch over the machine buried.</summary>
        private static BuriedView BuildBuried(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look, LineMachines machines)
        {
            var root = new GameObject("Buried", typeof(BuriedView));
            root.transform.SetParent(lot, false);
            var buried = new SerializedObject(root.GetComponent<BuriedView>());
            SetWorldLooks(buried.FindProperty("looks"), world => world.Buried, model => model, meshes, look);
            buried.FindProperty("worlds").intValue = LotWorlds.All.Length;

            buried.FindProperty("machines").objectReferenceValue = machines;
            buried.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<BuriedView>();
        }

        // The plate of a press's model over its floor and what stands on it, moved by the stroke: the first model's screw
        // turns as it goes, the metal ones' rams only slide.
        private static void PressParts(int tier, Transform group, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            List<(Transform piece, LineMachines.Motion motion, Vector3 axis, float rate)> parts)
        {
            Matrix4x4 plate = Matrix4x4.TRS(Vector3.up * PlateRest, Quaternion.identity, Vector3.one * LineScale);
            parts.Add((Model(StageModels.PlateModels[tier], group, meshes, look, plate, null).transform, LineMachines.Motion.Press, Vector3.up, 0f));
            parts.Add((Model(StageModels.RamModels[tier], group, meshes, look, plate, null).transform, LineMachines.Motion.Press, Vector3.up,
                tier == 0 ? ScrewTurn : 0f));
        }

        /// <summary>The truck (D5): its models parked at the lower row's left end, the bales it carries and the pile.</summary>
        private static TruckView BuildTruck(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look)
        {
            var root = new GameObject("Truck", typeof(TruckView));
            root.transform.SetParent(lot, false);
            var body = new GameObject(TruckBodyName);
            body.transform.SetParent(root.transform, false);
            body.transform.SetLocalPositionAndRotation(new Vector3(TruckParked, 0f, TruckRow), Quaternion.Euler(0f, TruckYaw, 0f));

            var truck = new SerializedObject(root.GetComponent<TruckView>());
            truck.FindProperty("body").objectReferenceValue = body.transform;
            SerializedProperty models = truck.FindProperty("models");
            SerializedProperty bales = truck.FindProperty("bales");
            models.arraySize = StageModels.TruckModels.Length;
            bales.arraySize = StageModels.BaleModels.Length;
            for (int t = 0; t < StageModels.TruckModels.Length; t++)
            {
                string name = StageModels.TruckModels[t];
                GameObject model = Model(name, body.transform, meshes, look, Matrix4x4.identity, $"{StageModels.MeshFolder}/{name} Shadow.asset");
                model.SetActive(t == 0);
                models.GetArrayElementAtIndex(t).objectReferenceValue = model;
                SetLook(bales.GetArrayElementAtIndex(t), Look(StageModels.BaleModels[t], BaleOnTruck, meshes, look));
            }

            truck.FindProperty("parkedX").floatValue = TruckParked;
            truck.FindProperty("awayX").floatValue = TruckAway;
            Model(StageModels.TableModel, root.transform, meshes, look, Matrix4x4.Translate(TablePlace),
                $"{StageModels.MeshFolder}/{StageModels.TableModel} Shadow.asset");
            SetPoints(truck.FindProperty("bedSlots"), BedSlots);
            SetPoints(truck.FindProperty("pileSlots"), TableSlots());
            truck.FindProperty("lineEnd").vector3Value = TruckRamp;
            truck.FindProperty("driveSeconds").floatValue = TruckDriveSeconds;
            truck.FindProperty("hopSeconds").floatValue = BaleHopSeconds;
            truck.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<TruckView>();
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

        /// <summary>
        /// A world's sweep across the field (its tantrum's look, in its root, hidden until a tantrum moves it from the villain to
        /// the field's edge, TantrumView): the Praia's wave as wide as the field (IR.5b); the Ferro-velho's big scrap side by
        /// side, each standing on its tread with its axle along x so it rolls towards the line (IR.5c). None on the Lixão.
        /// </summary>
        private static (Transform sweep, Transform[] rollers, float[] radii) BuildSweep(Transform worldRoot, LotWorld world,
            Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look)
        {
            if (world.Wave != null)
            {
                GameObject wave = Model(world.Wave, worldRoot, meshes, look, Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one * WaveScale), null);
                wave.SetActive(false);
                return (wave.transform, new Transform[0], new float[0]);
            }

            if (world.Rubble == null || world.Rubble.Length == 0)
            {
                return (null, new Transform[0], new float[0]);
            }

            var sweep = new GameObject("Rubble").transform;
            sweep.SetParent(worldRoot, false);
            var rollers = new Transform[world.Rubble.Length];
            var radii = new float[world.Rubble.Length];
            for (int i = 0; i < rollers.Length; i++)
            {
                (string model, float radius, float x, float scale) = world.Rubble[i];
                radii[i] = radius * scale;
                Matrix4x4 at = Matrix4x4.TRS(new Vector3(x, radii[i], 0f), Quaternion.identity, Vector3.one * scale);
                rollers[i] = Model(model, sweep, meshes, look, at, null).transform;
            }

            sweep.gameObject.SetActive(false);
            return (sweep, rollers, radii);
        }

        /// <summary>The wave's size on the lot: as wide as the field (wave_crest is 3.28 m across at size 1).</summary>
        public const float WaveScale = 2.6f;

        /// <summary>A world's line looks: its four kinds of junk, then the crushed block and the bale.</summary>
        public static (string model, float scale)[] FlowOf(LotWorld world)
        {
            var looks = new (string, float)[LineFlow.LookCount];
            for (int i = 0; i < LineFlow.JunkKinds; i++)
            {
                looks[i] = world.Flow[i];
            }

            looks[LineFlow.CrushedLook] = FlowLooks[LineFlow.CrushedLook];
            looks[LineFlow.BaleLook] = FlowLooks[LineFlow.BaleLook];
            return looks;
        }

        /// <summary>A view's looks grouped by world (<see cref="WorldLooks"/>): each world's list, its models through <paramref name="model"/>.</summary>
        private static void SetWorldLooks(SerializedProperty list, Func<LotWorld, (string model, float scale)[]> of, Func<string, string> model,
            Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look)
        {
            int each = of(LotWorlds.All[0]).Length;
            list.arraySize = each * LotWorlds.All.Length;
            for (int w = 0; w < LotWorlds.All.Length; w++)
            {
                (string model, float scale)[] looks = of(LotWorlds.All[w]);
                if (looks.Length != each)
                {
                    throw new InvalidOperationException(LotWorlds.All[w].Tag + ": every world has the same number of looks in a view");
                }

                for (int i = 0; i < each; i++)
                {
                    SetLook(list.GetArrayElementAtIndex(w * each + i), Look(model(looks[i].model), looks[i].scale, meshes, look));
                }
            }
        }

        internal static InstancedLook Look(string model, float scale, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look)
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

        internal static void SetLook(SerializedProperty property, InstancedLook value)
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

            // Per world: its four kinds of junk, then the crushed block and the bale (the same everywhere).
            SetWorldLooks(flow.FindProperty("looks"), world => FlowOf(world), model => model, meshes, look);
            flow.FindProperty("worlds").intValue = LotWorlds.All.Length;
            SerializedProperty later = flow.FindProperty("laterBales");
            later.arraySize = StageModels.BaleModels.Length - 1;
            for (int t = 1; t < StageModels.BaleModels.Length; t++)
            {
                SetLook(later.GetArrayElementAtIndex(t - 1), Look(StageModels.BaleModels[t], FlowLooks[LineFlow.BaleLook].scale, meshes, look));
            }


            flow.FindProperty("visualRate").floatValue = ScreenItemsPerSecond;
            flow.ApplyModifiedPropertiesWithoutUndo();
            return root.GetComponent<LineFlow>();
        }

        /// <summary>
        /// The heap of loose junk (IR.13): <see cref="PilePieces"/> pieces from a fixed seed, packed from the surface to the ground of a
        /// mound on the field (above <see cref="FieldEdge"/>), the higher a piece lies the sooner it leaves: its rank is its place
        /// in the order of height, so every layer of the cleaning takes the same number of pieces off the top.
        /// </summary>
        public static List<TerrainAreas.Piece> Junk()
        {
            var random = new System.Random(JunkSeed);
            var drafts = new List<(float height, TerrainAreas.Piece piece)>();
            for (int j = 0; j < PilePieces; j++)
            {
                int lookIndex = PileMix[random.Next(PileMix.Length)];
                (string _, Vector3 lie, float lift, float shadow) = JunkLooks[lookIndex];
                double angle = random.NextDouble() * Math.PI * 2d;
                double reach = Math.Sqrt(random.NextDouble());
                float x = PileCenter.x + (float)(Math.Cos(angle) * reach) * PileRadius.x;
                float z = PileCenter.z + (float)(Math.Sin(angle) * reach) * PileRadius.y;
                float surface = PileHeight * (1f - Mathf.Pow((float)reach, 1.7f));
                float low = Mathf.Pow((float)random.NextDouble(), PileDepthBias); // 0 = ground, 1 = surface: denser near the ground, so a lowered heap stays full
                float scale = (lookIndex == 4 ? 1.1f : 0.9f) + (float)random.NextDouble() * 0.5f;
                float height = surface * low;
                Quaternion tilt = Quaternion.Euler(((float)random.NextDouble() - 0.5f) * 70f, (float)random.NextDouble() * 360f,
                    ((float)random.NextDouble() - 0.5f) * 70f);
                bool onGround = height < 0.3f;
                drafts.Add((height + low * PileHeight * 0.5f + ((float)random.NextDouble() - 0.5f) * PileNoise, new TerrainAreas.Piece
                {
                    look = lookIndex,
                    position = new Vector3(x, 0.05f + height + lift * scale, Mathf.Min(z, FieldEdge - 0.05f)),
                    rotation = tilt * Quaternion.Euler(lie),
                    scale = scale,
                    shadow = onGround ? shadow : 0f,
                }));
            }

            drafts.Sort((a, b) => b.height.CompareTo(a.height)); // the highest first
            var pieces = new List<TerrainAreas.Piece>(drafts.Count);
            for (int i = 0; i < drafts.Count; i++)
            {
                TerrainAreas.Piece piece = drafts[i].piece;
                piece.rank = (i + 0.5f) / drafts.Count;
                pieces.Add(piece);
            }

            return pieces;
        }

        private static TerrainAreas BuildAreas(Transform lot, Dictionary<string, (Mesh body, Mesh outline)> meshes, StageLook.Set look,
            InstancedLook disc)
        {
            var root = new GameObject("Areas", typeof(TerrainAreas));
            root.transform.SetParent(lot, false);
            var areas = new SerializedObject(root.GetComponent<TerrainAreas>());
            SerializedProperty looks = areas.FindProperty("looks");
            int kinds = JunkLooks.Length;
            looks.arraySize = kinds * LotWorlds.All.Length;
            for (int w = 0; w < LotWorlds.All.Length; w++)
            {
                for (int i = 0; i < kinds; i++)
                {
                    SetLook(looks.GetArrayElementAtIndex(w * kinds + i), Look(LotWorlds.All[w].Junk[i].model, 1f, meshes, look));
                }
            }

            areas.FindProperty("worlds").intValue = LotWorlds.All.Length;

            List<TerrainAreas.Piece> junk = Junk();
            SerializedProperty pieces = areas.FindProperty("pieces");
            pieces.arraySize = junk.Count;
            for (int i = 0; i < junk.Count; i++)
            {
                SerializedProperty piece = pieces.GetArrayElementAtIndex(i);
                piece.FindPropertyRelative("look").intValue = junk[i].look;
                piece.FindPropertyRelative("rank").floatValue = junk[i].rank;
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
