using System;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioCast;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The Bibopzis at work on the lot (decisions D4, D5): each one walks to junk lying on the field (a piece of the lot still
    /// there, junk the villain threw, or the foot of the heap), picks a load up, carries it down to the funnel and throws it
    /// in, again and again. A trip lasts the economy's <see cref="LineTuning.TripSeconds"/> to the area being cleaned (IR.4e: it grows as the
    /// nearer areas are cleaned, and the walk keeps the cast's pace), and shorter while thrown junk lies near; a Bibopzi the
    /// throw hit is dented and goes to the workshop to be mended, on the economy's clock (D13, <see cref="Repair"/>) (<see cref="LineCrew"/>). The load flies from the hands into the funnel's
    /// mouth in an arc, and only then does it reach the line (<see cref="Run"/> counts the loads that landed), so what the
    /// player sees is what the line gets. In cover they crouch where they are; at the park's party they cheer. Up to
    /// <see cref="Most"/> are shown, the rest are a number on the HUD. The figures are the studio cast's
    /// <see cref="BibopziStage"/> on its moves sheet (K.26: walk, pick, carry, take cover, dizzy, in four headings, one
    /// instanced draw): the crew only says where each one is, which way it goes and what it does (<see cref="Pose"/>).
    /// Contact shadows and the loads (thrown, and carried away from the camera, where the sheet's own box hides behind
    /// the body) by <see cref="InstancedBatches"/>; fixed arrays, nothing allocated per frame.
    /// </summary>
    public sealed class HelperCrew : MonoBehaviour
    {
        private const int ShadowLook = 0;
        private const int LoadLook = 0;
        private const int GoldLoadLook = 1;
        private const int BackpackLook = 0;
        private const int ShoesLook = 1;

        [Header("Figures (the studio cast)")]
        [Tooltip("The cast's stage on the moves sheet, with at least Most figures.")]
        [SerializeField] private BibopziStage stage;
        [SerializeField, Min(0.01f)] private float figureSize = 1f;
        [SerializeField] private Color paint = Color.white;
        [Tooltip("Most Bibopzis shown at once; more are counted on the HUD.")]
        [SerializeField, Min(1)] private int most = 8;
        [Tooltip("Seconds a Bibopzi the throw hit stays dizzy on the spot before it goes on, slowly.")]
        [SerializeField, Min(0f)] private float dizzySeconds = 2.5f;

        [Header("The workshop (D13: a hit Bibopzi is dented and goes to be repaired)")]
        [Tooltip("Where the dented Bibopzis wait to be mended (each at its own place around it).")]
        [SerializeField] private Vector3[] workshopSpots = Array.Empty<Vector3>();
        [Tooltip("What the workshop looks at (the dented ones face it).")]
        [SerializeField] private Vector3 workshopBench;
        [Tooltip("The paint of a dented Bibopzi (duller), and how much smaller it looks.")]
        [SerializeField] private Color dentedPaint = new Color(0.62f, 0.6f, 0.6f, 1f);
        [SerializeField, Range(0.6f, 1f)] private float dentedSize = 0.92f;
        [Tooltip("Sparks at the workshop (the lot's puff, emitted small and warm).")]
        [SerializeField] private ParticleSystem sparks;
        [SerializeField] private Color sparkColor = new Color(1f, 0.78f, 0.3f, 1f);
        [SerializeField, Min(0.1f)] private float sparkSeconds = 0.55f;

        [Header("Shadows and loads")]
        [Tooltip("A flat disc of 1 m in the lot's shadow colour.")]
        [SerializeField] private InstancedLook shadow;
        [SerializeField] private float shadowHeight = 0.056f;
        [SerializeField] private float shadowSize = 0.36f;
        [Tooltip("The load (the carry clip's own box): thrown into the funnel, and drawn over a figure carrying away from the camera.")]
        [SerializeField] private InstancedLook load;
        [Tooltip("The same load in gold, thrown while the junk is gold (D13).")]
        [SerializeField] private InstancedLook goldLoad;
        [Tooltip("Height of the hands holding the load up to throw it (metres over the feet).")]
        [SerializeField] private float loadHeight = 1.02f;
        [Tooltip("How high the throw's arc rises over the straight line from the hands to the mouth.")]
        [SerializeField, Min(0f)] private float throwHeight = 0.6f;
        [Tooltip("Carrying away from the camera: the box over the shoulders (height over the feet)...")]
        [SerializeField] private float backCarryHeight = 0.7f;
        [Tooltip("...and nearer the camera than the figure, so it is drawn over the back.")]
        [SerializeField] private float backCarryForward = 0.12f;

        [Header("Where they go")]
        [Tooltip("Beside the funnel, where the loads are thrown in (one per Bibopzi, repeated).")]
        [SerializeField] private Vector3[] dropSpots = Array.Empty<Vector3>();
        [Tooltip("The foot of the heap, for when the lot is clean.")]
        [SerializeField] private Vector3[] heapSpots = Array.Empty<Vector3>();
        [Tooltip("Where they play once the lot is clean (IR.32): 4 stroll points, 2 spots beside the benches, 2 for the ball game.")]
        [SerializeField] private Vector3[] playSpots = Array.Empty<Vector3>();
        [SerializeField] private float feetHeight = 0.06f;
        [SerializeField] private TerrainAreas areas;
        [SerializeField] private TantrumView tantrum;

        [Header("The trip")]
        [Tooltip("Seconds of a trip spent picking the load up and throwing it in (the rest is the walk out and the carry back).")]
        [SerializeField, Min(0.1f)] private float pickSeconds = CrewTrip.PickSeconds;
        [SerializeField, Min(0.1f)] private float dropSeconds = CrewTrip.DropSeconds;
        [Tooltip("The carry back lasts this many times the walk out (the cast walks faster than it carries).")]
        [SerializeField, Range(0.25f, 4f)] private float carryRatio = BibopziMoves.WalkSpeed / BibopziMoves.CarrySpeed;

        [Header("The crew of D19: the specials and the gear past the 8th")]
        [Tooltip("The carrier's thrown load is drawn this much bigger.")]
        [SerializeField, Min(1f)] private float carrierLoadSize = 1.35f;
        [Tooltip("The backpack (worn on the back once the crew has one) and the pair of shoes (under the feet).")]
        [SerializeField] private InstancedLook backpack;
        [SerializeField] private InstancedLook shoes;
        [Tooltip("The backpack's height over the feet and how far behind the figure it hangs (metres at the figure's size).")]
        [SerializeField] private float backpackHeight = 0.34f;
        [SerializeField] private float backpackBehind = 0.1f;
        [Tooltip("Each backpack level past the first makes it this much bigger, up to the most.")]
        [SerializeField, Min(0f)] private float backpackGrowth = 0.07f;
        [SerializeField, Min(1f)] private float backpackMostSize = 1.45f;

        private InstancedBatches shadows;
        private InstancedBatches loads;
        private InstancedBatches gear;
        private float[] paces;
        private float[] carries;
        private int specials;
        private int backpackLevel;
        private int shoesLevel;
        private float shoesPace = 1f;
        private float[] progress;
        private Vector3[] targets;
        private int[] thrownPiece;
        private int[] trips;
        private Vector3[] positions;
        private float[] yaws;
        private CrewMove[] moves;
        private float[] amounts;
        private bool[] loaded;
        private bool[] away;
        private bool[] dented;
        private Vector3[] hitAt;
        private float sparkLeft;
        private bool golden;
        private int shown = -1;
        private bool partying;
        private bool playing;
        private float playClock;
        private bool ballShown;
        private Vector3 ballAt;
        private Vector3 mouth;

        /// <summary>The number of <see cref="playSpots"/> the play needs: 4 stroll points, 2 bench spots, 2 ball spots.</summary>
        public const int PlaySpotCount = 8;

        /// <summary>The distance, in metres, between the two spots beside one bench (one at each end).</summary>
        private const float BenchSpan = 1.9f;
        private const float StrollSeconds = 12f;
        private const float BallSeconds = 2.6f;

        /// <summary>Most Bibopzis shown at once.</summary>
        public int Most => most;

        /// <summary>Bibopzis shown now.</summary>
        public int Shown => Mathf.Max(0, shown);

        public int DrawCalls => (Stage != null ? Stage.DrawCalls : 0) + (shadows?.DrawCalls ?? 0) + (loads?.DrawCalls ?? 0) + (gear?.DrawCalls ?? 0);

        /// <summary>The cast's stage the figures are drawn on (captures enable it and draw it for their camera).</summary>
        public BibopziStage Figures => Stage;

        /// <summary>
        /// The folder under Resources with each shop hat's stage as a prefab (IR.5e): the same stage on that hat's moves sheet
        /// (K.27), named by <see cref="ShopLooks.HatIds"/>. Only the hat worn is in memory, its sheet with it.
        /// </summary>
        public const string HatFolder = "Hats";

        /// <summary>The path of hat <paramref name="hat"/>'s stage under Resources (1: the shop's first hat).</summary>
        public static string HatPath(int hat) => HatFolder + "/" + ShopLooks.HatIds[hat - 1];

        // The stage of the hat worn (the base's until a hat is): an instance of the hat's prefab, under the crew.
        private BibopziStage Stage => worn != null ? worn : stage;
        private BibopziStage worn;
        private int wornHat;

        /// <summary>
        /// The hat the crew wears (0: none, the base; <c>k</c>: the shop's hat <c>k</c>, K.27). True when it changed. A change loads
        /// the hat's stage from Resources and lets the one worn before leave memory; a hat that cannot be loaded leaves the crew
        /// as it was (logged).
        /// </summary>
        public bool Wear(int hat)
        {
            int next = hat <= 0 || hat > ShopLooks.HatIds.Length ? 0 : hat;
            if (next == wornHat)
            {
                return false;
            }

            BibopziStage loaded = null;
            if (next > 0)
            {
                var prefab = Resources.Load<GameObject>(HatPath(next));
                BibopziStage hatStage = prefab != null ? prefab.GetComponent<BibopziStage>() : null;
                string problem = hatStage == null ? "no hat prefab at Resources/" + HatPath(next)
                    : hatStage.FigureCount < most ? "the hat's stage needs " + most + " figures" : hatStage.Validate();
                if (problem != null)
                {
                    Debug.LogError("[HelperCrew] " + problem, this);
                    return false;
                }

                GameObject made = Instantiate(prefab, transform, false);
                made.name = prefab.name;
                if (!Application.isPlaying)
                {
                    made.hideFlags = HideFlags.DontSave; // a capture or a test in the Editor never saves a hat into the scene
                }

                loaded = made.GetComponent<BibopziStage>();
            }

            TakeHatOff();
            stage.gameObject.SetActive(loaded == null); // a stage off releases its batches; the next one takes the figures from the next frame
            worn = loaded;
            wornHat = next;
            if (Application.isPlaying)
            {
                Resources.UnloadUnusedAssets(); // the hat worn before: its moves sheet leaves memory
            }

            return true;
        }

        // Takes the worn hat's stage away now, so the unload right after finds its sheet free.
        private void TakeHatOff()
        {
            if (worn != null)
            {
                DestroyImmediate(worn.gameObject);
            }

            worn = null;
            wornHat = 0;
        }

        public CrewMove MoveOf(int index) => moves[index];

        public string Validate()
        {
            if (dropSpots == null || dropSpots.Length == 0 || heapSpots == null || heapSpots.Length == 0 || areas == null || tantrum == null
                || workshopSpots == null || workshopSpots.Length == 0)
            {
                return "the crew needs drop spots, heap spots, the workshop, the lot and the tantrum";
            }

            if (stage == null || stage.FigureCount < most)
            {
                return "the crew needs the cast's stage with " + most + " figures";
            }


            return stage.Validate() ?? shadow.Validate() ?? load.Validate() ?? goldLoad.Validate() ?? backpack.Validate() ?? shoes.Validate();
        }

        private void Prepare()
        {
            if (shadows != null)
            {
                return;
            }

            shadows = new InstancedBatches(new[] { shadow }, most, gameObject.layer);
            loads = new InstancedBatches(new[] { load, goldLoad }, most, gameObject.layer);
            gear = new InstancedBatches(new[] { backpack, shoes }, most, gameObject.layer);
            paces = new float[most];
            carries = new float[most];
            for (int i = 0; i < most; i++)
            {
                paces[i] = 1f;
                carries[i] = 1f;
            }

            progress = new float[most];
            targets = new Vector3[most];
            thrownPiece = new int[most];
            trips = new int[most];
            positions = new Vector3[most];
            yaws = new float[most];
            moves = new CrewMove[most];
            amounts = new float[most];
            loaded = new bool[most];
            away = new bool[most];
            dented = new bool[most];
            hitAt = new Vector3[most];
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[HelperCrew] " + error, this);
                enabled = false;
            }
        }

        private void OnDestroy()
        {
            if (worn != null && !Application.isPlaying)
            {
                DestroyImmediate(worn.gameObject);
            }

            shadows?.Dispose();
            loads?.Dispose();
            gear?.Dispose();
            shadows = null;
            loads = null;
            gear = null;
        }

        /// <summary>Where Bibopzi <paramref name="index"/> stands now.</summary>
        public Vector3 Spot(int index)
        {
            Prepare();
            return positions[Mathf.Clamp(index, 0, most - 1)];
        }

        /// <summary>Shows <paramref name="helpers"/> Bibopzis (up to <see cref="Most"/>); true when one more arrived.</summary>
        public bool SetCount(int helpers)
        {
            Prepare();
            int count = Mathf.Clamp(helpers, 0, most);
            if (count == shown)
            {
                return false;
            }

            bool first = shown < 0;
            for (int i = Mathf.Max(0, shown); i < count; i++)
            {
                // A new Bibopzi starts at its place by the funnel and sets off for a load.
                positions[i] = Drop(i);
                progress[i] = 0f;
                trips[i] = 0;
                thrownPiece[i] = -1;
                moves[i] = CrewMove.Stand;
                loaded[i] = false;
                away[i] = false;
                dented[i] = false;
                NewTarget(i);
            }

            bool arrived = !first && count > shown;
            shown = count;
            if (first)
            {
                Scatter(); // the crew of a game just opened is already at work, each at its own point of the trip
            }

            return arrived;
        }

        /// <summary>Spreads the shown Bibopzis over the trip (golden-ratio steps), so no two walk in step.</summary>
        public void Scatter()
        {
            Prepare();
            for (int i = 0; i < Shown; i++)
            {
                progress[i] = Mathf.Repeat(i * 0.618034f, 1f);
            }
        }

        /// <summary>Where the loads land: the funnel's mouth on the model shown now.</summary>
        public void SetMouth(Vector3 point)
        {
            mouth = point;
        }

        /// <summary>
        /// The crew of D19 from the economy: the specials (the first slots, in the shop's order: own paint, the runner's pace,
        /// the carrier's load) and the gear past the 8th (the backpack, the shoes, which also quicken every walk). Cheap: call it
        /// when the rates change.
        /// </summary>
        public void SetCrew(in LineRates rates, int specialMask, LineTuning tuning)
        {
            Prepare();
            specials = specialMask;
            backpackLevel = rates.Backpack;
            shoesLevel = rates.Shoes;
            shoesPace = 1f + (float)(tuning.ShoesStep * rates.Shoes);
            for (int i = 0; i < most; i++)
            {
                paces[i] = shoesPace;
                carries[i] = 1f;
            }

            int runner = LineModel.SlotOf(SeedItem.Runner, specialMask);
            int carrier = LineModel.SlotOf(SeedItem.Carrier, specialMask);
            if (runner >= 0 && runner < most)
            {
                paces[runner] *= (float)tuning.RunnerPace;
            }

            if (carrier >= 0 && carrier < most)
            {
                carries[carrier] = (float)tuning.CarrierLoad;
            }
        }

        /// <summary>
        /// What the shown crew lands in one trip's time, in plain loads (each one's pace times its load): a landed load of
        /// <see cref="Run"/> is worth the crew's items over a trip divided by this, so what lands is what the economy brings.
        /// </summary>
        public float LoadsPerTrip
        {
            get
            {
                Prepare();
                float sum = 0f;
                for (int i = 0; i < Shown; i++)
                {
                    sum += paces[i] * carries[i];
                }

                return sum;
            }
        }

        /// <summary>Bibopzi <paramref name="index"/>'s paint: a special's own, or the crew's.</summary>
        public Color PaintOf(int index)
        {
            int bit = SpecialBitOf(index);
            return bit >= 0 ? ShopLooks.SpecialColors[bit] : paint;
        }

        /// <summary>The body of Bibopzi <paramref name="index"/> in the shop's pictures: 0 the crew's colour, <c>k + 1</c> special <c>k</c>'s.</summary>
        public int BodyOf(int index) => SpecialBitOf(index) + 1;

        /// <summary>The hat the crew wears (0: none).</summary>
        public int WornHat => wornHat;

        // The special (bit) that is Bibopzi <paramref name="index"/>, in the order the specials are in the crew; -1 for a plain one.
        private int SpecialBitOf(int index)
        {
            int slot = 0;
            for (int bit = 0; bit < LineTuning.SpecialCount; bit++)
            {
                if (((specials >> bit) & 1) == 0)
                {
                    continue;
                }

                if (slot == index)
                {
                    return bit;
                }

                slot++;
            }

            return -1;
        }

        /// <summary>The Bibopzis cheer at the park's party now (they do not play meanwhile).</summary>
        public bool Partying => partying;

        /// <summary>The park's party: every Bibopzi cheers where it is (false: back to work).</summary>
        public void SetParty(bool on)
        {
            partying = on;
        }

        /// <summary>
        /// The lot is clean and the park not yet shown (IR.32): the Bibopzis stop fetching junk and play on the lot (stroll,
        /// stand by the benches, toss a ball). False: back to work.
        /// </summary>
        public void SetPlaying(bool on)
        {
            on &= playSpots != null && playSpots.Length >= PlaySpotCount;
            if (playing == on)
            {
                return;
            }

            playing = on;
            playClock = 0f;
            ballShown = false;
            if (!on)
            {
                for (int i = 0; i < progress?.Length; i++)
                {
                    progress[i] = 0f; // back at the funnel, from the start of a trip
                    positions[i] = Drop(i);
                    NewTarget(i);
                }
            }
        }

        /// <summary>True while the crew plays on the clean lot (<see cref="SetPlaying"/>).</summary>
        public bool Playing => playing;

        /// <summary>
        /// Moves every shown Bibopzi <paramref name="deltaTime"/> seconds along its trip (the economy's
        /// <see cref="LineTuning.TripSeconds"/> when <paramref name="cleaned"/> of the lot is clean), as <paramref name="crew"/> leaves it (cover, a hit, junk near the line), and
        /// tells the cast's stage where each one is and what it does. Returns the loads that landed in the funnel, in plain loads (a
        /// carrier's counts for its load; <see cref="LoadsPerTrip"/>).
        /// </summary>
        public float Run(float deltaTime, LineCrew crew, LineTuning tuning, float cleaned)
        {
            Prepare();
            float landed = 0f;
            float tripSeconds = Mathf.Max(0.5f, (float)tuning.TripSeconds(cleaned));
            float pickShare = pickSeconds / tripSeconds;
            float dropShare = dropSeconds / tripSeconds;
            golden = crew != null && crew.ValueFactor > 1d;
            float near = crew != null && crew.NearLeft > 0d ? 1f / Mathf.Max(0.1f, (float)tuning.NearTripFraction) : 1f;
            bool spark = false;
            sparkLeft -= deltaTime;
            if (sparkLeft <= 0f)
            {
                sparkLeft += sparkSeconds;
                spark = true;
            }

            playClock += deltaTime;
            ballShown = false;
            for (int i = 0; i < Shown; i++)
            {
                if (partying)
                {
                    moves[i] = CrewMove.Stand;
                    amounts[i] = 0f;
                    loaded[i] = false;
                    dented[i] = false;
                    continue;
                }

                if (playing)
                {
                    Play(i);
                    continue;
                }

                bool repairing = crew != null && crew.InRepair(i);
                if (repairing || away[i])
                {
                    Repair(i, crew, repairing, spark);
                    continue;
                }

                if (crew != null && crew.Covering)
                {
                    moves[i] = CrewMove.Cover;
                    loaded[i] = false;
                    continue;
                }

                float speed = near * paces[i];
                CrewMove before = CrewTrip.Stage(progress[i], pickShare, dropShare, out float was, carryRatio);
                progress[i] += deltaTime * speed / tripSeconds;
                if (progress[i] >= 1f)
                {
                    progress[i] -= 1f;
                    trips[i]++;
                    NewTarget(i);
                }

                CrewMove move = CrewTrip.Stage(progress[i], pickShare, dropShare, out float along, carryRatio);
                if (before == CrewMove.Drop && was < CrewTrip.ThrowLands && (move != CrewMove.Drop || along >= CrewTrip.ThrowLands))
                {
                    landed += carries[i]; // the load went into the funnel's mouth
                }

                if (before == CrewMove.Pick && move == CrewMove.Carry && thrownPiece[i] >= 0)
                {
                    tantrum.Take(thrownPiece[i]); // the thrown piece goes up with the load
                    thrownPiece[i] = -1;
                }

                Vector3 drop = Drop(i);
                Vector3 from = positions[i];
                switch (move)
                {
                    case CrewMove.Walk:
                        positions[i] = Vector3.Lerp(drop, targets[i], Ease(along));
                        break;
                    case CrewMove.Pick:
                        positions[i] = targets[i];
                        break;
                    case CrewMove.Carry:
                        positions[i] = Vector3.Lerp(targets[i], drop, Ease(along));
                        break;
                    default:
                        positions[i] = drop;
                        break;
                }

                yaws[i] = move == CrewMove.Drop ? CrewTrip.Facing(positions[i], mouth, yaws[i]) : CrewTrip.Facing(from, positions[i], yaws[i]);
                moves[i] = move;
                amounts[i] = along;
                loaded[i] = move == CrewMove.Carry;
            }

            Pose();
            return landed;
        }

        // A clean lot (IR.32): four kinds by place in the crew: strolling between two points, standing by a bench, and the two
        // sides of a ball toss. Under reduced motion they stand where they would be, and the ball stays in the box.
        private void Play(int i)
        {
            bool calm = ReduceMotion.Active;
            int kind = i % 4;
            int group = i / 4;
            amounts[i] = 0f;
            loaded[i] = false;
            dented[i] = false;
            if (kind == 0)
            {
                Vector3 a = PlaySpot(group * 2);
                Vector3 b = PlaySpot(group * 2 + 1);
                float phase = calm ? 0f : Mathf.Repeat(playClock / StrollSeconds + i * 0.31f, 1f);
                float leg = phase < 0.4f ? phase / 0.4f : phase >= 0.5f && phase < 0.9f ? 1f - (phase - 0.5f) / 0.4f : phase < 0.5f ? 1f : 0f;
                bool walking = phase < 0.4f || (phase >= 0.5f && phase < 0.9f);
                Vector3 from = positions[i];
                positions[i] = Vector3.Lerp(a, b, Ease(leg));
                moves[i] = walking ? CrewMove.Walk : CrewMove.Stand;
                yaws[i] = walking ? CrewTrip.Facing(from, positions[i], yaws[i]) : yaws[i];
                return;
            }

            if (kind == 1)
            {
                // Stands beside the bench (IR.33, D45), whole and level with it; a second one takes its other end.
                Vector3 spot = PlaySpot(4 + group % 2);
                spot.x -= group / 2 % 2 * BenchSpan;
                positions[i] = spot;
                moves[i] = CrewMove.Stand;
                return;
            }

            // The ball: kind 2 stands at one end, kind 3 at the other, a pair side by side with the next group shifted back.
            Vector3 shift = new Vector3(0f, 0f, -0.9f * group);
            Vector3 here = PlaySpot(kind == 2 ? 6 : 7) + shift;
            Vector3 there = PlaySpot(kind == 2 ? 7 : 6) + shift;
            positions[i] = here;
            yaws[i] = CrewTrip.Facing(here, there, yaws[i]);
            moves[i] = CrewMove.Stand;
            if (kind != 2 || i + 1 >= Shown || calm)
            {
                return; // the first of the pair drives the toss, when its partner is there
            }

            float turn = Mathf.Repeat(playClock / BallSeconds + group * 0.17f, 1f);
            bool outward = turn < 0.5f;
            float u = outward ? turn * 2f : (turn - 0.5f) * 2f;
            Vector3 start = outward ? here : there;
            Vector3 end = outward ? there : here;
            ballAt = Vector3.Lerp(start, end, u) + Vector3.up * (0.55f + 2.2f * u * (1f - u));
            ballShown = true;
            // Whoever just let go cheers for a moment; the other waits with arms down.
            if (u < 0.3f)
            {
                moves[outward ? i : i + 1] = CrewMove.Drop;
            }
        }

        private Vector3 PlaySpot(int index)
        {
            Vector3 spot = playSpots[index % PlaySpotCount];
            return new Vector3(spot.x, feetHeight, spot.z);
        }

        /// <summary>
        /// Bibopzi <paramref name="index"/> is dented and away being repaired (D13), on the economy's clock: dizzy where it was
        /// hit, a limp to its place at the workshop, dizzy there under the sparks while it is mended, and a walk back, mended,
        /// to its spot by the funnel, which it reaches as the repair ends; then it sets off for a load again.
        /// </summary>
        private void Repair(int index, LineCrew crew, bool repairing, bool spark)
        {
            if (!repairing)
            {
                // Mended: back at work from its spot by the funnel.
                away[index] = false;
                dented[index] = false;
                positions[index] = Drop(index);
                progress[index] = 0f;
                NewTarget(index);
                moves[index] = CrewMove.Stand;
                return;
            }

            if (!away[index])
            {
                away[index] = true;
                hitAt[index] = positions[index];
                loaded[index] = false;
                if (thrownPiece[index] >= 0)
                {
                    tantrum.Take(thrownPiece[index]); // the piece it went for is lost in the fall
                    thrownPiece[index] = -1;
                }
            }

            float total = Mathf.Max(0.1f, (float)crew.RepairLength(index));
            float left = (float)crew.RepairLeft(index);
            float elapsed = total - left;
            float pace = BibopziMoves.WalkSpeed * figureSize;
            Vector3 place = WorkshopPlace(index);
            Vector3 drop = Drop(index);
            float limp = Mathf.Min(Vector3.Distance(hitAt[index], place) / (0.6f * pace), 0.35f * total);
            float back = Mathf.Min(Vector3.Distance(place, drop) / pace, 0.3f * total);
            Vector3 from = positions[index];
            amounts[index] = 0f;
            if (elapsed < dizzySeconds)
            {
                positions[index] = hitAt[index];
                moves[index] = CrewMove.Dizzy;
                dented[index] = true;
            }
            else if (elapsed < dizzySeconds + limp)
            {
                positions[index] = Vector3.Lerp(hitAt[index], place, Ease((elapsed - dizzySeconds) / Mathf.Max(0.01f, limp)));
                moves[index] = CrewMove.Limp;
                dented[index] = true;
            }
            else if (left > back)
            {
                positions[index] = place;
                moves[index] = CrewMove.Dizzy;
                dented[index] = left > back + 1f; // mended a moment before it leaves
                yaws[index] = CrewTrip.Facing(place, workshopBench, yaws[index]);
                if (spark && dented[index] && sparks != null)
                {
                    var burst = new ParticleSystem.EmitParams
                    {
                        position = place + Vector3.up * 0.55f * figureSize,
                        startColor = sparkColor,
                        startSize = 0.06f,
                        startLifetime = 0.45f,
                        velocity = new Vector3(((index * 7 + (int)(elapsed * 10f)) % 5 - 2) * 0.35f, 1.4f, 0.2f),
                    };
                    sparks.Emit(burst, 1);
                }

                return;
            }
            else
            {
                positions[index] = Vector3.Lerp(place, drop, Ease(1f - left / Mathf.Max(0.01f, back)));
                moves[index] = CrewMove.Walk;
                dented[index] = false;
            }

            yaws[index] = CrewTrip.Facing(from, positions[index], yaws[index]);
        }

        /// <summary>True while Bibopzi <paramref name="index"/> shows dented (D13: hit, on its way to the workshop or there).</summary>
        public bool IsDented(int index) => index >= 0 && index < Shown && dented[index];

        /// <summary>Where Bibopzi <paramref name="index"/> waits at the workshop.</summary>
        public Vector3 WorkshopPlace(int index)
        {
            Vector3 spot = workshopSpots[index % workshopSpots.Length];
            return new Vector3(spot.x, feetHeight, spot.z);
        }

        // The cast's stage shows what the crew decided: as many figures as are shown, each at its place, its way and its move;
        // a dented one duller and a little smaller (D13).
        private void Pose()
        {
            BibopziStage figures = Stage;
            figures.Visible = Shown;
            for (int i = 0; i < Shown; i++)
            {
                figures.SetPlace(i, positions[i], YawFor(moves[i], yaws[i]));
                figures.SetPose(i, partying ? BibopziStage.Pose.Cheer : PoseOf(moves[i]));
                figures.SetLook(i, dented[i] ? figureSize * dentedSize : figureSize, dented[i] ? dentedPaint : PaintOf(i));
            }
        }

        /// <summary>The cast's pose of each move (the one place a move becomes a clip of the moves sheet).</summary>
        public static BibopziStage.Pose PoseOf(CrewMove move)
        {
            switch (move)
            {
                case CrewMove.Walk:
                case CrewMove.Limp:
                    return BibopziStage.Pose.Walk;
                case CrewMove.Carry:
                    return BibopziStage.Pose.Carry;
                case CrewMove.Pick:
                    return BibopziStage.Pose.Pick;
                case CrewMove.Drop:
                    return BibopziStage.Pose.Cheer; // arms up: the throw into the funnel
                case CrewMove.Cover:
                    return BibopziStage.Pose.Protect;
                case CrewMove.Dizzy:
                    return BibopziStage.Pose.Dizzy;
                default:
                    return BibopziStage.Pose.Stand;
            }
        }

        // Walking, carrying, picking and dizzy keep the way the Bibopzi goes, throwing faces the funnel; cover and waiting
        // face the camera.
        private static float YawFor(CrewMove move, float yaw)
        {
            return move == CrewMove.Cover || move == CrewMove.Stand ? 0f : yaw;
        }

        /// <summary>
        /// True when a figure heading <paramref name="yaw"/> shows its back on the screen (the moves sheet's "away" block:
        /// the heading is more up the screen than across it, as the cast's shader picks it for a camera looking down -Z).
        /// </summary>
        public static bool ShowsBack(float yaw)
        {
            float radians = yaw * Mathf.Deg2Rad;
            return -Mathf.Cos(radians) > Mathf.Abs(Mathf.Sin(radians));
        }

        private static float Ease(float t) => t * t * (3f - 2f * t);

        private Vector3 Drop(int index)
        {
            Vector3 spot = dropSpots[index % dropSpots.Length];
            return new Vector3(spot.x, feetHeight, spot.z);
        }

        // The next load, on the field (the line lies below it, D5: no walk crosses the machines): thrown junk nearest the
        // funnel first, then a piece still on the lot, then the foot of the heap.
        private void NewTarget(int index)
        {
            Vector3 drop = Drop(index);
            if (tantrum.TryReserve(drop, out int piece, out Vector3 at))
            {
                thrownPiece[index] = piece;
                targets[index] = new Vector3(at.x, feetHeight, at.z);
                return;
            }

            thrownPiece[index] = -1;
            int pick = index * 7 + trips[index] * 13;
            if (!areas.TryPieceOnTheGround(pick, out Vector3 ground))
            {
                ground = heapSpots[(int)((uint)pick % (uint)heapSpots.Length)];
            }

            targets[index] = new Vector3(ground.x, feetHeight, ground.z);
        }

        private void LateUpdate()
        {
            Frame(null);
        }

        /// <summary>
        /// Draws the crew's shadows and the loads (thrown into the funnel, and carried away from the camera) for
        /// <paramref name="camera"/> only, or every camera when null; the cast's stage draws the figures itself. Captures call it.
        /// </summary>
        public void Frame(Camera camera)
        {
            Prepare();
            shadows.Clear();
            loads.Clear();
            gear.Clear();
            for (int i = 0; i < Shown; i++)
            {
                Vector3 feet = positions[i];
                AddGear(i, feet);
                shadows.Add(ShadowLook, new Vector3(feet.x, shadowHeight, feet.z), Quaternion.identity, shadowSize);
                if (!playing && moves[i] == CrewMove.Drop
                    && CrewTrip.Thrown(feet + Vector3.up * loadHeight, mouth, amounts[i], throwHeight, out Vector3 flying))
                {
                    // The carry clip holds its own box; throwing, the box goes up over the head and flies into the funnel.
                    loads.Add(golden ? GoldLoadLook : LoadLook, flying, Quaternion.Euler(amounts[i] * 220f, yaws[i], 0f), carries[i] > 1f ? carrierLoadSize : 1f);
                }
                else if (moves[i] == CrewMove.Carry && ShowsBack(yaws[i]))
                {
                    // Seen from behind, the sheet's box is hidden by the body: draw it over the shoulders, on the camera's side.
                    loads.Add(golden ? GoldLoadLook : LoadLook, feet + new Vector3(0f, backCarryHeight, backCarryForward), Quaternion.Euler(0f, yaws[i], 0f), 1f);
                }
            }

            if (ballShown)
            {
                loads.Add(LoadLook, ballAt, Quaternion.Euler(playClock * 300f, playClock * 90f, 0f), 0.45f);
            }

            shadows.Draw(camera);
            loads.Draw(camera);
            gear.Draw(camera);
        }

        // The gear past the 8th (D19): the backpack hangs behind the figure (seen over its back when it walks away, peeking out
        // beside it otherwise), the shoes lie under its feet; both turn with the way the figure faces.
        private void AddGear(int index, Vector3 feet)
        {
            if (backpackLevel <= 0 && shoesLevel <= 0)
            {
                return;
            }

            float yaw = partying ? 0f : YawFor(moves[index], yaws[index]);
            Quaternion turn = Quaternion.Euler(0f, yaw, 0f);
            float size = dented[index] ? figureSize * dentedSize : figureSize;
            if (backpackLevel > 0)
            {
                float grown = Mathf.Min(backpackMostSize, 1f + backpackGrowth * (backpackLevel - 1));
                Vector3 back = turn * Vector3.back * (backpackBehind * size);
                gear.Add(BackpackLook, feet + Vector3.up * (backpackHeight * size) + back, turn, size * grown);
            }

            if (shoesLevel > 0)
            {
                gear.Add(ShoesLook, feet, turn, size);
            }
        }
    }
}
