using System;
using JungleDegree.IdleRecycling.Economy;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The rare find (D19, <see cref="FindClock"/>): a piece of gold junk that shows by itself every so often, stuck on the belt
    /// or lying on the lot (in turn), bobbing and turning with a spark now and then, until the player taps it or its time ends.
    /// One piece at a time, drawn by <see cref="InstancedBatches"/> with its contact shadow; the sparks are the lot's puff,
    /// emitted small and warm. Nothing allocated per frame.
    /// </summary>
    public sealed class FindView : MonoBehaviour
    {
        [Tooltip("The gold junk a find can be, per world (WorldLooks; one is picked per find).")]
        [SerializeField] private InstancedLook[] looks = Array.Empty<InstancedLook>();
        [SerializeField, Min(1)] private int worlds = 1;
        [Tooltip("A flat disc of 1 m in the lot's shadow colour.")]
        [SerializeField] private InstancedLook shadow;
        [SerializeField] private float shadowHeight = 0.056f;
        [Tooltip("Where a find sticks on the belt (on its surface, before the machines' lift).")]
        [SerializeField] private Vector3[] beltSpots = Array.Empty<Vector3>();
        [Tooltip("Where a find lies on the lot when no piece of junk is left to lie by (the foot of the heap).")]
        [SerializeField] private Vector3[] lotSpots = Array.Empty<Vector3>();
        [SerializeField] private TerrainAreas areas;
        [SerializeField] private ParticleSystem sparks;
        [SerializeField] private Color sparkColor = new Color(1f, 0.86f, 0.4f, 1f);
        [SerializeField, Min(0.05f)] private float sparkSeconds = 0.3f;
        [Tooltip("The find is drawn this much bigger than the line's junk, so it reads as special.")]
        [SerializeField, Min(0.1f)] private float size = 1.4f;
        [SerializeField, Min(0f)] private float bob = 0.08f;
        [SerializeField, Min(0f)] private float hover = 0.12f;
        [SerializeField] private float spinDegreesPerSecond = 90f;
        [SerializeField, Min(0.05f)] private float popSeconds = 0.3f;
        [Tooltip("In its last seconds it blinks, so the player sees it is going.")]
        [SerializeField, Min(0f)] private float goingSeconds = 2f;

        private InstancedBatches batches;
        private InstancedBatches shadows;
        private bool showing;
        private int shownNumber = -1;
        private int kind;
        private Vector3 at;
        private float clock;
        private float left;
        private float sparkLeft;
        private int lookOffset;

        /// <summary>True while a find shows on the lot.</summary>
        public bool Showing => showing;

        /// <summary>Where the find is (its middle: the tap's target).</summary>
        public Vector3 Point => at + Vector3.up * (hover + 0.15f * size);

        public int DrawCalls => (batches?.DrawCalls ?? 0) + (shadows?.DrawCalls ?? 0);

        public string Validate()
        {
            if (looks == null || looks.Length == 0 || beltSpots == null || beltSpots.Length == 0 || lotSpots == null || lotSpots.Length == 0
                || areas == null || sparks == null)
            {
                return "the find needs gold junk, spots on the belt and the lot, the lot and its sparks";
            }

            string grouped = WorldLooks.Validate(looks.Length, worlds);
            if (grouped != null)
            {
                return grouped;
            }

            foreach (InstancedLook look in looks)
            {
                string problem = look.Validate();
                if (problem != null)
                {
                    return problem;
                }
            }

            return shadow.Validate();
        }

        private void Prepare()
        {
            if (batches == null)
            {
                batches = new InstancedBatches(looks, 1, gameObject.layer);
                shadows = new InstancedBatches(new[] { shadow }, 1, gameObject.layer);
            }
        }

        /// <summary>The finds are world <paramref name="world"/>'s gold junk from now on (D18).</summary>
        public void SetWorld(int world)
        {
            lookOffset = WorldLooks.Offset(world, looks.Length, worlds);
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[FindView] " + error, this);
                enabled = false;
            }
        }

        private void OnDestroy()
        {
            batches?.Dispose();
            shadows?.Dispose();
            batches = null;
            shadows = null;
        }

        /// <summary>
        /// Follows the finds' clock <paramref name="deltaTime"/> seconds: a new find takes its place (on the belt, lifted by
        /// <paramref name="beltLift"/>, or on the lot), the one shown bobs and sparks, and it goes when the clock says so.
        /// </summary>
        public void Run(float deltaTime, FindClock finds, float beltLift)
        {
            Prepare();
            showing = finds.Showing;
            if (!showing)
            {
                return;
            }

            if (finds.Number != shownNumber)
            {
                shownNumber = finds.Number;
                kind = shownNumber % WorldLooks.PerWorld(looks.Length, worlds);
                clock = 0f;
                if (finds.OnBelt)
                {
                    at = beltSpots[shownNumber % beltSpots.Length] + Vector3.up * beltLift;
                }
                else if (!areas.TryPieceOnTheGround(shownNumber * 11, out at))
                {
                    at = lotSpots[shownNumber % lotSpots.Length];
                }
            }

            clock += deltaTime;
            left = (float)finds.ShownLeft;
            sparkLeft -= deltaTime;
            if (sparkLeft <= 0f)
            {
                sparkLeft += sparkSeconds;
                var spark = new ParticleSystem.EmitParams
                {
                    position = Point + new Vector3(((shownNumber * 7 + (int)(clock * 10f)) % 5 - 2) * 0.06f, 0.1f, -0.1f),
                    startColor = sparkColor,
                    startSize = 0.07f,
                    startLifetime = 0.5f,
                    velocity = new Vector3(((int)(clock * 13f) % 3 - 1) * 0.3f, 0.9f, 0f),
                };
                sparks.Emit(spark, 1);
            }
        }

        /// <summary>The find was tapped: it goes at once (the game pays and puffs).</summary>
        public void Take()
        {
            showing = false;
        }

        /// <summary>No find shown (a new world, the park).</summary>
        public void Clear()
        {
            showing = false;
            shownNumber = -1;
        }

        private void LateUpdate()
        {
            Frame(null);
        }

        /// <summary>Draws the find (for <paramref name="camera"/> only, or every camera when null); captures call it.</summary>
        public void Frame(Camera camera)
        {
            Prepare();
            batches.Clear();
            shadows.Clear();
            if (showing)
            {
                float pop = Mathf.Clamp01(clock / popSeconds);
                float scale = size * (pop < 1f ? 1.15f * Mathf.Sin(pop * Mathf.PI * 0.5f) : 1f);
                if (left < goingSeconds && Mathf.Repeat(left * 4f, 1f) < 0.3f)
                {
                    scale *= 0.85f; // blinking out
                }

                Vector3 position = at + Vector3.up * (hover + bob * Mathf.Sin(clock * 3.1f));
                batches.Add(lookOffset + kind, position, Quaternion.Euler(0f, clock * spinDegreesPerSecond, 12f), scale);
                shadows.Add(0, new Vector3(at.x, shadowHeight, at.z), Quaternion.identity, 0.4f * scale);
            }

            shadows.Draw(camera);
            batches.Draw(camera);
        }
    }
}
