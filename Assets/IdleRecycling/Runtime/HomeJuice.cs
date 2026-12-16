using System;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The home panel's feel (IR.26, P11 touch, P12 transitions, P14 gain): ONE <c>Update</c> over flat arrays, so a plate is
    /// never a component that ticks. A held plate shrinks to 0.94, drops 10 units and loses its shadow; the PLAY plate
    /// breathes; the leaves drift; the seeds' chip pulses with gold sparks when the count grows; the panel's stack rises and fades
    /// in when it opens. Everything decorative stops under <see cref="ReduceMotion"/>; the press feedback stays (it answers the
    /// touch). Pre-built objects only: nothing is created or destroyed here, and a frame allocates nothing.
    /// </summary>
    public sealed class HomeJuice : MonoBehaviour
    {
        private const float PressedScale = 0.94f;
        private const float BreatheSize = 0.018f;
        private const float EnterSeconds = 0.35f;
        private const float EnterRise = 48f;
        private const float PulseSeconds = 0.5f;
        private const float SparkReach = 96f;

        [Serializable]
        public struct Plate
        {
            [Tooltip("The plate's face: it scales and drops.")]
            public RectTransform face;
            [Tooltip("The soft shadow under it: it fades while held. May be empty.")]
            public Graphic shadow;
            [Tooltip("How far the face drops while held, in canvas units.")]
            public float drop;
        }

        [SerializeField] private Plate[] plates = Array.Empty<Plate>();
        [Tooltip("The plate that breathes (PLAY); -1 for none.")]
        [SerializeField] private int breathing = -1;
        [SerializeField] private RectTransform[] floaters = Array.Empty<RectTransform>();
        [Tooltip("What pulses when the seeds grow (the chip), and the gold sparks around it.")]
        [SerializeField] private RectTransform pulsed;
        [SerializeField] private Graphic[] sparks = Array.Empty<Graphic>();
        [Tooltip("The panel's content: it rises and fades in when the panel opens.")]
        [SerializeField] private RectTransform rise;
        [SerializeField] private CanvasGroup fade;
        [Tooltip("A screen's juice: the entry plays every time the page is switched on.")]
        [SerializeField] private bool beginWhenShown;

        private bool ready;
        private float[] held;
        private bool[] down;
        private float[] shown;
        private Vector2[] plateBase;
        private float[] shadowAlpha;
        private Vector2[] floaterBase;
        private float[] floaterTurn;
        private Vector2[] sparkBase;
        private Vector2[] sparkWay;
        private Vector2 riseBase;
        private float enteredAt = -10f;
        private float pulsedAt = -10f;

        public void Setup(Plate[] platesFound, int breathingPlate, RectTransform[] leaves, RectTransform chip, Graphic[] gold, RectTransform stack, CanvasGroup group)
        {
            plates = platesFound;
            breathing = breathingPlate;
            floaters = leaves;
            pulsed = chip;
            sparks = gold;
            rise = stack;
            fade = group;
        }

        /// <summary>The entry plays whenever the object is switched on (the menu's screens and cards; the home panel is begun by its screen).</summary>
        public void BeginWhenShown() => beginWhenShown = true;

        /// <summary>Called by <see cref="PressFeedback"/>.</summary>
        public void Hold(int plate, bool isDown)
        {
            if (ready && plate >= 0 && plate < down.Length)
            {
                down[plate] = isDown;
            }
        }

        /// <summary>The panel came up: reads reduce motion and plays the entry.</summary>
        public void Begin()
        {
            Prepare();
            ReduceMotion.Refresh();
            enteredAt = Time.unscaledTime;
            pulsedAt = -10f;
            for (int i = 0; i < floaters.Length; i++)
            {
                floaters[i].anchoredPosition = floaterBase[i];
            }

            Apply(0f, Time.unscaledTime, true);
        }

        /// <summary>Finishes the entry at once (captures, which draw without ticking).</summary>
        public void Settle()
        {
            Prepare();
            enteredAt = float.NegativeInfinity;
            Apply(0f, Time.unscaledTime, true);
        }

        /// <summary>The seeds grew: the chip pulses and the sparks fly (nothing under reduce motion).</summary>
        public void Pulse()
        {
            if (!ReduceMotion.Active)
            {
                pulsedAt = Time.unscaledTime;
            }
        }

        private void Prepare()
        {
            if (ready)
            {
                return;
            }

            int count = plates.Length;
            held = new float[count];
            down = new bool[count];
            shown = new float[count];
            plateBase = new Vector2[count];
            shadowAlpha = new float[count];
            for (int i = 0; i < count; i++)
            {
                plateBase[i] = plates[i].face.anchoredPosition;
                shadowAlpha[i] = plates[i].shadow != null ? plates[i].shadow.color.a : 0f;
                shown[i] = -1f;
            }

            floaterBase = new Vector2[floaters.Length];
            floaterTurn = new float[floaters.Length];
            for (int i = 0; i < floaters.Length; i++)
            {
                floaterBase[i] = floaters[i].anchoredPosition;
                floaterTurn[i] = floaters[i].localEulerAngles.z;
            }

            sparkBase = new Vector2[sparks.Length];
            sparkWay = new Vector2[sparks.Length];
            for (int i = 0; i < sparks.Length; i++)
            {
                sparkBase[i] = sparks[i].rectTransform.anchoredPosition;
                float angle = (18f + i * 360f / Mathf.Max(1, sparks.Length)) * Mathf.Deg2Rad;
                sparkWay[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            }

            riseBase = rise != null ? rise.anchoredPosition : Vector2.zero;
            ready = true;
        }

        private void OnEnable()
        {
            if (ready)
            {
                Array.Clear(down, 0, down.Length);
            }

            if (beginWhenShown)
            {
                Begin();
            }
        }

        private void Update()
        {
            if (ready)
            {
                Apply(Time.unscaledDeltaTime, Time.unscaledTime, false);
            }
        }

        private void Apply(float dt, float now, bool snap)
        {
            bool calm = ReduceMotion.Active;
            for (int i = 0; i < plates.Length; i++)
            {
                held[i] = snap ? 0f : Mathf.MoveTowards(held[i], down[i] ? 1f : 0f, dt * (down[i] ? 16f : 9f));
                float breathe = i == breathing && !calm ? 1f + BreatheSize * Mathf.Sin(now * 2.4f) : 1f;
                float scale = Mathf.Lerp(1f, PressedScale, held[i]) * breathe;
                if (Mathf.Approximately(scale, shown[i]))
                {
                    continue;
                }

                shown[i] = scale;
                RectTransform face = plates[i].face;
                face.localScale = new Vector3(scale, scale, 1f);
                face.anchoredPosition = plateBase[i] + new Vector2(0f, -plates[i].drop * held[i]);
                Graphic shadow = plates[i].shadow;
                if (shadow != null)
                {
                    Color color = shadow.color;
                    color.a = shadowAlpha[i] * (1f - held[i]);
                    shadow.color = color;
                }
            }

            if (!calm)
            {
                for (int i = 0; i < floaters.Length; i++)
                {
                    float phase = i * 1.7f;
                    floaters[i].anchoredPosition = floaterBase[i] + new Vector2(Mathf.Sin(now * 0.35f + phase) * 10f, Mathf.Sin(now * 0.5f + phase * 1.3f) * 16f);
                    floaters[i].localRotation = Quaternion.Euler(0f, 0f, floaterTurn[i] + Mathf.Sin(now * 0.6f + phase) * 8f);
                }
            }

            float pulse = (now - pulsedAt) / PulseSeconds;
            if (pulsed != null)
            {
                float grow = pulse >= 0f && pulse < 1f ? 1f + 0.14f * Mathf.Sin(pulse * Mathf.PI) : 1f;
                pulsed.localScale = new Vector3(grow, grow, 1f);
            }

            for (int i = 0; i < sparks.Length; i++)
            {
                bool flying = pulse >= 0f && pulse < 1f;
                Color color = sparks[i].color;
                color.a = flying ? 1f - pulse : 0f;
                sparks[i].color = color;
                sparks[i].rectTransform.anchoredPosition = sparkBase[i] + sparkWay[i] * (SparkReach * (flying ? Mathf.Sqrt(pulse) : 0f));
            }

            if (rise != null && fade != null)
            {
                float enter = calm ? 1f : Mathf.Clamp01((now - enteredAt) / EnterSeconds);
                float eased = 1f - (1f - enter) * (1f - enter) * (1f - enter);
                fade.alpha = eased;
                rise.anchoredPosition = riseBase + new Vector2(0f, -EnterRise * (1f - eased));
            }
        }
    }
}
