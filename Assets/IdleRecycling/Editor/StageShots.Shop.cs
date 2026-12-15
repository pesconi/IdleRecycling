using System;
using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioCast.Editor;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The menu's item pictures (D23): the machines in each paint and the bales' table (the money bonus), rendered from the
    /// game's own models, and a Bibopzi per hat and body colour on a clear ground (the shop, the crew), composed from the
    /// kit's portraits of the current character. Under Resources, loaded only while the menu is up. Run once the scene is
    /// built, then configure again. Batchmode:
    ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StageShots.ShopPicturesAndQuit
    /// </summary>
    public static partial class StageShots
    {
        private const string ShopPictureFolder = "Assets/IdleRecycling/Resources/" + ShopCatalog.Folder;
        private const int FigureSize = 512;
        private const int ViewSize = 768;
        private const int PortraitHeight = 456;
        private const int PortraitFloor = 28; // the feet's line over the picture's bottom, pixels
        private const float IconHeroHeight = 0.7f; // of the icon's frame
        private const float IconHeroFloor = 0.07f;

        public static void ShopPicturesAndQuit()
        {
            try
            {
                ProjectSetup.EnsureFolder(ShopPictureFolder);
                var made = new List<string>();
                using (var stage = new Stage())
                {
                    stage.Show(new Pose("vitrine", 31, 27, 24, 6, 0.5f, press: 8));
                    for (int paint = 0; paint <= ShopLooks.PaintColors.Length; paint++)
                    {
                        ShopLooks.Wear(paint);
                        made.Add(View(stage, "paint_" + paint, new Vector3(-0.55f, 0.6f, PlayScene.UpperRow + 0.85f), 7f));
                    }

                    ShopLooks.Wear(0);
                    made.Add(View(stage, Path.GetFileName(ShopCatalog.MoneyPicture), PlayScene.TablePlace + new Vector3(1.2f, 0.5f, -0.2f), 7f));
                    Figures(made);
                }

                foreach (string path in made)
                {
                    Import(path, path.Contains("figure_") ? FigureSize : ViewSize);
                }

                Debug.Log("[IdleRecycling] PASS shop pictures " + made.Count);
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL shop pictures");
                EditorApplication.Exit(1);
            }
        }

        // What a modal page covers (the park's and the offline cards, a screen of the menu) takes no touch: it is left out of
        // the fit, which counts every button whatever stands over it. Returns what was hidden, to show again.
        public static List<GameObject> HideCovered(RectTransform canvas)
        {
            var safe = (RectTransform)canvas.Find("Safe");
            int top = -1;
            foreach (Transform piece in safe)
            {
                bool modal = piece.name == "ParkCard" || piece.name == "OfflineCard" || piece.name == "PieceModal";
                if (piece.name == "Menu")
                {
                    foreach (Transform screen in piece)
                    {
                        modal |= screen.gameObject.activeSelf; // a screen, or the menu's list
                    }
                }

                if (modal && piece.gameObject.activeSelf)
                {
                    top = piece.GetSiblingIndex();
                }
            }

            var hidden = new List<GameObject>();
            for (int i = 0; i < top; i++)
            {
                GameObject piece = safe.GetChild(i).gameObject;
                if (piece.activeSelf)
                {
                    piece.SetActive(false);
                    hidden.Add(piece);
                }
            }

            return hidden;
        }

        private static string View(Stage stage, string name, Vector3 target, float distance)
        {
            RenderTexture shot = stage.DrawCloseUp(ViewSize, ViewSize, target, distance, 16f);
            string path = Save(name, Pixels(shot));
            stage.Release(shot);
            return path;
        }

        // Every hat on every body colour: the kit's portraits share one camera and one crop, so the crew's line up reads as
        // one crew.
        private static void Figures(List<string> made)
        {
            var bodies = new List<Color> { CrewColour() };
            bodies.AddRange(ShopLooks.SpecialColors);

            RectInt crop = BibopziPortraits.CommonCrop();
            for (int hat = 0; hat <= ShopLooks.HatIds.Length; hat++)
            {
                string id = hat == 0 ? "base" : ShopLooks.HatIds[hat - 1];
                for (int body = 0; body < bodies.Count; body++)
                {
                    Texture2D portrait = BibopziPortraits.Paint(id, bodies[body], StageScene.PaintParts, crop, PortraitHeight);
                    made.Add(Save("figure_" + hat + "_" + body, OnFloor(portrait)));
                    UnityEngine.Object.DestroyImmediate(portrait);
                }
            }
        }

        private static Color CrewColour() =>
            new SerializedObject(UnityEngine.Object.FindAnyObjectByType<HelperCrew>()).FindProperty("paint").colorValue;

        // The icon's Bibopzi (IR.8d): the portrait standing in the middle of the frame over a soft shadow.
        private static void PutHero(Texture2D frame, string hat)
        {
            Texture2D portrait = BibopziPortraits.Paint(hat, CrewColour(), StageScene.PaintParts, BibopziPortraits.CommonCrop());
            int size = frame.width;
            float tall = size * IconHeroHeight;
            float wide = tall * portrait.width / portrait.height;
            float left = (size - wide) * 0.5f;
            float floor = size * IconHeroFloor;
            Color[] pixels = frame.GetPixels();
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int at = y * size + x;
                    float dx = (x - size * 0.5f) / (wide * 0.55f);
                    float dy = (y - (floor + tall * 0.02f)) / (tall * 0.06f);
                    float shade = Mathf.Clamp01((1f - Mathf.Sqrt(dx * dx + dy * dy)) * 2f);
                    pixels[at] = Color.Lerp(pixels[at], Color.black, shade * 0.3f);
                    float u = (x + 0.5f - left) / wide;
                    float v = (y + 0.5f - floor) / tall;
                    if (u > 0f && u < 1f && v > 0f && v < 1f)
                    {
                        Color top = portrait.GetPixelBilinear(u, v);
                        pixels[at] = Color.Lerp(pixels[at], top, top.a);
                    }
                }
            }

            frame.SetPixels(pixels);
            frame.Apply();
            UnityEngine.Object.DestroyImmediate(portrait);
        }

        // The portrait standing on a flat disc, in the middle of a clear square.
        private static Texture2D OnFloor(Texture2D portrait)
        {
            Color floor = MenuHudBuilder.Backdrop * 0.82f;
            float radiusX = PortraitHeight * 0.36f;
            float radiusY = PortraitHeight * 0.065f;
            var pixels = new Color[FigureSize * FigureSize];
            const int samples = 4;
            for (int y = 0; y < FigureSize; y++)
            {
                for (int x = 0; x < FigureSize; x++)
                {
                    int inside = 0;
                    for (int i = 0; i < samples * samples; i++)
                    {
                        float dx = (x + (i % samples + 0.5f) / samples - FigureSize * 0.5f) / radiusX;
                        float dy = (y + (i / samples + 0.5f) / samples - (PortraitFloor + radiusY * 0.4f)) / radiusY;
                        inside += dx * dx + dy * dy <= 1f ? 1 : 0;
                    }

                    pixels[y * FigureSize + x] = new Color(floor.r, floor.g, floor.b, inside / (float)(samples * samples));
                }
            }

            int left = (FigureSize - portrait.width) / 2;
            Color[] over = portrait.GetPixels();
            for (int y = 0; y < portrait.height; y++)
            {
                for (int x = 0; x < portrait.width; x++)
                {
                    Color top = over[y * portrait.width + x];
                    if (top.a <= 0f)
                    {
                        continue;
                    }

                    int at = (PortraitFloor + y) * FigureSize + left + x;
                    Color under = pixels[at];
                    float alpha = top.a + under.a * (1f - top.a);
                    Color colour = (top * top.a + under * (under.a * (1f - top.a))) / alpha;
                    colour.a = alpha;
                    pixels[at] = colour;
                }
            }

            var picture = new Texture2D(FigureSize, FigureSize, TextureFormat.RGBA32, false);
            picture.SetPixels(pixels);
            picture.Apply();
            return picture;
        }

        private static Texture2D Pixels(RenderTexture target)
        {
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            image.Apply();
            RenderTexture.active = previous;
            return image;
        }

        private static string Save(string name, Texture2D image)
        {
            string path = ShopPictureFolder + "/" + name + ".png";
            File.WriteAllBytes(path, image.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(image);
            return path;
        }

        // A sprite, block-compressed on the phone: the menu holds a handful of them at a time.
        private static void Import(string path, int size)
        {
            AssetDatabase.ImportAsset(path);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = true;
            importer.alphaIsTransparency = path.Contains("figure_");
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = size;
            TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
            android.overridden = true;
            android.maxTextureSize = size;
            android.format = TextureImporterFormat.ASTC_6x6;
            importer.SetPlatformTextureSettings(android);
            importer.SaveAndReimport();
        }
    }
}
