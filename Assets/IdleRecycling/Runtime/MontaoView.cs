using System;
using JungleDegree.IdleRecycling.Economy;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The villain (D1: the heap with a face, an orange cone and fists): its three moods as objects (angry, worried,
    /// defeated; body, ink and shadow each), the one of the terrain's cleaning shown (<see cref="TerrainCleanup.Mood"/>), the
    /// whole heap shrinking as the terrain is cleaned, a shudder when a bale is sold and a grumble when its mood drops.
    /// In a tantrum (D4) it turns angry whatever its mood, trembles harder and harder through the warning and heaves junk
    /// out with its fists during the throw; then its mood comes back. When the park is revealed it sinks away; a new terrain
    /// brings it back full and angry.
    /// </summary>
    public sealed class MontaoView : MonoBehaviour
    {
        [Tooltip("Angry, worried, defeated.")]
        [SerializeField] private GameObject[] moods = new GameObject[3];
        [SerializeField, Range(0f, 1f)] private float worriedAt = 0.34f;
        [SerializeField, Range(0f, 1f)] private float defeatedAt = 0.7f;
        [Tooltip("Size left when the terrain is clean, of its full size.")]
        [SerializeField, Range(0.1f, 1f)] private float smallest = 0.62f;
        [SerializeField, Min(0.05f)] private float shudderSeconds = 0.35f;
        [SerializeField, Range(0f, 0.3f)] private float shudder = 0.06f;
        [SerializeField, Min(0.1f)] private float exitSeconds = 0.9f;
        [Tooltip("Tremble at the end of a tantrum's warning (it grows from nothing).")]
        [SerializeField, Range(0f, 0.3f)] private float rage = 0.09f;
        [Tooltip("Heaves a second while it throws, and how much each one squashes it.")]
        [SerializeField, Min(0.5f)] private float heavesPerSecond = 2.6f;
        [SerializeField, Range(0f, 0.4f)] private float heave = 0.16f;
        [Tooltip("Where it speaks from: the head's height over its feet at full size (D14's balloon).")]
        [SerializeField, Min(0f)] private float headHeight = 2.4f;
        [Tooltip("What it becomes in the park (D14): a flower bed with its cone and a content face, grown where it sank.")]
        [SerializeField] private Transform bed;
        [SerializeField, Min(0.1f)] private float bedSeconds = 0.8f;

        private Vector3 fullScale;
        private float size = 1f;
        private float shudderLeft;
        private float exitLeft = -1f;
        private int mood = -1;
        private bool prepared;
        private TantrumPhase tantrum;
        private float tantrumLeft;
        private float tantrumLength = 1f;
        private Vector3 bedScale;
        private float bedLeft = -1f;

        public int Mood => mood;

        /// <summary>True while it sinks away (the park's reveal).</summary>
        public bool Leaving => exitLeft > 0f;

        /// <summary>The point its balloon stands over (world): its head, as big as it is now.</summary>
        /// <summary>True once it sank away and its flower bed stands in the park.</summary>
        public bool Gone => bed.gameObject.activeSelf;

        public Vector3 Head => transform.position + Vector3.up * (headHeight * size);

        /// <summary>The point the park's flower bed speaks from (world).</summary>
        public Vector3 BedHead => bed.position + Vector3.up * (headHeight * 0.45f);

        public string Validate()
        {
            if (moods == null || moods.Length != 3 || Array.IndexOf(moods, null) >= 0)
            {
                return "the villain needs its three moods";
            }

            if (bed == null)
            {
                return "the villain needs its flower bed for the park";
            }

            return worriedAt < defeatedAt ? null : "the villain worries before it is defeated";
        }

        private void Prepare()
        {
            if (!prepared)
            {
                fullScale = transform.localScale;
                bedScale = bed.localScale;
                bed.gameObject.SetActive(false);
                prepared = true;
            }
        }

        /// <summary>Shows the mood and size of a terrain cleaned this far; true when the mood dropped (it grumbles).</summary>
        public bool SetCleaned(float cleaned)
        {
            Prepare();
            size = TerrainCleanup.VillainScale(cleaned, smallest);
            int next = TerrainCleanup.Mood(cleaned, worriedAt, defeatedAt);
            bool dropped = mood >= 0 && next > mood;
            if (next != mood)
            {
                for (int i = 0; i < moods.Length; i++)
                {
                    moods[i].SetActive(i == (tantrum != TantrumPhase.Calm ? 0 : next));
                }

                mood = next;
                if (dropped)
                {
                    shudderLeft = shudderSeconds * 2f;
                }
            }

            if (exitLeft < 0f)
            {
                gameObject.SetActive(true);
                Apply(0f);
            }

            return dropped;
        }

        /// <summary>
        /// Shows the tantrum: <paramref name="phase"/>, with <paramref name="secondsLeft"/> of its <paramref name="length"/>
        /// seconds left (the tremble grows through the warning).
        /// </summary>
        public void SetTantrum(TantrumPhase phase, float secondsLeft, float length)
        {
            Prepare();
            bool raging = phase != TantrumPhase.Calm;
            if (raging != (tantrum != TantrumPhase.Calm) && mood >= 0 && exitLeft < 0f)
            {
                for (int i = 0; i < moods.Length; i++)
                {
                    moods[i].SetActive(raging ? i == 0 : i == mood); // angry while it rages, its own mood after
                }

                if (!raging)
                {
                    Apply(0f);
                }
            }

            tantrum = phase;
            tantrumLeft = secondsLeft;
            tantrumLength = Mathf.Max(0.1f, length);
        }

        /// <summary>A bale was sold: a short shudder (ignored while one runs).</summary>
        public void Shudder()
        {
            if (shudderLeft <= 0f)
            {
                shudderLeft = shudderSeconds;
            }
        }

        /// <summary>The park is revealed: it sinks into the ground.</summary>
        public void Leave()
        {
            Prepare();
            exitLeft = exitSeconds;
        }

        /// <summary>Already sunk, its flower bed grown (a capture of the park; nothing runs in edit mode).</summary>
        public void SetGone()
        {
            Prepare();
            exitLeft = -1f;
            bedLeft = -1f;
            for (int i = 0; i < moods.Length; i++)
            {
                moods[i].SetActive(false);
            }

            bed.localScale = bedScale;
            bed.gameObject.SetActive(true);
        }

        /// <summary>A new terrain: back, full and angry.</summary>
        public void Return()
        {
            Prepare();
            exitLeft = -1f;
            mood = -1;
            bedLeft = -1f;
            bed.gameObject.SetActive(false);
            tantrum = TantrumPhase.Calm;
            gameObject.SetActive(true);
            SetCleaned(0f);
        }

        private void Update()
        {
            if (bedLeft > 0f)
            {
                bedLeft = Mathf.Max(0f, bedLeft - Time.deltaTime);
                float grown = 1f - bedLeft / bedSeconds;
                bed.localScale = bedScale * (1f + 0.12f * Mathf.Sin(grown * Mathf.PI)) * Mathf.SmoothStep(0f, 1f, grown);
            }

            if (Gone)
            {
                return;
            }

            if (exitLeft > 0f)
            {
                exitLeft = Mathf.Max(0f, exitLeft - Time.deltaTime);
                float t = 1f - exitLeft / exitSeconds;
                transform.localScale = fullScale * (size * (1f - t * t));
                if (exitLeft <= 0f)
                {
                    for (int i = 0; i < moods.Length; i++)
                    {
                        moods[i].SetActive(false); // gone; it stays awake to grow its bed
                    }

                    bedLeft = bedSeconds;
                    bed.localScale = Vector3.zero;
                    bed.gameObject.SetActive(true);
                }

                return;
            }

            if (tantrum == TantrumPhase.Warning)
            {
                float grow = 1f - Mathf.Clamp01(tantrumLeft / tantrumLength);
                Apply(Mathf.Sin(Time.time * 47f) * rage * grow * grow);
                return;
            }

            if (tantrum == TantrumPhase.Throwing)
            {
                float beat = Mathf.Abs(Mathf.Sin(Time.time * Mathf.PI * heavesPerSecond));
                Apply(-heave * beat * beat);
                return;
            }

            if (shudderLeft > 0f)
            {
                shudderLeft = Mathf.Max(0f, shudderLeft - Time.deltaTime);
                Apply(Mathf.Sin(shudderLeft * 40f) * shudder * Mathf.Min(1f, shudderLeft / shudderSeconds));
            }
        }

        private void Apply(float wobble)
        {
            transform.localScale = new Vector3(fullScale.x * size * (1f + wobble), fullScale.y * size * (1f - wobble), fullScale.z * size * (1f + wobble));
        }
    }
}
