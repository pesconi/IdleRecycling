using System;
using JungleDegree.IdleRecycling.Economy;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The machines of the line. The upgraded ones (funnel, belt, crusher, press) come in their models in order (the art
    /// sheet's wood, steel blue, safety bands, bigger and doubled: one object per model with its body, ink and shadow), the
    /// one of the machine's tier shown; a purchase squashes the machine for a moment, a new model pops in bigger, and the
    /// lift of a model is how much higher than the first model it carries the junk.
    /// <para>The machines live in the line's rhythm (IR.4f, D6 item 2), with no rule of their own: <see cref="Run"/> reads
    /// what the line holds (<see cref="LineFlow"/>) and moves the pieces modelled apart, in one loop over flat arrays — the
    /// crusher's rollers and gears turn while there is junk in it, the press's plate comes down onto the block in it and goes
    /// back up (its screw turning with it), the funnel coughs each item out onto the belt (<see cref="Coughed"/>; no dust: it
    /// cluttered the line) — and the belts' cleats run along them at the belt's speed, drawn in one batch (<see cref="Frame"/>). Nothing
    /// is created or allocated after the first frame.</para>
    /// </summary>
    public sealed class LineMachines : MonoBehaviour
    {
        public const int Count = 6;
        public const int Funnel = 0;
        public const int Belt = 1;
        public const int Crusher = 2;

        /// <summary>The worlds' own machines (D18) after the line's three, one per kind: the Praia's washer (IR.5b), the
        /// Ferro-velho's magnet (IR.5c). Their models come with their world (<see cref="AttachWorld"/>), never all at once.</summary>
        public const int Washer = 3;
        public const int Magnet = 4;

        /// <summary>The press (D22), on the line's lower row in every world, after the worlds' own machines: no tantrum
        /// buries it and it takes nothing from the line.</summary>
        public const int Press = 5;

        /// <summary>The index of each machine's last model (four models: <see cref="LineModel.Tier"/> 0 to 3).</summary>
        public const int LastModel = 3;

        /// <summary>The machine a world's own machine of <paramref name="kind"/> is (-1 for none).</summary>
        public static int MachineOf(WorldMachineKind kind) => kind == WorldMachineKind.None ? -1 : Crusher + (int)kind;

        /// <summary>The machine an upgrade grows on the line (-1 for the Bibopzis; the world's machine by its kind).</summary>
        public static int MachineOf(LineUpgrade upgrade, WorldMachineKind kind) =>
            upgrade == LineUpgrade.Helpers ? -1
            : upgrade == LineUpgrade.Press ? Press
            : upgrade == LineUpgrade.WorldMachine ? MachineOf(kind) : (int)upgrade;

        /// <summary>The upgrade that grows <paramref name="machine"/> (the worlds' own machines grow with the world's machine upgrade).</summary>
        public static LineUpgrade UpgradeOf(int machine) =>
            machine <= Crusher ? (LineUpgrade)machine : machine == Press ? LineUpgrade.Press : LineUpgrade.WorldMachine;

        /// <summary>Whether every world's line has <paramref name="machine"/> (its models are in the scene).</summary>
        public static bool OfTheLine(int machine) => machine <= Crusher || machine == Press;

        /// <summary>Whether <paramref name="machine"/> stands on the line of a world whose own machine is <paramref name="kind"/>.</summary>
        public static bool Present(int machine, WorldMachineKind kind) => OfTheLine(machine) || machine == MachineOf(kind);

        [Serializable]
        public struct Machine
        {
            [Tooltip("The models in order; a tier past the last shows the last.")]
            public GameObject[] models;
            [Tooltip("Metres each model raises the junk it carries, over the first model.")]
            public float[] lifts;
        }

        /// <summary>How a piece moves.</summary>
        public enum Motion
        {
            /// <summary>Turns about its axis while the crusher has junk in it (its rate in turns per turn of the rollers).</summary>
            Roll,
            /// <summary>Goes down and up with the press's stroke; turns about its axis by its rate in degrees per metre.</summary>
            Press,
            /// <summary>Turns about its axis while junk is on the line (the washer's brush; its rate in turns per turn of the rollers).</summary>
            Spin,
        }

        [Serializable]
        public struct Part
        {
            public Transform piece;
            public Motion motion;
            [Tooltip("The axis it turns about, in its own frame.")]
            public Vector3 axis;
            [Tooltip("Roll: turns for one of the rollers' (the sign is the way); Press: degrees a metre of stroke.")]
            public float rate;
        }

        /// <summary>A line along a belt's surface where its cleats run, for one model of the belt.</summary>
        [Serializable]
        public struct Track
        {
            [Tooltip("The belt's model it belongs to.")]
            public int model;
            [Tooltip("The middle of the cleats on the model's surface (its own heights), in the lot's frame, the way the belt runs.")]
            public Vector3[] points;
            [Tooltip("Metres a second at the belt's first speed (the same as the junk on it).")]
            public float speed;
            [Tooltip("Metres between two cleats.")]
            public float spacing;
            [Tooltip("The cleat's look (0 wood, 1 steel) and its size.")]
            public int look;
            public float scale;
        }

        [SerializeField] private Machine[] machines = new Machine[Count];
        [Tooltip("Seconds of a squash after a purchase.")]
        [SerializeField, Min(0.05f)] private float squashSeconds = 0.28f;
        [SerializeField, Range(0f, 0.4f)] private float squash = 0.12f;

        [Header("Moving pieces (IR.4f)")]
        [SerializeField] private Part[] parts = Array.Empty<Part>();
        [Tooltip("Degrees a second the crusher's rollers turn with junk in it, at the belt's first speed.")]
        [SerializeField, Min(0f)] private float rollSpeed = 420f;
        [Tooltip("Seconds the rollers take to get up to speed or to stop.")]
        [SerializeField, Min(0.01f)] private float rollSpinUp = 0.35f;
        [Tooltip("Height of the press's plate's middle at rest and lowest, in the lot's frame.")]
        [SerializeField] private float plateRest = 0.76f;
        [SerializeField] private float plateLowest = 0.3f;
        [Tooltip("Metres from a block's base in the press to the plate's middle resting on it.")]
        [SerializeField, Min(0f)] private float plateOverBlock = 0.17f;
        [Tooltip("Metres a second the plate goes back up.")]
        [SerializeField, Min(0.05f)] private float plateRise = 2.5f;
        [Tooltip("Strength of the funnel's cough (a purchase is 1) and the least seconds between two.")]
        [SerializeField, Range(0f, 1f)] private float cough = 0.3f;
        [SerializeField, Min(0f)] private float coughGap = 0.3f;

        [Header("Belt cleats (IR.4f)")]
        [SerializeField] private Track[] tracks = Array.Empty<Track>();
        [Tooltip("Wood, steel.")]
        [SerializeField] private InstancedLook[] cleats = new InstancedLook[2];
        [Tooltip("Metres at a belt's ends over which a cleat shrinks away round the roller.")]
        [SerializeField, Min(0.01f)] private float cleatTurn = 0.06f;

        private int worldMachine = -1;
        private Transform[] spinners = Array.Empty<Transform>();
        private Quaternion[] spinnerTurns = Array.Empty<Quaternion>();
        private Vector3 spinAxis = Vector3.forward;
        private int[] shown;
        private float[] squashLeft;
        private float[] squashStrength;
        private Quaternion[] partTurns;
        private Vector3[] partPlaces;
        private float[][] trackLengths;
        private Quaternion[][] trackTurns;
        private float[] trackPhases;
        private InstancedBatches batches;
        private float rollRate;
        private float rollAngle;
        private float spinAngle;
        private float plate;
        private long lastPast = -1;
        private float coughLeft;

        /// <summary>True when the funnel coughed in the last <see cref="Run"/>.</summary>
        public bool Coughed { get; private set; }

        /// <summary>Degrees the crusher's rollers turn a second now.</summary>
        public float RollRate => rollRate;

        /// <summary>Height of the press's plate's middle now, in the lot's frame.</summary>
        public float Plate => plate;

        /// <summary>The cleats drawn in the last <see cref="Frame"/>.</summary>
        public int CleatsDrawn { get; private set; }

        public int DrawCalls => batches?.DrawCalls ?? 0;

        public string Validate()
        {
            if (machines == null || machines.Length != Count)
            {
                return "the line has " + Count + " machines";
            }

            for (int m = 0; m < Count; m++)
            {
                Machine machine = machines[m];
                // The line's own have their models here; a world's own machine has its lifts here and its models in its
                // world (attached when the world is shown).
                bool own = OfTheLine(m);
                if (machine.lifts == null || machine.lifts.Length != LastModel + 1 || machine.models == null
                    || (own && machine.models.Length != machine.lifts.Length) || (!own && machine.models.Length != 0))
                {
                    return "every machine needs a lift per model, and the line's own their models";
                }

                foreach (GameObject model in machine.models)
                {
                    if (model == null)
                    {
                        return "a machine model is missing";
                    }
                }
            }

            foreach (Part part in parts)
            {
                if (part.piece == null || part.axis.sqrMagnitude < 1e-6f)
                {
                    return "a moving piece needs its object and an axis";
                }
            }

            if (!(plateLowest < plateRest))
            {
                return "the press's plate goes down from its rest";
            }

            foreach (Track track in tracks)
            {
                if (track.points == null || track.points.Length < 2 || !(track.spacing > 0f) || track.look < 0 || track.look >= (cleats?.Length ?? 0))
                {
                    return "a belt's track needs two points, a spacing and a cleat";
                }
            }

            if (tracks.Length > 0)
            {
                foreach (InstancedLook look in cleats)
                {
                    string problem = look.Validate();
                    if (problem != null)
                    {
                        return problem;
                    }
                }
            }

            return null;
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[LineMachines] " + error, this);
                enabled = false;
                return;
            }

            Prepare();
        }

        private void OnDestroy()
        {
            batches?.Dispose();
            batches = null;
        }

        private void Prepare()
        {
            if (shown != null)
            {
                return;
            }

            shown = new int[Count];
            squashLeft = new float[Count];
            squashStrength = new float[Count];
            for (int i = 0; i < Count; i++)
            {
                shown[i] = -1;
            }

            partTurns = new Quaternion[parts.Length];
            partPlaces = new Vector3[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                partTurns[i] = parts[i].piece.localRotation;
                partPlaces[i] = parts[i].piece.localPosition;
            }

            plate = plateRest;
            trackLengths = new float[tracks.Length][];
            trackTurns = new Quaternion[tracks.Length][];
            trackPhases = new float[tracks.Length];
            int most = 0;
            for (int t = 0; t < tracks.Length; t++)
            {
                Vector3[] points = tracks[t].points;
                var lengths = new float[points.Length];
                var turns = new Quaternion[points.Length - 1];
                for (int i = 1; i < points.Length; i++)
                {
                    Vector3 along = points[i] - points[i - 1];
                    lengths[i] = lengths[i - 1] + along.magnitude;
                    turns[i - 1] = CleatTurn(along);
                }

                trackLengths[t] = lengths;
                trackTurns[t] = turns;
                most += Mathf.CeilToInt(lengths[points.Length - 1] / tracks[t].spacing) + 1;
            }

            if (tracks.Length > 0)
            {
                batches = new InstancedBatches(cleats, Mathf.Max(1, most), gameObject.layer);
            }
        }

        /// <summary>A cleat lies across the belt (its own z), its thin side (x) along the way <paramref name="along"/>, upright on the surface.</summary>
        public static Quaternion CleatTurn(Vector3 along)
        {
            Vector3 forward = along.sqrMagnitude > 1e-8f ? along.normalized : Vector3.right;
            Vector3 up = Vector3.up - forward * Vector3.Dot(Vector3.up, forward);
            up = up.sqrMagnitude > 1e-6f ? up.normalized : Vector3.up;
            return Quaternion.LookRotation(Vector3.Cross(forward, up), up);
        }

        /// <summary>
        /// Puts world <paramref name="set"/>'s own machine on the line (its models and spinning pieces, from the world's prefab)
        /// in place of the world shown before's, whose models leave with it. On a world change only.
        /// </summary>
        public void AttachWorld(WorldSet set)
        {
            Prepare();
            for (int m = Washer; m <= Magnet; m++)
            {
                machines[m].models = Array.Empty<GameObject>();
                shown[m] = -1;
                squashLeft[m] = 0f;
            }

            worldMachine = set != null && set.Machine >= Washer && set.Machine <= Magnet ? set.Machine : -1;
            spinners = worldMachine >= 0 ? set.Spinners : Array.Empty<Transform>();
            spinnerTurns = new Quaternion[spinners.Length];
            for (int i = 0; i < spinners.Length; i++)
            {
                spinnerTurns[i] = spinners[i].localRotation;
            }

            if (worldMachine < 0)
            {
                return;
            }

            spinAxis = set.SpinAxis;
            machines[worldMachine].models = set.MachineModels;
            foreach (GameObject model in set.MachineModels)
            {
                model.SetActive(false);
            }

            Place();
        }

        /// <summary>The model index a tier shows for <paramref name="machine"/>.</summary>
        public int ModelFor(int machine, int tier) => Mathf.Clamp(tier, 0, machines[machine].models.Length - 1);

        public int Shown(int machine)
        {
            Prepare();
            return shown[machine];
        }

        /// <summary>Metres the junk rides higher on <paramref name="machine"/>'s model now.</summary>
        public float Lift(int machine)
        {
            Prepare();
            return machine < 0 || shown[machine] < 0 ? 0f : machines[machine].lifts[shown[machine]];
        }

        /// <summary>
        /// Shows the model of <paramref name="tier"/>, or none when the machine is not on this world's line
        /// (<paramref name="present"/> false: the washer outside the Praia); true when a new model came in.
        /// </summary>
        public bool SetTier(int machine, int tier, bool present = true)
        {
            Prepare();
            if (!present || machines[machine].models.Length == 0)
            {
                if (shown[machine] >= 0)
                {
                    foreach (GameObject hidden in machines[machine].models)
                    {
                        hidden.SetActive(false);
                    }

                    shown[machine] = -1;
                }

                return false;
            }

            int model = ModelFor(machine, tier);
            if (model == shown[machine])
            {
                return false;
            }

            GameObject[] models = machines[machine].models;
            for (int i = 0; i < models.Length; i++)
            {
                models[i].SetActive(i == model);
            }

            bool changed = shown[machine] >= 0;
            shown[machine] = model;
            if (changed)
            {
                Squash(machine, 2.5f);
            }

            return changed;
        }

        /// <summary>True when <paramref name="machine"/> is on the line now.</summary>
        public bool IsShown(int machine)
        {
            Prepare();
            return shown[machine] >= 0;
        }

        /// <summary>The middle of a machine's shown model, a little above it (for effects and labels).</summary>
        public Vector3 Top(int machine)
        {
            Prepare();
            Transform model = machines[machine].models[Mathf.Max(0, shown[machine])].transform;
            return model.position + Vector3.up * (1.2f + Lift(machine));
        }

        /// <summary>Squashes a machine for a moment (a purchase: 1; a new model: stronger).</summary>
        public void Squash(int machine, float strength = 1f)
        {
            Prepare();
            squashLeft[machine] = squashSeconds;
            squashStrength[machine] = strength;
        }

        /// <summary>Back to rest: rollers still, the plate up, the cleats where they start (a new terrain, a capture).</summary>
        public void Clear()
        {
            Prepare();
            rollRate = 0f;
            rollAngle = 0f;
            spinAngle = 0f;
            plate = plateRest;
            lastPast = -1;
            coughLeft = 0f;
            Coughed = false;
            for (int t = 0; t < trackPhases.Length; t++)
            {
                trackPhases[t] = 0f;
            }

            Place();
        }

        /// <summary>
        /// Moves the pieces <paramref name="deltaTime"/> seconds with what <paramref name="flow"/> holds now, everything at
        /// <paramref name="speed"/> times the belt's first speed (the line's own).
        /// </summary>
        public void Run(float deltaTime, LineFlow flow, float speed)
        {
            Prepare();
            deltaTime = Mathf.Max(0f, deltaTime);
            speed = Mathf.Max(0.1f, speed);

            // The crusher's rollers get up to speed while it has junk in it and run down when it is empty.
            float roll = flow.InCrusher > 0 ? rollSpeed * speed : 0f;
            rollRate = Mathf.MoveTowards(rollRate, roll, rollSpeed * speed / rollSpinUp * deltaTime);
            rollAngle = Mathf.Repeat(rollAngle + rollRate * deltaTime, 360f * 64f);
            if (flow.Count > 0)
            {
                spinAngle = Mathf.Repeat(spinAngle + rollSpeed * speed * deltaTime, 360f * 64f); // the world machine's spinner, while junk runs under it
            }

            // The press's plate rests on the highest block in it and goes back up when the block is out (a block that comes
            // in under the rising plate lifts it: the plate never cuts into a block).
            bool block = !float.IsNegativeInfinity(flow.PressTop);
            float target = block ? Mathf.Clamp(flow.PressTop + plateOverBlock, plateLowest, plateRest) : plateRest;
            plate = target < plate || block ? target : Mathf.MoveTowards(plate, target, plateRise * deltaTime);

            // The funnel coughs each item out onto the belt (at most one cough a gap).
            long past = flow.PastFunnel;
            coughLeft -= deltaTime;
            Coughed = false;
            if (lastPast >= 0 && past > lastPast && coughLeft <= 0f)
            {
                Coughed = true;
                coughLeft = coughGap;
                Squash(Funnel, cough);
            }

            lastPast = past;

            for (int t = 0; t < tracks.Length; t++)
            {
                trackPhases[t] = Mathf.Repeat(trackPhases[t] + tracks[t].speed * speed * deltaTime, tracks[t].spacing);
            }

            Place();
        }

        private void Place()
        {
            for (int i = 0; i < parts.Length; i++)
            {
                Part part = parts[i];
                float degrees;
                if (part.motion == Motion.Roll || part.motion == Motion.Spin)
                {
                    degrees = (part.motion == Motion.Roll ? rollAngle : spinAngle) * part.rate;
                }
                else
                {
                    float stroke = plate - plateRest;
                    part.piece.localPosition = partPlaces[i] + Vector3.up * stroke;
                    degrees = stroke * part.rate;
                }

                part.piece.localRotation = partTurns[i] * Quaternion.AngleAxis(degrees, part.axis);
            }

            Quaternion spin = Quaternion.AngleAxis(spinAngle, spinAxis);
            for (int i = 0; i < spinners.Length; i++)
            {
                spinners[i].localRotation = spinnerTurns[i] * spin;
            }
        }

        private void Update()
        {
            for (int i = 0; i < Count; i++)
            {
                if (squashLeft[i] <= 0f || shown[i] < 0)
                {
                    continue;
                }

                squashLeft[i] = Mathf.Max(0f, squashLeft[i] - Time.deltaTime);
                float t = 1f - squashLeft[i] / squashSeconds;
                float wave = Mathf.Sin(t * Mathf.PI * 2f) * (1f - t) * squash * squashStrength[i];
                machines[i].models[shown[i]].transform.localScale = new Vector3(1f + wave * 0.5f, 1f - wave, 1f + wave * 0.5f);
            }
        }

        private void LateUpdate()
        {
            Frame(null);
        }

        /// <summary>
        /// Draws the shown belt's cleats where they run now (for <paramref name="camera"/> only, or every camera when null):
        /// one every spacing from the track's start, shrinking away at its ends as if turning round the rollers.
        /// </summary>
        public void Frame(Camera camera)
        {
            Prepare();
            if (batches == null)
            {
                return;
            }

            batches.Clear();
            int drawn = 0;
            for (int t = 0; t < tracks.Length; t++)
            {
                Track track = tracks[t];
                if (track.model != shown[Belt])
                {
                    continue;
                }

                float[] lengths = trackLengths[t];
                float length = lengths[lengths.Length - 1];
                int segment = 1;
                for (float at = trackPhases[t]; at <= length; at += track.spacing)
                {
                    while (segment < lengths.Length - 1 && lengths[segment] < at)
                    {
                        segment++;
                    }

                    float span = lengths[segment] - lengths[segment - 1];
                    float k = span > 1e-6f ? (at - lengths[segment - 1]) / span : 0f;
                    Vector3 position = Vector3.LerpUnclamped(track.points[segment - 1], track.points[segment], k);
                    float ends = Mathf.Clamp01(Mathf.Min(at, length - at) / cleatTurn);
                    if (ends <= 0f)
                    {
                        continue;
                    }

                    batches.Add(track.look, position, trackTurns[t][segment - 1], track.scale * ends);
                    drawn++;
                }
            }

            CleatsDrawn = drawn;
            batches.Draw(camera);
        }
    }
}
