using System;
using System.IO;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The album's paintings (IR.15b): the clean park of each world in three lights, rendered from the engine itself (the
    /// same scene, the same toon materials), portrait 2:3 and no HUD. The light changes the way the game's own light does:
    /// the key light and the ambient of the world's look and the sky and fog of its palette move toward the hour's colours,
    /// no filter over the image. Repeatable: the same scene and the same seeds give the same files.
    ///   Unity.exe -batchmode -projectPath . -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StageShots.PaintingsAndQuit
    /// </summary>
    public static partial class StageShots
    {
        /// <summary>Where the paintings are written: under Resources, so the panel loads one when it opens (T35).</summary>
        public const string PaintingFolder = "Assets/IdleRecycling/Resources/" + PaintingCatalog.Folder;

        /// <summary>The size of a painting's image; it is drawn at twice this and brought down, so the edges are clean.</summary>
        public const int PaintingWidth = 768;
        public const int PaintingHeight = 1152;

        /// <summary>The half-size image (T53): the album's thumbnails and, on the weak quality steps, every use of a painting.</summary>
        public const int SmallPaintingWidth = PaintingWidth / 2;
        public const int SmallPaintingHeight = PaintingHeight / 2;

        private const int PaintingSupersample = 2;

        // Nearer than the game's width fit, so the lot fills a portrait frame; the middle of the park, between the pond and the line.
        private const float ParkZoom = 0.8f;
        private static readonly Vector3 ParkCentre = new Vector3(0f, 0f, -2.2f);

        public static void PaintingsAndQuit()
        {
            try
            {
                ProjectSetup.EnsureFolder(PaintingFolder);
                for (int world = 0; world < PaintingCatalog.Worlds; world++)
                {
                    // One scene opening per world: the world is posed once and drawn in each light.
                    using (var stage = new Stage())
                    {
                        stage.Show(new Pose("pintura", 35, 32, 28, 7, 1f, true, 0f, false, world: world, machine: world > 0 ? 24 : 0));
                        stage.Canvas.enabled = false;
                        for (int light = 0; light < PaintingCatalog.Lights; light++)
                        {
                            Painting(stage, PaintingCatalog.At(PaintingCatalog.Index(world, (PaintingLight)light)));
                        }
                    }
                }

                MakeSmallPaintings();
                Debug.Log("[IdleRecycling] PASS paintings " + PaintingCatalog.Count);
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL paintings");
                EditorApplication.Exit(1);
            }
        }

        /// <summary>Only the half-size images, from the paintings already on disk (T53).</summary>
        public static void SmallPaintingsAndQuit()
        {
            try
            {
                MakeSmallPaintings();
                Debug.Log("[IdleRecycling] PASS small paintings " + PaintingCatalog.Count);
                EditorApplication.Exit(0);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL small paintings");
                EditorApplication.Exit(1);
            }
        }

        // Each painting brought down to half its size with a bilinear blit (the full image has no mips, so this is the one reduction).
        private static void MakeSmallPaintings()
        {
            for (int i = 0; i < PaintingCatalog.Count; i++)
            {
                PaintingId id = PaintingCatalog.At(i);
                string source = PaintingFolder + "/" + PaintingCatalog.FileName(id) + ".png";
                string path = PaintingFolder + "/" + PaintingCatalog.FileName(id) + PaintingCatalog.SmallSuffix + ".png";
                var full = new Texture2D(2, 2, TextureFormat.RGBA32, false, false);
                try
                {
                    if (!ImageConversion.LoadImage(full, File.ReadAllBytes(source)))
                    {
                        throw new InvalidOperationException("cannot read " + source);
                    }

                    // The PNG is sRGB: the blit goes through an sRGB target so the reduction averages in the same space as the full image.
                    full.filterMode = FilterMode.Bilinear;
                    var small = RenderTexture.GetTemporary(SmallPaintingWidth, SmallPaintingHeight, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                    Graphics.Blit(full, small);
                    Texture2D image = Read(small, new RectInt(0, 0, small.width, small.height));
                    RenderTexture.ReleaseTemporary(small);
                    File.WriteAllBytes(path, image.EncodeToPNG());
                    UnityEngine.Object.DestroyImmediate(image);
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(full);
                }

                AssetDatabase.ImportAsset(path);
                ImportPainting(path);
                Debug.Log("[IdleRecycling] PASS small painting " + path);
            }
        }

        // The park framed for a portrait: the game's own camera at the width of a 2:3 frame, drawn nearer and centred on the park
        // (the line stays at the foot of the frame, the pond at the top), so the lot fills the frame and not the lower half.
        private static RenderTexture DrawPark(Stage stage)
        {
            float aspect = (float)PaintingWidth / PaintingHeight;
            stage.Framing.Frame(aspect);
            float distance = stage.Camera.transform.position.magnitude * ParkZoom;
            float fov = PortraitFraming.VerticalFov(stage.Framing.HorizontalFov, aspect);
            return stage.DrawCloseUp(PaintingWidth * PaintingSupersample, PaintingHeight * PaintingSupersample, ParkCentre, distance, fov);
        }

        private static void Painting(Stage stage, PaintingId id)
        {
            string path = PaintingFolder + "/" + PaintingCatalog.FileName(id) + ".png";
            Relight(stage.World, id.Light);
            RenderTexture big = DrawPark(stage);
            var small = RenderTexture.GetTemporary(PaintingWidth, PaintingHeight, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Graphics.Blit(big, small);
            Texture2D image = Read(small, new RectInt(0, 0, small.width, small.height));
            RenderTexture.ReleaseTemporary(small);
            stage.Release(big);
            File.WriteAllBytes(path, image.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(image);

            AssetDatabase.ImportAsset(path);
            ImportPainting(path);
            Debug.Log("[IdleRecycling] PASS painting " + path);
        }

        // A painting is a sprite loaded on demand, ASTC compressed, no mips and not readable: shown at about its own size, one at a time.
        private static void ImportPainting(string path)
        {
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false; // shown at about its own size, one at a time
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaSource = TextureImporterAlphaSource.None;
            importer.isReadable = false;
            var compressed = new TextureImporterPlatformSettings
            {
                name = "Android",
                overridden = true,
                maxTextureSize = 2048,
                format = TextureImporterFormat.ASTC_6x6,
                textureCompression = TextureImporterCompression.Compressed,
                compressionQuality = 100,
            };
            importer.SetPlatformTextureSettings(compressed);
            importer.SaveAndReimport();
        }

        // The hour's light over the world on stage: copies of the world's own look and palette, moved toward the hour's
        // colours, written to the same globals the game's light writes. The world's assets are not touched.
        private static void Relight(WorldSet world, PaintingLight light)
        {
            StageLook.Set set = StageLook.Ensure();
            Light sun = UnityEngine.Object.FindAnyObjectByType<Light>() ?? throw new InvalidOperationException("no sun on stage");
            ToonVinylLook look = UnityEngine.Object.Instantiate(world.Light);
            ToonPalette palette = UnityEngine.Object.Instantiate(world.Palette);
            try
            {
                Hour hour = Hours[(int)light];
                var data = new SerializedObject(look);
                Shift(data, "keyColor", hour.Key, hour.KeyShare);
                Scale(data, "keyIntensity", hour.KeyIntensity);
                Scale(data, "directIntensity", hour.KeyIntensity);
                Shift(data, "skyAmbient", hour.AmbientSky, hour.AmbientShare);
                Shift(data, "groundAmbient", hour.AmbientGround, hour.AmbientShare);
                Scale(data, "ambientIntensity", hour.AmbientIntensity);
                Shift(data, "shadowTint", hour.Shade, hour.ShadeShare);
                Shift(data, "rimColor", hour.Key, hour.KeyShare * 0.6f);
                data.ApplyModifiedPropertiesWithoutUndo();
                string problem = look.Validate();
                if (problem != null)
                {
                    throw new InvalidOperationException("painting light " + light + ": " + problem);
                }

                Color[] colors = palette.Colors;
                colors[0] = Color.Lerp(colors[0], hour.SkyTop, hour.SkyShare);
                colors[1] = Color.Lerp(colors[1], hour.SkyBottom, hour.SkyShare);
                colors[2] = Color.Lerp(colors[2], hour.Fog, hour.SkyShare);
                palette.EditorAssign(colors, palette.FogStart, palette.FogEnd);
                problem = palette.Validate();
                if (problem != null)
                {
                    throw new InvalidOperationException("painting sky " + light + ": " + problem);
                }

                ToonVinylLookApplier.ApplyGlobally(look, sun);
                ToonPaletteApplier.ApplyGlobally(palette, set.Sky);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(look);
                UnityEngine.Object.DestroyImmediate(palette);
            }
        }

        private static void Shift(SerializedObject data, string name, Color toward, float share)
        {
            SerializedProperty property = data.FindProperty(name);
            property.colorValue = Color.Lerp(property.colorValue, toward, share);
        }

        private static void Scale(SerializedObject data, string name, float factor)
        {
            SerializedProperty property = data.FindProperty(name);
            property.floatValue *= factor;
        }

        // The three hours as data: how far each colour of the world's light moves toward the hour's colour (0 stays, 1 is it).
        private readonly struct Hour
        {
            public Hour(Color key, float keyShare, float keyIntensity, Color ambientSky, Color ambientGround, float ambientShare,
                float ambientIntensity, Color shade, float shadeShare, Color skyTop, Color skyBottom, Color fog, float skyShare)
            {
                Key = key;
                KeyShare = keyShare;
                KeyIntensity = keyIntensity;
                AmbientSky = ambientSky;
                AmbientGround = ambientGround;
                AmbientShare = ambientShare;
                AmbientIntensity = ambientIntensity;
                Shade = shade;
                ShadeShare = shadeShare;
                SkyTop = skyTop;
                SkyBottom = skyBottom;
                Fog = fog;
                SkyShare = skyShare;
            }

            public readonly Color Key;
            public readonly float KeyShare;
            public readonly float KeyIntensity;
            public readonly Color AmbientSky;
            public readonly Color AmbientGround;
            public readonly float AmbientShare;
            public readonly float AmbientIntensity;
            public readonly Color Shade;
            public readonly float ShadeShare;
            public readonly Color SkyTop;
            public readonly Color SkyBottom;
            public readonly Color Fog;
            public readonly float SkyShare;
        }

        private static readonly Hour[] Hours =
        {
            // Morning: a clear cool sky and a soft bright sun.
            new Hour(new Color(1f, 0.97f, 0.88f), 0.35f, 1.05f, new Color(0.88f, 0.94f, 1f), new Color(0.82f, 0.8f, 0.76f), 0.3f, 1.05f,
                new Color(0.55f, 0.6f, 0.8f), 0.3f, new Color(0.5f, 0.76f, 0.98f), new Color(1f, 0.94f, 0.84f), new Color(0.92f, 0.94f, 0.92f), 0.55f),
            // Dusk: a low orange sun, violet shade, a violet sky burning orange at the horizon.
            new Hour(new Color(1f, 0.64f, 0.4f), 0.7f, 1.12f, new Color(1f, 0.74f, 0.66f), new Color(0.78f, 0.56f, 0.64f), 0.6f, 1.12f,
                new Color(0.58f, 0.4f, 0.72f), 0.65f, new Color(0.34f, 0.28f, 0.56f), new Color(1f, 0.62f, 0.36f), new Color(0.95f, 0.64f, 0.52f), 0.85f),
            // Night: a cold blue moon and a deep blue sky; the ambient stays high enough to read every shape.
            new Hour(new Color(0.55f, 0.62f, 1f), 0.9f, 0.8f, new Color(0.3f, 0.4f, 0.95f), new Color(0.26f, 0.28f, 0.6f), 0.85f, 1.3f,
                new Color(0.2f, 0.2f, 0.62f), 0.8f, new Color(0.05f, 0.08f, 0.24f), new Color(0.18f, 0.24f, 0.5f), new Color(0.15f, 0.2f, 0.42f), 0.9f),
        };
    }
}
