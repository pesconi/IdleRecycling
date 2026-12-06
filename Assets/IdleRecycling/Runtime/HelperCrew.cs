using System;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioCast;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The Bibopzis at work on the lot (decision D4): each one walks to junk lying on the ground (a piece of the lot still
    /// there, junk the villain threw near the line, or the foot of the heap), picks a load up, carries it to the funnel and tips
    /// it in, again and again. A trip lasts the economy's <see cref="LineTuning.TripSeconds"/>, slower for a Bibopzi the throw
    /// hit and shorter while thrown junk lies near (<see cref="LineCrew"/>), so what the player sees is what the line gets. In
    /// cover they crouch where they are; at the park's party they cheer. Up to <see cref="Most"/> are shown, the rest are a
    /// number on the HUD. The figures are the studio cast's <see cref="BibopziStage"/> on its moves sheet (K.26: walk, pick,
    /// carry, take cover, dizzy, in four headings, one instanced draw): the crew only says where each one is, which way it
    /// goes and what it does (<see cref="Pose"/>). Contact shadows and the load tipped into the funnel by
    /// <see cref="InstancedBatches"/>; fixed arrays, nothing allocated per frame.
    /// </summary>
    public sealed class HelperCrew : MonoBehaviour
    {
        private const int ShadowLook = 0;
        private const int LoadLook = 0;

        [Header("Figures (the studio cast)")]
        [Tooltip("The cast's stage on the moves sheet, with at least Most figures.")]
        [SerializeField] private BibopziStage stage;
        [SerializeField, Min(0.01f)] private float figureSize = 1f;
        [SerializeField] private Color paint = Color.white;
        [Tooltip("Most Bibopzis shown at once; more are counted on the HUD.")]
        [SerializeField, Min(1)] private int most = 8;
        [Tooltip("Seconds a Bibopzi the throw hit stays dizzy on the spot before it goes on, slowly.")]
        [SerializeField, Min(0f)] private float dizzySeconds = 2.5f;

        [Header("Shadows and loads")]
        [Tooltip("A flat disc of 1 m in the lot's shadow colour.")]
        [SerializeField] private InstancedLook shadow;
        [SerializeField] private float shadowHeight = 0.056f;
        [SerializeField] private float shadowSize = 0.36f;
        [Tooltip("The load a Bibopzi lifts over its head and tips into the funnel (the carry clip has its own).")]
        [SerializeField] private InstancedLook load;
        [SerializeField] private float loadHeight = 1.02f;

        [Header("Where they go")]
        [Tooltip("Beside the funnel, where the loads are tipped in (one per Bibopzi, repeated).")]
        [SerializeField] private Vector3[] dropSpots = Array.Empty<Vector3>();
        [Tooltip("The foot of the heap, for when the lot is clean.")]
        [SerializeField] private Vector3[] heapSpots = Array.Empty<Vector3>();
        [SerializeField] private float feetHeight = 0.06f;
        [SerializeField] private TerrainAreas areas;
        [SerializeField] private TantrumView tantrum;

        [Header("The trip (shares of its time)")]
        [SerializeField, Range(0.02f, 0.4f)] private float pickShare = 0.12f;
        [SerializeField, Range(0.02f, 0.4f)] private float dropShare = 0.09f;

        private InstancedBatches shadows;
        private InstancedBatches loads;
        private float[] progress;
        private Vector3[] targets;
        private int[] thrownPiece;
        private int[] trips;
        private Vector3[] positions;
        private float[] yaws;
        private CrewMove[] moves;
        private float[] amounts;
        private bool[] loaded;
        private int shown = -1;
        private bool partying;

        /// <summary>Most Bibopzis shown at once.</summary>
        public int Most => most;

        /// <summary>Bibopzis shown now.</summary>
        public int Shown => Mathf.Max(0, shown);

        public int DrawCalls => (stage != null ? stage.DrawCalls : 0) + (shadows?.DrawCalls ?? 0) + (loads?.DrawCalls ?? 0);

        /// <summary>The cast's stage the figures are drawn on (captures enable it and draw it for their camera).</summary>
        public BibopziStage Figures => stage;

        public CrewMove MoveOf(int index) => moves[index];

        public string Validate()
        {
            if (dropSpots == null || dropSpots.Length == 0 || heapSpots == null || heapSpots.Length == 0 || areas == null || tantrum == null)
            {
                return "the crew needs drop spots, heap spots, the lot and the tantrum";
            }

            if (stage == null || stage.FigureCount < most)
            {
                return "the crew needs the cast's stage with " + most + " figures";
            }

            return stage.Validate() ?? shadow.Validate() ?? load.Validate();
        }

        private void Prepare()
        {
            if (shadows != null)
            {
                return;
            }

            shadows = new InstancedBatches(new[] { shadow }, most, gameObject.layer);
            loads = new InstancedBatches(new[] { load }, most, gameObject.layer);
            progress = new float[most];
            targets = new Vector3[most];
            thrownPiece = new int[most];
            trips = new int[most];
            positions = new Vector3[most];
            yaws = new float[most];
            moves = new CrewMove[most];
            amounts = new float[most];
            loaded = new bool[most];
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
            shadows?.Dispose();
            loads?.Dispose();
            shadows = null;
            loads = null;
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

        /// <summary>The park's party: every Bibopzi cheers where it is (false: back to work).</summary>
        public void SetParty(bool on)
        {
            partying = on;
        }

        /// <summary>
        /// Moves every shown Bibopzi <paramref name="deltaTime"/> seconds along its trip (the economy's
        /// <see cref="LineTuning.TripSeconds"/>), as <paramref name="crew"/> leaves it (cover, a hit, junk near the line), and
        /// tells the cast's stage where each one is and what it does.
        /// </summary>
        public void Run(float deltaTime, LineCrew crew, LineTuning tuning)
        {
            Prepare();
            float tripSeconds = Mathf.Max(0.5f, (float)tuning.TripSeconds);
            float hitSpeed = (float)tuning.HitSpeed;
            float dizzyFrom = (float)tuning.HitSeconds - dizzySeconds;
            float near = crew != null && crew.NearLeft > 0d ? 1f / Mathf.Max(0.1f, (float)tuning.NearTripFraction) : 1f;
            for (int i = 0; i < Shown; i++)
            {
                if (partying)
                {
                    moves[i] = CrewMove.Stand;
                    amounts[i] = 0f;
                    loaded[i] = false;
                    continue;
                }

                if (crew != null && crew.Covering)
                {
                    moves[i] = CrewMove.Cover;
                    loaded[i] = false;
                    continue;
                }

                bool hit = crew != null && crew.IsHit(i);
                float speed = (hit ? hitSpeed : 1f) * near;
                CrewMove before = CrewTrip.Stage(progress[i], pickShare, dropShare, out _);
                progress[i] += deltaTime * speed / tripSeconds;
                if (progress[i] >= 1f)
                {
                    progress[i] -= 1f;
                    trips[i]++;
                    NewTarget(i);
                }

                CrewMove move = CrewTrip.Stage(progress[i], pickShare, dropShare, out float along);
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

                yaws[i] = CrewTrip.Facing(from, positions[i], yaws[i]);
                bool dizzy = hit && crew.SlowLeft(i) > dizzyFrom && (move == CrewMove.Walk || move == CrewMove.Carry);
                moves[i] = dizzy ? CrewMove.Dizzy : move;
                amounts[i] = along;
                loaded[i] = move == CrewMove.Carry;
            }

            Pose();
        }

        // The cast's stage shows what the crew decided: as many figures as are shown, each at its place, its way and its move.
        private void Pose()
        {
            stage.Visible = Shown;
            for (int i = 0; i < Shown; i++)
            {
                stage.SetPlace(i, positions[i], YawFor(moves[i], yaws[i]));
                stage.SetPose(i, partying ? BibopziStage.Pose.Cheer : PoseOf(moves[i]));
                stage.SetLook(i, figureSize, paint);
            }
        }

        /// <summary>The cast's pose of each move (the one place a move becomes a clip of the moves sheet).</summary>
        public static BibopziStage.Pose PoseOf(CrewMove move)
        {
            switch (move)
            {
                case CrewMove.Walk:
                    return BibopziStage.Pose.Walk;
                case CrewMove.Carry:
                    return BibopziStage.Pose.Carry;
                case CrewMove.Pick:
                    return BibopziStage.Pose.Pick;
                case CrewMove.Drop:
                    return BibopziStage.Pose.Cheer; // arms up: the load goes over into the funnel
                case CrewMove.Cover:
                    return BibopziStage.Pose.Protect;
                case CrewMove.Dizzy:
                    return BibopziStage.Pose.Dizzy;
                default:
                    return BibopziStage.Pose.Stand;
            }
        }

        // Walking, carrying, picking and dizzy keep the way the Bibopzi goes; tipping, cover and waiting face the camera.
        private static float YawFor(CrewMove move, float yaw)
        {
            return move == CrewMove.Drop || move == CrewMove.Cover || move == CrewMove.Stand ? 0f : yaw;
        }

        private static float Ease(float t) => t * t * (3f - 2f * t);

        private Vector3 Drop(int index)
        {
            Vector3 spot = dropSpots[index % dropSpots.Length];
            return new Vector3(spot.x, feetHeight, spot.z);
        }

        // The next load, on the Bibopzi's own side of the line (it never walks through the machines): thrown junk near the
        // line first, then a piece still on the lot, then the foot of the heap.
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
            float side = Mathf.Sign(drop.x);
            if (!areas.TryPieceOnTheGround(pick, side, out Vector3 ground))
            {
                ground = HeapSpot(pick, side);
            }

            targets[index] = new Vector3(ground.x, feetHeight, ground.z);
        }

        // A heap spot on that side, searched from pick on (any spot when the heap has none there).
        private Vector3 HeapSpot(int pick, float side)
        {
            int count = heapSpots.Length;
            for (int k = 0; k < count; k++)
            {
                Vector3 spot = heapSpots[(int)((uint)(pick + k) % (uint)count)];
                if (spot.x * side >= 0f)
                {
                    return spot;
                }
            }

            return heapSpots[(int)((uint)pick % (uint)count)];
        }

        private void LateUpdate()
        {
            Frame(null);
        }

        /// <summary>
        /// Draws the crew's shadows and the loads going into the funnel (for <paramref name="camera"/> only, or every camera
        /// when null); the cast's stage draws the figures itself. Captures call it.
        /// </summary>
        public void Frame(Camera camera)
        {
            Prepare();
            shadows.Clear();
            loads.Clear();
            for (int i = 0; i < Shown; i++)
            {
                Vector3 feet = positions[i];
                shadows.Add(ShadowLook, new Vector3(feet.x, shadowHeight, feet.z), Quaternion.identity, shadowSize);
                if (moves[i] == CrewMove.Drop && amounts[i] < 0.6f)
                {
                    // The carry clip holds its own package; tipping it in, the load goes up over the head and into the funnel.
                    float lift = 1f + 0.3f * amounts[i];
                    loads.Add(LoadLook, feet + Vector3.up * (loadHeight * lift), Quaternion.Euler(0f, i * 40f, 0f), 1f);
                }
            }

            shadows.Draw(camera);
            loads.Draw(camera);
        }
    }
}
