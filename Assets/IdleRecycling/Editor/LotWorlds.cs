using System;
using JungleDegree.StudioKit.UI;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The worlds' own art as data (D18): per world, in the tuning's order, its ground and backdrop, the models of its
    /// revival's fifteen pieces (the same places and roles as the dump's: <see cref="LotRevival.Looks"/>), its fliers, the
    /// colours of its ground before and after, its sky after, its villain, and its junk on the lot, on the line, in the
    /// tantrum and on a machine. The Lixão's are the IR.4 values; the Praia's (IR.5b) turn the dump into a beach: the oily
    /// grey sand turns golden, the murky sea turquoise, the stumps are driftwood, the trees palms, the bushes umbrellas, the
    /// pond a tide pool, the butterflies gulls; the Marolão throws its junk in a wave. The Ferro-velho's (IR.5c) turn a
    /// scrapyard into a garden: the oily earth turns to clover, the drums and chain-link go, flowering trees, sunflowers, tyre
    /// planters, a brick pond, a scrap bench and wind spinners come, dragonflies fly; the Ferrugão rolls big scrap.
    /// </summary>
    public sealed class LotWorld
    {
        /// <summary>The assets' prefix and folder ("Lot1", "Lot2").</summary>
        public string Tag;
        public string Ground;
        public string Backdrop;

        /// <summary>The revival's pieces by slot (LotRevival.Looks' roles), each with whether it casts a projected shadow.</summary>
        public (string model, bool shadow)[] Revival;
        public string[] Fliers;

        /// <summary>Small things scattered over each area (from a fixed seed): tufts and patches of flowers (shells on the beach).</summary>
        public int TuftsPerArea = 7;
        public int FlowersPerArea = 2;

        /// <summary>The ground's colours: before (the earth and its puddles) and after (the clean cover in three tones).</summary>
        public Color32 Dirt;
        public Color32 Puddle;
        public Color32 Clean;
        public Color32 CleanLight;
        public Color32 CleanDark;

        /// <summary>The backdrop's colours after, from its own: null when its own are already the clean ones (then the
        /// before is <see cref="Murk"/> of them).</summary>
        public Func<Color32, Color32> BackdropPark;

        public Color SkyTop;
        public Color SkyBottom;
        public Color Fog;
        public Color ParkSkyTop;
        public Color ParkSkyBottom;
        public Color ParkFog;

        public string[] Villain;
        public string Bed;

        /// <summary>The loose junk on the lot (six kinds: how each lies, how high, its shadow).</summary>
        public (string model, Vector3 lie, float lift, float shadow)[] Junk;

        /// <summary>The line's four kinds (the crushed block and the bale are the same everywhere).</summary>
        public (string model, float scale)[] Flow;

        /// <summary>The four kinds that fly in a tantrum (odd ones lie on their side), and their gold.</summary>
        public (string model, float scale)[] Thrown;

        /// <summary>What a tantrum heaps on the machine it struck (six kinds).</summary>
        public (string model, float scale)[] Buried;

        /// <summary>The world's own machine's piece that spins over the junk (its model and pivot on the sheet's scale), if it has one.</summary>
        public (string model, Vector3 pivot) Spinner;

        /// <summary>The villain's sweep: a wave (its model) or big scrap rolling (model, radius on the sheet, lane x, scale); none: it only throws.</summary>
        public string Wave;
        public (string model, float radius, float x, float scale)[] Rubble;

        public string Folder => "Assets/IdleRecycling/Art/" + Tag;
    }

    public static class LotWorlds
    {
        public static readonly LotWorld Lixao = new LotWorld
        {
            Tag = "Lot1",
            Ground = "ground_lot1",
            Backdrop = "backdrop_lot1",
            Revival = LotRevival.Looks,
            Fliers = LotRevival.Butterflies,
            Dirt = StageLook.Dirt,
            Puddle = LotRevival.Puddle,
            Clean = LotRevival.Grass,
            CleanLight = LotRevival.GrassLight,
            CleanDark = LotRevival.GrassDark,
            BackdropPark = LotRevival.BackdropPark,
            ParkSkyTop = LotRevival.ParkSkyTop,
            ParkSkyBottom = LotRevival.ParkSkyBottom,
            ParkFog = LotRevival.ParkFog,
            Villain = StageModels.VillainModels,
            Bed = StageModels.BedModel,
            Junk = PlayScene.JunkLooks,
            Flow = new[] { ("item_bottle", 0.62f), ("item_can", 0.66f), ("item_box", 0.66f), ("item_bag", 0.62f) },
            Thrown = PlayScene.ThrownLooks,
            Buried = PlayScene.BuriedLooks,
        };

        public static readonly LotWorld Praia = new LotWorld
        {
            Tag = "Lot2",
            Ground = "ground_lot2",
            Backdrop = "backdrop_lot2",
            Revival = new[]
            {
                ("lot2_driftwood", true), ("lot2_post", true), ("lot2_post_rope", true), ("beach_palm_round", true),
                ("beach_palm_tall", true), ("beach_umbrella_red", true), ("beach_umbrella_blue", true), ("beach_grass", false),
                ("beach_shells_warm", false), ("beach_shells_cool", false), ("beach_tidepool", false), ("beach_chair", true),
                ("beach_flag", true), ("beach_fence", true), ("beach_plank", false),
            },
            Fliers = new[] { "beach_gull_a", "beach_gull_b" },
            TuftsPerArea = 3, // a beach is sparser than a park (and its pieces heavier: IR.5b's triangle budget)
            FlowersPerArea = 1,
            // The beach before: grey sand stained with oil and slicks; after: warm golden sand with paler and deeper drifts.
            Dirt = UiRoleColors.Hex(0xa49b88),
            Puddle = UiRoleColors.Hex(0x5d6168),
            Clean = UiRoleColors.Hex(0xe8cf98),
            CleanLight = UiRoleColors.Hex(0xf2dfb0),
            CleanDark = UiRoleColors.Hex(0xd9bb80),
            BackdropPark = null,
            SkyTop = UiRoleColors.Hex(0xa3b2ba),
            SkyBottom = UiRoleColors.Hex(0xdcd3c0),
            Fog = UiRoleColors.Hex(0xd2cbbb),
            ParkSkyTop = UiRoleColors.Hex(0x48ace6),
            ParkSkyBottom = UiRoleColors.Hex(0xd6f0f2),
            ParkFog = UiRoleColors.Hex(0xcfeaec),
            Villain = new[] { "marolao_angry", "marolao_worried", "marolao_defeated" },
            Bed = "marolao_bed",
            Spinner = (StageModels.BrushModel, StageModels.BrushPivot),
            Wave = StageModels.WaveModel,
            Junk = new[]
            {
                ("item_bottle", new Vector3(0f, 0f, 90f), 0.11f, 0.4f),
                ("item_pail", new Vector3(0f, 0f, 90f), 0.17f, 0.4f),
                ("item_flipflop", Vector3.zero, 0.01f, 0.36f),
                ("item_buoy", Vector3.zero, 0.0f, 0.44f),
                ("item_tire", Vector3.zero, 0.04f, 0.62f),
                ("lot2_driftwood", Vector3.zero, 0.0f, 0.5f),
            },
            Flow = new[] { ("item_flipflop", 0.66f), ("item_bottle", 0.62f), ("item_buoy", 0.6f), ("item_pail", 0.62f) },
            Thrown = new[] { ("item_flipflop", 0.85f), ("item_bottle", 0.8f), ("item_buoy", 0.8f), ("item_pail", 0.8f) },
            Buried = new[]
            {
                ("soak_seaweed", 1.1f), ("item_flipflop", 1.1f), ("soak_seaweed", 1.0f), ("item_bottle", 1.05f), ("item_buoy", 0.95f),
                ("item_pail", 1.0f),
            },
        };

        public static readonly LotWorld FerroVelho = new LotWorld
        {
            Tag = "Lot3",
            Ground = "ground_lot3",
            Backdrop = "backdrop_lot3",
            Revival = new[]
            {
                ("lot3_drum", true), ("lot3_post", true), ("lot3_post_chain", true), ("yard_tree_round", true),
                ("yard_tree_tall", true), ("yard_sunflowers", true), ("yard_tire_planter", true), ("yard_clover", false),
                ("yard_flowers_warm", false), ("yard_flowers_cool", false), ("yard_pond", false), ("yard_bench", true),
                ("yard_windmill", true), ("yard_fence", true), ("yard_plate", false),
            },
            Fliers = new[] { "yard_dragonfly_a", "yard_dragonfly_b" },
            TuftsPerArea = 4,
            FlowersPerArea = 1,
            // The scrapyard before: dark earth soaked with oil, black slicks; after: a clover lawn in three greens.
            Dirt = UiRoleColors.Hex(0x7a6a5c),
            Puddle = UiRoleColors.Hex(0x3e3c42),
            Clean = UiRoleColors.Hex(0x8fc46a),
            CleanLight = UiRoleColors.Hex(0xa7d47e),
            CleanDark = UiRoleColors.Hex(0x76ad58),
            BackdropPark = null,
            SkyTop = UiRoleColors.Hex(0xa9a08e),
            SkyBottom = UiRoleColors.Hex(0xd8c29c),
            Fog = UiRoleColors.Hex(0xcdb894),
            ParkSkyTop = UiRoleColors.Hex(0x5aa9e8),
            ParkSkyBottom = UiRoleColors.Hex(0xf2e6c8),
            ParkFog = UiRoleColors.Hex(0xe8dfc6),
            Villain = new[] { "ferrugao_angry", "ferrugao_worried", "ferrugao_defeated" },
            Bed = "ferrugao_bed",
            Spinner = (StageModels.DrumModel, StageModels.DrumPivot),
            Rubble = new[]
            {
                ("rubble_tire", StageModels.RubbleRadii[0], -2.3f, 1.2f),
                ("rubble_barrel", StageModels.RubbleRadii[1], 0.2f, 1.2f),
                ("rubble_wheel", StageModels.RubbleRadii[2], 2.5f, 1.2f),
            },
            Junk = new[]
            {
                ("item_can", new Vector3(0f, 0f, 90f), 0.09f, 0.36f),
                ("item_gear", Vector3.zero, 0.02f, 0.42f),
                ("item_hubcap", Vector3.zero, 0.01f, 0.44f),
                ("item_pipe", Vector3.zero, 0.05f, 0.42f),
                ("item_tire", Vector3.zero, 0.04f, 0.62f),
                ("scrap_sheet", Vector3.zero, 0.02f, 0.5f),
            },
            Flow = new[] { ("item_can", 0.66f), ("item_gear", 0.62f), ("item_pipe", 0.6f), ("item_hubcap", 0.6f) },
            Thrown = new[] { ("item_gear", 0.85f), ("item_can", 0.8f), ("item_hubcap", 0.8f), ("item_pipe", 0.8f) },
            Buried = new[]
            {
                ("scrap_sheet", 1.1f), ("item_gear", 1.1f), ("scrap_sheet", 1.0f), ("item_can", 1.05f), ("item_hubcap", 0.95f),
                ("item_pipe", 1.0f),
            },
        };

        /// <summary>Every world with its own art, in the tuning's order.</summary>
        public static readonly LotWorld[] All = { Lixao, Praia, FerroVelho };

        /// <summary>
        /// A colour seen through the dirt of a world before it is cleaned: greyer, a little darker and towards the dust (the
        /// beach's sea before, from its own clean colours).
        /// </summary>
        public static Color32 Murk(Color32 clean)
        {
            Color c = clean;
            float grey = c.r * 0.3f + c.g * 0.59f + c.b * 0.11f;
            var dust = new Color(0.56f, 0.53f, 0.47f);
            Color washed = Color.Lerp(new Color(grey, grey, grey), c, 0.4f);
            Color murky = Color.Lerp(washed, dust, 0.25f) * 0.9f;
            return new Color32((byte)Mathf.RoundToInt(Mathf.Clamp01(murky.r) * 255f), (byte)Mathf.RoundToInt(Mathf.Clamp01(murky.g) * 255f),
                (byte)Mathf.RoundToInt(Mathf.Clamp01(murky.b) * 255f), clean.a);
        }
    }
}
