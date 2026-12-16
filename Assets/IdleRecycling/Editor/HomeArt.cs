using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The home panel's art as project assets (IR.26): the sprites of the style B proof (painted by code, no AI and no pack)
    /// are written once as PNGs with their 9-slice borders, so the game loads files and paints nothing at run time.
    /// Writing is idempotent: a PNG whose bytes did not change is left alone (no import churn).
    /// </summary>
    internal static class HomeArt
    {
        public const string Folder = "Assets/IdleRecycling/Art/Home";

        /// <summary>The painted sprites by name (<c>Main</c>, <c>NavBar</c>, <c>Card</c>, ...) as imported assets.</summary>
        public static Dictionary<string, Sprite> Ensure(out StyleProof.HomeKit kit)
        {
            kit = StyleProof.ExportHomeKit();
            Directory.CreateDirectory(Folder);
            bool changed = false;
            foreach (KeyValuePair<string, Sprite> pair in kit.Sprites)
            {
                string path = Folder + "/" + pair.Key + ".png";
                byte[] bytes = pair.Value.texture.EncodeToPNG();
                if (!File.Exists(path) || !SameBytes(File.ReadAllBytes(path), bytes))
                {
                    File.WriteAllBytes(path, bytes);
                    changed = true;
                }
            }

            if (changed)
            {
                AssetDatabase.Refresh();
            }

            var found = new Dictionary<string, Sprite>();
            foreach (KeyValuePair<string, Sprite> pair in kit.Sprites)
            {
                string path = Folder + "/" + pair.Key + ".png";
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                Vector4 border = pair.Value.border;
                if (importer.textureType != TextureImporterType.Sprite || importer.spriteBorder != border || importer.mipmapEnabled
                    || importer.textureCompression != TextureImporterCompression.Uncompressed)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    importer.spritePixelsPerUnit = 100f;
                    importer.spriteBorder = border;
                    importer.mipmapEnabled = false;
                    importer.alphaIsTransparency = true;
                    importer.filterMode = FilterMode.Bilinear;
                    importer.wrapMode = TextureWrapMode.Clamp;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.maxTextureSize = 1024;
                    importer.SaveAndReimport();
                }

                found[pair.Key] = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            }

            return found;
        }

        private static bool SameBytes(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
