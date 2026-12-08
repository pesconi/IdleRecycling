using System;
using JungleDegree.StudioKit.Swarm;
using JungleDegree.StudioKit.Toon;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// One look drawn in batches: a body mesh with its instanced material and, optionally, its ink shell drawn from the same
    /// instances. A look of blob shadows has the kit's BlobShadowInstanced material and a flat disc of radius 0.5 as its body
    /// (the instance's size is then the disc's width in metres).
    /// </summary>
    [Serializable]
    public struct InstancedLook
    {
        public Mesh body;
        [Tooltip("StudioKit/ToonVinyl (or BlobShadowInstanced) with GPU instancing on and the instances keyword.")]
        public Material bodyMaterial;
        public Mesh outline;
        [Tooltip("StudioKit/ToonOutline with GPU instancing on and the instances keyword (none without an outline mesh).")]
        public Material outlineMaterial;
        [Tooltip("Uniform scale of the look on top of each instance's own.")]
        public float scale;

        public string Validate()
        {
            if (body == null || ToonInstanceDraw.ValidateMaterial(bodyMaterial) != null)
            {
                return "a look needs a body mesh and an instanced material";
            }

            if (outline != null && (ToonInstanceDraw.ValidateMaterial(outlineMaterial) != null
                || ToonInstanceDraw.ValidatePair(bodyMaterial, outlineMaterial) != null))
            {
                return body.name + ": an outline needs an instanced outline material of the same layout";
            }

            return scale > 0f ? null : body.name + ": a look needs a scale above 0";
        }
    }

    /// <summary>
    /// Instances of several looks gathered each frame into fixed arrays (one per look, allocated once) and drawn by the kit's
    /// <see cref="ToonInstanceDraw"/> (the device's route: one structured buffer, or blocks of 256): one call per look for
    /// the bodies and one for the outlines, which read the same instances. <see cref="Clear"/>, <see cref="Add"/> as many as
    /// fit, then <see cref="Draw"/>; <see cref="Dispose"/> frees the buffers. Nothing is allocated per frame; instances past
    /// the capacity are dropped.
    /// </summary>
    public sealed class InstancedBatches : IDisposable
    {
        /// <summary>The batches' bounds: a cube this wide around the origin holds the whole lot.</summary>
        public const float WorldSize = 60f;

        private static readonly Bounds World = new Bounds(Vector3.zero, Vector3.one * WorldSize);

        private readonly InstancedLook[] looks;
        private readonly int capacity;
        private readonly int layer;
        private readonly NativeArray<ToonInstance>[] instances;
        private readonly ToonInstanceDraw[] draws;
        private readonly int[] counts;
        private readonly bool[] changed;

        public InstancedBatches(InstancedLook[] looks, int capacityPerLook, int layer)
        {
            this.looks = looks ?? throw new ArgumentNullException(nameof(looks));
            capacity = Mathf.Max(1, capacityPerLook);
            this.layer = layer;
            instances = new NativeArray<ToonInstance>[looks.Length];
            draws = new ToonInstanceDraw[looks.Length];
            counts = new int[looks.Length];
            changed = new bool[looks.Length];
            for (int i = 0; i < looks.Length; i++)
            {
                instances[i] = new NativeArray<ToonInstance>(capacity, Allocator.Persistent);
                draws[i] = NewDraw(i);
            }
        }

        public int LookCount => looks.Length;
        public int Count(int look) => counts[look];

        /// <summary>Calls of the last <see cref="Draw"/> (bodies and outlines, on the route in use).</summary>
        public int DrawCalls { get; private set; }

        private ToonInstanceDraw NewDraw(int look)
        {
            InstancedLook data = looks[look];
            return new ToonInstanceDraw(data.bodyMaterial, data.outline != null ? data.outlineMaterial : null, capacity, layer);
        }

        public void Clear()
        {
            Array.Clear(counts, 0, counts.Length);
            for (int i = 0; i < changed.Length; i++)
            {
                changed[i] = true;
            }
        }

        /// <summary>Adds an instance of <paramref name="look"/> at <paramref name="position"/> (its scale times the look's).</summary>
        public void Add(int look, Vector3 position, Quaternion rotation, float scale)
        {
            int count = counts[look];
            if (count >= capacity || !(scale > 0f))
            {
                return;
            }

            float size = scale * looks[look].scale;
            float3x3 turn = new float3x3((quaternion)rotation) * size;
            NativeArray<ToonInstance> list = instances[look];
            list[count] = new ToonInstance
            {
                Row0 = new float4(turn.c0.x, turn.c1.x, turn.c2.x, position.x),
                Row1 = new float4(turn.c0.y, turn.c1.y, turn.c2.y, position.y),
                Row2 = new float4(turn.c0.z, turn.c1.z, turn.c2.z, position.z),
                Tint = new float4(1f, 1f, 1f, size), // white: the model's own colours; w: a blob shadow's width
            };
            counts[look] = count + 1;
            changed[look] = true;
        }

        /// <summary>
        /// Draws every look with instances, for <paramref name="camera"/> only or for every camera when null. A look's instances
        /// go to the GPU only when they changed since the last draw (<see cref="Clear"/> or <see cref="Add"/>), so a batch kept
        /// as it is from one frame to the next is only drawn.
        /// </summary>
        public void Draw(Camera camera)
        {
            DrawCalls = 0;
            for (int i = 0; i < looks.Length; i++)
            {
                int count = counts[i];
                if (count == 0)
                {
                    continue;
                }

                if (draws[i].Stale)
                {
                    draws[i].Dispose(); // the route changed (a setting or a test forced it): rebuilt once
                    draws[i] = NewDraw(i);
                    changed[i] = true;
                }

                ToonInstanceDraw draw = draws[i];
                if (changed[i])
                {
                    draw.Upload(instances[i], count);
                    changed[i] = false;
                }

                draw.Draw(looks[i].body, count, World, camera);
                int calls = ToonInstanceDraw.Calls(draw.Route, count);
                DrawCalls += calls;
                if (looks[i].outline != null && !StageDetail.SimpleOutlines)
                {
                    draw.DrawShadows(looks[i].outline, count, World, camera);
                    DrawCalls += calls;
                }
            }
        }

        public void Dispose()
        {
            for (int i = 0; i < looks.Length; i++)
            {
                draws[i]?.Dispose();
                draws[i] = null;
                if (instances[i].IsCreated)
                {
                    instances[i].Dispose();
                }
            }
        }
    }
}
