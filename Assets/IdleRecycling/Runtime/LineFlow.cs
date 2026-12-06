using System;
using JungleDegree.StudioKit.ItemFlow;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The junk on its way down the line, on the kit's item flow (<see cref="ItemFlowSimulation"/>, fixed arrays, one
    /// <c>Step</c> per frame): tossed off the villain into the funnel, along the belt, through the crusher (a station: it
    /// comes out a crushed block), tossed into the press (a station: it comes out a bale) and onto the pile where it is sold.
    /// <para>The line's economy is the game's (<see cref="Economy.LineSession"/>): the flow pays nothing itself. Each item it
    /// carries stands for <see cref="Batch"/> real items (its value is that count), so the screen never shows more than about
    /// <see cref="visualRate"/> items a second whatever the line makes; <see cref="StepItems"/> is what reached the pile in the
    /// last step. The belt's model sets how fast everything moves (<c>speed</c>). Items never overtake one another, so the
    /// n-th item from the front was spawned n-th after the delivered ones: that sequence number picks its kind of junk and
    /// its tumble, stable for its whole trip, with no per-item state.</para>
    /// Drawn in batches by look (<see cref="InstancedBatches"/>); nothing is allocated per frame.
    /// </summary>
    public sealed class LineFlow : MonoBehaviour
    {
        /// <summary>Order of <see cref="looks"/>: the junk kinds first, then the crushed block and the bale.</summary>
        public const int JunkKinds = 4;
        public const int CrushedLook = 4;
        public const int BaleLook = 5;
        public const int LookCount = 6;

        [SerializeField] private ItemSegment[] segments = Array.Empty<ItemSegment>();
        [Tooltip("Most items on the line at once (allocated once).")]
        [SerializeField, Min(8)] private int capacity = 160;
        [Tooltip("Most items a second the screen shows; above it each item stands for several.")]
        [SerializeField, Min(0.5f)] private float visualRate = 5f;
        [SerializeField, Min(0.1f)] private float gravity = 9.81f;
        [Tooltip("Bottle, can, box, bag, crushed block, bale.")]
        [SerializeField] private InstancedLook[] looks = new InstancedLook[LookCount];
        [Tooltip("Sideways scatter of the junk before the crusher (metres).")]
        [SerializeField, Min(0f)] private float scatter = 0.05f;
        [Tooltip("Degrees a falling or tossed item turns per metre.")]
        [SerializeField] private float tumble = 260f;
        [Tooltip("Machine that lifts each segment when it grows (-1 none): 0 funnel, 1 belt, 2 crusher.")]
        [SerializeField] private int[] segmentMachine = Array.Empty<int>();

        private ItemFlowSimulation simulation;
        private InstancedBatches batches;
        private float[] lifts;
        private float[] keys;
        private int[] order;

        /// <summary>Real items each item on the screen stands for (set by <see cref="Run"/>).</summary>
        public int Batch { get; private set; } = 1;

        /// <summary>Real items that reached the pile in the last step.</summary>
        public double StepItems => simulation == null ? 0d : simulation.StepValue;

        /// <summary>Items on the line now.</summary>
        public int Count => simulation == null ? 0 : simulation.Count;

        public int SegmentCount => segments.Length;
        public int MachineOf(int segment) => segmentMachine != null && segment < segmentMachine.Length ? segmentMachine[segment] : -1;

        /// <summary>Where the bales are sold (the end of the line).</summary>
        public Vector3 SellPoint => segments.Length == 0 ? transform.position : segments[segments.Length - 1].End;

        public int DrawCalls => batches == null ? 0 : batches.DrawCalls;

        /// <summary>Real items each screen item stands for at <paramref name="itemsPerSecond"/>, never more than <paramref name="visualRate"/> a second on screen.</summary>
        public static int BatchFor(double itemsPerSecond, float visualRate)
        {
            if (!(itemsPerSecond > visualRate) || double.IsInfinity(itemsPerSecond))
            {
                return 1;
            }

            return (int)Math.Min(1 << 20, Math.Ceiling(itemsPerSecond / visualRate));
        }

        /// <summary>The junk kind (0 to <see cref="JunkKinds"/> - 1) and the tumble seed of the item spawned <paramref name="sequence"/>-th.</summary>
        public static uint Hash(long sequence)
        {
            unchecked
            {
                uint h = (uint)sequence * 2654435761u;
                h ^= h >> 15;
                h *= 2246822519u;
                h ^= h >> 13;
                return h;
            }
        }

        /// <summary>Null when the line can run, otherwise what is wrong.</summary>
        public string Validate()
        {
            if (looks == null || looks.Length != LookCount)
            {
                return "the line needs " + LookCount + " looks";
            }

            foreach (InstancedLook look in looks)
            {
                string problem = look.Validate();
                if (problem != null)
                {
                    return problem;
                }
            }

            if (segmentMachine == null || segmentMachine.Length != segments.Length)
            {
                return "every segment needs its machine (-1 for none)";
            }

            string error = ItemPath.Validate(segments);
            return error ?? ItemFlowSimulation.Validate(new ItemPath(segments), Settings(capacity, gravity));
        }

        private static ItemFlowSettings Settings(int capacity, float gravity) => new ItemFlowSettings(capacity, 0f, 1d, gravity);

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[LineFlow] " + error, this);
                enabled = false;
                return;
            }

            Prepare();
        }

        private void Prepare()
        {
            if (simulation != null)
            {
                return;
            }

            simulation = new ItemFlowSimulation(new ItemPath(segments), Settings(capacity, gravity));
            batches = new InstancedBatches(looks, capacity, gameObject.layer);
            lifts = new float[segments.Length];
            keys = new float[capacity];
            order = new int[capacity];
        }

        /// <summary>Raises a segment by <paramref name="lift"/> metres (its machine grew).</summary>
        public void SetLift(int segment, float lift)
        {
            Prepare();
            lifts[segment] = lift;
        }

        /// <summary>
        /// Moves the line <paramref name="deltaTime"/> seconds: spawns at <paramref name="itemsPerSecond"/> real items (in
        /// batches), everything moving at <paramref name="speed"/> times the path's own speeds. <see cref="StepItems"/> then
        /// holds the real items sold.
        /// </summary>
        public void Run(float deltaTime, double itemsPerSecond, float speed)
        {
            Prepare();
            speed = Mathf.Max(0.1f, speed);
            Batch = BatchFor(itemsPerSecond, visualRate);
            simulation.TrySetItemValue(Batch);
            simulation.TrySetSpawnPerSecond(itemsPerSecond > 0d ? (float)(itemsPerSecond / Batch / speed) : 0f);
            simulation.Step(deltaTime * speed, null, null);
        }

        /// <summary>Removes every item (a new terrain starts with an empty line).</summary>
        public void Clear()
        {
            simulation?.Clear();
        }

        private void LateUpdate()
        {
            Frame(Time.time, null);
        }

        private void OnDestroy()
        {
            batches?.Dispose();
            batches = null;
            simulation = null;
        }

        /// <summary>Draws the items (for <paramref name="camera"/> only, or every camera when null); captures call it.</summary>
        public void Frame(float time, Camera camera)
        {
            Prepare();
            int count = simulation.Count;
            batches.Clear();
            if (count == 0)
            {
                return;
            }

            // Rank by progress along the path: the front item is the oldest.
            for (int i = 0; i < count; i++)
            {
                keys[i] = simulation.SegmentOf(i) * 1000f + simulation.DistanceOf(i);
                order[i] = i;
            }

            for (int i = 1; i < count; i++)
            {
                int item = order[i];
                float key = keys[item];
                int j = i - 1;
                while (j >= 0 && keys[order[j]] < key)
                {
                    order[j + 1] = order[j];
                    j--;
                }

                order[j + 1] = item;
            }

            long first = simulation.TotalDelivered;
            for (int rank = 0; rank < count; rank++)
            {
                int item = order[rank];
                uint hash = Hash(first + rank);
                int segment = simulation.SegmentOf(item);
                int stations = simulation.StationsPassed(item);
                int look = stations == 0 ? (int)(hash % JunkKinds) : stations == 1 ? CrushedLook : BaleLook;
                Vector3 position = simulation.PositionOf(item);
                position.y += lifts[segment];
                float spin = (hash >> 8) % 360u;
                Quaternion rotation;
                if (segments[segment].Kind == ItemSegmentKind.Conveyor && segments[segment].Start.y == segments[segment].End.y)
                {
                    rotation = Quaternion.Euler(0f, spin, 0f); // lying on a belt or the pile
                }
                else
                {
                    float turn = simulation.DistanceOf(item) * tumble;
                    rotation = Quaternion.Euler(turn, spin, turn * 0.6f);
                }

                if (stations == 0)
                {
                    position.x += ((hash >> 20) % 5u - 2f) * 0.5f * scatter;
                }

                batches.Add(look, position, rotation, 1f);
            }

            batches.Draw(camera);
        }
    }
}
