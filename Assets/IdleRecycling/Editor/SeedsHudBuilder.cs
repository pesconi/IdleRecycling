using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// Builds the seeds' HUD (D18, IR.5a) from the kit's pieces, as <see cref="StageHud"/> builds the line's: the seeds' button
    /// left of the money (a light face, the seed icon and the count), the seed shop's page (a light card: the title, the seeds
    /// and the money bonus, the four tabs of D19, the tab's items as the line's upgrade buttons with a round swatch, "parques" and
    /// "fechar") and the gallery of parks (a
    /// light card with a postcard per world: the park's picture in an ink frame and its caption). Wires them to
    /// <see cref="SeedsHud"/> and the game. Three text sizes only.
    /// </summary>
    public static class SeedsHudBuilder
    {
        /// <summary>The postcards' pictures, in <see cref="SeedsHud.WorldNames"/> order (a world without one shows its frame only).
        /// Under Resources: the gallery loads them when it opens and lets them go when it closes.</summary>
        public static readonly string[] PostcardPaths =
        {
            "Assets/IdleRecycling/Resources/Postcards/Postcard_Lixao.png", "Assets/IdleRecycling/Resources/Postcards/Postcard_Praia.png",
            "Assets/IdleRecycling/Resources/Postcards/Postcard_FerroVelho.png",
        };

        // The name Resources.Load takes for a postcard's path.
        private static string ResourceName(string path) =>
            path == null || !File.Exists(path) ? string.Empty : SeedsHud.PostcardFolder + "/" + Path.GetFileNameWithoutExtension(path);

        /// <summary>The postcard's picture on a world's row (canvas units, 2:1) and the size its PNG is rendered at.</summary>
        public static readonly Vector2 PictureSize = new Vector2(380f, 180f);
        public const int PictureWidth = 1024;
        public const int PictureHeight = 484;

        /// <summary>The shop's card (D19): the title, the seeds' line, the tabs, up to <see cref="SeedsHud.Slots"/> items and the two buttons.</summary>
        public const float ShopCardHeight = 1230f;
        public const float ItemHeight = 120f;
        public const float TabHeight = 80f;
        public const float TabsY = -265f;
        public const float FirstItemY = -330f;
        public const float SwatchSize = 64f;
        public const float GalleryTop = 220f;
        public const float GalleryBottom = 250f;
        /// <summary>A world's row in the worlds' menu (D19): the postcard on the left; its lines and "jogar" on the right.</summary>
        public const float PostcardStep = 300f;
        public const float PlayWidth = 300f;

        // The swatch's colour in the still prefab (the game writes it per tab).
        private static Color ShopLooksColor(int slot) => slot == 0 ? ShopLooks.OwnPaintColor : ShopLooks.PaintColors[(slot - 1) % ShopLooks.PaintColors.Length];

        public static Button Build(UiBuilder ui, RectTransform safe, UiRoleColors colors, StageFonts.Set fonts, string seed,
            GameObject root, Vector2 buttonPosition, LineGame game)
        {
            float cardWidth = ScreenFit.Width - 2f * ScreenFit.SideMargin;
            float inner = cardWidth - 80f;
            var top = new Vector2(0.5f, 1f);
            var bottom = new Vector2(0.5f, 0f);
            var center = new Vector2(0.5f, 0.5f);

            (Button seedsButton, TMP_Text seedsLabel) = ui.PillButton("Seeds", safe, bottom, buttonPosition,
                new Vector2(StageHud.BoostWidth, StageHud.MoneyHeight), colors.Card, seed + " 0", (int)StageHud.ButtonSize, true);
            seedsLabel.spriteAsset = fonts.Icons;

            // The shop.
            RectTransform shopContent = ui.MenuPage("SeedShop", safe, 0.35f, out RectTransform shopPage);
            Image shopCard = ui.Card("Card", shopContent, center, new Vector2(0f, 40f), new Vector2(cardWidth, ShopCardHeight));
            UiBuilder.Column(shopCard.rectTransform);
            TMP_Text shopTitle = ui.Caption("Title", shopCard.rectTransform, top, new Vector2(0f, -100f), new Vector2(inner, 90f),
                StageHud.MoneySize, colors.Ink, true);
            TMP_Text shopLine = ui.Caption("Line", shopCard.rectTransform, top, new Vector2(0f, -180f), new Vector2(inner, 60f),
                StageHud.LineSize, colors.Ink, true);
            shopLine.text = StageHud.Sample("seeds.line", seed, 0, 0);
            // The tabs (D19): four pills across the card, the bar's text size; the game colours the one shown.
            int tabCount = SeedsHud.TabNames.Length;
            float tabWidth = (inner - (tabCount - 1) * ScreenFit.Gap * 0.5f) / tabCount;
            var tabButtons = new Button[tabCount];
            var tabLabels = new TMP_Text[tabCount];
            for (int i = 0; i < tabCount; i++)
            {
                float x = -inner * 0.5f + tabWidth * 0.5f + i * (tabWidth + ScreenFit.Gap * 0.5f);
                (Button tab, TMP_Text tabLabel) = ui.PillButton("Tab" + (SeedsHud.Tab)i, shopCard.rectTransform, top,
                    new Vector2(x, TabsY), new Vector2(tabWidth, TabHeight), i == 0 ? colors.Primary : colors.Unavailable,
                    GameTexts.Get(SeedsHud.TabNames[i]), (int)StageHud.LineSize, i != 0);
                tabButtons[i] = tab;
                tabLabels[i] = tabLabel;
            }

            var itemButtons = new Button[SeedsHud.Slots];
            var itemLabels = new TMP_Text[itemButtons.Length];
            var swatches = new Image[itemButtons.Length];
            Sprite pill = StageHud.EnsurePill();
            for (int i = 0; i < itemButtons.Length; i++)
            {
                (Button item, TMP_Text label) = ui.PillButton("Item" + i, shopCard.rectTransform, top,
                    new Vector2(0f, FirstItemY - ItemHeight * 0.5f - i * (ItemHeight + ScreenFit.Gap)), new Vector2(inner, ItemHeight),
                    colors.Unavailable, GameTexts.Get("seeds.start_bibopzi") + "\n" + seed + " 4", (int)StageHud.ButtonSize, true);
                label.spriteAsset = fonts.Icons;
                // A paint's colour or a special's body, a round swatch with the ink line at the button's left.
                Image swatch = UiBuilder.Image("Swatch", (RectTransform)item.transform, pill, new Vector2(0f, 0.5f),
                    new Vector2(ItemHeight * 0.5f, 0f), new Vector2(SwatchSize, SwatchSize), ShopLooksColor(i));
                ClayUi.MakePill(swatch, pill, SwatchSize);
                ClayUi.AddInkLine(swatch, colors.Ink, 4f);
                swatch.raycastTarget = false;
                swatch.gameObject.SetActive(false);
                itemButtons[i] = item;
                itemLabels[i] = label;
                swatches[i] = swatch;
            }

            (Button galleryButton, TMP_Text _) = ui.PillButton("Parks", shopCard.rectTransform, bottom,
                new Vector2(StageHud.OfflineDoubleX, StageHud.OfflineButtonY), new Vector2(StageHud.OfflineDoubleWidth, StageHud.ButtonHeight),
                colors.Card, GameTexts.Get("worlds.title"), (int)StageHud.ButtonSize, true);
            (Button shopClose, TMP_Text _) = ui.PillButton("Close", shopCard.rectTransform, bottom,
                new Vector2(StageHud.OfflineCloseX, StageHud.OfflineButtonY), new Vector2(StageHud.OfflineCloseWidth, StageHud.ButtonHeight),
                colors.Primary, GameTexts.Get("common.close"), (int)StageHud.ButtonSize);
            shopPage.gameObject.SetActive(false);

            // The gallery: the card grows with the postcards shown (SeedsHud sets its height).
            RectTransform galleryContent = ui.MenuPage("Gallery", safe, 0.35f, out RectTransform galleryPage);
            int count = SeedsHud.WorldNames.Length;
            Image galleryCard = ui.Card("Card", galleryContent, center, new Vector2(0f, 40f),
                new Vector2(cardWidth, GalleryTop + count * PostcardStep + GalleryBottom));
            UiBuilder.Column(galleryCard.rectTransform);
            TMP_Text galleryTitle = ui.Caption("Title", galleryCard.rectTransform, top, new Vector2(0f, -100f), new Vector2(inner, 90f),
                StageHud.MoneySize, colors.Ink, true);
            var postcards = new SeedsHud.Postcard[count];
            for (int i = 0; i < count; i++)
            {
                var postcard = new GameObject("Postcard" + i, typeof(RectTransform));
                var rect = postcard.GetComponent<RectTransform>();
                rect.SetParent(galleryCard.rectTransform, false);
                rect.anchorMin = rect.anchorMax = top;
                rect.pivot = new Vector2(0.5f, 1f);
                rect.anchoredPosition = new Vector2(0f, -GalleryTop - i * PostcardStep);
                rect.sizeDelta = new Vector2(inner, PostcardStep);
                var left = new Vector2(0f, 1f);
                Image picture = UiBuilder.Image("Picture", rect, null, left, new Vector2(PictureSize.x * 0.5f, -PictureSize.y * 0.5f - 10f), PictureSize, Color.white);
                picture.preserveAspect = false;
                picture.raycastTarget = false;
                ClayUi.AddInkLine(picture, colors.Ink, 5f);
                float column = inner - PictureSize.x - 30f;
                float columnX = PictureSize.x + 30f + column * 0.5f;
                TMP_Text caption = ui.Caption("Caption", rect, left, new Vector2(columnX, -75f), new Vector2(column, 130f),
                    StageHud.LineSize, colors.Ink, true);
                caption.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
                caption.enableAutoSizing = true;
                caption.fontSizeMin = StageHud.LineSize * 0.6f;
                caption.fontSizeMax = StageHud.LineSize;
                caption.text = GameTexts.Get(SeedsHud.WorldNames[i]);
                (Button play, TMP_Text _) = ui.PillButton("Play", rect, left, new Vector2(columnX, -PostcardStep + StageHud.ButtonHeight * 0.5f + 30f),
                    new Vector2(PlayWidth, StageHud.ButtonHeight), colors.Primary, GameTexts.Get("common.play"), (int)StageHud.ButtonSize);
                play.gameObject.SetActive(false);
                postcards[i] = new SeedsHud.Postcard
                {
                    root = postcard, picture = picture, caption = caption, play = play, resource = ResourceName(PostcardPaths[i]),
                };
            }

            (Button galleryClose, TMP_Text _) = ui.PillButton("Close", galleryCard.rectTransform, bottom,
                new Vector2(0f, StageHud.OfflineButtonY), new Vector2(StageHud.OfflineCloseWidth, StageHud.ButtonHeight),
                colors.Primary, GameTexts.Get("common.close"), (int)StageHud.ButtonSize);
            galleryPage.gameObject.SetActive(false);

            var hud = root.AddComponent<SeedsHud>();
            var data = new SerializedObject(hud);
            data.FindProperty("seedsButton").objectReferenceValue = seedsButton;
            data.FindProperty("seedsLabel").objectReferenceValue = seedsLabel;
            data.FindProperty("seedTag").stringValue = seed;
            data.FindProperty("shopPage").objectReferenceValue = shopPage.gameObject;
            data.FindProperty("shopLine").objectReferenceValue = shopLine;
            SerializedProperty items = data.FindProperty("items");
            SerializedProperty swatchList = data.FindProperty("swatches");
            items.arraySize = itemButtons.Length;
            swatchList.arraySize = itemButtons.Length;
            for (int i = 0; i < itemButtons.Length; i++)
            {
                SerializedProperty entry = items.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("button").objectReferenceValue = itemButtons[i];
                entry.FindPropertyRelative("face").objectReferenceValue = itemButtons[i].GetComponent<Image>();
                entry.FindPropertyRelative("label").objectReferenceValue = itemLabels[i];
                swatchList.GetArrayElementAtIndex(i).objectReferenceValue = swatches[i];
            }

            SerializedProperty tabList = data.FindProperty("tabs");
            SerializedProperty tabLabelList = data.FindProperty("tabLabels");
            tabList.arraySize = tabButtons.Length;
            tabLabelList.arraySize = tabButtons.Length;
            for (int i = 0; i < tabButtons.Length; i++)
            {
                tabList.GetArrayElementAtIndex(i).objectReferenceValue = tabButtons[i];
                tabLabelList.GetArrayElementAtIndex(i).objectReferenceValue = tabLabels[i];
            }


            data.FindProperty("galleryButton").objectReferenceValue = galleryButton;
            data.FindProperty("shopClose").objectReferenceValue = shopClose;
            data.FindProperty("galleryPage").objectReferenceValue = galleryPage.gameObject;
            data.FindProperty("galleryCard").objectReferenceValue = galleryCard.rectTransform;
            data.FindProperty("galleryCardTop").floatValue = GalleryTop;
            data.FindProperty("galleryCardBottom").floatValue = GalleryBottom;
            data.FindProperty("postcardStep").floatValue = PostcardStep;
            SerializedProperty cards = data.FindProperty("postcards");
            cards.arraySize = postcards.Length;
            for (int i = 0; i < postcards.Length; i++)
            {
                SerializedProperty entry = cards.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("root").objectReferenceValue = postcards[i].root;
                entry.FindPropertyRelative("picture").objectReferenceValue = postcards[i].picture;
                entry.FindPropertyRelative("caption").objectReferenceValue = postcards[i].caption;
                entry.FindPropertyRelative("play").objectReferenceValue = postcards[i].play;
                entry.FindPropertyRelative("resource").stringValue = postcards[i].resource;
            }

            data.FindProperty("unseenTint").colorValue = Color.Lerp(colors.Ink, Color.white, 0.25f);
            data.FindProperty("galleryClose").objectReferenceValue = galleryClose;
            data.FindProperty("available").colorValue = colors.Primary;
            data.FindProperty("unavailable").colorValue = colors.Unavailable;
            data.FindProperty("ink").colorValue = colors.Ink;
            data.FindProperty("textOnColor").objectReferenceValue = fonts.OnColor;
            data.FindProperty("textOnCard").objectReferenceValue = fonts.OnCard;
            var fixedLabels = new List<TMP_Text> { shopTitle, StageHud.LabelOf(galleryButton), StageHud.LabelOf(shopClose), galleryTitle,
                StageHud.LabelOf(galleryClose) };
            var fixedKeys = new List<string> { "seeds.title", "worlds.title", "common.close", "worlds.title", "common.close" };
            foreach (SeedsHud.Postcard postcard in postcards)
            {
                fixedLabels.Add(StageHud.LabelOf(postcard.play));
                fixedKeys.Add("common.play");
            }

            data.FindProperty("fixedTexts").objectReferenceValue = StageHud.Bind(root, fixedLabels.ToArray(), fixedKeys.ToArray());
            data.ApplyModifiedPropertiesWithoutUndo();

            var wiring = new SerializedObject(game);
            wiring.FindProperty("seeds").objectReferenceValue = hud;
            wiring.ApplyModifiedPropertiesWithoutUndo();
            return seedsButton;
        }
    }
}
