using System;
using JungleDegree.IdleRecycling.Economy;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The view of the Bibopzis away being repaired (D25, IR.11), so the player sees who the boss hit and how long each one is
    /// gone: a flash and a pop on the figure at the hit, a clock (a pie of what is left and the seconds) that follows each one
    /// over its head, and a strip of the crew's portraits, each with its own countdown. It only shows what
    /// <see cref="RepairWatch"/> reports; the pieces are a fixed set built by the Editor, nothing is created or destroyed at
    /// run time and nothing is allocated per frame.
    /// </summary>
    public sealed class RepairBoard : MonoBehaviour
    {
        [Serializable]
        public struct Marker
        {
            public RectTransform root;
            public Image pie;
            public TMP_Text seconds;
            public Image flash;
        }

        [Serializable]
        public struct Chip
        {
            public RectTransform root;
            public Image head;
            public Image pie;
            public TMP_Text seconds;
            public Image flash;
        }

        /// <summary>The Resources folder of the crew's heads (<c>head_&lt;hat&gt;_&lt;body&gt;</c>, rendered by the Editor from the shop's portraits).</summary>
        public const string HeadFolder = "Crew";

        /// <summary>The Bibopzis the board follows: the ones the line shows at most.</summary>
        public const int Slots = 8;

        public const int Hats = 5;
        public const int Bodies = 1 + LineTuning.SpecialCount;

        [SerializeField] private Marker[] markers = Array.Empty<Marker>();
        [SerializeField] private Chip[] chips = Array.Empty<Chip>();
        [SerializeField] private RectTransform strip;
        [Tooltip("Canvas units from the figure's middle up to the clock's middle.")]
        [SerializeField] private Vector2 markerRise = new Vector2(0f, 128f);
        [SerializeField, Min(0f)] private float markerHalf = 52f;
        private const float ApartShare = 1.05f;
        [SerializeField, Min(1f)] private float chipPitch = 114f;
        [SerializeField] private Color pieColor = new Color(1f, 0.62f, 0.26f);
        [SerializeField] private Color soonColor = new Color(0.24f, 0.76f, 0.43f);
        [Tooltip("Seconds left from which the clock turns to the colour of 'back soon'.")]
        [SerializeField, Min(0f)] private float soonSeconds = 5f;
        [SerializeField, Min(0.05f)] private float hitSeconds = 0.7f;
        [SerializeField, Min(0f)] private float popScale = 0.7f;
        [SerializeField, Min(0f)] private float flashGrow = 1.8f;

        private HudText[] markerTexts;
        private HudText[] chipTexts;
        private int[] markerSeconds;
        private int[] markerSoon;
        private int[] chipSeconds;
        private int[] chipLook;
        private int[] chipOf;
        private float[] hitLeft;
        private bool[] markerOn;
        private Sprite[] heads;
        private RectTransform space;
        private int chipsShown = -1;
        private int liveAnimations;

        public string Validate()
        {
            if (strip == null || markers == null || chips == null || markers.Length != Slots || chips.Length != Slots)
            {
                return "the repair board needs a clock and a portrait for each Bibopzi it can show";
            }

            for (int i = 0; i < markers.Length; i++)
            {
                Marker m = markers[i];
                Chip c = chips[i];
                if (m.root == null || m.pie == null || m.seconds == null || m.flash == null
                    || c.root == null || c.head == null || c.pie == null || c.seconds == null || c.flash == null)
                {
                    return "the repair board's clock " + i + " or portrait " + i + " is missing a piece";
                }
            }

            return null;
        }

        private void Awake() => Prepare();

        // The arrays made once (also on the first use, where nothing ran Awake: the stage that draws the captures).
        private void Prepare()
        {
            if (markerOn != null)
            {
                return;
            }

            int count = markers.Length;
            markerTexts = new HudText[count];
            chipTexts = new HudText[count];
            markerSeconds = new int[count];
            markerSoon = new int[count];
            chipSeconds = new int[count];
            chipLook = new int[count];
            chipOf = new int[count];
            hitLeft = new float[count];
            markerOn = new bool[count];
            heads = new Sprite[Hats * Bodies];
            for (int i = 0; i < count; i++)
            {
                markerTexts[i] = new HudText(8);
                chipTexts[i] = new HudText(8);
            }

            space = (RectTransform)markers[0].root.parent;
            Clear();
        }

        /// <summary>Hides everything and forgets the hits (a new line, a load, the park).</summary>
        public void Clear()
        {
            Prepare();
            for (int i = 0; i < markers.Length; i++)
            {
                markers[i].root.gameObject.SetActive(false);
                markers[i].flash.gameObject.SetActive(false);
                chips[i].root.gameObject.SetActive(false);
                markerOn[i] = false;
                markerSeconds[i] = -1;
                markerSoon[i] = -1;
                chipSeconds[i] = -1;
                chipLook[i] = -1;
                hitLeft[i] = 0f;
            }

            strip.gameObject.SetActive(false);
            chipsShown = -1;
            liveAnimations = 0;
        }

        /// <summary>
        /// Every frame: the clocks over the Bibopzis in repair (<paramref name="screenPoints"/>: where each one stands, in
        /// pixels), the strip's portraits (<paramref name="looks"/>: <c>hat * Bodies + body</c> of each) and the hit's flash
        /// for the ones <paramref name="watch"/> says are newly hit.
        /// </summary>
        public void Show(RepairWatch watch, Vector2[] screenPoints, int[] looks, Camera canvasCamera, float deltaTime)
        {
            Prepare();
            int active = watch.Active;
            if (active == 0 && liveAnimations == 0 && chipsShown <= 0)
            {
                return;
            }

            int shown = 0;
            int count = Mathf.Min(markers.Length, watch.Capacity);
            for (int i = 0; i < count; i++)
            {
                bool on = watch.InRepair(i);
                if (on != markerOn[i])
                {
                    markerOn[i] = on;
                    markers[i].root.gameObject.SetActive(on);
                    markerSeconds[i] = -1;
                }

                if (watch.Fresh(i))
                {
                    liveAnimations += hitLeft[i] > 0f ? 0 : 1;
                    hitLeft[i] = hitSeconds;
                }

                if (on)
                {
                    int second = Mathf.CeilToInt(watch.SecondsLeft(i));
                    bool soon = watch.SecondsLeft(i) <= soonSeconds;
                    Marker marker = markers[i];
                    marker.pie.fillAmount = watch.Share(i);
                    if (soon != (markerSoon[i] == 1))
                    {
                        markerSoon[i] = soon ? 1 : 0;
                        marker.pie.color = soon ? soonColor : pieColor;
                    }

                    if (second != markerSeconds[i])
                    {
                        markerSeconds[i] = second;
                        markerTexts[i].Clear().Append(second).Append('s').WriteTo(marker.seconds);
                    }

                    PlaceOn(marker.root, screenPoints[i], true, canvasCamera);
                    Apart(marker.root, shown);
                    chipOf[shown++] = i;
                }

                Animate(i, deltaTime, on, screenPoints[i], canvasCamera);
            }

            ShowStrip(watch, looks, shown);
        }

        // The hit's pop (the clock lands big and settles) and the flash over the figure; both gone after hitSeconds.
        private void Animate(int i, float deltaTime, bool on, Vector2 screenPoint, Camera canvasCamera)
        {
            Marker marker = markers[i];
            if (hitLeft[i] <= 0f)
            {
                return;
            }

            hitLeft[i] = Mathf.Max(0f, hitLeft[i] - deltaTime);
            bool running = hitLeft[i] > 0f;
            float t = 1f - hitLeft[i] / hitSeconds; // 0 at the hit, 1 at the end
            marker.flash.gameObject.SetActive(running && on);
            if (running && on)
            {
                var flashRect = (RectTransform)marker.flash.transform;
                PlaceOn(flashRect, screenPoint, false, canvasCamera);
                flashRect.localScale = Vector3.one * (1f + (flashGrow - 1f) * t);
                Color flash = marker.flash.color;
                flash.a = 0.75f * (1f - t) * (1f - t);
                marker.flash.color = flash;
            }

            marker.root.localScale = Vector3.one * PopOf(i);
            liveAnimations -= running ? 0 : 1;
        }

        // The size of Bibopzi i's clock and portrait: big at the hit, settling to 1.
        private float PopOf(int i)
        {
            if (hitLeft[i] <= 0f)
            {
                return 1f;
            }

            float left = hitLeft[i] / hitSeconds;
            return 1f + popScale * left * left;
        }

        // The clock over a figure (rise: up from it), or the flash on it, kept inside the screen's column.
        private void PlaceOn(RectTransform rect, Vector2 screenPoint, bool rise, Camera canvasCamera)
        {
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(space, screenPoint, canvasCamera, out Vector2 local))
            {
                return;
            }

            Vector2 at = local - space.rect.center + (rise ? markerRise : Vector2.zero);
            float side = space.rect.width * 0.5f - markerHalf;
            at.x = Mathf.Clamp(at.x, -side, side);
            rect.anchoredPosition = at;
        }

        // Figures that stand together (the workshop) would stack their clocks: a clock steps sideways, toward the middle of the
        // screen, from each of the first <paramref name="placed"/> clocks it overlaps, so every time stays readable.
        private void Apart(RectTransform rect, int placed)
        {
            float gap = markerHalf * 2f * ApartShare;
            Vector2 at = rect.anchoredPosition;
            for (int pass = 0; pass <= placed; pass++)
            {
                bool moved = false;
                for (int k = 0; k < placed; k++)
                {
                    Vector2 other = markers[chipOf[k]].root.anchoredPosition;
                    if (Mathf.Abs(at.y - other.y) < gap && Mathf.Abs(at.x - other.x) < gap)
                    {
                        at.x = other.x + (other.x > 0f ? -gap : gap);
                        moved = true;
                    }
                }

                if (!moved)
                {
                    break;
                }
            }

            rect.anchoredPosition = at;
        }

        private void ShowStrip(RepairWatch watch, int[] looks, int shown)
        {
            bool repack = shown != chipsShown;
            if (repack)
            {
                strip.gameObject.SetActive(shown > 0);
            }

            for (int k = 0; k < chips.Length; k++)
            {
                Chip chip = chips[k];
                bool on = k < shown;
                if (repack)
                {
                    chip.root.gameObject.SetActive(on);
                    chip.root.anchoredPosition = new Vector2((k - (shown - 1) * 0.5f) * chipPitch, 0f);
                    chipSeconds[k] = -1;
                }

                if (!on)
                {
                    continue;
                }

                int bibopzi = chipOf[k];
                chip.root.localScale = Vector3.one * PopOf(bibopzi);
                Color glow = chip.flash.color;
                glow.a = hitLeft[bibopzi] > 0f ? 0.8f * hitLeft[bibopzi] / hitSeconds : 0f;
                chip.flash.color = glow;
                int look = looks[bibopzi];
                if (look != chipLook[k])
                {
                    chipLook[k] = look;
                    chip.head.sprite = HeadOf(look);
                    chip.head.enabled = chip.head.sprite != null;
                }

                int second = Mathf.CeilToInt(watch.SecondsLeft(bibopzi));
                chip.pie.fillAmount = watch.Share(bibopzi);
                chip.pie.color = markerSoon[bibopzi] == 1 ? soonColor : pieColor;
                if (second != chipSeconds[k])
                {
                    chipSeconds[k] = second;
                    chipTexts[k].Clear().Append(second).Append('s').WriteTo(chip.seconds);
                }
            }

            chipsShown = shown;
        }

        // A head loaded once, when a Bibopzi with that look is first hit; a look without a picture shows no head.
        private Sprite HeadOf(int look)
        {
            if (look < 0 || look >= heads.Length)
            {
                return null;
            }

            if (heads[look] == null)
            {
                heads[look] = Resources.Load<Sprite>(HeadFolder + "/head_" + look / Bodies + "_" + look % Bodies);
            }

            return heads[look];
        }

        /// <summary>The look code of a Bibopzi in <paramref name="hat"/> with <paramref name="body"/> (see <see cref="Show"/>).</summary>
        public static int LookOf(int hat, int body) => Mathf.Clamp(hat, 0, Hats - 1) * Bodies + Mathf.Clamp(body, 0, Bodies - 1);
    }
}
