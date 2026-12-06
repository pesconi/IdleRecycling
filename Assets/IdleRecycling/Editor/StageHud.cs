using System;
using System.IO;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.Incremental;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The stage's HUD (P2: money and the "terreno limpo" bar at the bottom, under the line), built from the kit's pieces
    /// (<see cref="UiBuilder"/>) in the game's font, on the screen's column: the money capsule, the bar with its line on an
    /// ink plate, and the four upgrades (Funil, Esteira, Triturador, Bibopzis) two by two, the one the money pays for in the
    /// main action's green, the others unavailable. Still: no game yet (IR.4 writes them). Three text sizes only.
    /// </summary>
    public static class StageHud
    {
        public const string PillPath = "Assets/IdleRecycling/Art/UI/Pill.png";

        /// <summary>The three sizes of the standard: the money, the buttons, the bar's line.</summary>
        public const float MoneySize = 60f;
        public const float ButtonSize = 44f;
        public const float LineSize = 34f;

        public const float BottomMargin = 48f;
        public const float ButtonHeight = 124f;
        public const float BarHeight = 48f;
        public const float PlateHeight = 56f;
        public const float MoneyHeight = 92f;
        /// <summary>The money and the bar's line share one width (the sheet's dark capsules, one over the other).</summary>
        public const float CapsuleWidth = 520f;

        /// <summary>What the still HUD shows: a few coins, the first sliver of the lot cleaned.</summary>
        public const double StageMoney = 8d;
        public const float StageCleaned = 0.12f;

        /// <summary>The game's colours by role: the studio's, with the sheet's green for the main action.</summary>
        public static UiRoleColors Colors => new UiRoleColors { Primary = UiRoleColors.Hex(0x3dbe6b), Ink = StageLook.Ink };

        /// <summary>The player's names of the upgrades (T2), in <see cref="LineUpgrade"/> order.</summary>
        public static readonly string[] UpgradeNames = { "FUNIL", "ESTEIRA", "TRITURADOR", "BIBOPZIS" };

        /// <summary>The highest point of the HUD over the bottom of the safe area, in canvas units (the framing keeps the line above it).</summary>
        public const float Top = BottomMargin + 2f * ButtonHeight + 3f * ScreenFit.Gap + BarHeight + PlateGap + PlateHeight + MoneyHeight;

        /// <summary>The bar's line sits just over the bar (they read as one piece).</summary>
        public const float PlateGap = 6f;

        public static Canvas Build(Camera camera, StageFonts.Set fonts)
        {
            var root = new GameObject("Hud", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = camera.nearClipPlane + 0.2f;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ScreenFit.Width, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            RectTransform safe = UiBuilder.Stretch("Safe", root.transform);
            safe.gameObject.AddComponent<SafeAreaFitter>();
            UiRoleColors colors = Colors;
            var ui = new UiBuilder(new UiBuilder.Skin
            {
                Colors = colors,
                Pill = EnsurePill(),
                Font = fonts.Font,
                TextOnColor = fonts.OnColor,
                TextOnCard = fonts.OnCard,
                Icons = fonts.Icons,
            });

            var bottom = new Vector2(0.5f, 0f);
            string coin = SdfFontFactory.IconTag(StageFonts.Coin);
            UpgradeDefinition[] upgrades = new LineTuning().CreateUpgrades();
            var buttons = new Button[upgrades.Length];
            for (int i = 0; i < upgrades.Length; i++)
            {
                int row = 1 - i / 2;
                float y = BottomMargin + ButtonHeight * 0.5f + row * (ButtonHeight + ScreenFit.Gap);
                double price = upgrades[i].CostOfNext(0);
                bool affordable = price <= StageMoney;
                (Button button, TMP_Text _) = ui.PillButton("Upgrade" + (LineUpgrade)i, safe, bottom, new Vector2(0f, y),
                    new Vector2(400f, ButtonHeight), affordable ? colors.Primary : colors.Unavailable,
                    UpgradeNames[i] + "\n" + coin + " " + IncrementalNumberFormat.ToText(price), (int)ButtonSize, !affordable);
                buttons[i] = button;
            }

            UiBuilder.ColumnHalves(buttons[0], buttons[1]);
            UiBuilder.ColumnHalves(buttons[2], buttons[3]);

            float barY = BottomMargin + 2f * ButtonHeight + 2f * ScreenFit.Gap + BarHeight * 0.5f;
            Sprite pill = EnsurePill();
            Image track = UiBuilder.Image("CleanBar", safe, pill, bottom, new Vector2(0f, barY), new Vector2(600f, BarHeight), colors.Ink);
            ClayUi.MakePill(track, pill, BarHeight);
            UiBuilder.Column(track.rectTransform);
            Image fill = UiBuilder.Image("Fill", track.rectTransform, pill, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, colors.Primary);
            ClayUi.MakePill(fill, pill, BarHeight - 16f);
            RectTransform fillRect = fill.rectTransform;
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(StageCleaned, 1f);
            fillRect.offsetMin = new Vector2(8f, 8f);
            fillRect.offsetMax = new Vector2(Mathf.Max(0f, BarHeight - 16f - 8f), -8f); // never thinner than a round dot
            ClayUi.AddGloss(fillRect, pill, BarHeight - 16f);

            float plateY = barY + BarHeight * 0.5f + PlateGap + PlateHeight * 0.5f;
            Image plate = ui.Plate("CleanPlate", safe, bottom, new Vector2(0f, plateY), new Vector2(CapsuleWidth, PlateHeight), 0.55f);
            TMP_Text line = ui.Caption("CleanLine", plate.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(CapsuleWidth - 40f, PlateHeight - 8f), LineSize, Color.white, false);
            line.text = "TERRENO LIMPO " + Mathf.RoundToInt(StageCleaned * 100f) + "%";

            float moneyY = plateY + PlateHeight * 0.5f + ScreenFit.Gap + MoneyHeight * 0.5f;
            // The sheet's money capsule: the kit's ink plate, nearly opaque, white numbers with the ink outline.
            Image capsule = ui.Plate("Money", safe, bottom, new Vector2(0f, moneyY), new Vector2(CapsuleWidth, MoneyHeight), 0.9f);
            TMP_Text money = ui.Caption("Amount", capsule.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(CapsuleWidth - 40f, MoneyHeight - 16f), MoneySize, Color.white, false);
            money.text = coin + " " + IncrementalNumberFormat.ToText(StageMoney);
            return canvas;
        }

        /// <summary>The pill sprite: a 64 px white disc with a soft edge, sliced by half its side (<see cref="ClayUi.MakePill"/>).</summary>
        public static Sprite EnsurePill()
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PillPath);
            if (sprite != null)
            {
                return sprite;
            }

            ProjectSetup.EnsureFolder(Path.GetDirectoryName(PillPath).Replace('\\', '/'));
            var texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    float distance = new Vector2(x + 0.5f - 32f, y + 0.5f - 32f).magnitude;
                    texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(32f - distance)));
                }
            }

            File.WriteAllBytes(PillPath, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(PillPath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(PillPath);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spriteBorder = new Vector4(32f, 32f, 32f, 32f);
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(PillPath) ?? throw new InvalidOperationException("the pill sprite did not import");
        }
    }
}
