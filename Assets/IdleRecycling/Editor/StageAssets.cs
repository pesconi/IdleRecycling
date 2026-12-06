using System;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>Writes generated assets in place, so every reference to them (scenes, materials) keeps its GUID.</summary>
    public static class StageAssets
    {
        /// <summary>Saves <paramref name="mesh"/> at <paramref name="path"/>, or copies it over the mesh already there.</summary>
        public static Mesh SaveMesh(Mesh mesh, string path)
        {
            var existing = AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if (existing == null)
            {
                AssetDatabase.CreateAsset(mesh, path);
                return mesh;
            }

            existing.Clear();
            EditorUtility.CopySerialized(mesh, existing);
            UnityEngine.Object.DestroyImmediate(mesh);
            EditorUtility.SetDirty(existing);
            return existing;
        }

        /// <summary>The material at <paramref name="path"/> on <paramref name="shaderName"/>, made when missing, then configured.</summary>
        public static Material SaveMaterial(string path, string shaderName, Action<Material> configure)
        {
            Shader shader = Shader.Find(shaderName) ?? throw new InvalidOperationException("missing shader " + shaderName);
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(shader);
                AssetDatabase.CreateAsset(material, path);
            }

            material.shader = shader;
            configure(material);
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>The asset of type <typeparamref name="T"/> at <paramref name="path"/>, made when missing.</summary>
        public static T Ensure<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }
    }
}
