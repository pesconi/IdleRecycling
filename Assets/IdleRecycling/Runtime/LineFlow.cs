using System;
using JungleDegree.StudioKit.ItemFlow;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The junk on its way down the line, on the kit's item flow (<see cref="ItemFlowSimulation"/>, fixed arrays, one
    /// <c>Step</c> per frame): thrown into the funnel by the Bibopzis, along the belt, through the crusher (a station: it
    /// comes out a crushed block), round the U of the line (D5), up into the press (a station: it comes out a bale) and on
    /// to the truck that takes it away.
    /// <para>Junk only enters when a Bibopzi throws it in (D5): <see cref="Feed"/> puts a load in the funnel and the
    /// machines take it out at what they can carry (<see cref="Run"/>), so the line runs at the least of the two, as the
    /// economy counts it (<see cref="Economy.LineModel"/>). The funnel holds a bounded amount; what does not fit spills,
    /// like the economy's surplus over what the machines take.</para>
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
        [Tooltip("Per world (WorldLooks): four kinds of junk (the dump's bottle, can, box, bag), the crushed block, the bale.")]
        [SerializeField] private InstancedLook[] looks = new InstancedLook[LookCount];
        [Tooltip("The bale of the press's later models (D22), the same in every world; the first model's is the world's bale look.")]
        [SerializeField] private InstancedLook[] laterBales = new InstancedLook[LineMachines.LastModel];
        [SerializeField, Min(1)] private int worlds = 1;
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
        private double waiting;
        private int belt = -1;
        private int crusherStation = -1;
        private int pressStation = -1;
        private long pastFunnel;
        private long pastOffset;
        private int lookOffset;
        private int baleTier;

        /// <summary>Real items each item on the screen stands for (set by <see cref="Run"/>).</summary>
        public int Batch { get; private set; } = 1;

        /// <summary>Real items that reached the end of the line in the last step.</summary>
        public double StepItems => simulation == null ? 0d : simulation.StepValue;

        /// <summary>Items on the screen (bales) that reached the end of the line in the last step.</summary>
        public int StepBales => simulation == null ? 0 : simulation.StepDelivered;

        /// <summary>Real items thrown into the funnel and not yet taken by the machines.</summary>
        public double Waiting => waiting;

        /// <summary>The middle of the funnel's mouth on its first model (the machines' lift raises it), where loads are thrown.</summary>
        public Vector3 Mouth => segments.Length == 0 ? transform.position : segments[0].Start;

        /// <summary>Items on the line now.</summary>
        public int Count => simulation == null ? 0 : simulation.Count;

        /// <summary>
        /// Items that ever left the funnel's chute onto the belt (it only grows; a cleared line keeps it): the funnel coughs
        /// each one out (IR.4f). Counted after each <see cref="Run"/>, like the two below.
        /// </summary>
        public long PastFunnel => pastFunnel;

        /// <summary>Items in the crusher now (its rollers turn while there is one).</summary>
        public int InCrusher { get; private set; }

        /// <summary>The highest base of an item in the press now (the plate rests on it), or -infinity when it is empty.</summary>
        public float PressTop { get; private set; } = float.NegativeInfinity;

        public int SegmentCount => segments.Length;
        public int MachineOf(int segment) => segmentMachine != null && segment < segmentMachine.Length ? segmentMachine[segment] : -1;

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
            if (looks == null || worlds < 1 || looks.Length != LookCount * worlds)
            {
                return "the line needs " + LookCount + " looks a world";
            }

            if (laterBales == null || laterBales.Length != LineMachines.LastModel)
            {
                return "the line needs a bale per later model of the press";
            }

            foreach (InstancedLook[] group in new[] { looks, laterBales })
            {
                foreach (InstancedLook look in group)
                {
                    string problem = look.Validate();
                    if (problem != null)
                    {
                        return problem;
                    }
                }
            }

            if (segmentMachine == null || segmentMachine.Length != segments.Length)
            {
                return "every segment needs its machine (-1 for none)";
            }

            string error = ItemPath.Validate(segments);
            return error ?? ItemFlowSimulation.Validate(new ItemPath(segments), Settings(capacity, gravity));
        }

        /// <summary>The line carries world <paramref name="world"/>'s junk from now on (D18).</summary>
        public void SetWorld(int world)
        {
            lookOffset = WorldLooks.Offset(world, looks.Length, worlds);
        }

        /// <summary>The bales come out as model <paramref name="tier"/> of the press makes them (D22), those on the line too.</summary>
        public void SetBaleTier(int tier)
        {
            baleTier = Mathf.Clamp(tier, 0, LineMachines.LastModel);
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
            // One batch: the worlds' looks, then the later bales.
            var all = new InstancedLook[looks.Length + laterBales.Length];
            looks.CopyTo(all, 0);
            laterBales.CopyTo(all, looks.Length);
            batches = new InstancedBatches(all, capacity, gameObject.layer);
            lifts = new float[segments.Length];
            keys = new float[capacity];
            order = new int[capacity];

            // The machines' stretches of the path: the first belt after the funnel's falls, the first station (the crusher)
            // and the last (the press).
            for (int i = 0; i < segments.Length; i++)
            {
                if (belt < 0 && segments[i].Kind == ItemSegmentKind.Conveyor)
                {
                    belt = i;
                }

                if (segments[i].Kind == ItemSegmentKind.Station)
                {
                    crusherStation = crusherStation < 0 ? i : crusherStation;
                    pressStation = i;
                }
            }
        }

        // What the machines show (IR.4f): counted over the items once per step, nothing allocated.
        private void Survey()
        {
            int inCrusher = 0;
            long past = simulation.TotalDelivered;
            float top = float.NegativeInfinity;
            for (int i = 0; i < simulation.Count; i++)
            {
                int segment = simulation.SegmentOf(i);
                if (segment >= belt)
                {
                    past++;
                }

                if (segment == crusherStation)
                {
                    inCrusher++;
                }
                else if (segment == pressStation)
                {
                    top = Mathf.Max(top, simulation.PositionOf(i).y + lifts[segment]);
                }
            }

            pastFunnel = past + pastOffset;
            InCrusher = inCrusher;
            PressTop = top;
        }

        /// <summary>Raises a segment by <paramref name="lift"/> metres (its machine grew).</summary>
        public void SetLift(int segment, float lift)
        {
            Prepare();
            lifts[segment] = lift;
        }

        /// <summary>
        /// A Bibopzi threw <paramref name="items"/> real items into the funnel; it holds at most <paramref name="most"/> (or
        /// the one load, if bigger): the rest spills, as the economy's surplus over what the machines take.
        /// </summary>
        public void Feed(double items, double most)
        {
            if (items > 0d && !double.IsInfinity(items))
            {
                waiting = Math.Min(Math.Max(most, items), waiting + items);
            }
        }

        /// <summary>
        /// Moves the line <paramref name="deltaTime"/> seconds: the machines take the thrown junk out of the funnel at up to
        /// <paramref name="capacity"/> real items a second (in batches of <see cref="Batch"/>), everything moving at
        /// <paramref name="speed"/> times the path's own speeds. <see cref="StepItems"/> then holds the real items that
        /// reached the end.
        /// </summary>
        public void Run(float deltaTime, double capacity, float speed)
        {
            Prepare();
            speed = Mathf.Max(0.1f, speed);
            Batch = BatchFor(capacity, visualRate);
            double rate = waiting >= Batch && capacity > 0d && deltaTime > 0f ? Math.Min(capacity, waiting / deltaTime) : 0d;
            long before = simulation.TotalDelivered + simulation.Count;
            simulation.TrySetItemValue(Batch);
            simulation.TrySetSpawnPerSecond(rate > 0d ? (float)(rate / Batch / speed) : 0f);
            simulation.Step(deltaTime * speed, null, null);
            long spawned = simulation.TotalDelivered + simulation.Count - before;
            waiting = Math.Max(0d, waiting - spawned * (double)Batch);
            Survey();
        }

        /// <summary>Removes every item and the junk in the funnel (a new terrain starts with an empty line).</summary>
        public void Clear()
        {
            simulation?.Clear();
            waiting = 0d;
            // The funnel goes on counting from where it was: it only coughs for what leaves it from now on.
            pastOffset = pastFunnel - (simulation?.TotalDelivered ?? 0L);
            InCrusher = 0;
            PressTop = float.NegativeInfinity;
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
                if (segments[segment].Kind == ItemSegmentKind.Station
                    || (segments[segment].Kind == ItemSegmentKind.Conveyor && segments[segment].Start.y == segments[segment].End.y))
                {
                    rotation = Quaternion.Euler(0f, spin, 0f); // lying on a belt or the pile, upright in a machine (the press's plate comes down on it)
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

                int index = look == BaleLook && baleTier > 0 ? looks.Length + baleTier - 1 : lookOffset + look;
                batches.Add(index, position, rotation, 1f);
            }

            batches.Draw(camera);
        }
    }
}
