using System;
using System.IO;
using JungleDegree.StudioCast.Editor;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The crew's heads for the repair strip (D25, IR.11): each hat on each body, cropped from the kit's portraits (the same
    /// ones the shop shows, K.31), so a Bibopzi in repair looks the same in the strip as on the line.
    ///   Unity.exe -batchmode -projectPath . -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StageShots.CrewHeadsAndQuit
    /// </summary>
    public static partial class StageShots
    {
        private const string HeadFolder = "Assets/IdleRecycling/Resources/" + RepairBoard.HeadFolder;
        private const int HeadSize = 128;
        private const int HeadSource = 456;
        private const float HeadShare = 0.56f; // of the portrait's height, from the top: the head and a little of the shoulders

        public static void CrewHeadsAndQuit()
        {
            try
            {
                ProjectSetup.EnsureFolder(HeadFolder);
                using var stage = new Stage();
                stage.Show(new Pose("vitrine", 31, 27, 24, 6, 0.5f, press: 8));
                var bodies = new System.Collections.Generic.List<Color> { CrewColour() };
                bodies.AddRange(ShopLooks.SpecialColors);
                RectInt crop = BibopziPortraits.CommonCrop();
                int made = 0;
                for (int hat = 0; hat < RepairBoard.Hats; hat++)
                {
                    string id = hat == 0 ? "base" : ShopLooks.HatIds[hat - 1];
                    for (int body = 0; body < RepairBoard.Bodies; body++)
                    {
                        Texture2D portrait = BibopziPortraits.Paint(id, bodies[body], StageScene.PaintParts, crop, HeadSource);
                        Texture2D head = Head(portrait);
                        UnityEngine.Object.DestroyImmediate(portrait);
                        string path = HeadFolder + "/head_" + hat + "_" + body + ".png";
                        File.WriteAllBytes(path, head.EncodeToPNG());
                        UnityEngine.Object.DestroyImmediate(head);
                        ImportHead(path);
                        made++;
                    }
                }

                Debug.Log("[IdleRecycling] PASS crew heads " + made);
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL crew heads");
                EditorApplication.Exit(1);
            }
        }

        // The top of the figure (its opaque box), as a square centred on the box, scaled to HeadSize.
        private static Texture2D Head(Texture2D portrait)
        {
            Color[] pixels = portrait.GetPixels();
            int width = portrait.width;
            int height = portrait.height;
            int left = width;
            int right = -1;
            int top = -1;
            int bottom = height;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (pixels[y * width + x].a > 0.05f)
                    {
                        left = Mathf.Min(left, x);
                        right = Mathf.Max(right, x);
                        top = Mathf.Max(top, y);
                        bottom = Mathf.Min(bottom, y);
                    }
                }
            }

            float side = (top - bottom + 1) * HeadShare;
            float centre = (left + right + 1) * 0.5f;
            float from = top + 1 - side;
            var head = new Texture2D(HeadSize, HeadSize, TextureFormat.RGBA32, false);
            var result = new Color[HeadSize * HeadSize];
            for (int y = 0; y < HeadSize; y++)
            {
                for (int x = 0; x < HeadSize; x++)
                {
                    float u = (centre - side * 0.5f + (x + 0.5f) / HeadSize * side) / width;
                    float v = (from + (y + 0.5f) / HeadSize * side) / height;
                    result[y * HeadSize + x] = portrait.GetPixelBilinear(u, v);
                }
            }

            head.SetPixels(result);
            head.Apply();
            return head;
        }

        private static void ImportHead(string path)
        {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = HeadSize;
            TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
            android.overridden = true;
            android.maxTextureSize = HeadSize;
            android.format = TextureImporterFormat.ASTC_6x6;
            importer.SetPlatformTextureSettings(android);
            importer.SaveAndReimport();
        }
    }
}
