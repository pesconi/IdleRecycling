using System;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The villain (D1: the heap with a face, an orange cone and fists): its three moods as objects (angry, worried,
    /// defeated; body, ink and shadow each), the one of the terrain's cleaning shown (<see cref="TerrainCleanup.Mood"/>), the
    /// whole heap shrinking as the terrain is cleaned, a shudder when a bale is sold and a grumble when its mood drops.
    /// When the park is revealed it sinks away; a new terrain brings it back full and angry.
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

        private Vector3 fullScale;
        private float size = 1f;
        private float shudderLeft;
        private float exitLeft = -1f;
        private int mood = -1;
        private bool prepared;

        public int Mood => mood;

        /// <summary>True while it sinks away (the park's reveal).</summary>
        public bool Leaving => exitLeft > 0f;

        public string Validate()
        {
            if (moods == null || moods.Length != 3 || Array.IndexOf(moods, null) >= 0)
            {
                return "the villain needs its three moods";
            }

            return worriedAt < defeatedAt ? null : "the villain worries before it is defeated";
        }

        private void Prepare()
        {
            if (!prepared)
            {
                fullScale = transform.localScale;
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
                    moods[i].SetActive(i == next);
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

        /// <summary>A new terrain: back, full and angry.</summary>
        public void Return()
        {
            Prepare();
            exitLeft = -1f;
            mood = -1;
            gameObject.SetActive(true);
            SetCleaned(0f);
        }

        private void Update()
        {
            if (exitLeft > 0f)
            {
                exitLeft = Mathf.Max(0f, exitLeft - Time.deltaTime);
                float t = 1f - exitLeft / exitSeconds;
                transform.localScale = fullScale * (size * (1f - t * t));
                if (exitLeft <= 0f)
                {
                    gameObject.SetActive(false);
                }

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
