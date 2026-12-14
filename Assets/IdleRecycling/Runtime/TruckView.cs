using System;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The truck that takes the bales away (decision D5; only a look, no rule nor upgrade of its own): it backs in from the left of the
    /// lower row, the bales the press makes go onto its bed, and it drives off; what it carries is sold when it leaves
    /// (<see cref="Run"/> returns it). Bales that come while it is away hop from the end of the line onto the bale table
    /// beside the press (IR.4f: two by two by two) and, when it is back, hop from the table onto its bed one by one, the top
    /// one first; each takes its share of what the table holds with it.
    /// A cycle: in (<see cref="driveSeconds"/>), loading (the table's bales hop up; then until the bed is full or
    /// <see cref="loadSeconds"/> passed with at least one bale; an empty truck waits), out, away for <see cref="awaySeconds"/>.
    /// The truck and the bales change with the press's model (D22, <see cref="SetTier"/>): the truck's models stand under
    /// <see cref="body"/> (each with its planar shadow riding along), one shown; the bales are drawn in one batch.
    /// Nothing allocated per frame.
    /// </summary>
    public sealed class TruckView : MonoBehaviour
    {
        private enum Phase
        {
            Arriving,
            Loading,
            Leaving,
            Away,
        }

        [Tooltip("The truck (moved along x between away and parked), its models under it.")]
        [SerializeField] private Transform body;
        [Tooltip("The truck's models, one a model of the press.")]
        [SerializeField] private GameObject[] models = new GameObject[LineMachines.LastModel + 1];
        [Tooltip("Seconds of the squash when a new model comes in, and how much.")]
        [SerializeField, Min(0.05f)] private float squashSeconds = 0.28f;
        [SerializeField, Range(0f, 0.4f)] private float squash = 0.2f;
        [SerializeField] private float parkedX = -2.2f;
        [Tooltip("Off the left of the screen, where it comes from and goes to.")]
        [SerializeField] private float awayX = -7.5f;
        [SerializeField, Min(0.2f)] private float driveSeconds = 1.6f;
        [SerializeField, Min(0.5f)] private float loadSeconds = 6f;
        [SerializeField, Min(0f)] private float awaySeconds = 0.8f;
        [Tooltip("A bale as it lies on the bed and on the table, one a model of the press.")]
        [SerializeField] private InstancedLook[] bales = new InstancedLook[LineMachines.LastModel + 1];
        [Tooltip("Where the bales lie on the bed, in the truck's own frame (its count is the most it takes).")]
        [SerializeField] private Vector3[] bedSlots = Array.Empty<Vector3>();
        [Tooltip("Where bales wait on the table while the truck is away (world), filled in order: the bottom layer first.")]
        [SerializeField] private Vector3[] pileSlots = Array.Empty<Vector3>();
        [Tooltip("Where a bale leaves the line (world): it hops from here onto the table.")]
        [SerializeField] private Vector3 lineEnd;
        [Tooltip("Seconds of a bale's hop (onto the table, or from it onto the bed) and how high it goes over the straight line.")]
        [SerializeField, Min(0.05f)] private float hopSeconds = 0.3f;
        [SerializeField, Min(0f)] private float hopHeight = 0.45f;
        [Tooltip("How far the truck bobs as it drives (metres).")]
        [SerializeField, Min(0f)] private float bob = 0.025f;

        private InstancedBatches batches;
        private Phase phase = Phase.Loading;
        private float left;
        private float loadedFor;
        private int onBed;
        private int waiting;
        private double carried;
        private double pending;
        private float drive;
        private float[] landing;
        private int hopsLeft;
        private float hopClock;
        private int shown = -1;
        private float squashLeft;

        /// <summary>Most bales the bed takes.</summary>
        public int Capacity => bedSlots.Length;

        /// <summary>Most bales the table takes.</summary>
        public int TableSize => pileSlots.Length;

        /// <summary>Bales on the bed now, and waiting on the table.</summary>
        public int OnBed => onBed;
        public int Waiting => waiting;

        /// <summary>Bales still to hop from the table onto the bed.</summary>
        public int Hopping => hopsLeft;

        /// <summary>True while the truck stands at the line.</summary>
        public bool Parked => phase == Phase.Loading;

        /// <summary>The model of the truck and of its bales now.</summary>
        public int Tier => Mathf.Max(0, shown);

        /// <summary>Shows the truck and the bales of model <paramref name="tier"/> of the press; true when they changed.</summary>
        public bool SetTier(int tier)
        {
            int model = Mathf.Clamp(tier, 0, models.Length - 1);
            if (model == shown)
            {
                return false;
            }

            for (int i = 0; i < models.Length; i++)
            {
                models[i].SetActive(i == model);
            }

            bool changed = shown >= 0;
            shown = model;
            squashLeft = changed ? squashSeconds : 0f;
            return changed;
        }

        /// <summary>Where the sale shows (over the bed of the truck as it is now).</summary>
        public Vector3 SalePoint => body.position + Vector3.up * 1.2f;

        public int DrawCalls => batches?.DrawCalls ?? 0;

        public string Validate()
        {
            if (body == null || bedSlots == null || bedSlots.Length == 0 || pileSlots == null || pileSlots.Length == 0)
            {
                return "the truck needs its body, a bed and a table";
            }

            if (models == null || bales == null || models.Length != LineMachines.LastModel + 1 || bales.Length != models.Length)
            {
                return "the truck needs a model and a bale per model of the press";
            }

            for (int i = 0; i < models.Length; i++)
            {
                if (models[i] == null)
                {
                    return "a truck model is missing";
                }

                string problem = bales[i].Validate();
                if (problem != null)
                {
                    return problem;
                }
            }

            return null;
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[TruckView] " + error, this);
                enabled = false;
            }
        }

        private void Prepare()
        {
            if (batches == null)
            {
                batches = new InstancedBatches(bales, bedSlots.Length + pileSlots.Length + 1, gameObject.layer);
            }

            if (landing == null || landing.Length != pileSlots.Length)
            {
                landing = new float[pileSlots.Length];
                ClearLandings();
            }
        }

        private void ClearLandings()
        {
            for (int i = 0; i < landing.Length; i++)
            {
                landing[i] = hopSeconds;
            }
        }

        private void OnDestroy()
        {
            batches?.Dispose();
            batches = null;
        }

        /// <summary>Back to the start: parked and empty, nothing waiting or owed (a new terrain, a capture).</summary>
        public void Clear()
        {
            Prepare();
            phase = Phase.Loading;
            left = 0f;
            loadedFor = 0f;
            onBed = 0;
            waiting = 0;
            carried = 0d;
            pending = 0d;
            drive = 0f;
            hopsLeft = 0;
            hopClock = 0f;
            ClearLandings();
            squashLeft = 0f;
            body.localScale = Vector3.one;
            Place(parkedX, 0f);
        }

        /// <summary>
        /// <paramref name="bales"/> bales reached the end of the line, worth <paramref name="items"/> real items: onto the bed
        /// when the truck is there, otherwise onto the table (the items are owed either way, and sold with a truck).
        /// </summary>
        public void Receive(double items, int bales)
        {
            if (!(items > 0d) || double.IsInfinity(items))
            {
                return;
            }

            Prepare();
            if (phase == Phase.Loading)
            {
                carried += items;
                onBed = Mathf.Min(Capacity, onBed + Mathf.Max(1, bales));
                return;
            }

            pending += items;
            for (int i = 0; i < Mathf.Max(1, bales) && waiting < pileSlots.Length; i++)
            {
                landing[waiting] = 0f;
                waiting++;
            }
        }

        /// <summary>Moves the truck <paramref name="deltaTime"/> seconds; returns the real items sold as it drove off (0 otherwise).</summary>
        public double Run(float deltaTime)
        {
            Prepare();
            for (int i = 0; i < waiting; i++)
            {
                landing[i] = Mathf.Min(hopSeconds, landing[i] + deltaTime);
            }

            double sold = 0d;
            switch (phase)
            {
                case Phase.Loading:
                    Hop(deltaTime);
                    if (onBed > 0)
                    {
                        loadedFor += deltaTime;
                    }

                    if (hopsLeft == 0 && (onBed >= Capacity || (onBed > 0 && loadedFor >= loadSeconds)))
                    {
                        sold = carried;
                        carried = 0d;
                        phase = Phase.Leaving;
                        left = driveSeconds;
                    }

                    break;
                case Phase.Leaving:
                    left -= deltaTime;
                    if (left <= 0f)
                    {
                        onBed = 0;
                        phase = Phase.Away;
                        left = awaySeconds;
                    }

                    break;
                case Phase.Away:
                    left -= deltaTime;
                    if (left <= 0f)
                    {
                        phase = Phase.Arriving;
                        left = driveSeconds;
                    }

                    break;
                case Phase.Arriving:
                    left -= deltaTime;
                    if (left <= 0f)
                    {
                        // Back at the line: the table's bales hop up first, one by one.
                        phase = Phase.Loading;
                        loadedFor = 0f;
                        hopsLeft = Mathf.Min(Capacity, waiting);
                        hopClock = 0f;
                    }

                    break;
            }

            drive += deltaTime;
            Place(X(), phase == Phase.Arriving || phase == Phase.Leaving ? Mathf.Abs(Mathf.Sin(drive * 14f)) * bob : 0f);
            return sold;
        }

        // The table's top bale goes up each hop, with its share of what the table holds; a full bed stops the hops (the
        // rest wait for the next truck, with their share).
        private void Hop(float deltaTime)
        {
            if (hopsLeft > 0 && (onBed >= Capacity || waiting == 0))
            {
                hopsLeft = 0;
            }

            if (hopsLeft == 0)
            {
                return;
            }

            hopClock += deltaTime;
            while (hopsLeft > 0 && hopClock >= hopSeconds)
            {
                hopClock -= hopSeconds;
                double share = pending / waiting;
                waiting--;
                pending = waiting == 0 ? 0d : pending - share;
                carried += share;
                onBed = Mathf.Min(Capacity, onBed + 1);
                hopsLeft = onBed >= Capacity || waiting == 0 ? 0 : hopsLeft - 1;
            }
        }

        // Backing in eases to a stop; driving off speeds up from one.
        private float X()
        {
            float t = driveSeconds > 0f ? Mathf.Clamp01(1f - left / driveSeconds) : 1f;
            switch (phase)
            {
                case Phase.Arriving:
                    return Mathf.Lerp(awayX, parkedX, 1f - (1f - t) * (1f - t));
                case Phase.Leaving:
                    return Mathf.Lerp(parkedX, awayX, t * t);
                case Phase.Away:
                    return awayX;
                default:
                    return parkedX;
            }
        }

        private void Place(float x, float lift)
        {
            Vector3 at = body.localPosition;
            body.localPosition = new Vector3(x, lift, at.z);
        }

        /// <summary>A bale's hop from <paramref name="from"/> to <paramref name="to"/>, <paramref name="t"/> from 0 to 1: an arc <paramref name="height"/> over the straight line.</summary>
        public static Vector3 Arc(Vector3 from, Vector3 to, float t, float height)
        {
            t = Mathf.Clamp01(t);
            return Vector3.LerpUnclamped(from, to, t) + Vector3.up * (4f * height * t * (1f - t));
        }

        private void Update()
        {
            if (squashLeft <= 0f)
            {
                return;
            }

            squashLeft = Mathf.Max(0f, squashLeft - Time.deltaTime);
            float t = 1f - squashLeft / squashSeconds;
            float wave = Mathf.Sin(t * Mathf.PI * 2f) * (1f - t) * squash;
            body.localScale = new Vector3(1f + wave * 0.5f, 1f - wave, 1f + wave * 0.5f);
        }

        private void LateUpdate()
        {
            Frame(null);
        }

        /// <summary>Draws the bales on the bed, on the table and hopping (for <paramref name="camera"/> only, or every camera when null).</summary>
        public void Frame(Camera camera)
        {
            Prepare();
            batches.Clear();
            Matrix4x4 truck = body.localToWorldMatrix;
            Quaternion turn = body.rotation;
            int tier = Tier;
            for (int i = 0; i < onBed; i++)
            {
                batches.Add(tier, truck.MultiplyPoint3x4(bedSlots[i]), turn, 1f);
            }

            // The top bale of the table is in the air on its way to the bed.
            int resting = hopsLeft > 0 && waiting > 0 && onBed < Capacity ? waiting - 1 : waiting;
            if (resting < waiting)
            {
                Vector3 to = truck.MultiplyPoint3x4(bedSlots[onBed]);
                float t = hopClock / hopSeconds;
                batches.Add(tier, Arc(pileSlots[resting], to, t, hopHeight), Quaternion.Slerp(TableTurn(resting), turn, t), 1f);
            }

            for (int i = 0; i < resting; i++)
            {
                float t = landing[i] / hopSeconds;
                Vector3 at = t < 1f ? Arc(lineEnd, pileSlots[i], t, hopHeight) : pileSlots[i];
                batches.Add(tier, at, TableTurn(i), 1f);
            }

            batches.Draw(camera);
        }

        // The bales on the table lie a little askew, each its own way.
        private static Quaternion TableTurn(int slot) => Quaternion.Euler(0f, (slot * 37 % 11 - 5) * 1.5f, 0f);
    }
}
