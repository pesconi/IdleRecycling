using System;
using JungleDegree.IdleRecycling.Economy;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The junk the villain throws in a tantrum (decision D4): when the throw starts, a fixed set of pieces flies from its fists
    /// in arcs, one onto each Bibopzi the throw hit and sent to be repaired (D13; it bounces off beside it) and the rest onto
    /// spots near the line; when the Bibopzis hid in time the pieces are gold (D13: the gold junk, <see cref="Gold"/>). Landed
    /// pieces lie there while <see cref="LineCrew.NearLeft"/> lasts, and the Bibopzis take them first (shorter trips: the
    /// economy's near junk); the ones nobody took shrink away. A pool of pieces in fixed arrays, drawn with the line's junk
    /// looks and their shadows by <see cref="InstancedBatches"/>; nothing allocated per frame.
    /// </summary>
    public sealed class TantrumView : MonoBehaviour
    {
        private const int Hidden = 0;
        private const int Flying = 1;
        private const int Lying = 2;
        private const int Reserved = 3;
        private const int Deflected = 4;

        [Tooltip("The junk that flies, per world (WorldLooks): the dump's bottle, can, box, bag; the beach's flip-flop, bottle, buoy, pail.")]
        [SerializeField] private InstancedLook[] looks = Array.Empty<InstancedLook>();
        [Tooltip("The same junk in gold (D13: what the villain throws at Bibopzis that hid in time), in the same order.")]
        [SerializeField] private InstancedLook[] goldLooks = Array.Empty<InstancedLook>();
        [SerializeField, Min(1)] private int worlds = 1;
        [Tooltip("A flat disc of 1 m in the lot's shadow colour.")]
        [SerializeField] private InstancedLook shadow;
        [SerializeField] private float shadowHeight = 0.056f;
        [Tooltip("Where the pieces leave the villain's fists.")]
        [SerializeField] private Vector3 throwFrom = new Vector3(0f, 2.4f, -5.6f);
        [Tooltip("Where the pieces that hit nobody land, near the line (used in turn).")]
        [SerializeField] private Vector3[] landingSpots = Array.Empty<Vector3>();
        [SerializeField, Min(1)] private int piecesPerThrow = 8;
        [Tooltip("Seconds a piece flies (D19: long enough to be tapped in the air).")]
        [SerializeField, Min(0.2f)] private float flightSeconds = 1.35f;
        [SerializeField, Min(0f)] private float arcHeight = 2.6f;
        [Tooltip("How far a piece that hits a Bibopzi bounces off it.")]
        [SerializeField, Min(0f)] private float bounce = 0.45f;
        [SerializeField] private float lyingHeight = 0.12f;
        [SerializeField, Min(0.1f)] private float fadeSeconds = 1.5f;
        [Tooltip("A piece knocked aside (D19) flies off this far and high in this many seconds, shrinking away.")]
        [SerializeField] private Vector3 deflectTravel = new Vector3(2.6f, 1.6f, 1.2f);
        [SerializeField, Min(0.1f)] private float deflectSeconds = 0.6f;

        [Header("The sweep across the field: the beach's wave (IR.5b), the scrapyard's rolling scrap (IR.5c)")]
        [Tooltip("Depth (z) where the sweep stops, on the field's edge by the line (D5: the machines are out of its reach).")]
        [SerializeField] private float waveReach = 0.2f;
        [Tooltip("How high the sweep tosses the junk it carries (lower than a throw).")]
        [SerializeField, Min(0f)] private float waveArc = 0.9f;
        [Tooltip("How high a rolling piece hops on the field's bumps, in metres.")]
        [SerializeField, Min(0f)] private float rollHop = 0.06f;

        private InstancedBatches batches;
        private InstancedBatches shadows;
        private int[] states;
        private Vector3[] from;
        private Vector3[] to;
        private float[] clock;
        private int[] kinds;
        private bool gold;
        private float[] spins;
        private TantrumPhase seenPhase;
        private float nearLeft;
        private int thuds;
        private int lookOffset;
        // The world's sweep (its objects come with its world, WorldSet): the wave or the rolling scrap, none on the Lixão.
        private TantrumKind sweepKind;
        private Transform sweep;
        private Vector3 sweepSize;
        private Transform[] rollers = Array.Empty<Transform>();
        private float[] radii = Array.Empty<float>();
        private Quaternion[] rollerTurns = Array.Empty<Quaternion>();
        private Vector3[] rollerPlaces = Array.Empty<Vector3>();
        private float waveAt = -1f;

        /// <summary>Grows each time a piece lands on a Bibopzi (the game plays the bonk).</summary>
        public int Thuds => thuds;

        /// <summary>True when the last throw was gold (the Bibopzis hid in time, D13).</summary>
        public bool Gold => gold;

        /// <summary>Pieces flying or lying now.</summary>
        public int Active
        {
            get
            {
                Prepare();
                int active = 0;
                foreach (int state in states)
                {
                    active += state == Hidden ? 0 : 1;
                }

                return active;
            }
        }

        public int DrawCalls => (batches?.DrawCalls ?? 0) + (shadows?.DrawCalls ?? 0);

        /// <summary>How far the sweep has gone (0 at the villain, 1 by the line), or -1 when none goes.</summary>
        public float WaveAt => waveAt;

        public string Validate()
        {
            string grouped = WorldLooks.Validate(looks?.Length ?? 0, worlds);
            if (grouped != null)
            {
                return grouped;
            }

            if (looks == null || looks.Length == 0 || landingSpots == null || landingSpots.Length == 0
                || goldLooks == null || goldLooks.Length != looks.Length)
            {
                return "the tantrum needs junk looks, the same in gold, and landing spots";
            }

            for (int i = 0; i < looks.Length * 2; i++)
            {
                InstancedLook look = i < looks.Length ? looks[i] : goldLooks[i - looks.Length];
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
            if (batches != null)
            {
                return;
            }

            var all = new InstancedLook[looks.Length + goldLooks.Length];
            looks.CopyTo(all, 0);
            goldLooks.CopyTo(all, looks.Length);
            batches = new InstancedBatches(all, piecesPerThrow, gameObject.layer);
            shadows = new InstancedBatches(new[] { shadow }, piecesPerThrow, gameObject.layer);
            states = new int[piecesPerThrow];
            from = new Vector3[piecesPerThrow];
            to = new Vector3[piecesPerThrow];
            clock = new float[piecesPerThrow];
            kinds = new int[piecesPerThrow];
            spins = new float[piecesPerThrow];
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[TantrumView] " + error, this);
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
        /// Throws world <paramref name="world"/>'s junk from now on (D18) in its villain's <paramref name="kind"/> of tantrum: on
        /// the Praia the surf rolls in from the villain while the junk flies, lower, and breaks by the line (IR.5b); on the
        /// Ferro-velho big scrap rolls in the same way, turning as it goes (IR.5c). The sweep's objects are the world's own
        /// (<paramref name="set"/>; none on the Lixão). On a world change only.
        /// </summary>
        public void SetWorld(int world, TantrumKind kind, WorldSet set)
        {
            lookOffset = WorldLooks.Offset(world, looks.Length, worlds);
            sweep = set != null && kind != TantrumKind.Throw ? set.Sweep : null;
            sweepKind = sweep != null ? kind : TantrumKind.Throw;
            sweepSize = sweep != null ? sweep.localScale : Vector3.one;
            bool rolls = sweepKind == TantrumKind.Roll;
            rollers = rolls ? set.Rollers : Array.Empty<Transform>();
            radii = rolls ? set.RollerRadii : Array.Empty<float>();
            rollerTurns = new Quaternion[rollers.Length];
            rollerPlaces = new Vector3[rollers.Length];
            for (int i = 0; i < rollers.Length; i++)
            {
                rollerTurns[i] = rollers[i].localRotation;
                rollerPlaces[i] = rollers[i].localPosition;
            }

            ShowWave(-1f);
        }

        /// <summary>
        /// The sweep at <paramref name="at"/> of its way (0 to 1; below 0 hidden): from the villain's place to the field's edge.
        /// A wave swells up as it comes and spreads flat as it breaks; rolling scrap turns by the way it went over its radius
        /// and hops on the field's bumps. Moves a few transforms; nothing allocated.
        /// </summary>
        public void ShowWave(float at)
        {
            waveAt = sweep != null && at >= 0f ? Mathf.Min(1f, at) : -1f;
            if (sweep == null)
            {
                return;
            }

            bool shown = waveAt >= 0f;
            if (sweep.gameObject.activeSelf != shown)
            {
                sweep.gameObject.SetActive(shown);
            }

            if (!shown)
            {
                return;
            }

            float eased = sweepKind == TantrumKind.Roll ? waveAt : waveAt * waveAt * (3f - 2f * waveAt);
            float z = Mathf.Lerp(throwFrom.z, waveReach, eased);
            sweep.localPosition = new Vector3(0f, 0f, z);
            if (sweepKind == TantrumKind.Wave)
            {
                float swell = Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.15f + waveAt * 0.95f));
                sweep.localScale = Vector3.Scale(sweepSize, new Vector3(1f, Mathf.Max(0.05f, swell), 0.8f + 0.4f * waveAt));
                return;
            }

            float travelled = z - throwFrom.z;
            for (int i = 0; i < rollers.Length; i++)
            {
                float radius = Mathf.Max(0.05f, radii[i]);
                float turn = travelled / radius * Mathf.Rad2Deg;
                float hop = rollHop * Mathf.Abs(Mathf.Sin(travelled * (2.1f + 0.7f * i) + i));
                rollers[i].localPosition = rollerPlaces[i] + Vector3.up * hop;
                rollers[i].localRotation = rollerTurns[i] * Quaternion.AngleAxis(turn, Vector3.right);
            }
        }

        /// <summary>Every piece gone (a new terrain, a load).</summary>
        public void Clear()
        {
            Prepare();
            Array.Clear(states, 0, states.Length);
            seenPhase = TantrumPhase.Calm;
            nearLeft = 0f;
        }

        /// <summary>
        /// Follows the tantrum <paramref name="deltaTime"/> seconds: throws when it starts (onto the Bibopzis of
        /// <paramref name="crewView"/> it hit), flies and lands the pieces, and lets the ones nobody took go when the near junk ends.
        /// </summary>
        public void Run(float deltaTime, LineCrew crew, HelperCrew crewView, float throwSeconds)
        {
            Prepare();
            if (crew.Phase == TantrumPhase.Throwing && seenPhase != TantrumPhase.Throwing)
            {
                Throw(crew, crewView, throwSeconds);
            }

            seenPhase = crew.Phase;
            ShowWave(sweep != null && crew.Phase == TantrumPhase.Throwing ? 1f - (float)(crew.PhaseLeft / Mathf.Max(0.01f, throwSeconds)) : -1f);
            nearLeft = crew.Phase == TantrumPhase.Calm ? (float)crew.NearLeft : float.MaxValue;
            for (int i = 0; i < states.Length; i++)
            {
                if (states[i] == Deflected)
                {
                    clock[i] += deltaTime;
                    if (clock[i] >= deflectSeconds)
                    {
                        states[i] = Hidden;
                    }

                    continue;
                }

                if (states[i] != Flying)
                {
                    continue;
                }

                clock[i] += deltaTime;
                if (clock[i] >= flightSeconds)
                {
                    states[i] = Lying;
                    if (spins[i] < 0f)
                    {
                        thuds++; // a Bibopzi's piece: it bounced off its head
                    }
                }
            }

            if (crew.Phase == TantrumPhase.Calm && crew.NearLeft <= 0d)
            {
                for (int i = 0; i < states.Length; i++)
                {
                    if (states[i] == Lying)
                    {
                        states[i] = Hidden;
                    }
                }
            }
        }

        private void Throw(LineCrew crew, HelperCrew crewView, float throwSeconds)
        {
            int piece = 0;
            int shown = crewView.Shown;
            gold = crew.LastCovered; // the junk they hid from in time is gold (D13)
            for (int i = 0; i < shown && piece < states.Length; i++)
            {
                if (crew.InRepair(i))
                {
                    Vector3 at = crewView.Spot(i);
                    float side = (i & 1) == 0 ? 1f : -1f;
                    Launch(piece++, new Vector3(at.x + side * bounce, 0f, at.z + 0.2f), 0.12f * i, crew.Tantrums + i, true);
                }
            }

            int first = crew.Tantrums * 3;
            for (int k = 0; piece < states.Length; k++)
            {
                Vector3 spot = landingSpots[(first + k) % landingSpots.Length];
                float delay = Mathf.Min(throwSeconds - flightSeconds, 0.1f + 0.18f * piece);
                Launch(piece++, spot, Mathf.Max(0f, delay), crew.Tantrums * 5 + k, false);
            }
        }

        private void Launch(int piece, Vector3 landing, float delay, int seed, bool onABibopzi)
        {
            uint hash = LineFlow.Hash(seed);
            states[piece] = Flying;
            float spread = ((hash >> 4) % 9u - 4f) * 0.08f;
            from[piece] = throwFrom + new Vector3(spread, 0f, 0f);
            to[piece] = new Vector3(landing.x, lyingHeight, landing.z);
            clock[piece] = -delay;
            kinds[piece] = (int)(hash % (uint)WorldLooks.PerWorld(looks.Length, worlds));
            float spin = 60f + (hash >> 12) % 300u;
            spins[piece] = onABibopzi ? -spin : spin;
        }

        /// <summary>
        /// The player's tap at <paramref name="screenPoint"/> (pixels) during a throw (D19): the flying piece nearest it, within
        /// <paramref name="radius"/> pixels as <paramref name="camera"/> sees it, is knocked aside and flies off the lot. False
        /// when none is near; <paramref name="at"/> is where it was hit.
        /// </summary>
        public bool TryDeflect(Camera camera, Vector2 screenPoint, float radius, out Vector3 at)
        {
            Prepare();
            at = default;
            int best = -1;
            float bestDistance = radius * radius;
            for (int i = 0; i < states.Length; i++)
            {
                if (states[i] != Flying || clock[i] < 0f)
                {
                    continue;
                }

                Vector3 position = FlightPoint(i);
                Vector3 screen = camera.WorldToScreenPoint(position);
                float distance = (new Vector2(screen.x, screen.y) - screenPoint).sqrMagnitude;
                if (screen.z > 0f && distance <= bestDistance)
                {
                    bestDistance = distance;
                    best = i;
                    at = position;
                }
            }

            if (best < 0)
            {
                return false;
            }

            float side = at.x < 0f ? -1f : 1f; // away from the middle of the lot
            states[best] = Deflected;
            from[best] = at;
            to[best] = at + new Vector3(side * deflectTravel.x, deflectTravel.y, deflectTravel.z);
            clock[best] = 0f;
            return true;
        }

        private Vector3 FlightPoint(int piece)
        {
            float t = clock[piece] / flightSeconds;
            return Vector3.Lerp(from[piece], to[piece], t) + Vector3.up * (4f * (sweep != null ? waveArc : arcHeight) * t * (1f - t));
        }

        /// <summary>
        /// A lying piece for a Bibopzi starting a trip from <paramref name="near"/>: the nearest one nobody took (all of them
        /// lie on the field, D5). False when none is left.
        /// </summary>
        public bool TryReserve(Vector3 near, out int piece, out Vector3 at)
        {
            Prepare();
            piece = -1;
            at = default;
            float best = float.MaxValue;
            for (int i = 0; i < states.Length; i++)
            {
                if (states[i] != Lying)
                {
                    continue;
                }

                float distance = (to[i] - near).sqrMagnitude;
                if (distance < best)
                {
                    best = distance;
                    piece = i;
                }
            }

            if (piece < 0)
            {
                return false;
            }

            states[piece] = Reserved;
            at = to[piece];
            return true;
        }

        /// <summary>A Bibopzi picked the piece up: it goes with the load.</summary>
        public void Take(int piece)
        {
            Prepare();
            if (piece >= 0 && piece < states.Length)
            {
                states[piece] = Hidden;
            }
        }

        private void LateUpdate()
        {
            Frame(null);
        }

        /// <summary>Draws the pieces (for <paramref name="camera"/> only, or every camera when null); captures call it.</summary>
        public void Frame(Camera camera)
        {
            Prepare();
            batches.Clear();
            shadows.Clear();
            float fade = Mathf.Clamp01(nearLeft / fadeSeconds);
            for (int i = 0; i < states.Length; i++)
            {
                int state = states[i];
                if (state == Hidden)
                {
                    continue;
                }

                Vector3 position;
                Quaternion rotation;
                float scale = 1f;
                if (state == Deflected)
                {
                    float k = Mathf.Clamp01(clock[i] / deflectSeconds);
                    position = Vector3.Lerp(from[i], to[i], k) + Vector3.up * (0.8f * k * (1f - k));
                    float whirl = 900f * clock[i];
                    rotation = Quaternion.Euler(whirl, whirl * 0.5f, whirl * 0.3f);
                    scale = 1f - k;
                    batches.Add(lookOffset + (gold ? kinds[i] + looks.Length : kinds[i]), position, rotation, scale);
                    continue; // high in the air: no shadow on the lot
                }

                if (state == Flying)
                {
                    float t = clock[i] / flightSeconds;
                    if (t < 0f)
                    {
                        continue; // still in the fist
                    }

                    position = FlightPoint(i);
                    float turn = Mathf.Abs(spins[i]) * clock[i] * 4f;
                    rotation = Quaternion.Euler(turn, turn * 0.7f, 0f);
                    scale = 0.85f + 0.15f * t;
                }
                else
                {
                    position = to[i];
                    rotation = Quaternion.Euler(0f, Mathf.Abs(spins[i]), 90f * (kinds[i] & 1));
                    scale = state == Lying ? fade : 1f;
                }

                batches.Add(lookOffset + (gold ? kinds[i] + looks.Length : kinds[i]), position, rotation, scale);
                shadows.Add(0, new Vector3(position.x, shadowHeight, position.z), Quaternion.identity, 0.42f * scale);
            }

            shadows.Draw(camera);
            batches.Draw(camera);
        }
    }
}
