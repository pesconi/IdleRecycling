using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The long coloured shadows of the art standard on a flat lot, made once in the Editor: every triangle of a placed body
    /// that faces the sun is pushed along the sun's travel down to the ground, and all of them become one flat mesh drawn in
    /// the shadow colour just above the ground (one draw, no shadow map, nothing per frame). Overlapping triangles are the
    /// same opaque colour, so the shadow never darkens twice.
    /// </summary>
    public static class PlanarShadow
    {
        /// <summary>A triangle lower than this over the shadow is lying on the ground (a puddle, a plank): it casts nothing
        /// and is never painted over.</summary>
        public const float LyingHeight = 0.12f;

        /// <summary>A body as placed on the stage.</summary>
        public readonly struct Caster
        {
            public Caster(Mesh mesh, Matrix4x4 placement)
            {
                Mesh = mesh;
                Placement = placement;
            }

            public Mesh Mesh { get; }
            public Matrix4x4 Placement { get; }
        }

        /// <summary>The shadow of <paramref name="casters"/> for light travelling along <paramref name="travel"/> (pointing down), lying at <paramref name="groundY"/>.</summary>
        public static Mesh Build(IReadOnlyList<Caster> casters, Vector3 travel, float groundY, string name)
        {
            Vector3 light = travel.normalized;
            if (light.y > -0.05f)
            {
                throw new System.ArgumentException("the sun must shine downwards", nameof(travel));
            }

            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            foreach (Caster caster in casters)
            {
                Vector3[] local = caster.Mesh.vertices;
                int[] indices = caster.Mesh.triangles;
                int first = vertices.Count;
                var projected = new Vector3[local.Length];
                var world = new Vector3[local.Length];
                for (int i = 0; i < local.Length; i++)
                {
                    world[i] = caster.Placement.MultiplyPoint3x4(local[i]);
                    float drop = (world[i].y - groundY) / -light.y;
                    Vector3 onGround = world[i] + light * Mathf.Max(0f, drop);
                    onGround.y = groundY;
                    projected[i] = onGround;
                }

                // Only the triangles lit by the sun: for a closed body they cover the whole silhouette, at half the cost.
                var used = new Dictionary<int, int>();
                for (int t = 0; t < indices.Length; t += 3)
                {
                    Vector3 a = world[indices[t]], b = world[indices[t + 1]], c = world[indices[t + 2]];
                    Vector3 normal = Vector3.Cross(b - a, c - a); // outward for Unity's clockwise front faces
                    if (Vector3.Dot(normal, light) >= 0f || Mathf.Max(a.y, Mathf.Max(b.y, c.y)) < groundY + LyingHeight)
                    {
                        continue;
                    }

                    for (int k = 0; k < 3; k++)
                    {
                        int source = indices[t + k];
                        if (!used.TryGetValue(source, out int at))
                        {
                            at = vertices.Count - first;
                            used.Add(source, at);
                            vertices.Add(projected[source]);
                        }

                        triangles.Add(first + at);
                    }
                }
            }

            // Seen from above, so every triangle faces up whatever its winding was.
            for (int t = 0; t < triangles.Count; t += 3)
            {
                Vector3 a = vertices[triangles[t]], b = vertices[triangles[t + 1]], c = vertices[triangles[t + 2]];
                if (Vector3.Cross(b - a, c - a).y < 0f)
                {
                    (triangles[t + 1], triangles[t + 2]) = (triangles[t + 2], triangles[t + 1]);
                }
            }

            var mesh = new Mesh { name = name, indexFormat = vertices.Count > 65535 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            var normals = new Vector3[vertices.Count];
            for (int i = 0; i < normals.Length; i++)
            {
                normals[i] = Vector3.up;
            }

            mesh.normals = normals;
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
