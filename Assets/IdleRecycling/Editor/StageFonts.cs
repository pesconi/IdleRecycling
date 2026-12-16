using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The game's type (D1): Baloo 2 ExtraBold for titles and numbers, and (D36, IR.26) Medium and SemiBold for the body, from the author's release, SIL OFL 1.1, made from the official variable font by
    /// <c>Tools/fonts/baloo2_extrabold.py</c> (register in <c>docs/licencas.md</c>), baked once by the kit's
    /// <see cref="SdfFontFactory"/> into a static atlas with every character the game writes, a material per role (text on a
    /// vivid face, text on a light card, numbers) and the inline icons of the captions (the coin, drawn by code).
    /// </summary>
    public static class StageFonts
    {
        public const string Folder = "Assets/IdleRecycling/Fonts";
        public const string FontPath = Folder + "/Baloo2-ExtraBold.ttf";
        public const string LicencePath = Folder + "/Baloo2-OFL.txt";
        public const string SdfPath = Folder + "/Baloo2-ExtraBold SDF.asset";
        public const string OnColorPath = Folder + "/Baloo2 OnColor.mat";
        public const string OnCardPath = Folder + "/Baloo2 OnCard.mat";
        public const string NumbersPath = Folder + "/Baloo2 Numbers.mat";
        public const string MediumPath = Folder + "/Baloo2-Medium.ttf";
        public const string SemiBoldPath = Folder + "/Baloo2-SemiBold.ttf";
        public const string BodyLicencePath = Folder + "/Baloo2-Body-OFL.txt";
        public const string MediumSdfPath = Folder + "/Baloo2-Medium SDF.asset";
        public const string SemiBoldSdfPath = Folder + "/Baloo2-SemiBold SDF.asset";
        public const string BodyOnCardPath = Folder + "/Baloo2 Body OnCard.mat";
        public const string TitleShadowPath = Folder + "/Baloo2 Title Shadow.mat";
        public const string TitleRimPath = Folder + "/Baloo2 Title Rim.mat";
        public const string TitleInkPath = Folder + "/Baloo2 Title Ink.mat";
        public const string PlayShadowPath = Folder + "/Baloo2 Play Shadow.mat";
        public const string BodyOnColorPath = Folder + "/Baloo2 Body OnColor.mat";
        public const string IconsTexturePath = Folder + "/Icons.png";
        public const string IconsPath = Folder + "/Icons.asset";

        /// <summary>SHA-256 of the font and its licence as the script writes them (docs/licencas.md).</summary>
        public const string FontSha256 = "dc26f2d042fb950d826bb786242fbcb72d59ba8686a0ce88e5c11d866f6e3402";
        public const string LicenceSha256 = "ad09b05dc8bc678c9daf7c4c5f7ef1f55e5726127f4330b2e98e40b9dffcb860";
        public const string MediumSha256 = "9cedaced49115a8287750f81138898fa13ae9b66059a99a8fd7a9dc8b48ac1ce";
        public const string SemiBoldSha256 = "d12984e4dddf94b94cd39167d79a49cb9a0e19a207666c752562cb482e6c55a3";
        public const string BodyLicenceSha256 = "71553532f1a32adcd610d11a79535fae28c56df4e3e877c5ae3b585633e36efc";

        /// <summary>
        /// Every character the game writes: ASCII (the numbers and the short numbers), the Portuguese accents, every character of
        /// the language files (<see cref="GameTexts"/>, D3) and the gold junk's "×" and "·" (D13).
        /// </summary>
        public static string Characters => SdfFontFactory.Ascii + SdfFontFactory.PortugueseAccents + SdfFontFactory.CharactersOf(GameTexts.Set) + "×·";

        /// <summary>The inline icons, by name (<see cref="SdfFontFactory.IconTag"/>).</summary>
        public const string Coin = "coin";

        /// <summary>The rewarded ad's mark (IR.6): a play triangle on a white tile.</summary>
        public const string Ad = "ad";

        /// <summary>The seed (D18): a warm brown seed with a green sprout, in the ink line.</summary>
        public const string Seed = "seed";

        private static readonly string[] IconNames = { Coin, Ad, Seed };
        private const int IconCell = 128;

        // Outline widths (SDF units): the thin line of captions, a thicker one on the HUD's numbers.
        private const float CaptionOutline = 0.22f;
        private const float NumberOutline = 0.3f;

        public sealed class Set
        {
            public TMP_FontAsset Font;
            public TMP_FontAsset Medium;
            public TMP_FontAsset SemiBold;
            public Material BodyOnCard;
            public Material BodyOnColor;
            public Material TitleShadow;
            public Material TitleRim;
            public Material TitleInk;
            public Material PlayShadow;
            public Material OnColor;
            public Material OnCard;
            public Material Numbers;
            public TMP_SpriteAsset Icons;
        }

        public static Set Ensure()
        {
            Font ttf = AssetDatabase.LoadAssetAtPath<Font>(FontPath)
                ?? throw new InvalidOperationException(FontPath + " missing: run Tools/fonts/baloo2_extrabold.py (docs/licencas.md)");
            List<string> problems = Problems();
            if (problems.Count > 0)
            {
                throw new InvalidOperationException("font: " + string.Join("; ", problems));
            }

            TMP_FontAsset sdf = SdfFontFactory.EnsureStatic(ttf, SdfPath, Characters);
            Color ink = StageLook.Ink;
            var body = new[]
            {
                SdfFontFactory.EnsureStatic(AssetDatabase.LoadAssetAtPath<Font>(MediumPath), MediumSdfPath, Characters),
                SdfFontFactory.EnsureStatic(AssetDatabase.LoadAssetAtPath<Font>(SemiBoldPath), SemiBoldSdfPath, Characters),
            };
            var set = new Set
            {
                Font = sdf,
                Medium = body[0],
                SemiBold = body[1],
                BodyOnCard = SdfFontFactory.WritePreset(BodyOnCardPath, body[0], Color.white, ink, 0f),
                BodyOnColor = SdfFontFactory.WritePreset(BodyOnColorPath, body[1], Color.white, ink, CaptionOutline),
                // The home title's layers (IR.26): an offset shadow, a cream rim, the ink outline; the face is OnCard (no outline).
                TitleShadow = SdfFontFactory.WritePreset(TitleShadowPath, sdf, Color.white, new Color(0.05f, 0.03f, 0f, 0.55f), 0.42f),
                TitleRim = SdfFontFactory.WritePreset(TitleRimPath, sdf, Color.white, new Color(1f, 0.957f, 0.847f, 1f), 0.46f),
                TitleInk = SdfFontFactory.WritePreset(TitleInkPath, sdf, Color.white, ink, 0.36f),
                PlayShadow = SdfFontFactory.WritePreset(PlayShadowPath, sdf, Color.white, new Color(0.1f, 0.3f, 0.1f, 0.85f), CaptionOutline),
                OnColor = SdfFontFactory.WritePreset(OnColorPath, sdf, Color.white, ink, CaptionOutline),
                OnCard = SdfFontFactory.WritePreset(OnCardPath, sdf, Color.white, ink, 0f),
                Numbers = SdfFontFactory.WritePreset(NumbersPath, sdf, Color.white, ink, NumberOutline),
                Icons = SdfFontFactory.BuildIconSheet(IconsTexturePath, IconsPath, IconNames, IconCell, DrawIcon),
            };
            AssetDatabase.SaveAssets();
            return set;
        }

        /// <summary>The font and its licence are the registered files (docs/licencas.md): SHA-256 of each.</summary>
        public static List<string> Problems()
        {
            var problems = new List<string>();
            foreach ((string path, string expected) in new[]
            {
                (FontPath, FontSha256), (LicencePath, LicenceSha256), (MediumPath, MediumSha256), (SemiBoldPath, SemiBoldSha256),
                (BodyLicencePath, BodyLicenceSha256),
            })
            {
                if (!File.Exists(path))
                {
                    problems.Add(path + " missing: run Tools/fonts/baloo2_extrabold.py (docs/licencas.md)");
                    continue;
                }

                using (SHA256 sha = SHA256.Create())
                {
                    string actual = BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-", "").ToLowerInvariant();
                    if (actual != expected)
                    {
                        problems.Add(path + " is not the registered file (sha256 " + actual + ")");
                    }
                }
            }

            return problems;
        }

        // The coin of the sheet: gold rim, a deeper orange face, a small shine top left and the ink line around it.
        private static Color DrawIcon(int icon, Vector2 point)
        {
            if (icon == 2)
            {
                return DrawSeed(point);
            }

            if (icon == 1)
            {
                return DrawAd(point);
            }

            Vector2 center = new Vector2(IconCell * 0.5f, IconCell * 0.5f);
            float radius = (point - center).magnitude / (IconCell * 0.5f);
            if (radius > 0.98f)
            {
                return Color.clear;
            }

            if (radius > 0.86f)
            {
                return StageLook.Ink;
            }

            Vector2 shine = center + new Vector2(-0.34f, 0.34f) * (IconCell * 0.5f);
            if ((point - shine).magnitude < IconCell * 0.09f)
            {
                return UiRoleColors.Hex(0xfff1c4);
            }

            return radius > 0.6f ? UiRoleColors.Hex(0xffc93c) : UiRoleColors.Hex(0xf29a2e);
        }

        // The seed (D18): a brown seed leaning a little, a shine on it, two green leaves sprouting from its top, all in the ink
        // line (each shape is an ellipse; a point just outside any of them is the line).
        private static Color DrawSeed(Vector2 point)
        {
            Vector2 p = (point - new Vector2(IconCell * 0.5f, IconCell * 0.5f)) / (IconCell * 0.5f); // -1..1
            float body = Ellipse(p, new Vector2(0.02f, -0.26f), new Vector2(0.5f, 0.62f), -14f);
            float left = Ellipse(p, new Vector2(-0.3f, 0.5f), new Vector2(0.34f, 0.17f), 28f);
            float right = Ellipse(p, new Vector2(0.3f, 0.58f), new Vector2(0.34f, 0.17f), -28f);
            float nearest = Mathf.Min(body, Mathf.Min(left, right));
            if (nearest > 1.55f)
            {
                return Color.clear;
            }

            if (nearest > 1f)
            {
                return StageLook.Ink;
            }

            if (body <= 1f)
            {
                return Ellipse(p, new Vector2(-0.16f, -0.02f), new Vector2(0.12f, 0.2f), -14f) < 1f
                    ? UiRoleColors.Hex(0xf6d7a7) : body > 0.55f ? UiRoleColors.Hex(0x9c5f2e) : UiRoleColors.Hex(0xc07a3c);
            }

            return UiRoleColors.Hex(0x5cc85a);
        }

        // (x/a)² + (y/b)² of p around centre in an ellipse turned by degrees: under 1 inside.
        private static float Ellipse(Vector2 p, Vector2 centre, Vector2 radii, float degrees)
        {
            Vector2 d = p - centre;
            float turn = degrees * Mathf.Deg2Rad;
            float x = d.x * Mathf.Cos(turn) + d.y * Mathf.Sin(turn);
            float y = -d.x * Mathf.Sin(turn) + d.y * Mathf.Cos(turn);
            return x * x / (radii.x * radii.x) + y * y / (radii.y * radii.y);
        }

        // The ad's mark (IR.6): a white rounded tile with the ink line and an ink play triangle pointing right.
        private static Color DrawAd(Vector2 point)
        {
            Vector2 p = (point - new Vector2(IconCell * 0.5f, IconCell * 0.5f)) / (IconCell * 0.5f); // -1..1
            const float half = 0.86f;
            const float round = 0.28f;
            Vector2 q = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - new Vector2(half - round, half - round);
            float edge = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - round;
            if (edge > 0.06f)
            {
                return Color.clear;
            }

            if (edge > -0.08f)
            {
                return StageLook.Ink;
            }

            // Triangle with vertices (-0.32, ±0.42) and (0.46, 0): inside when right of the left side and under both slopes.
            bool inside = p.x > -0.32f && Mathf.Abs(p.y) < 0.42f * (0.46f - p.x) / 0.78f;
            return inside ? StageLook.Ink : UiRoleColors.Hex(0xfff4ea);
        }
    }
}
