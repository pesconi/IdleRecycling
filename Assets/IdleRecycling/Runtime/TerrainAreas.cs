using System;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The pile of junk of the lot, in layers (D26 C, IR.13): a heap of a thousand loose pieces (bottles, cans, boxes, bags,
    /// tires, planks as data: look, place, turn, size and the moment each leaves) whose top comes off first. The world's
    /// cleaning is cut into equal layers (<see cref="PileLayers"/>); every piece belongs to the layer its <see cref="Piece.rank"/>
    /// falls in and leaves during that layer's cleaning with a short shrink (<see cref="TerrainCleanup"/>), so the heap
    /// visibly lowers layer by layer. Everything is flat arrays drawn in instanced batches by look, with a contact shadow
    /// for the pieces on the ground; no component per piece, and the batches are rebuilt only when the cleaning moves.
    /// </summary>
    public sealed class TerrainAreas : MonoBehaviour
    {
        /// <summary>A round spot of the field (centre and radius), the unit the grass of the revival grows in.</summary>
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
            [Tooltip("When it leaves, 0 (first, the top of the heap) to 1 (last, the ground) of the whole cleaning.")]
            [Range(0f, 1f)] public float rank;
            public Vector3 position;
            public Quaternion rotation;
            [Min(0.01f)] public float scale;
            [Tooltip("Size of its contact shadow (metres across, 0 for none).")]
            public float shadow;
        }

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
        private float[] pieceScales;
        private int[] pieceLayers;
        private float[] pieceOrders;
        private float[] layerStates;
        private float cleaned = -1f;
        private int lookOffset;
        private int layerCount = 1;
        private bool stale = true;

        public int PieceCount => pieces.Length;

        /// <summary>Layers of the pile now (the world's, see <see cref="SetWorld"/>).</summary>
        public int LayerCount => layerCount;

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
            if (looks == null || looks.Length == 0 || pieces == null || pieces.Length == 0)
            {
                return "the lot needs looks and pieces";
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
                if (piece.look < 0 || piece.look >= WorldLooks.PerWorld(looks.Length, worlds) || !(piece.rank >= 0f && piece.rank <= 1f))
                {
                    return "a piece names a look that does not exist or a rank outside 0 to 1";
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
            pieceScales = new float[pieces.Length];
            pieceLayers = new int[pieces.Length];
            pieceOrders = new float[pieces.Length];
            layerStates = new float[PileLayers.MostLayers];
            Layer(layerCount);
            SetCleaned(0f);
        }

        /// <summary>Shows world <paramref name="world"/>'s junk (D18: the same heap, its own looks) cut into <paramref name="layers"/> layers.</summary>
        public void SetWorld(int world, int layers)
        {
            Prepare();
            lookOffset = WorldLooks.Offset(world, looks.Length, worlds);
            Layer(layers);
            stale = true;
            float again = cleaned;
            cleaned = -1f;
            SetCleaned(again < 0f ? 0f : again);
        }

        // Which layer each piece belongs to and where in the layer's cleaning it leaves.
        private void Layer(int layers)
        {
            layerCount = Mathf.Clamp(layers, 1, PileLayers.MostLayers);
            for (int i = 0; i < pieces.Length; i++)
            {
                float scaled = Mathf.Clamp01(pieces[i].rank) * layerCount;
                int layer = Mathf.Min(layerCount - 1, (int)scaled);
                pieceLayers[i] = layer;
                pieceOrders[i] = scaled - layer;
            }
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
            for (int i = 0; i < layerCount; i++)
            {
                layerStates[i] = TerrainCleanup.AreaState(fraction, i, layerCount);
            }

            for (int i = 0; i < pieces.Length; i++)
            {
                float scale = TerrainCleanup.PieceScale(layerStates[pieceLayers[i]], pieceOrders[i]);
                if (scale != pieceScales[i])
                {
                    pieceScales[i] = scale;
                    stale = true;
                }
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
            if (stale)
            {
                Gather();
                stale = false;
            }

            shadows.Draw(camera);
            batches.Draw(camera);
        }

        // The instances change only when the cleaning moved a piece: the batches keep them from one frame to the next.
        private void Gather()
        {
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
        }
    }
}
