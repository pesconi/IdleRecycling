using System;
using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioCast;
using JungleDegree.StudioCast.Editor;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The menu's item pictures (D23), rendered from the game's own models: a Bibopzi per hat and body colour on a clear
    /// ground (the shop, the crew), the machines in each paint and the bales' table (the money bonus). Under Resources, loaded
    /// only while the menu is up. Run once the scene is built, then configure again. Batchmode:
    ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StageShots.ShopPicturesAndQuit
    /// </summary>
    public static partial class StageShots
    {
        private const string ShopPictureFolder = "Assets/IdleRecycling/Resources/" + ShopCatalog.Folder;
        private const int FigureSize = 512;
        private const int ViewSize = 768;
        private const int FigureLayer = 30;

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
                    Figures(stage, made);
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
                bool modal = piece.name == "ParkCard" || piece.name == "OfflineCard";
                if (piece.name == "Menu")
                {
                    foreach (Transform screen in piece)
                    {
                        modal |= screen.gameObject.activeSelf && screen.GetComponent<MenuScreen>() != null;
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

        // Every hat on every body colour, at one scale (the tallest hat fits), so the crew's line up reads as one crew.
        private static void Figures(Stage stage, List<string> made)
        {
            var orange = new SerializedObject(UnityEngine.Object.FindAnyObjectByType<HelperCrew>()).FindProperty("paint").colorValue;
            var bodies = new List<Color> { orange };
            bodies.AddRange(ShopLooks.SpecialColors);

            var vinyl = new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/IdleRecycling/Art/Lot1/Lot1 Plastic.mat"));
            BibopziCast.DressVinyl(vinyl);
            var ink = AssetDatabase.LoadAssetAtPath<Material>("Assets/IdleRecycling/Art/Lot1/Lot1 Ink 14mm.mat");
            var floor = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            floor.SetColor("_BaseColor", MenuHudBuilder.Backdrop * 0.82f);

            var meshes = new Mesh[ShopLooks.HatIds.Length + 1];
            float tall = 0f;
            for (int hat = 0; hat < meshes.Length; hat++)
            {
                string id = hat == 0 ? "base" : ShopLooks.HatIds[hat - 1];
                meshes[hat] = BibopziCast.ModelMesh(Array.Find(BibopziHats.All, h => h.Id == id), "detail", "portrait");
                tall = Mathf.Max(tall, meshes[hat].bounds.max.y);
            }

            var room = new Vector3(0f, 40f, 0f);
            for (int hat = 0; hat < meshes.Length; hat++)
            {
                for (int body = 0; body < bodies.Count; body++)
                {
                    var figure = new GameObject("Portrait") { layer = FigureLayer };
                    figure.transform.SetPositionAndRotation(room, Quaternion.Euler(0f, 16f, 0f));
                    figure.AddComponent<MeshFilter>().sharedMesh = meshes[hat];
                    var renderer = figure.AddComponent<MeshRenderer>();
                    renderer.sharedMaterials = new[] { vinyl, ink };
                    var block = new MaterialPropertyBlock();
                    block.SetColor("_TintColor", bodies[body]);
                    renderer.SetPropertyBlock(block);
                    GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    disc.layer = FigureLayer;
                    disc.transform.position = room;
                    disc.transform.localScale = new Vector3(tall * 0.8f, 0.01f, tall * 0.6f);
                    disc.GetComponent<Renderer>().sharedMaterial = floor;

                    Vector3 middle = room + Vector3.up * (tall * 0.5f);
                    made.Add(Save("figure_" + hat + "_" + body, Cutout(stage, middle + new Vector3(0f, tall * 0.35f, tall * 3.1f), middle)));
                    UnityEngine.Object.DestroyImmediate(disc);
                    UnityEngine.Object.DestroyImmediate(figure);
                }
            }

            UnityEngine.Object.DestroyImmediate(vinyl);
            UnityEngine.Object.DestroyImmediate(floor);
        }

        // The figure on a clear ground: rendered over black and over white, the difference is what the ground shows through
        // (whatever alpha the shaders write).
        private static Texture2D Cutout(Stage stage, Vector3 eye, Vector3 look)
        {
            Camera camera = stage.Camera;
            int mask = camera.cullingMask;
            CameraClearFlags flags = camera.clearFlags;
            Color back = camera.backgroundColor;
            stage.Canvas.enabled = false;
            var target = new RenderTexture(FigureSize, FigureSize, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            {
                antiAliasing = ProjectSetup.Msaa,
            };
            camera.targetTexture = target;
            camera.cullingMask = 1 << FigureLayer;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.transform.position = eye;
            camera.transform.LookAt(look);
            camera.fieldOfView = 24f;
            camera.aspect = 1f;

            camera.backgroundColor = Color.black;
            camera.Render();
            Texture2D dark = Pixels(target);
            camera.backgroundColor = Color.white;
            camera.Render();
            Texture2D light = Pixels(target);

            camera.ResetAspect();
            camera.cullingMask = mask;
            camera.clearFlags = flags;
            camera.backgroundColor = back;
            stage.Release(target);
            stage.Canvas.enabled = true;

            Color[] under = dark.GetPixels();
            Color[] over = light.GetPixels();
            for (int i = 0; i < under.Length; i++)
            {
                Color low = under[i].linear;
                Color high = over[i].linear;
                float alpha = Mathf.Clamp01(1f - (high.r - low.r + high.g - low.g + high.b - low.b) / 3f);
                Color colour = alpha > 0.004f ? new Color(low.r / alpha, low.g / alpha, low.b / alpha).gamma : Color.clear;
                colour.a = alpha > 0.004f ? alpha : 0f;
                under[i] = colour;
            }

            var cut = new Texture2D(dark.width, dark.height, TextureFormat.RGBA32, false);
            cut.SetPixels(under);
            cut.Apply();
            UnityEngine.Object.DestroyImmediate(dark);
            UnityEngine.Object.DestroyImmediate(light);
            return cut;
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
