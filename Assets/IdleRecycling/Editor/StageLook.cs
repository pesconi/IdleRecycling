using System.Collections.Generic;
using JungleDegree.StudioKit.Toon;
using JungleDegree.StudioKit.UI;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// Light, sky and materials of the first lot (art sheet D1, section 4: "antes", the dump): a low warm sun from the top
    /// left with long violet shadows, a dusty warm sky, the kit's vinyl shading in two tones with a hard edge, the three
    /// materials of the standard (matte, metal, plastic) and the ink outline. Everything is data in assets the scene points
    /// at; rebuilding rewrites them in place.
    /// </summary>
    public static class StageLook
    {
        public const string Folder = "Assets/IdleRecycling/Art/Lot1";
        public const string LookPath = Folder + "/Lot1 Light.asset";
        public const string PalettePath = Folder + "/Lot1 Palette.asset";
        public const string SkyPath = Folder + "/Lot1 Sky.mat";
        public const string ShadowPath = Folder + "/Lot1 Shadow.mat";
        public const string ShadowMeshPath = Folder + "/Lot1 Shadows.asset";

        // The opaque draw order (IR.4d, GPU gate): the bodies first, then what they mostly hide, so the depth test drops the
        // hidden pixels before they are shaded: the ink's inner hull, the shadow sheet, and last the ground under it all.
        // The picture is the same (all opaque and depth-tested); only the order changes.
        public const int OutlineQueue = 2001;
        public const int ShadowQueue = 2002;
        public const int GroundQueue = 2003;

        /// <summary>The ink of every outline: dark violet, never pure black (sheet: #2A2233).</summary>
        public static readonly Color Ink = UiRoleColors.Hex(0x2a2233);

        /// <summary>Where the sun's light travels (down, to the right of the screen and away from the camera), as in the sheet.</summary>
        public static readonly Vector3 SunTravel = new Vector3(-0.55f, -0.75f, -0.35f);

        /// <summary>The lot's dirt (the ground model's "paper.dirt", the palette's ground).</summary>
        public static readonly Color Dirt = UiRoleColors.Hex(0x9b8263);

        /// <summary>The top of the sky over the far mountains (IR.4e, D10): a dusty blue that fades into the dust of the haze
        /// (#E9CFA3) towards the horizon; until IR.4e the sky was all dust (#C9C4B6), and the screen's top read as unfinished.</summary>
        public static readonly Color SkyTop = UiRoleColors.Hex(0x9fb4c4);

        /// <summary>The lot's earth in the long shadows: the dirt (#9B8263) under a violet shade.</summary>
        public static readonly Color GroundShadow = UiRoleColors.Hex(0x6b5660);

        /// <summary>Height of the shadow sheet: over the ground's bumps (its top rises to 0.053), under anything lying on it.</summary>
        public const float ShadowHeight = 0.055f;

        public sealed class Set
        {
            public ToonVinylLook Look;
            public ToonPalette Palette;
            public Material Sky;
            public Material Shadow;
            public Dictionary<StageModels.Finish, Material> Bodies;

            /// <summary>The ground's matte body, drawn after everything standing on it (<see cref="GroundQueue"/>).</summary>
            public Material Ground;
            public Dictionary<float, Material> Outlines;

            /// <summary>The same materials with GPU instancing on, for what is drawn in batches (items, junk, shadows).</summary>
            public Dictionary<StageModels.Finish, Material> InstancedBodies;
            public Dictionary<float, Material> InstancedOutlines;
            public Material InstancedShadow;

            /// <summary>The bursts: confetti and puffs, lit particles in the lot's light.</summary>
            public Material Particles;

            /// <summary>Each world's light and palette (LotWorlds.All's order; the first are <see cref="Look"/> and <see cref="Palette"/>).</summary>
            public ToonVinylLook[] Lights;
            public ToonPalette[] Palettes;
        }

        public static Set Ensure()
        {
            ProjectSetup.EnsureFolder(Folder);
            var set = new Set
            {
                Look = EnsureLook(),
                Palette = EnsurePalette(),
                Sky = StageAssets.SaveMaterial(SkyPath, ToonShaderIds.SkyGradientShader, _ => { }),
                Shadow = StageAssets.SaveMaterial(ShadowPath, "Universal Render Pipeline/Unlit", material =>
                {
                    material.SetColor("_BaseColor", GroundShadow);
                    material.enableInstancing = false;
                    // URP's Unlit recomputes its queue from the surface type plus this offset when it validates the material.
                    material.SetFloat("_QueueOffset", ShadowQueue - (int)UnityEngine.Rendering.RenderQueue.Geometry);
                    material.renderQueue = ShadowQueue;
                }),
                Bodies = new Dictionary<StageModels.Finish, Material>(),
                Outlines = new Dictionary<float, Material>(),
                InstancedBodies = new Dictionary<StageModels.Finish, Material>(),
                InstancedOutlines = new Dictionary<float, Material>(),
                // The loose junk's contact shadows: the kit's blob shadows of the same instances, in the lot's shadow colour.
                InstancedShadow = StageAssets.SaveMaterial(Folder + "/Lot1 Shadow Instanced.mat", BlobShadowShader, material =>
                {
                    material.SetColor("_ShadowColor", GroundShadow);
                    material.SetFloat("_GroundHeight", ShadowHeight + 0.001f);
                    material.enableInstancing = true;
                }),
                Particles = StageAssets.SaveMaterial(Folder + "/Lot1 Particles.mat", "Universal Render Pipeline/Particles/Simple Lit", material =>
                {
                    material.SetColor("_BaseColor", Color.white);
                    material.enableInstancing = false;
                }),
            };

            // The three materials of the standard: the highlight is what tells them apart.
            // The metal ones take the seed shop's paint on the machines' bodies (D19: the kit's vinyl accent, marked in the models).
            set.Bodies[StageModels.Finish.Matte] = Body("Matte", 0f, 0.3f, 0.6f);
            set.Bodies[StageModels.Finish.Metal] = Body("Metal", 0.55f, 0.18f, 1f, accent: true);
            set.Bodies[StageModels.Finish.Plastic] = Body("Plastic", 0.4f, 0.32f, 1f);
            set.Ground = Body("Ground", 0f, 0.3f, 0.6f);
            set.Ground.renderQueue = GroundQueue;
            set.InstancedBodies[StageModels.Finish.Matte] = Body("Matte Instanced", 0f, 0.3f, 0.6f, true);
            set.InstancedBodies[StageModels.Finish.Metal] = Body("Metal Instanced", 0.55f, 0.18f, 1f, true, accent: true);
            set.InstancedBodies[StageModels.Finish.Plastic] = Body("Plastic Instanced", 0.4f, 0.32f, 1f, true);
            foreach (StageModels.Model model in StageModels.All)
            {
                if (model.Outline > 0f && !set.Outlines.ContainsKey(model.Outline))
                {
                    float width = model.Outline;
                    set.Outlines[width] = Outline($"{Folder}/Lot1 Ink {Mathf.RoundToInt(width * 1000f)}mm.mat", width, false);
                    set.InstancedOutlines[width] = Outline($"{Folder}/Lot1 Ink {Mathf.RoundToInt(width * 1000f)}mm Instanced.mat", width, true);
                }
            }

            set.Lights = new[] { set.Look, EnsureBeachLook(), EnsureScrapLook() };
            set.Palettes = new[] { set.Palette, EnsureBeachPalette(), EnsureScrapPalette() };
            AssetDatabase.SaveAssets();
            return set;
        }

        private static Material Body(string name, float gloss, float size, float rim, bool instanced = false, bool accent = false)
        {
            return StageAssets.SaveMaterial($"{Folder}/Lot1 {name}.mat", ToonShaderIds.ToonVinylShader, material =>
            {
                material.SetFloat("_VinylGloss", gloss);
                material.SetFloat("_VinylSpecSize", size);
                material.SetFloat("_VinylRim", rim);
                SetInstanced(material, instanced);
                if (accent)
                {
                    ToonVinylAccent.EnableOn(material);
                }
                else
                {
                    ToonVinylAccent.RemoveFrom(material);
                }
            });
        }

        /// <summary>The kit's blob shadows of an instanced toon draw.</summary>
        public const string BlobShadowShader = "StudioKit/BlobShadowInstanced";

        // Drawn by the kit's ToonInstanceDraw: GPU instancing on and the transform read from the instance.
        private static void SetInstanced(Material material, bool instanced)
        {
            material.enableInstancing = instanced;
            if (instanced)
            {
                material.EnableKeyword(ToonShaderIds.InstancesKeyword);
            }
            else
            {
                material.DisableKeyword(ToonShaderIds.InstancesKeyword);
            }
        }

        private static Material Outline(string path, float width, bool instanced)
        {
            return StageAssets.SaveMaterial(path, ToonShaderIds.ToonOutlineShader, material =>
            {
                material.SetColor(ToonShaderIds.OutlineColor, Ink);
                material.SetFloat(ToonShaderIds.OutlineWidth, width);
                SetInstanced(material, instanced);
                material.renderQueue = OutlineQueue;
            });
        }

        // The sheet's light of the dump: a low warm sun, violet shade with a hard edge, a dusty sky above, the earth below.
        private static ToonVinylLook EnsureLook()
        {
            var look = StageAssets.Ensure<ToonVinylLook>(LookPath);
            var serialized = new SerializedObject(look);
            serialized.FindProperty("softness").floatValue = 0.02f;
            serialized.FindProperty("lambert").floatValue = 0.2f;
            serialized.FindProperty("shadowTint").colorValue = new Color(0.6f, 0.5f, 0.72f);
            serialized.FindProperty("keyColor").colorValue = new Color(1f, 0.94f, 0.85f);
            serialized.FindProperty("keyIntensity").floatValue = 0.9f;
            serialized.FindProperty("directIntensity").floatValue = 0.8f;
            serialized.FindProperty("skyAmbient").colorValue = new Color(0.9f, 0.86f, 0.8f);
            serialized.FindProperty("groundAmbient").colorValue = new Color(0.66f, 0.56f, 0.66f);
            serialized.FindProperty("ambientIntensity").floatValue = 0.42f;
            serialized.FindProperty("rimColor").colorValue = new Color(1f, 0.92f, 0.8f);
            serialized.FindProperty("rimStrength").floatValue = 0.25f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(look);
            string problem = look.Validate();
            if (problem != null)
            {
                throw new System.InvalidOperationException("lot 1 light: " + problem);
            }

            return look;
        }

        /// <summary>The beach's folder (IR.5b): its light, palette, ground and backdrop.</summary>
        public static string BeachFolder => LotWorlds.Praia.Folder;

        // The beach's light (IR.5b): a high clear sun, cooler blue shade, the sand's warm bounce from below.
        private static ToonVinylLook EnsureBeachLook()
        {
            ProjectSetup.EnsureFolder(BeachFolder);
            var look = StageAssets.Ensure<ToonVinylLook>(BeachFolder + "/Lot2 Light.asset");
            var serialized = new SerializedObject(look);
            serialized.FindProperty("softness").floatValue = 0.02f;
            serialized.FindProperty("lambert").floatValue = 0.2f;
            serialized.FindProperty("shadowTint").colorValue = new Color(0.55f, 0.6f, 0.78f);
            serialized.FindProperty("keyColor").colorValue = new Color(1f, 0.97f, 0.9f);
            serialized.FindProperty("keyIntensity").floatValue = 0.95f;
            serialized.FindProperty("directIntensity").floatValue = 0.82f;
            serialized.FindProperty("skyAmbient").colorValue = new Color(0.86f, 0.91f, 0.94f);
            serialized.FindProperty("groundAmbient").colorValue = new Color(0.8f, 0.72f, 0.62f);
            serialized.FindProperty("ambientIntensity").floatValue = 0.44f;
            serialized.FindProperty("rimColor").colorValue = new Color(1f, 0.96f, 0.88f);
            serialized.FindProperty("rimStrength").floatValue = 0.25f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(look);
            string problem = look.Validate();
            if (problem != null)
            {
                throw new System.InvalidOperationException("lot 2 light: " + problem);
            }

            return look;
        }

        // The beach before it is cleaned: a hazy grey sky over the grey sand; the slots as the dump's, in the beach's colours.
        private static ToonPalette EnsureBeachPalette()
        {
            ProjectSetup.EnsureFolder(BeachFolder);
            var palette = StageAssets.Ensure<ToonPalette>(BeachFolder + "/Lot2 Palette.asset");
            LotWorld beach = LotWorlds.Praia;
            Color[] colors =
            {
                beach.SkyTop, beach.SkyBottom, beach.Fog, beach.Dirt, beach.Dirt,
                UiRoleColors.Hex(0x7d7462), UiRoleColors.Hex(0xff8a2b), UiRoleColors.Hex(0x6f6a5e), UiRoleColors.Hex(0x9a8a68),
                UiRoleColors.Hex(0x6f6a5e), beach.Puddle, UiRoleColors.Hex(0x3dbe6b), Ink,
                UiRoleColors.Hex(0xc2a774), UiRoleColors.Hex(0x8a7650), UiRoleColors.Hex(0x6e8a96), UiRoleColors.Hex(0x5a7480),
            };
            palette.EditorAssign(colors, 24f, 70f);
            EditorUtility.SetDirty(palette);
            string problem = palette.Validate();
            if (problem != null)
            {
                throw new System.InvalidOperationException("lot 2 palette: " + problem);
            }

            return palette;
        }

        /// <summary>The scrapyard's folder (IR.5c): its light, palette, ground and backdrop.</summary>
        public static string ScrapFolder => LotWorlds.FerroVelho.Folder;

        // The scrapyard's light (IR.5c): a low warm afternoon sun, violet-blue shade on the steel, a rusty bounce from below.
        private static ToonVinylLook EnsureScrapLook()
        {
            ProjectSetup.EnsureFolder(ScrapFolder);
            var look = StageAssets.Ensure<ToonVinylLook>(ScrapFolder + "/Lot3 Light.asset");
            var serialized = new SerializedObject(look);
            serialized.FindProperty("softness").floatValue = 0.02f;
            serialized.FindProperty("lambert").floatValue = 0.22f;
            serialized.FindProperty("shadowTint").colorValue = new Color(0.56f, 0.55f, 0.76f);
            serialized.FindProperty("keyColor").colorValue = new Color(1f, 0.93f, 0.82f);
            serialized.FindProperty("keyIntensity").floatValue = 0.95f;
            serialized.FindProperty("directIntensity").floatValue = 0.8f;
            serialized.FindProperty("skyAmbient").colorValue = new Color(0.84f, 0.87f, 0.94f);
            serialized.FindProperty("groundAmbient").colorValue = new Color(0.78f, 0.66f, 0.56f);
            serialized.FindProperty("ambientIntensity").floatValue = 0.44f;
            serialized.FindProperty("rimColor").colorValue = new Color(1f, 0.92f, 0.82f);
            serialized.FindProperty("rimStrength").floatValue = 0.25f;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(look);
            string problem = look.Validate();
            if (problem != null)
            {
                throw new System.InvalidOperationException("lot 3 light: " + problem);
            }

            return look;
        }

        // The scrapyard before it is cleaned: a smoggy ochre sky over oily earth; the slots as the dump's, in rust and steel.
        private static ToonPalette EnsureScrapPalette()
        {
            ProjectSetup.EnsureFolder(ScrapFolder);
            var palette = StageAssets.Ensure<ToonPalette>(ScrapFolder + "/Lot3 Palette.asset");
            LotWorld yard = LotWorlds.FerroVelho;
            Color[] colors =
            {
                yard.SkyTop, yard.SkyBottom, yard.Fog, yard.Dirt, yard.Dirt,
                UiRoleColors.Hex(0x6a5546), UiRoleColors.Hex(0xff8a2b), UiRoleColors.Hex(0x5e5a5c), UiRoleColors.Hex(0x8a5a3a),
                UiRoleColors.Hex(0x5e5a5c), yard.Puddle, UiRoleColors.Hex(0x3dbe6b), Ink,
                UiRoleColors.Hex(0xb0703e), UiRoleColors.Hex(0x7a4a2c), UiRoleColors.Hex(0x6a7a8c), UiRoleColors.Hex(0x546474),
            };
            palette.EditorAssign(colors, 24f, 70f);
            EditorUtility.SetDirty(palette);
            string problem = palette.Validate();
            if (problem != null)
            {
                throw new System.InvalidOperationException("lot 3 palette: " + problem);
            }

            return palette;
        }

        // Sky and haze of the sheet (a dusty blue top, IR.4e, to the dust #E9CFA3); the rest of the kit's palette slots carry the lot's colours
        // (earth, wood, metal) so nothing reads as an unset white.
        private static ToonPalette EnsurePalette()
        {
            var palette = StageAssets.Ensure<ToonPalette>(PalettePath);
            Color dust = UiRoleColors.Hex(0xe9cfa3);
            Color[] colors =
            {
                SkyTop, dust, dust, Dirt, Dirt,
                UiRoleColors.Hex(0x6e5a45), UiRoleColors.Hex(0xff8a2b), UiRoleColors.Hex(0x6f5a47), UiRoleColors.Hex(0x8f6b48),
                UiRoleColors.Hex(0x6f5a47), UiRoleColors.Hex(0x6f7368), UiRoleColors.Hex(0x3dbe6b), Ink,
                UiRoleColors.Hex(0xa9825a), UiRoleColors.Hex(0x7a5a3c), UiRoleColors.Hex(0x6e7c88), UiRoleColors.Hex(0x5a6870),
            };
            palette.EditorAssign(colors, 24f, 70f);
            EditorUtility.SetDirty(palette);
            string problem = palette.Validate();
            if (problem != null)
            {
                throw new System.InvalidOperationException("lot 1 palette: " + problem);
            }

            return palette;
        }
    }
}
