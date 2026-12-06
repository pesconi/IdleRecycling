using System;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The truck that takes the bales away (decision D5; only a look, no rule nor upgrade): it backs in from the left of the
    /// lower row, the bales the press makes go onto its bed, and it drives off; what it carries is sold when it leaves
    /// (<see cref="Run"/> returns it). Bales that come while it is away wait in a small pile and go up when it is back.
    /// A cycle: in (<see cref="driveSeconds"/>), loading (until the bed is full or <see cref="loadSeconds"/> passed with at
    /// least one bale; an empty truck waits), out, away for <see cref="awaySeconds"/>. The truck is a model under
    /// <see cref="body"/> (its planar shadow rides along); the bales are drawn in one batch. Nothing allocated per frame.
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

        [Tooltip("The truck's model (moved along x between away and parked).")]
        [SerializeField] private Transform body;
        [SerializeField] private float parkedX = -2.2f;
        [Tooltip("Off the left of the screen, where it comes from and goes to.")]
        [SerializeField] private float awayX = -7.5f;
        [SerializeField, Min(0.2f)] private float driveSeconds = 1.6f;
        [SerializeField, Min(0.5f)] private float loadSeconds = 6f;
        [SerializeField, Min(0f)] private float awaySeconds = 0.8f;
        [Tooltip("A bale as it lies on the bed and in the pile.")]
        [SerializeField] private InstancedLook bale;
        [Tooltip("Where the bales lie on the bed, in the truck's own frame (its count is the most it takes).")]
        [SerializeField] private Vector3[] bedSlots = Array.Empty<Vector3>();
        [Tooltip("Where bales wait while the truck is away (world).")]
        [SerializeField] private Vector3[] pileSlots = Array.Empty<Vector3>();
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

        /// <summary>Most bales the bed takes.</summary>
        public int Capacity => bedSlots.Length;

        /// <summary>Bales on the bed now, and waiting in the pile.</summary>
        public int OnBed => onBed;
        public int Waiting => waiting;

        /// <summary>True while the truck stands at the line.</summary>
        public bool Parked => phase == Phase.Loading;

        /// <summary>Where the sale shows (over the bed of the truck as it is now).</summary>
        public Vector3 SalePoint => body.position + Vector3.up * 1.2f;

        public int DrawCalls => batches?.DrawCalls ?? 0;

        public string Validate()
        {
            if (body == null || bedSlots == null || bedSlots.Length == 0 || pileSlots == null || pileSlots.Length == 0)
            {
                return "the truck needs its model, a bed and a pile";
            }

            return bale.Validate();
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
                batches = new InstancedBatches(new[] { bale }, bedSlots.Length + pileSlots.Length, gameObject.layer);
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
            phase = Phase.Loading;
            left = 0f;
            loadedFor = 0f;
            onBed = 0;
            waiting = 0;
            carried = 0d;
            pending = 0d;
            drive = 0f;
            Place(parkedX, 0f);
        }

        /// <summary>
        /// <paramref name="bales"/> bales reached the end of the line, worth <paramref name="items"/> real items: onto the bed
        /// when the truck is there, otherwise into the pile (the items are owed either way, and sold with the next truck).
        /// </summary>
        public void Receive(double items, int bales)
        {
            if (!(items > 0d) || double.IsInfinity(items))
            {
                return;
            }

            if (phase == Phase.Loading)
            {
                carried += items;
                onBed = Mathf.Min(Capacity, onBed + Mathf.Max(1, bales));
            }
            else
            {
                pending += items;
                waiting = Mathf.Min(pileSlots.Length, waiting + Mathf.Max(1, bales));
            }
        }

        /// <summary>Moves the truck <paramref name="deltaTime"/> seconds; returns the real items sold as it drove off (0 otherwise).</summary>
        public double Run(float deltaTime)
        {
            double sold = 0d;
            switch (phase)
            {
                case Phase.Loading:
                    if (onBed > 0)
                    {
                        loadedFor += deltaTime;
                    }

                    if (onBed >= Capacity || (onBed > 0 && loadedFor >= loadSeconds))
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
                        // The bales that waited go up first.
                        phase = Phase.Loading;
                        loadedFor = 0f;
                        onBed = Mathf.Min(Capacity, waiting);
                        carried = pending;
                        pending = 0d;
                        waiting = 0;
                    }

                    break;
            }

            drive += deltaTime;
            Place(X(), phase == Phase.Arriving || phase == Phase.Leaving ? Mathf.Abs(Mathf.Sin(drive * 14f)) * bob : 0f);
            return sold;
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

        private void LateUpdate()
        {
            Frame(null);
        }

        /// <summary>Draws the bales on the bed and in the pile (for <paramref name="camera"/> only, or every camera when null).</summary>
        public void Frame(Camera camera)
        {
            Prepare();
            batches.Clear();
            Matrix4x4 truck = body.localToWorldMatrix;
            Quaternion turn = body.rotation;
            for (int i = 0; i < onBed; i++)
            {
                batches.Add(0, truck.MultiplyPoint3x4(bedSlots[i]), turn, 1f);
            }

            for (int i = 0; i < waiting; i++)
            {
                batches.Add(0, pileSlots[i], Quaternion.Euler(0f, i * 23f, 0f), 1f);
            }

            batches.Draw(camera);
        }
    }
}
