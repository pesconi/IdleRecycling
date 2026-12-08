using System;
using JungleDegree.StudioKit.Toon;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The lot coming back to life as it is cleaned (IR.4b, decision D6 item 3): from the middle of each area a patch of grass
    /// spreads with its cleaning and what the junk hid comes back, piece by piece, until the lot shows what it was before the
    /// dump (the park of the art sheet, D1). Only a look: nothing here touches the economy.
    /// <para>The ground's top is a grid of vertices (<see cref="ground"/>) that carries the dump's colours (earth, puddles) in
    /// its colours and the park's (grass in two greens) in UV channel <see cref="CleanChannel"/>; a copy of it is painted from
    /// one to the other with a kept array when the cleaning changes: no pixel more than the earth it replaces. How green a
    /// vertex is comes from a smooth function of where it stands (each area's patch grows round its middle with an irregular
    /// edge, <see cref="Order"/>; the last of the cleaning greens what no patch reached; the villain's place waits for the
    /// park, <see cref="ParkMask"/>), so the grass's edge is a soft curve, never the grid's steps.</para>
    /// <para>The pieces (<see cref="blooms"/>: trees, bushes, flowers, tufts, the path's stones, benches, lamps, the painted
    /// fence; and the dump's stumps and broken fence, which go) are drawn in batches by look, each with its own projected
    /// shadow from the same place and size; a piece pops in with a little jump when the grass reaches it (or shrinks away),
    /// and the pond, where the villain stood, comes when the park is revealed. Flat arrays, no component per area or per
    /// piece, nothing allocated after the first frame.</para>
    /// <para>Round the lot, the world follows the whole cleaning (D11 "A+"): the far hills and the earth outside the slab
    /// (<see cref="scenery"/>, the same two colours per vertex) green, and the sky and its haze turn from the dump's dust to a
    /// clear blue (<see cref="Background"/>); the slab's rim that no patch reaches greens with them, so no seam shows.</para>
    /// <para>When an area is all clean while playing, its party: a few butterflies rise from its middle for
    /// <see cref="FlightSeconds"/>, landing on the area's perches (D15: two small ones that settle, not a show) (<see cref="Celebrate"/>; a pool of flights, each a wing drawn twice, mirrored and
    /// flapping, in batches) and <see cref="SetCleaned"/> tells the game, which plays the short sound.</para>
    /// </summary>
    public sealed class TerrainRevival : MonoBehaviour
    {
        /// <summary>The area of the pieces that come with the park (where the villain stood): not an area of the cleaning.</summary>
        public const int ParkArea = -1;

        /// <summary>The ground mesh's UV channel with the park's colour of each vertex (rgba 0 to 1).</summary>
        public const int CleanChannel = 4;

        /// <summary>
        /// How a patch spreads: a point at <c>order</c> (its distance from the area's middle over the reach) turns from
        /// <c>order × Spread</c> of the area's cleaning, over <see cref="Edge"/>; past an order of (1 + Edge) / Spread the
        /// patch never reaches it.
        /// </summary>
        public const float Spread = 0.8f;
        public const float Edge = 0.2f;

        /// <summary>How fine the irregular edges are (noise frequencies per metre).</summary>
        public const float EdgeFrequency = 1.3f;
        public const float ParkFrequency = 1.7f;

        /// <summary>
        /// The least change of the cleaning that paints the ground again (every sale moves it a little; a step this small is
        /// a fraction of a vertex's colour). The pieces follow every change.
        /// </summary>
        public const float PaintStep = 0.001f;

        /// <summary>An area's party (D11): how many butterflies, how long they fly, how big and how fast their wings beat.</summary>
        public const int ButterfliesPerParty = 2;
        public const int MaxFlights = 32;
        public const float FlySeconds = 1.3f;
        public const float RestSeconds = 4.5f;
        public const float FadeSeconds = 0.4f;
        public const float FlightSeconds = FlySeconds + RestSeconds + FadeSeconds;
        public const float ButterflyScale = 1.2f;
        public const float RestFlapDegrees = 72f;
        public const float TakeOffReach = 0.55f;
        public const float FlyHeight = 0.7f;
        public const float FlapsPerSecond = 9f;
        public const float FlapDegrees = 55f;
        private const float NotFlying = -100f; // a flight not in the air (one waiting its turn has a small negative age)

        /// <summary>The share of the cleaning where the world round the lot starts to turn (it is the park's at the end).</summary>
        public const float BackgroundStart = 0.3f;

        /// <summary>Where the slab's rim starts to follow the world round it: past this order from every area's middle (the
        /// patches never reach it), over <see cref="FarEdge"/>.</summary>
        public const float FarFrom = 1.2f;
        public const float FarEdge = 0.5f;

        /// <summary>Half the width of the soft rim round the villain's place.</summary>
        public const float ParkRim = 0.4f;

        /// <summary>A sky: its top and its horizon (sRGB, as the kit's sky gradient takes them) and the haze of the distance.</summary>
        [Serializable]
        public struct SkyLook
        {
            public Color top;
            public Color bottom;
            public Color fog;

            public static SkyLook Lerp(SkyLook a, SkyLook b, float t) => new SkyLook
            {
                top = Color.Lerp(a.top, b.top, t),
                bottom = Color.Lerp(a.bottom, b.bottom, t),
                fog = Color.Lerp(a.fog, b.fog, t),
            };
        }

        [Serializable]
        public struct Bloom
        {
            public int look;
            [Tooltip("The area whose cleaning brings it (or takes it away); -1: the park's reveal.")]
            public int area;
            [Tooltip("Where it stands in its area's patch: its distance from the middle over the reach (0 the middle, 1 the rim).")]
            [Min(0f)] public float order;
            public Vector3 position;
            public Quaternion rotation;
            [Min(0.01f)] public float scale;
            [Tooltip("A piece of the dump: it is there while the area is dirty and shrinks away as it is cleaned.")]
            public bool leaves;
        }

        [SerializeField] private InstancedLook[] looks = Array.Empty<InstancedLook>();
        [Tooltip("Per look, its projected shadow among the shadow looks (-1: none).")]
        [SerializeField] private int[] shadowOf = Array.Empty<int>();
        [Tooltip("Projected shadows of a look, flat, drawn by the kit's blob shadows at the piece's place and size.")]
        [SerializeField] private InstancedLook[] shadows = Array.Empty<InstancedLook>();
        [SerializeField] private Bloom[] blooms = Array.Empty<Bloom>();

        [Tooltip("The middles of the areas, in the order they are cleaned (the lot's areas).")]
        [SerializeField] private Vector3[] areaCenters = Array.Empty<Vector3>();
        [Tooltip("Metres from an area's middle its patch of grass reaches when the area is clean.")]
        [SerializeField, Min(0.5f)] private float reach = 2.4f;
        [Tooltip("Metres the patches' edges wander (noise).")]
        [SerializeField, Min(0f)] private float edgeNoise = 0.35f;
        [Tooltip("Where the villain stands: the ground there waits for the park.")]
        [SerializeField] private Vector3 parkCenter;
        [SerializeField, Min(0f)] private float parkReach = 2.3f;

        [Tooltip("The ground's top: a grid with the dump's colours and the park's in UV channel 4.")]
        [SerializeField] private MeshFilter ground;

        [Tooltip("Scenery round the lot that greens with the whole cleaning (the far hills, the earth outside the slab): the dump's colours in its colours, the park's in UV channel 4.")]
        [SerializeField] private MeshFilter[] scenery = Array.Empty<MeshFilter>();
        [SerializeField] private SkyLook dumpSky;
        [SerializeField] private SkyLook parkSky;

        [Tooltip("A butterfly's wing per look (hinged at the body, reaching out along -x): an area's party.")]
        [SerializeField] private InstancedLook[] butterflies = Array.Empty<InstancedLook>();

        [Tooltip("Where an area's butterflies land (D15): ButterfliesPerParty perches per area, in area order (flower beds first).")]
        [SerializeField] private Vector3[] perches = Array.Empty<Vector3>();

        [Tooltip("The looks that cover the ground (tufts, flower beds): left out on the quality's last step (StageDetail.SparseGround).")]
        [SerializeField] private int[] groundCover = Array.Empty<int>();

        [Tooltip("Seconds a piece takes to pop in (or shrink away).")]
        [SerializeField, Min(0.05f)] private float popSeconds = 0.45f;

        private InstancedBatches batches;
        private InstancedBatches shadowBatches;
        private InstancedBatches flightBatches;
        private float[] flightAge;
        private Vector3[] flightFrom;
        private float[] flightTurn;
        private Vector3[] flightLand;
        private int nextFlight;
        private bool flying;
        private float[] areaStates;
        private float[] ages;
        private Mesh source;
        private Mesh painted;
        private Color32[] dirty;
        private Color32[] clean;
        private float[] orders;
        private float[] parkMask;
        private float[] far;
        private Color32[] colors;
        private Mesh[] sceneryOwn;
        private Mesh[] sceneryPainted;
        private Color32[][] sceneryDirty;
        private Color32[][] sceneryClean;
        private Color32[][] sceneryColors;
        private float cleaned = -1f;
        private float paintedAt = -1f;
        private bool paintedPark;
        private bool park;
        private bool laidOut;
        private bool laidOutSimpleShadows;
        private bool laidOutSparseGround;
        private bool[] covers;

        public int BloomCount => blooms.Length;
        public int LookCount => looks.Length;
        public int AreaCount => areaCenters.Length;
        public Bloom BloomAt(int index) => blooms[index];
        public InstancedLook LookAt(int index) => looks[index];
        public int ButterflyCount => butterflies.Length;
        public InstancedLook ButterflyAt(int index) => butterflies[index];
        public MeshFilter Ground => ground;
        public int DrawCalls => (batches?.DrawCalls ?? 0) + (shadowBatches?.DrawCalls ?? 0) + (flightBatches?.DrawCalls ?? 0);

        /// <summary>Butterflies in the air now.</summary>
        public int Flying
        {
            get
            {
                int count = 0;
                for (int i = 0; flightAge != null && i < flightAge.Length; i++)
                {
                    count += flightAge[i] != NotFlying ? 1 : 0;
                }

                return count;
            }
        }

        public string Validate()
        {
            if (looks == null || looks.Length == 0 || blooms == null || shadowOf == null || shadowOf.Length != looks.Length || shadows == null
                || areaCenters == null || areaCenters.Length == 0 || ground == null || ground.sharedMesh == null)
            {
                return "the revival needs looks, their shadows, pieces, areas and the ground";
            }

            foreach (InstancedLook look in looks)
            {
                string problem = look.Validate();
                if (problem != null)
                {
                    return problem;
                }
            }

            foreach (int look in groundCover ?? Array.Empty<int>())
            {
                if (look < 0 || look >= looks.Length)
                {
                    return "a ground cover look out of range: " + look;
                }
            }

            if (perches == null || perches.Length != areaCenters.Length * ButterfliesPerParty)
            {
                return "the revival needs " + ButterfliesPerParty + " perches per area";
            }

            if (butterflies == null || butterflies.Length == 0)
            {
                return "the revival needs its butterflies";
            }

            foreach (InstancedLook look in butterflies)
            {
                string problem = look.Validate();
                if (problem != null)
                {
                    return problem;
                }
            }

            foreach (InstancedLook look in shadows)
            {
                string problem = look.Validate();
                if (problem != null)
                {
                    return problem;
                }
            }

            foreach (int shadow in shadowOf)
            {
                if (shadow < -1 || shadow >= shadows.Length)
                {
                    return "a look names a shadow that does not exist";
                }
            }

            foreach (Bloom bloom in blooms)
            {
                if (bloom.look < 0 || bloom.look >= looks.Length || bloom.area < ParkArea || bloom.area >= areaCenters.Length)
                {
                    return "a piece names a look or an area that does not exist";
                }
            }

            if (!Paintable(ground.sharedMesh))
            {
                return "the ground needs readable dump colours and the park's in UV channel " + CleanChannel;
            }

            if (scenery == null)
            {
                return "the revival needs its scenery list";
            }

            foreach (MeshFilter piece in scenery)
            {
                if (piece == null || !Paintable(piece.sharedMesh))
                {
                    return "the scenery needs readable dump colours and the park's in UV channel " + CleanChannel;
                }
            }

            return null;
        }

        private static bool Paintable(Mesh mesh)
        {
            return mesh != null && mesh.isReadable && mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.Color)
                && mesh.HasVertexAttribute(UnityEngine.Rendering.VertexAttribute.TexCoord0 + CleanChannel);
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[TerrainRevival] " + error, this);
                enabled = false;
            }
        }

        private void Prepare()
        {
            if (batches != null)
            {
                return;
            }

            covers = new bool[looks.Length];
            foreach (int look in groundCover)
            {
                covers[look] = true;
            }

            int[] perLook = new int[looks.Length];
            int shadowed = 0;
            foreach (Bloom bloom in blooms)
            {
                perLook[bloom.look]++;
                shadowed += shadowOf[bloom.look] >= 0 ? 1 : 0;
            }

            int most = 1;
            foreach (int count in perLook)
            {
                most = Mathf.Max(most, count);
            }

            batches = new InstancedBatches(looks, most, gameObject.layer);
            shadowBatches = new InstancedBatches(shadows, Mathf.Max(1, shadowed), gameObject.layer);
            flightBatches = new InstancedBatches(butterflies, 2 * MaxFlights, gameObject.layer);
            flightAge = new float[MaxFlights];
            flightFrom = new Vector3[MaxFlights];
            flightTurn = new float[MaxFlights];
            flightLand = new Vector3[MaxFlights];
            for (int i = 0; i < MaxFlights; i++)
            {
                flightAge[i] = NotFlying;
            }
            areaStates = new float[areaCenters.Length];
            ages = new float[blooms.Length];
            for (int i = 0; i < ages.Length; i++)
            {
                ages[i] = -1f;
            }

            // Where each vertex stands in each area's patch and in the villain's place, worked out once.
            source = ground.sharedMesh;
            Vector3[] vertices = source.vertices;
            dirty = source.colors32;
            clean = CleanColours(source);
            orders = new float[vertices.Length * areaCenters.Length];
            parkMask = new float[vertices.Length];
            far = new float[vertices.Length];
            for (int v = 0; v < vertices.Length; v++)
            {
                float nearest = float.MaxValue;
                for (int a = 0; a < areaCenters.Length; a++)
                {
                    float order = Order(vertices[v], areaCenters[a], a, reach, edgeNoise);
                    orders[v * areaCenters.Length + a] = order;
                    nearest = Mathf.Min(nearest, order);
                }

                parkMask[v] = ParkMask(vertices[v], parkCenter, parkReach, edgeNoise);
                float t = Mathf.Clamp01((nearest - FarFrom) / FarEdge);
                far[v] = t * t * (3f - 2f * t);
            }

            // The colours change with the cleaning: a copy of each mesh, written with a kept array (the park's colours stay
            // on the CPU).
            painted = PaintedCopy(source);
            ground.sharedMesh = painted;
            colors = new Color32[vertices.Length];
            sceneryOwn = new Mesh[scenery.Length];
            sceneryPainted = new Mesh[scenery.Length];
            sceneryDirty = new Color32[scenery.Length][];
            sceneryClean = new Color32[scenery.Length][];
            sceneryColors = new Color32[scenery.Length][];
            for (int i = 0; i < scenery.Length; i++)
            {
                Mesh own = scenery[i].sharedMesh;
                sceneryOwn[i] = own;
                sceneryDirty[i] = own.colors32;
                sceneryClean[i] = CleanColours(own);
                sceneryColors[i] = new Color32[sceneryDirty[i].Length];
                sceneryPainted[i] = PaintedCopy(own);
                scenery[i].sharedMesh = sceneryPainted[i];
            }
        }

        private static Color32[] CleanColours(Mesh mesh)
        {
            var park = new System.Collections.Generic.List<Vector4>(mesh.vertexCount);
            mesh.GetUVs(CleanChannel, park);
            var clean = new Color32[park.Count];
            for (int v = 0; v < clean.Length; v++)
            {
                Vector4 c = park[v];
                clean[v] = new Color(c.x, c.y, c.z, c.w);
            }

            return clean;
        }

        private static Mesh PaintedCopy(Mesh own)
        {
            Mesh copy = Instantiate(own);
            copy.name = own.name + " (painted)";
            copy.uv5 = null;
            copy.MarkDynamic();
            return copy;
        }

        /// <summary>
        /// Shows the lot cleaned this far (0 to 1) and whether the park is revealed. <paramref name="animate"/> pops the pieces
        /// that come now (play) and throws the party of an area that is all clean now; without it everything is shown as it
        /// stands (a load, a new terrain, a capture). Returns how many areas had their party (the game plays its sound).
        /// </summary>
        public int SetCleaned(float fraction, bool parkRevealed, bool animate)
        {
            Prepare();
            if (fraction == cleaned && parkRevealed == park)
            {
                return 0;
            }

            cleaned = fraction;
            park = parkRevealed;
            int parties = 0;
            for (int i = 0; i < areaStates.Length; i++)
            {
                float before = areaStates[i];
                areaStates[i] = TerrainCleanup.AreaState(fraction, i, areaStates.Length);
                if (animate && before < 1f && areaStates[i] >= 1f)
                {
                    Celebrate(i);
                    parties++;
                }
            }

            for (int i = 0; i < blooms.Length; i++)
            {
                bool there = blooms[i].area == ParkArea ? park : areaStates[blooms[i].area] > Start(blooms[i].order);
                if (!there)
                {
                    ages[i] = -1f;
                }
                else if (ages[i] < 0f)
                {
                    ages[i] = animate ? 0f : popSeconds;
                }
            }

            laidOut = false;
            if (Mathf.Abs(fraction - paintedAt) >= PaintStep || park != paintedPark || (fraction != paintedAt && (fraction <= 0f || fraction >= 1f)))
            {
                paintedAt = fraction;
                paintedPark = park;
                Paint();
            }

            return parties;
        }

        /// <summary>The party of area <paramref name="area"/>: <see cref="ButterfliesPerParty"/> small butterflies take off near its perches and land on them.</summary>
        public void Celebrate(int area)
        {
            Prepare();
            if (area < 0 || area >= areaCenters.Length)
            {
                return;
            }

            for (int k = 0; k < ButterfliesPerParty; k++)
            {
                int i = nextFlight;
                nextFlight = (nextFlight + 1) % MaxFlights;
                float turn = (k + 0.37f * area) * Mathf.PI * 2f / ButterfliesPerParty + 0.5f * Hash(area, k);
                Vector3 land = perches[area * ButterfliesPerParty + k];
                flightAge[i] = -0.25f * k; // one after another
                flightLand[i] = land;
                flightFrom[i] = new Vector3(land.x + Mathf.Cos(turn) * TakeOffReach, 0f, land.z + Mathf.Sin(turn) * TakeOffReach);
                flightTurn[i] = turn;
            }

            flying = true;
        }

        /// <summary>
        /// Where flight <paramref name="index"/> is <paramref name="age"/> seconds in, its heading (degrees), its size (0 to 1)
        /// and its wings' lift (degrees): it hops up from the grass in a short arc, lands on its perch, rests there with its
        /// wings nearly closed, opening them slowly, and fades out small.
        /// </summary>
        public (Vector3 position, float heading, float size, float flap) Flight(int index, float age)
        {
            Vector3 from = flightFrom[index], land = flightLand[index];
            float heading = Mathf.Atan2(land.x - from.x, land.z - from.z) * Mathf.Rad2Deg;
            float grow = Mathf.Clamp01(age / 0.15f), fade = Mathf.Clamp01((age - FlySeconds - RestSeconds) / FadeSeconds);
            float size = grow * grow * (3f - 2f * grow) * (1f - fade * fade * (3f - 2f * fade));
            if (age < FlySeconds)
            {
                float t = Mathf.Clamp01(age / FlySeconds);
                float ease = t * t * (3f - 2f * t);
                Vector3 side = new Vector3(Mathf.Cos(flightTurn[index] + 1.57f), 0f, Mathf.Sin(flightTurn[index] + 1.57f));
                Vector3 at = Vector3.Lerp(from, land, ease) + side * (0.25f * Mathf.Sin(t * Mathf.PI))
                    + Vector3.up * (FlyHeight * Mathf.Sin(t * Mathf.PI) + 0.04f * Mathf.Sin(age * 14f) * (1f - t));
                return (at, heading, size, FlapDegrees * (0.5f + 0.5f * Mathf.Sin(age * Mathf.PI * 2f * FlapsPerSecond)));
            }

            float open = 0.5f + 0.5f * Mathf.Sin((age - FlySeconds) * Mathf.PI * 1.2f);
            return (land, heading, size, RestFlapDegrees - 14f * open);
        }

        /// <summary>How far the world round the lot has turned to the park's (0 the dump's, 1 the park's) at <paramref name="fraction"/> cleaned.</summary>
        public static float Background(float fraction)
        {
            float t = Mathf.Clamp01((fraction - BackgroundStart) / (1f - BackgroundStart));
            return t * t * (3f - 2f * t);
        }

        /// <summary>The world's turn now (the park's whole once it is revealed).</summary>
        public float BackgroundNow => park ? 1f : Background(Mathf.Max(0f, cleaned));

        /// <summary>The share of an area's cleaning a point at <paramref name="order"/> of its patch waits for.</summary>
        public static float Start(float order) => Mathf.Max(0f, order) * Spread;

        /// <summary>How green a point at <paramref name="order"/> of a patch is (0 the dump's, 1 the park's) when the area is <paramref name="areaState"/> clean.</summary>
        public static float Green(float areaState, float order)
        {
            float t = Mathf.Clamp01((areaState - Start(order)) / Edge);
            return t * t * (3f - 2f * t);
        }

        /// <summary>
        /// Where <paramref name="point"/> stands in the patch of area <paramref name="area"/> (middle <paramref name="center"/>):
        /// its distance over <paramref name="reach"/>, the edge wandering by <paramref name="edgeNoise"/> metres.
        /// </summary>
        public static float Order(Vector3 point, Vector3 center, int area, float reach, float edgeNoise)
        {
            float dx = point.x - center.x, dz = point.z - center.z;
            float wander = edgeNoise * Noise(point + new Vector3(area * 7.1f, 0f, area * 3.3f), EdgeFrequency);
            return Mathf.Max(0f, Mathf.Sqrt(dx * dx + dz * dz) + wander) / reach;
        }

        /// <summary>How much <paramref name="point"/> belongs to the villain's place (1 inside, 0 outside, a soft rim between).</summary>
        public static float ParkMask(Vector3 point, Vector3 center, float reach, float edgeNoise)
        {
            float dx = point.x - center.x, dz = point.z - center.z;
            float d = Mathf.Sqrt(dx * dx + dz * dz) + edgeNoise * Noise(point, ParkFrequency) - reach;
            float t = Mathf.Clamp01((d + ParkRim) / (2f * ParkRim));
            return 1f - t * t * (3f - 2f * t);
        }

        /// <summary>Smooth value noise in -1..1 over the lot (fixed: the same lot on every build and device).</summary>
        public static float Noise(Vector3 point, float frequency)
        {
            float x = point.x * frequency + 31.7f, z = point.z * frequency + 17.3f;
            int ix = Mathf.FloorToInt(x), iz = Mathf.FloorToInt(z);
            float fx = x - ix, fz = z - iz;
            fx = fx * fx * (3f - 2f * fx);
            fz = fz * fz * (3f - 2f * fz);
            float a = Hash(ix, iz), b = Hash(ix + 1, iz), c = Hash(ix, iz + 1), d = Hash(ix + 1, iz + 1);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fz);
        }

        private static float Hash(int x, int z)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + z * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xffff) / 32767.5f - 1f;
            }
        }

        /// <summary>
        /// A piece's size <paramref name="t"/> of the way through its pop (0 to 1): it grows past its size and settles back,
        /// a little jump (the last 30% of the way settles from 1.15).
        /// </summary>
        public static float Pop(float t)
        {
            t = Mathf.Clamp01(t);
            if (t < 0.7f)
            {
                float u = t / 0.7f;
                return 1.15f * (1f - (1f - u) * (1f - u));
            }

            float v = (t - 0.7f) / 0.3f;
            return Mathf.Lerp(1.15f, 1f, v * v * (3f - 2f * v));
        }

        /// <summary>How green vertex <paramref name="vertex"/> is now (0 the dump's, 1 the park's).</summary>
        public float GreenAt(int vertex)
        {
            Prepare();
            int count = areaStates.Length;
            // The end of the cleaning greens what no patch reached.
            float green = Green(areaStates[count - 1], 1f);
            int row = vertex * count;
            for (int a = 0; a < count; a++)
            {
                float state = areaStates[a];
                if (state > 0f)
                {
                    green = Mathf.Max(green, Green(state, orders[row + a]));
                }
            }

            green = Mathf.Max(green, BackgroundNow * far[vertex]); // the rim no patch reaches follows the world round it
            float mask = parkMask[vertex];
            return green * (1f - mask) + (park ? mask : 0f);
        }

        private void Paint()
        {
            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = Color32.Lerp(dirty[i], clean[i], GreenAt(i));
            }

            painted.SetColors(colors);
            float world = BackgroundNow;
            for (int s = 0; s < scenery.Length; s++)
            {
                Color32[] from = sceneryDirty[s], to = sceneryClean[s], into = sceneryColors[s];
                for (int i = 0; i < into.Length; i++)
                {
                    into[i] = Color32.Lerp(from[i], to[i], world);
                }

                sceneryPainted[s].SetColors(into);
            }

            ShowSky(SkyLook.Lerp(dumpSky, parkSky, world));
        }

        /// <summary>Writes a sky into the kit's global sky values (raw sRGB, as its palette applier does) and the haze.</summary>
        private static void ShowSky(SkyLook sky)
        {
            Shader.SetGlobalVector(ToonShaderIds.SkyTop, new Vector4(sky.top.r, sky.top.g, sky.top.b, 1f));
            Shader.SetGlobalVector(ToonShaderIds.SkyBottom, new Vector4(sky.bottom.r, sky.bottom.g, sky.bottom.b, 1f));
            RenderSettings.fogColor = sky.fog;
        }

        private void LateUpdate()
        {
            Advance(Time.deltaTime);
            Frame(null);
        }

        /// <summary>Moves the pops and the parties <paramref name="dt"/> seconds on (every frame; captures call it).</summary>
        public void Advance(float dt)
        {
            Prepare();
            for (int i = 0; i < ages.Length; i++)
            {
                if (ages[i] >= 0f && ages[i] < popSeconds)
                {
                    ages[i] = Mathf.Min(popSeconds, ages[i] + dt);
                    laidOut = false; // a piece popping: the batches change this frame
                }
            }

            AgeFlights(dt);
        }

        private void OnDestroy()
        {
            Release();
        }

        /// <summary>Frees the batches and puts the ground's own mesh back (the painted copy is destroyed).</summary>
        public void Release()
        {
            batches?.Dispose();
            shadowBatches?.Dispose();
            flightBatches?.Dispose();
            batches = null;
            shadowBatches = null;
            flightBatches = null;
            flying = false;
            if (painted != null)
            {
                if (ground != null && ground.sharedMesh == painted)
                {
                    ground.sharedMesh = source;
                }

                if (Application.isPlaying)
                {
                    Destroy(painted);
                }
                else
                {
                    DestroyImmediate(painted);
                }

                painted = null;
            }

            if (sceneryPainted != null)
            {
                for (int i = 0; i < sceneryPainted.Length; i++)
                {
                    if (scenery[i] != null && scenery[i].sharedMesh == sceneryPainted[i])
                    {
                        scenery[i].sharedMesh = sceneryOwn[i];
                    }

                    if (Application.isPlaying)
                    {
                        Destroy(sceneryPainted[i]);
                    }
                    else
                    {
                        DestroyImmediate(sceneryPainted[i]);
                    }
                }

                sceneryPainted = null;
                ShowSky(dumpSky);
            }

            cleaned = -1f;
            paintedAt = -1f;
            laidOut = false;
        }

        /// <summary>The size of piece <paramref name="index"/> now (1 whole; 0 not there).</summary>
        public float Size(int index)
        {
            Prepare();
            float age = ages[index];
            if (blooms[index].leaves)
            {
                if (age < 0f)
                {
                    return 1f; // the dump's piece, still there
                }

                float t = Mathf.Clamp01(age / popSeconds);
                return 1f - t * t * (3f - 2f * t);
            }

            return age < 0f ? 0f : Pop(age / popSeconds);
        }

        /// <summary>
        /// Draws the pieces there now (for <paramref name="camera"/> only, or every camera when null); captures call it. The
        /// batches are laid out again only when a piece pops, the cleaning changes or the shadows' detail does: a lot at rest
        /// is only drawn.
        /// </summary>
        public void Frame(Camera camera)
        {
            Prepare();
            if (!laidOut || laidOutSimpleShadows != StageDetail.SimpleShadows || laidOutSparseGround != StageDetail.SparseGround)
            {
                LayOut();
            }

            shadowBatches.Draw(camera);
            batches.Draw(camera);
            if (flying)
            {
                LayOutFlights();
                flightBatches.Draw(camera);
            }
        }

        private void AgeFlights(float dt)
        {
            if (!flying)
            {
                return;
            }

            bool any = false;
            for (int i = 0; i < flightAge.Length; i++)
            {
                if (flightAge[i] == NotFlying)
                {
                    continue;
                }

                flightAge[i] += dt;
                if (flightAge[i] >= FlightSeconds)
                {
                    flightAge[i] = NotFlying;
                    continue;
                }

                any = true;
            }

            flying = any;
        }

        private void LayOutFlights()
        {
            flightBatches.Clear();
            for (int i = 0; i < flightAge.Length; i++)
            {
                float age = flightAge[i];
                if (age == NotFlying || age < 0f)
                {
                    continue;
                }

                (Vector3 at, float heading, float size, float flap) = Flight(i, age);
                if (size <= 0f)
                {
                    continue;
                }

                Quaternion body = Quaternion.Euler(0f, heading, 0f);
                Quaternion lift = Quaternion.Euler(0f, 0f, -flap);
                int look = i % butterflies.Length;
                float scale = ButterflyScale * size;
                flightBatches.Add(look, at, body * lift, scale);
                flightBatches.Add(look, at, body * Quaternion.Euler(0f, 180f, 0f) * lift, scale);
            }
        }

        private void LayOut()
        {
            laidOut = true;
            laidOutSimpleShadows = StageDetail.SimpleShadows;
            laidOutSparseGround = StageDetail.SparseGround;
            batches.Clear();
            shadowBatches.Clear();
            for (int i = 0; i < blooms.Length; i++)
            {
                float size = Size(i);
                if (size <= 0f)
                {
                    continue;
                }

                Bloom bloom = blooms[i];
                if (laidOutSparseGround && covers[bloom.look])
                {
                    continue;
                }

                float scale = bloom.scale * size;
                batches.Add(bloom.look, bloom.position, bloom.rotation, scale);
                int shadow = shadowOf[bloom.look];
                if (shadow >= 0 && !laidOutSimpleShadows)
                {
                    shadowBatches.Add(shadow, bloom.position, Quaternion.identity, scale);
                }
            }
        }
    }
}
