using System;
using JungleDegree.IdleRecycling.Economy;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// A machine buried by a tantrum nobody hid from (decision D13): a heap of the line's junk falls onto it, piece by piece,
    /// and sits there while <see cref="LineCrew.Buried"/> lasts (the machine stops, as the line it holds); when the player
    /// digs it out (or the time runs out) the pieces fly off it and are gone; every hit of the repair minigame tears a share
    /// of them off, the top ones first (D22). The heap is fixed data, the same every time
    /// (<see cref="PieceCount"/> pieces in a dome over the machine's top, from a seed); drawn with the line's junk looks by
    /// <see cref="InstancedBatches"/>. Nothing is allocated per frame.
    /// </summary>
    public sealed class BuriedView : MonoBehaviour
    {
        public const int PieceCount = 22;

        [Tooltip("The junk of the heap per world (WorldLooks): the line's kinds; on the Praia, what the wave left (seaweed and the beach's junk).")]
        [SerializeField] private InstancedLook[] looks = Array.Empty<InstancedLook>();
        [SerializeField, Min(1)] private int worlds = 1;
        [SerializeField] private LineMachines machines;
        [Tooltip("Half the heap's width and depth over a machine (metres), and its height.")]
        [SerializeField] private Vector3 heapSize = new Vector3(0.62f, 0.6f, 0.42f);
        [Tooltip("How far under the machine's top the heap sits (the top is over the model's highest point).")]
        [SerializeField] private float sink = 0.18f;
        [SerializeField, Min(0.05f)] private float fallSeconds = 0.6f;
        [SerializeField, Min(0.05f)] private float flySeconds = 0.55f;
        [SerializeField] private int seed = 1313;

        private InstancedBatches batches;
        private Vector3[] offsets;
        private Vector3[] tumbles;
        private int[] kinds;
        private float[] tornFor; // seconds since a repair's hit tore the piece off (the first <see cref="torn"/> pieces)
        private int torn;
        private int machine = LineCrew.NoMachine;
        private Vector3 top;
        private float clock;
        private bool leaving;
        private int lookOffset;

        /// <summary>The machine the heap is on (or flying off), <see cref="LineCrew.NoMachine"/> when none.</summary>
        public int Machine => machine;

        /// <summary>True while the heap flies off a machine dug out.</summary>
        public bool Leaving => leaving;

        public int DrawCalls => batches?.DrawCalls ?? 0;

        public string Validate()
        {
            if (looks == null || looks.Length == 0 || machines == null)
            {
                return "the buried heap needs junk looks and the machines";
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

            return null;
        }

        private void Prepare()
        {
            if (batches != null)
            {
                return;
            }

            batches = new InstancedBatches(looks, PieceCount, gameObject.layer);
            offsets = new Vector3[PieceCount];
            tumbles = new Vector3[PieceCount];
            kinds = new int[PieceCount];
            tornFor = new float[PieceCount];
            for (int i = 0; i < PieceCount; i++)
            {
                uint hash = LineFlow.Hash(seed + i * 31);
                // A dome: rings from the top down, each piece a little off its ring.
                float ring = Mathf.Sqrt((i + 0.5f) / PieceCount);
                float angle = i * 2.39996f + (hash % 100u) * 0.01f;
                float x = Mathf.Cos(angle) * ring * heapSize.x;
                float z = Mathf.Sin(angle) * ring * heapSize.z;
                float y = (1f - ring * ring) * heapSize.y;
                offsets[i] = new Vector3(x, y, z);
                tumbles[i] = new Vector3((hash >> 3) % 360u, (hash >> 11) % 360u, (hash >> 19) % 360u);
                kinds[i] = (int)((hash >> 7) % (uint)WorldLooks.PerWorld(looks.Length, worlds));
            }
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[BuriedView] " + error, this);
                enabled = false;
            }
        }

        private void OnDestroy()
        {
            batches?.Dispose();
            batches = null;
        }

        /// <summary>Every piece gone at once (a new terrain, the park's party).</summary>
        public void Clear()
        {
            machine = LineCrew.NoMachine;
            leaving = false;
        }

        /// <summary>Follows <paramref name="crew"/>'s buried machine <paramref name="deltaTime"/> seconds: falls on, stays, flies off.</summary>
        public void Run(float deltaTime, LineCrew crew)
        {
            Prepare();
            int buried = crew != null ? crew.Buried : LineCrew.NoMachine;
            if (buried != LineCrew.NoMachine && (buried != machine || leaving))
            {
                machine = buried;
                leaving = false;
                clock = 0f;
                top = machines.Top(machine) + Vector3.down * sink;
                torn = 0;
            }
            else if (buried == LineCrew.NoMachine && machine != LineCrew.NoMachine && !leaving)
            {
                leaving = true;
                clock = 0f;
            }

            if (machine == LineCrew.NoMachine)
            {
                return;
            }

            clock += deltaTime;
            for (int i = 0; i < torn; i++)
            {
                tornFor[i] += deltaTime;
            }

            if (buried != LineCrew.NoMachine && crew.Repair.Open)
            {
                for (int share = PieceCount * crew.Repair.Hits / crew.Repair.Needed; torn < share; torn++)
                {
                    tornFor[torn] = 0f;
                }
            }

            if (leaving && clock >= flySeconds)
            {
                machine = LineCrew.NoMachine;
                leaving = false;
            }
        }

        /// <summary>Heaps world <paramref name="world"/>'s junk from now on (D18).</summary>
        public void SetWorld(int world)
        {
            lookOffset = WorldLooks.Offset(world, looks.Length, worlds);
        }

        private void LateUpdate()
        {
            Frame(null);
        }

        /// <summary>Draws the heap (for <paramref name="camera"/> only, or every camera when null); captures call it.</summary>
        public void Frame(Camera camera)
        {
            Prepare();
            batches.Clear();
            if (machine != LineCrew.NoMachine)
            {
                for (int i = 0; i < PieceCount; i++)
                {
                    Vector3 at = top + offsets[i];
                    float scale = 1f;
                    float flown = i < torn ? tornFor[i] : leaving ? clock : -1f;
                    if (flown >= 0f)
                    {
                        // Flung off the machine: outwards and up, then down, shrinking away.
                        float t = Mathf.Clamp01(flown / flySeconds);
                        if (t >= 1f)
                        {
                            continue;
                        }

                        Vector3 outwards = new Vector3(offsets[i].x, 0f, offsets[i].z).normalized;
                        at += outwards * (1.4f * t) + Vector3.up * (2.2f * t * (1f - t));
                        scale = 1f - t * t;
                    }
                    else
                    {
                        // Falling in one after the other from above.
                        float start = fallSeconds * 0.5f * i / PieceCount;
                        float t = Mathf.Clamp01((clock - start) / (fallSeconds * 0.5f));
                        if (t <= 0f)
                        {
                            continue;
                        }

                        at += Vector3.up * (1.6f * (1f - t) * (1f - t));
                    }

                    Quaternion turn = Quaternion.Euler(tumbles[i] + (flown >= 0f ? Vector3.one * (flown * 600f) : Vector3.zero));
                    batches.Add(lookOffset + kinds[i], at, turn, scale);
                }
            }

            batches.Draw(camera);
        }
    }
}
