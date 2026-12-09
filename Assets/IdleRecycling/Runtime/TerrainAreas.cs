using System;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The lot as areas whose look follows the cleaning (decision A1): each area holds its loose junk (bottles, cans, boxes,
    /// bags, tires, planks lying around, as data: look, place, turn, size and the moment it leaves), and as the terrain is
    /// cleaned the areas clear one after another, piece by piece (<see cref="TerrainCleanup"/>). Everything is in flat
    /// arrays drawn in batches by look, with a contact shadow per piece; no component per area or per piece. The art of a
    /// clean area (grass, flowers, the pond: IR.4b) reads <see cref="AreaState"/> and adds its own layer here.
    /// </summary>
    public sealed class TerrainAreas : MonoBehaviour
    {
        [Serializable]
        public struct Area
        {
            public Vector3 center;
            [Min(0.1f)] public float radius;
        }

        [Serializable]
        public struct Piece
        {
            public int look;
            public int area;
            [Tooltip("When it leaves, 0 to 1 of its area's cleaning.")]
            [Range(0f, 1f)] public float order;
            public Vector3 position;
            public Quaternion rotation;
            [Min(0.01f)] public float scale;
            [Tooltip("Size of its contact shadow (metres across, 0 for none).")]
            public float shadow;
        }

        [Tooltip("The areas in the order they are cleaned.")]
        [SerializeField] private Area[] areas = Array.Empty<Area>();
        [Tooltip("Per world (WorldLooks): bottle, can, box, bag, tire, plank (the line's junk lying on the ground); the Praia's own after.")]
        [SerializeField] private InstancedLook[] looks = Array.Empty<InstancedLook>();
        [Tooltip("The worlds the looks are grouped by (D18).")]
        [SerializeField, Min(1)] private int worlds = 1;
        [SerializeField] private Piece[] pieces = Array.Empty<Piece>();
        [Tooltip("A flat disc of 1 m drawn under each piece in the lot's shadow colour (instanced).")]
        [SerializeField] private InstancedLook shadow;
        [SerializeField] private float shadowHeight = 0.056f;

        private InstancedBatches batches;
        private InstancedBatches shadows;
        private float[] areaStates;
        private float[] pieceScales;
        private float cleaned = -1f;
        private int lookOffset;

        public int AreaCount => areas.Length;
        public int PieceCount => pieces.Length;
        public Area AreaAt(int index) => areas[index];

        /// <summary>How clean an area is now (0 dirty, 1 clean).</summary>
        public float AreaState(int area)
        {
            Prepare();
            return areaStates[area];
        }

        /// <summary>Pieces still showing (any part of them).</summary>
        public int PiecesLeft
        {
            get
            {
                Prepare();
                int left = 0;
                foreach (float scale in pieceScales)
                {
                    left += scale > 0f ? 1 : 0;
                }

                return left;
            }
        }

        /// <summary>
        /// A piece still lying on the lot (mostly whole), searched from <paramref name="start"/> on: where the Bibopzis go for
        /// a load (D4; the field is above the whole line since D5, so any piece will do). False when the lot is clean.
        /// </summary>
        public bool TryPieceOnTheGround(int start, out Vector3 position)
        {
            Prepare();
            int count = pieces.Length;
            for (int k = 0; k < count; k++)
            {
                int i = (int)((uint)(start + k) % (uint)count);
                if (pieceScales[i] > 0.5f)
                {
                    position = pieces[i].position;
                    return true;
                }
            }

            position = default;
            return false;
        }

        public int DrawCalls => (batches?.DrawCalls ?? 0) + (shadows?.DrawCalls ?? 0);

        public string Validate()
        {
            if (areas == null || areas.Length == 0 || looks == null || looks.Length == 0 || pieces == null)
            {
                return "the lot needs areas, looks and pieces";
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

            foreach (Piece piece in pieces)
            {
                if (piece.look < 0 || piece.look >= WorldLooks.PerWorld(looks.Length, worlds) || piece.area < 0 || piece.area >= areas.Length)
                {
                    return "a piece names a look or an area that does not exist";
                }
            }

            return shadow.Validate();
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[TerrainAreas] " + error, this);
                enabled = false;
            }
        }

        private void Prepare()
        {
            if (batches != null)
            {
                return;
            }

            int[] perLook = new int[looks.Length];
            foreach (Piece piece in pieces)
            {
                perLook[piece.look]++;
            }

            int most = 1;
            foreach (int count in perLook)
            {
                most = Mathf.Max(most, count);
            }

            batches = new InstancedBatches(looks, most, gameObject.layer);
            shadows = new InstancedBatches(new[] { shadow }, Mathf.Max(1, pieces.Length), gameObject.layer);
            areaStates = new float[areas.Length];
            pieceScales = new float[pieces.Length];
            SetCleaned(0f);
        }

        /// <summary>Shows world <paramref name="world"/>'s junk (D18: the same places, its own looks).</summary>
        public void SetWorld(int world)
        {
            lookOffset = WorldLooks.Offset(world, looks.Length, worlds);
        }

        /// <summary>Shows the lot cleaned this far (0 to 1).</summary>
        public void SetCleaned(float fraction)
        {
            Prepare();
            if (fraction == cleaned)
            {
                return;
            }

            cleaned = fraction;
            for (int i = 0; i < areas.Length; i++)
            {
                areaStates[i] = TerrainCleanup.AreaState(fraction, i, areas.Length);
            }

            for (int i = 0; i < pieces.Length; i++)
            {
                pieceScales[i] = TerrainCleanup.PieceScale(areaStates[pieces[i].area], pieces[i].order);
            }
        }

        private void LateUpdate()
        {
            Frame(null);
        }

        private void OnDestroy()
        {
            batches?.Dispose();
            shadows?.Dispose();
            batches = null;
            shadows = null;
        }

        /// <summary>Draws the junk left (for <paramref name="camera"/> only, or every camera when null); captures call it.</summary>
        public void Frame(Camera camera)
        {
            Prepare();
            batches.Clear();
            shadows.Clear();
            for (int i = 0; i < pieces.Length; i++)
            {
                float scale = pieceScales[i];
                if (scale <= 0f)
                {
                    continue;
                }

                Piece piece = pieces[i];
                batches.Add(lookOffset + piece.look, piece.position, piece.rotation, piece.scale * scale);
                if (piece.shadow > 0f)
                {
                    shadows.Add(0, new Vector3(piece.position.x, shadowHeight, piece.position.z), Quaternion.identity, piece.shadow * scale);
                }
            }

            shadows.Draw(camera);
            batches.Draw(camera);
        }
    }
}
