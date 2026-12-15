using System.Collections.Generic;
using System.IO;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// Builds the menu (D23) from the kit's pieces, as <see cref="StageHud"/> builds the line's: the seeds' button left of the
    /// money, the home panel (IR.15a) and the four screens (worlds, shop, crew,
    /// settings), each a light card over the safe area, with its title, the seeds and an "X". The cards' large pictures take the
    /// height left, so they fit every shape of phone. Wires them to <see cref="MenuHud"/> and the game.
    /// </summary>
    public static class MenuHudBuilder
    {
        /// <summary>The postcards' pictures, in <see cref="WorldsScreen.WorldNames"/> order (a world without one shows its frame
        /// only). Under Resources: the menu loads them when the worlds open and lets them go when it closes.</summary>
        public static readonly string[] PostcardPaths =
        {
            "Assets/IdleRecycling/Resources/Postcards/Postcard_Lixao.png", "Assets/IdleRecycling/Resources/Postcards/Postcard_Praia.png",
            "Assets/IdleRecycling/Resources/Postcards/Postcard_FerroVelho.png",
        };

        /// <summary>The size a postcard's PNG is rendered at.</summary>
        public const int PictureWidth = 1024;
        public const int PictureHeight = 484;

        private const float CardWidth = 1020f;
        private const float Inner = CardWidth - 80f;
        private const float CardTop = 16f;
        private const float CardBottom = 16f;
        private const float HeaderY = -90f;
        private const float ThumbSize = 170f;
        private static readonly Vector2 AlbumCell = new Vector2(230f, 345f);
        private static readonly Vector2 AlbumBig = new Vector2(560f, 840f);
        private const float ThumbStep = 188f;
        private const float WorldStep = 500f;
        private const float BarHeight = 64f;
        private const float ShortcutHeight = 120f;
        // The album painting is portrait 2:3 (IR.15b); the frame keeps that shape at the band's height and sits in the middle of the page.
        // A 2:3 picture sized to cover the home page (the canvas is 1080 wide and its page up to 2520 + the veil's margins tall).
        private static readonly Vector2 BackdropSize = new Vector2(1080f * 1.7f, 1080f * 1.7f * StageShots.PaintingHeight / StageShots.PaintingWidth);
        private static readonly Vector2 HomeFrame = new Vector2(444f * StageShots.PaintingWidth / StageShots.PaintingHeight, 444f);
        private static readonly Vector2 PostcardSize = new Vector2(720f, 340f);

        /// <summary>Behind the figures of the pictures: the sky of the item's card.</summary>
        public static readonly Color Backdrop = new Color32(0xBF, 0xE3, 0xEA, 0xFF);

        private static readonly Vector2 Top = new Vector2(0.5f, 1f);
        private static readonly Vector2 Bottom = new Vector2(0.5f, 0f);
        private static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        // The name Resources.Load takes for a postcard's path.
        private static string ResourceName(string path) =>
            path == null || !File.Exists(path) ? string.Empty : WorldsScreen.PostcardFolder + "/" + Path.GetFileNameWithoutExtension(path);

        private sealed class Pieces
        {
            public UiBuilder Ui;
            public UiRoleColors Colors;
            public Sprite Pill;
            public StageFonts.Set Fonts;
            public readonly List<TMP_Text> Labels = new List<TMP_Text>();
            public readonly List<string> Keys = new List<string>();

            public void Fixed(TMP_Text label, string key)
            {
                Labels.Add(label);
                Keys.Add(key);
            }
        }

        private struct Sheet
        {
            public RectTransform Page;
            public RectTransform Card;
            public Button Close;
            public TMP_Text Seeds;
        }

        public static Button Build(UiBuilder ui, RectTransform safe, UiRoleColors colors, StageFonts.Set fonts, string seed,
            GameObject root, Vector2 seedsPosition, LineGame game)
        {
            var build = new Pieces { Ui = ui, Colors = colors, Pill = StageHud.EnsurePill(), Fonts = fonts };
            (Button seedsButton, TMP_Text seedsLabel) = ui.PillButton("Seeds", safe, Bottom, seedsPosition,
                new Vector2(StageHud.BoostWidth, StageHud.MoneyHeight), colors.Card, seed + " 0", (int)StageHud.ButtonSize, true);
            seedsLabel.spriteAsset = fonts.Icons;

            RectTransform menu = UiBuilder.Stretch("Menu", safe);
            int count = MenuHud.PageNames.Length;
            var screens = new Sheet[count];
            for (int i = 0; i < count; i++)
            {
                screens[i] = NewScreen(build, menu, ((MenuPage)i).ToString(), MenuHud.PageNames[i], seed);
            }

            HomeScreen homeScreen = Home(build, menu, seed);
            var pages = new MenuScreen[count];
            pages[(int)MenuPage.Worlds] = Worlds(build, screens[(int)MenuPage.Worlds]);
            pages[(int)MenuPage.Shop] = Shop(build, screens[(int)MenuPage.Shop], seed);
            pages[(int)MenuPage.Crew] = Crew(build, screens[(int)MenuPage.Crew]);
            pages[(int)MenuPage.Settings] = Settings(build, screens[(int)MenuPage.Settings]);
            pages[(int)MenuPage.Album] = Album(build, screens[(int)MenuPage.Album]);

            var hud = root.AddComponent<MenuHud>();
            var data = new SerializedObject(hud);
            data.FindProperty("seedsButton").objectReferenceValue = seedsButton;
            data.FindProperty("seedsLabel").objectReferenceValue = seedsLabel;
            data.FindProperty("seedTag").stringValue = seed;
            data.FindProperty("fixedTexts").objectReferenceValue = StageHud.Bind(root, build.Labels.ToArray(), build.Keys.ToArray());
            data.FindProperty("home").objectReferenceValue = homeScreen;
            Set(data.FindProperty("screens"), pages);
            Set(data.FindProperty("closeButtons"), System.Array.ConvertAll(screens, s => s.Close));
            Set(data.FindProperty("seedCounts"), System.Array.ConvertAll(screens, s => s.Seeds));
            data.FindProperty("available").colorValue = colors.Primary;
            data.FindProperty("unavailable").colorValue = colors.Unavailable;
            data.FindProperty("ink").colorValue = colors.Ink;
            data.FindProperty("textOnColor").objectReferenceValue = fonts.OnColor;
            data.FindProperty("textOnCard").objectReferenceValue = fonts.OnCard;
            data.ApplyModifiedPropertiesWithoutUndo();

            var wiring = new SerializedObject(game);
            wiring.FindProperty("menu").objectReferenceValue = hud;
            wiring.ApplyModifiedPropertiesWithoutUndo();
            return seedsButton;
        }

        // The home panel (IR.15a): a dark veil over the factory and, on the column, the seeds and the settings, the painting
        // space (the world's postcard), the layer card with its bar and JOGAR, the shortcuts and the mission strip.
        private static HomeScreen Home(Pieces build, RectTransform menu, string seed)
        {
            RectTransform page = UiBuilder.Stretch("Home", menu);
            var veil = page.gameObject.AddComponent<Image>();
            veil.color = UiRoleColors.WithAlpha(build.Colors.Veil, 0.97f);
            // The painting the player chose for the background (IR.15c): faint, over the veil and under everything else, cropped to
            // fill the page (a 2:3 picture sized to cover it).
            Image backdrop = UiBuilder.Image("Backdrop", page, null, Middle, Vector2.zero, BackdropSize, UiRoleColors.WithAlpha(Color.white, 0.22f));
            backdrop.preserveAspect = true;
            backdrop.enabled = false;
            page.offsetMin = new Vector2(0f, -400f);
            page.offsetMax = new Vector2(0f, 400f);
            RectTransform content = UiBuilder.Stretch("Content", page);
            content.offsetMin = new Vector2(0f, 400f);
            content.offsetMax = new Vector2(0f, -400f);
            string coin = SdfFontFactory.IconTag(StageFonts.Coin);

            Image seedsPlate = build.Ui.Plate("SeedsPlate", content, Top, new Vector2(-330f, -70f), new Vector2(280f, 90f), 0.6f);
            TMP_Text seeds = build.Ui.Caption("Seeds", seedsPlate.rectTransform, Middle, Vector2.zero, new Vector2(250f, 80f),
                StageHud.ButtonSize, Color.white, false);
            seeds.spriteAsset = build.Fonts.Icons;
            seeds.text = seed + " 0";
            (Button settings, TMP_Text settingsLabel) = build.Ui.PillButton("Settings", content, Top, new Vector2(330f, -70f),
                new Vector2(280f, 90f), build.Colors.Card, GameTexts.Get(MenuHud.PageNames[(int)MenuPage.Settings]), (int)StageHud.LineSize, true);
            build.Fixed(settingsLabel, MenuHud.PageNames[(int)MenuPage.Settings]);

            float frameY = -140f - HomeFrame.y * 0.5f;
            RectTransform frame = Frame(build, "Painting", content, Color.white);
            frame.anchorMin = frame.anchorMax = Top;
            frame.anchoredPosition = new Vector2(0f, frameY);
            frame.sizeDelta = HomeFrame;
            Image painting = Picture("Picture", frame, Middle, Vector2.zero, HomeFrame);
            painting.preserveAspect = true;
            PaintingView paintingView = StageHud.PaintingGrid(build.Ui, build.Colors, painting);

            float nameY = -140f - HomeFrame.y - 55f;
            TMP_Text worldName = build.Ui.Caption("WorldName", content, Top, new Vector2(0f, nameY), new Vector2(Inner, 90f),
                StageHud.MoneySize, Color.white, false);

            float cardTop = nameY - 45f - 20f;
            Image card = build.Ui.Card("LayerCard", content, Top, new Vector2(0f, cardTop - 260f), new Vector2(Inner, 520f));
            card.raycastTarget = false;
            RectTransform cardRect = card.rectTransform;
            TMP_Text layerTitle = build.Ui.Caption("LayerTitle", cardRect, Top, new Vector2(0f, -62f), new Vector2(Inner - 60f, 80f),
                StageHud.MoneySize, build.Colors.Ink, true);
            TMP_Text layerNote = build.Ui.Caption("LayerNote", cardRect, Top, new Vector2(0f, -132f), new Vector2(Inner - 60f, 60f),
                StageHud.LineSize, build.Colors.Ink, true);
            layerNote.spriteAsset = build.Fonts.Icons;
            Image track = UiBuilder.Image("Bar", cardRect, build.Pill, Top, new Vector2(0f, -212f), new Vector2(Inner - 80f, BarHeight), build.Colors.Ink);
            ClayUi.MakePill(track, build.Pill, BarHeight);
            track.raycastTarget = false;
            Image fill = UiBuilder.Image("Fill", track.rectTransform, build.Pill, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, build.Colors.Primary);
            ClayUi.MakePill(fill, build.Pill, BarHeight - 16f);
            fill.raycastTarget = false;
            RectTransform fillRect = fill.rectTransform;
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(0.3f, 1f);
            fillRect.offsetMin = new Vector2(8f, 8f);
            fillRect.offsetMax = new Vector2(BarHeight - 16f - 8f, -8f);
            ClayUi.AddGloss(fillRect, build.Pill, BarHeight - 16f);
            TMP_Text barText = build.Ui.Caption("BarText", track.rectTransform, Middle, Vector2.zero, new Vector2(300f, BarHeight - 6f),
                StageHud.LineSize, Color.white, false);
            (Button play, TMP_Text playLabel) = build.Ui.PillButton("Play", cardRect, Top, new Vector2(0f, -400f),
                new Vector2(Inner - 160f, 140f), build.Colors.Primary, GameTexts.Get("common.play"), (int)StageHud.MoneySize);
            build.Fixed(playLabel, "common.play");

            const float stripHeight = 96f;
            const float stripY = 70f;
            Image strip = build.Ui.Plate("MissionStrip", content, Bottom, new Vector2(0f, stripY), new Vector2(Inner, stripHeight), 0.7f);
            TMP_Text mission = build.Ui.Caption("Mission", strip.rectTransform, Middle, Vector2.zero, new Vector2(Inner - 70f, stripHeight - 10f),
                StageHud.LineSize, Color.white, false);
            mission.spriteAsset = build.Fonts.Icons;
            mission.enableAutoSizing = true;
            mission.fontSizeMin = StageHud.LineSize * 0.6f;

            string[] keys = { MenuHud.PageNames[(int)MenuPage.Worlds], MenuHud.PageNames[(int)MenuPage.Shop], MenuHud.PageNames[(int)MenuPage.Crew], "home.album" };
            const float gap = 20f;
            float width = (Inner - 3f * gap) / 4f;
            float rowY = stripY + stripHeight * 0.5f + 28f + ShortcutHeight * 0.5f;
            var buttons = new Button[keys.Length];
            for (int i = 0; i < keys.Length; i++)
            {
                (Button button, TMP_Text label) = build.Ui.PillButton("Shortcut" + i, content, Bottom,
                    new Vector2((i - 1.5f) * (width + gap), rowY), new Vector2(width, ShortcutHeight), build.Colors.Card,
                    GameTexts.Get(keys[i]), (int)StageHud.LineSize, true);
                label.enableAutoSizing = true;
                label.fontSizeMin = StageHud.LineSize * 0.6f;
                build.Fixed(label, keys[i]);
                buttons[i] = button;
            }

            var home = page.gameObject.AddComponent<HomeScreen>();
            var data = new SerializedObject(home);
            data.FindProperty("painting").objectReferenceValue = paintingView;
            data.FindProperty("backdrop").objectReferenceValue = backdrop;

            data.FindProperty("worldName").objectReferenceValue = worldName;
            data.FindProperty("layerTitle").objectReferenceValue = layerTitle;
            data.FindProperty("layerNote").objectReferenceValue = layerNote;
            data.FindProperty("barFill").objectReferenceValue = fillRect;
            data.FindProperty("barDot").floatValue = BarHeight - 16f;
            data.FindProperty("barText").objectReferenceValue = barText;
            data.FindProperty("seeds").objectReferenceValue = seeds;
            data.FindProperty("mission").objectReferenceValue = mission;
            data.FindProperty("coinTag").stringValue = coin;
            data.FindProperty("play").objectReferenceValue = play;
            data.FindProperty("settings").objectReferenceValue = settings;
            Set(data.FindProperty("shortcuts"), new[] { buttons[0], buttons[1], buttons[2] });
            data.FindProperty("album").objectReferenceValue = buttons[3];
            data.ApplyModifiedPropertiesWithoutUndo();
            page.gameObject.SetActive(false);
            return home;
        }

        private static void Set(SerializedProperty list, Object[] values)
        {
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }

        // A screen: the veil (past the safe area, over the notches) and the card from the top to the bottom, with its header.
        private static Sheet NewScreen(Pieces build, RectTransform menu, string name, string titleKey, string seed)
        {
            RectTransform page = UiBuilder.Stretch(name, menu);
            var veil = page.gameObject.AddComponent<Image>();
            veil.color = UiRoleColors.WithAlpha(build.Colors.Veil, 0.6f);
            page.offsetMin = new Vector2(0f, -400f);
            page.offsetMax = new Vector2(0f, 400f);
            RectTransform content = UiBuilder.Stretch("Content", page);
            content.offsetMin = new Vector2(0f, 400f);
            content.offsetMax = new Vector2(0f, -400f);

            Image card = build.Ui.Card("Card", content, Middle, Vector2.zero, new Vector2(CardWidth, 1700f));
            Stretch(card.rectTransform, CardWidth, CardTop, CardBottom);
            TMP_Text title = build.Ui.Caption("Title", card.rectTransform, Top, new Vector2(-190f, HeaderY), new Vector2(520f, 90f),
                StageHud.MoneySize, build.Colors.Ink, true);
            title.text = GameTexts.Get(titleKey);
            build.Fixed(title, titleKey);
            TMP_Text seeds = build.Ui.Caption("Seeds", card.rectTransform, Top, new Vector2(230f, HeaderY), new Vector2(210f, 80f),
                StageHud.ButtonSize, build.Colors.Ink, true);
            seeds.spriteAsset = build.Fonts.Icons;
            seeds.text = seed + " 0";
            (Button close, TMP_Text _) = build.Ui.PillButton("Close", card.rectTransform, Top, new Vector2(415f, HeaderY),
                new Vector2(110f, 100f), build.Colors.Unavailable, "X", (int)StageHud.ButtonSize, true);
            page.gameObject.SetActive(false);
            return new Sheet { Page = page, Card = card.rectTransform, Close = close, Seeds = seeds };
        }

        // Stretches a rect over its parent's height, centred, with a fixed width and the two margins.
        private static void Stretch(RectTransform rect, float width, float top, float bottom)
        {
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(-width * 0.5f, bottom);
            rect.offsetMax = new Vector2(width * 0.5f, -top);
        }

        // A rounded frame with the ink line that clips what it holds.
        private static RectTransform Frame(Pieces build, string name, RectTransform parent, Color fill)
        {
            Image frame = UiBuilder.Image(name, parent, build.Pill, Middle, Vector2.zero, new Vector2(Inner, 600f), fill);
            ClayUi.MakePill(frame, build.Pill, 110f);
            ClayUi.AddInkLine(frame, build.Colors.Ink, 5f);
            frame.raycastTarget = false;
            frame.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            return frame.rectTransform;
        }

        private static Image Picture(string name, RectTransform parent, Vector2 anchor, Vector2 position, Vector2 size)
        {
            Image image = UiBuilder.Image(name, parent, null, anchor, position, size, Color.white);
            image.preserveAspect = true;
            image.raycastTarget = false;
            return image;
        }

        // A thumbnail: the ring of the one chosen behind it, its picture, the lock's veil and its tag under it.
        private static ShopScreen.Thumb Thumb(Pieces build, string name, RectTransform parent, float x, float y)
        {
            Image face = UiBuilder.Image(name, parent, build.Pill, Bottom, new Vector2(x, y), new Vector2(ThumbSize, ThumbSize), Backdrop);
            ClayUi.MakePill(face, build.Pill, 70f);
            var button = face.gameObject.AddComponent<Button>();
            button.targetGraphic = face;
            var rect = face.rectTransform;
            Image ring = UiBuilder.Image("Selected", rect, build.Pill, Middle, Vector2.zero, new Vector2(ThumbSize + 18f, ThumbSize + 18f),
                build.Colors.Primary);
            ClayUi.MakePill(ring, build.Pill, 88f);
            ring.raycastTarget = false;
            Image inside = UiBuilder.Image("Inside", rect, build.Pill, Middle, Vector2.zero, new Vector2(ThumbSize - 8f, ThumbSize - 8f), Backdrop);
            ClayUi.MakePill(inside, build.Pill, 62f);
            ClayUi.AddInkLine(inside, build.Colors.Ink, 4f);
            inside.raycastTarget = false;
            inside.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            Image picture = Picture("Picture", inside.rectTransform, Middle, Vector2.zero, new Vector2(ThumbSize + 36f, ThumbSize + 36f));
            Image locked = UiBuilder.Image("Locked", inside.rectTransform, null, Middle, Vector2.zero, new Vector2(ThumbSize, ThumbSize),
                UiRoleColors.WithAlpha(build.Colors.Ink, 0.62f));
            locked.raycastTarget = false;
            TMP_Text tag = build.Ui.Caption("Tag", rect, Middle, new Vector2(0f, -ThumbSize * 0.5f - 34f), new Vector2(ThumbStep - 8f, 46f),
                StageHud.LineSize, build.Colors.Ink, true);
            tag.spriteAsset = build.Fonts.Icons;
            return new ShopScreen.Thumb
            {
                button = button, selected = ring.gameObject, picture = picture, locked = locked.gameObject, tag = tag,
            };
        }

        private static void SetThumbs(SerializedProperty list, ShopScreen.Thumb[] thumbs)
        {
            list.arraySize = thumbs.Length;
            for (int i = 0; i < thumbs.Length; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("button").objectReferenceValue = thumbs[i].button;
                entry.FindPropertyRelative("selected").objectReferenceValue = thumbs[i].selected;
                entry.FindPropertyRelative("picture").objectReferenceValue = thumbs[i].picture;
                entry.FindPropertyRelative("locked").objectReferenceValue = thumbs[i].locked;
                entry.FindPropertyRelative("tag").objectReferenceValue = thumbs[i].tag;
            }
        }

        private static MenuScreen Worlds(Pieces build, Sheet screen)
        {
            RectTransform list = UiBuilder.Stretch("List", screen.Card);
            list.anchorMin = list.anchorMax = Middle;
            int count = WorldsScreen.WorldNames.Length;
            list.sizeDelta = new Vector2(Inner, count * WorldStep);
            list.anchoredPosition = new Vector2(0f, -70f);
            var postcards = new WorldsScreen.Postcard[count];
            for (int i = 0; i < count; i++)
            {
                float y = -i * WorldStep;
                RectTransform frame = Frame(build, "Frame" + i, list, Color.white);
                frame.anchorMin = frame.anchorMax = Top;
                frame.anchoredPosition = new Vector2(0f, y - PostcardSize.y * 0.5f);
                frame.sizeDelta = PostcardSize;
                Image picture = Picture("Picture", frame, Middle, Vector2.zero, PostcardSize);
                picture.preserveAspect = false;
                float textY = y - PostcardSize.y - 78f;
                TMP_Text caption = build.Ui.Caption("Caption" + i, list, Top, new Vector2(-160f, textY), new Vector2(600f, 144f),
                    StageHud.ButtonSize, build.Colors.Ink, true);
                caption.spriteAsset = build.Fonts.Icons;
                caption.enableAutoSizing = true;
                caption.fontSizeMin = StageHud.LineSize * 0.6f;
                caption.text = GameTexts.Get(WorldsScreen.WorldNames[i]);
                (Button play, TMP_Text playLabel) = build.Ui.PillButton("Play" + i, list, Top, new Vector2(300f, textY),
                    new Vector2(280f, 104f), build.Colors.Primary, GameTexts.Get("common.play"), (int)StageHud.ButtonSize);
                build.Fixed(playLabel, "common.play");
                play.gameObject.SetActive(false);
                postcards[i] = new WorldsScreen.Postcard { picture = picture, caption = caption, play = play, resource = ResourceName(PostcardPaths[i]) };
            }

            var page = screen.Page.gameObject.AddComponent<WorldsScreen>();
            var data = new SerializedObject(page);
            SerializedProperty cards = data.FindProperty("postcards");
            cards.arraySize = count;
            for (int i = 0; i < count; i++)
            {
                SerializedProperty entry = cards.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("picture").objectReferenceValue = postcards[i].picture;
                entry.FindPropertyRelative("caption").objectReferenceValue = postcards[i].caption;
                entry.FindPropertyRelative("play").objectReferenceValue = postcards[i].play;
                entry.FindPropertyRelative("resource").stringValue = postcards[i].resource;
            }

            data.FindProperty("unseenTint").colorValue = Color.Lerp(build.Colors.Ink, Color.white, 0.25f);
            data.ApplyModifiedPropertiesWithoutUndo();
            return page;
        }

        private static MenuScreen Shop(Pieces build, Sheet screen, string seed)
        {
            RectTransform card = screen.Card;
            int count = ShopCatalog.TabNames.Length;
            float tabWidth = (Inner - (count - 1) * 12f) / count;
            var tabs = new Button[count];
            var faces = new Image[count];
            var labels = new TMP_Text[count];
            for (int i = 0; i < count; i++)
            {
                (Button tab, TMP_Text label) = build.Ui.PillButton("Tab" + (ShopTab)i, card, Top,
                    new Vector2(-Inner * 0.5f + tabWidth * 0.5f + i * (tabWidth + 12f), -215f), new Vector2(tabWidth, 84f),
                    build.Colors.Unavailable, GameTexts.Get(ShopCatalog.TabNames[i]), (int)StageHud.LineSize, true);
                tabs[i] = tab;
                faces[i] = tab.GetComponent<Image>();
                labels[i] = label;
            }

            // The showcase takes the height between the tabs and the item's name.
            RectTransform frame = Frame(build, "Showcase", card, Backdrop);
            Stretch(frame, Inner, 280f, 610f);
            Image picture = Picture("Picture", frame, Middle, Vector2.zero, new Vector2(Inner, 600f));
            picture.preserveAspect = false;
            var fit = picture.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectRatio = 1f;
            fit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;

            TMP_Text name = build.Ui.Caption("Name", card, Bottom, new Vector2(0f, 560f), new Vector2(Inner, 80f), StageHud.MoneySize,
                build.Colors.Ink, true);
            TMP_Text note = build.Ui.Caption("Note", card, Bottom, new Vector2(0f, 490f), new Vector2(Inner, 56f), StageHud.LineSize,
                build.Colors.Ink, true);
            var thumbs = new ShopScreen.Thumb[ShopCatalog.Slots];
            for (int i = 0; i < thumbs.Length; i++)
            {
                thumbs[i] = Thumb(build, "Item" + i, card, (i - (thumbs.Length - 1) * 0.5f) * ThumbStep, 350f);
            }

            (Button action, TMP_Text actionLabel) = build.Ui.PillButton("Buy", card, Bottom, new Vector2(0f, 115f),
                new Vector2(Inner, 140f), build.Colors.Primary, GameTexts.Get("shop.buy") + "  " + seed + " 6", (int)StageHud.MoneySize);
            actionLabel.spriteAsset = build.Fonts.Icons;

            var page = screen.Page.gameObject.AddComponent<ShopScreen>();
            var data = new SerializedObject(page);
            Set(data.FindProperty("tabs"), tabs);
            Set(data.FindProperty("tabFaces"), faces);
            Set(data.FindProperty("tabLabels"), labels);
            data.FindProperty("picture").objectReferenceValue = picture;
            data.FindProperty("pictureFit").objectReferenceValue = fit;
            data.FindProperty("itemName").objectReferenceValue = name;
            data.FindProperty("itemNote").objectReferenceValue = note;
            SetThumbs(data.FindProperty("thumbs"), thumbs);
            data.FindProperty("thumbStep").floatValue = ThumbStep;
            data.FindProperty("action").objectReferenceValue = action;
            data.FindProperty("actionFace").objectReferenceValue = action.GetComponent<Image>();
            data.FindProperty("actionLabel").objectReferenceValue = actionLabel;
            data.ApplyModifiedPropertiesWithoutUndo();
            return page;
        }

        private static MenuScreen Crew(Pieces build, Sheet screen)
        {
            RectTransform card = screen.Card;
            RectTransform frame = Frame(build, "LineUp", card, Backdrop);
            Stretch(frame, Inner, 165f, 900f);
            // Two rows of four, placed by the frame's shares so they grow with it; the back row is drawn first.
            var figures = new Image[8];
            for (int row = 1; row >= 0; row--)
            {
                for (int i = 0; i < 4; i++)
                {
                    Image figure = Picture("Figure" + row + i, frame, Middle, Vector2.zero, Vector2.zero);
                    float x = 0.15f + i * 0.22f + row * 0.04f;
                    float low = row == 0 ? 0.03f : 0.34f;
                    figure.rectTransform.anchorMin = new Vector2(x - 0.22f, low - 0.05f);
                    figure.rectTransform.anchorMax = new Vector2(x + 0.22f, low + 0.71f);
                    figures[row * 4 + i] = figure; // the front row first: the specials stand there
                }
            }

            TMP_Text working = build.Ui.Caption("Working", card, Bottom, new Vector2(0f, 862f), new Vector2(Inner, 56f), StageHud.ButtonSize,
                build.Colors.Ink, true);
            TMP_Text hatsTitle = build.Ui.Caption("HatsTitle", card, Bottom, new Vector2(0f, 796f), new Vector2(Inner, 52f), StageHud.LineSize,
                build.Colors.Ink, true);
            hatsTitle.text = GameTexts.Get("crew.hats");
            build.Fixed(hatsTitle, "crew.hats");
            var hats = new ShopScreen.Thumb[ShopCatalog.Slots];
            for (int i = 0; i < hats.Length; i++)
            {
                hats[i] = Thumb(build, "Hat" + i, card, (i - (hats.Length - 1) * 0.5f) * ThumbStep, 670f);
            }

            TMP_Text specialsTitle = build.Ui.Caption("SpecialsTitle", card, Bottom, new Vector2(0f, 506f), new Vector2(Inner, 52f),
                StageHud.LineSize, build.Colors.Ink, true);
            specialsTitle.text = GameTexts.Get("crew.specials");
            build.Fixed(specialsTitle, "crew.specials");
            var page = screen.Page.gameObject.AddComponent<CrewScreen>();
            var data = new SerializedObject(page);
            SerializedProperty specials = data.FindProperty("specials");
            specials.arraySize = ShopLooks.SpecialNames.Length;
            for (int i = 0; i < specials.arraySize; i++)
            {
                Image row = build.Ui.Card("Special" + i, card, Bottom, new Vector2(0f, 412f - i * 156f), new Vector2(Inner, 142f));
                row.raycastTarget = false;
                RectTransform rect = row.rectTransform;
                Image picture = Picture("Picture", rect, Middle, new Vector2(-Inner * 0.5f + 86f, 0f), new Vector2(132f, 132f));
                TMP_Text name = build.Ui.Caption("Name", rect, Middle, new Vector2(-75f, 26f), new Vector2(430f, 56f), StageHud.ButtonSize,
                    build.Colors.Ink, true);
                TMP_Text deed = build.Ui.Caption("Deed", rect, Middle, new Vector2(-75f, -30f), new Vector2(430f, 46f), StageHud.LineSize,
                    build.Colors.Ink, true);
                (Button button, TMP_Text label) = build.Ui.PillButton("See", rect, Middle, new Vector2(Inner * 0.5f - 150f, 0f),
                    new Vector2(264f, 100f), build.Colors.Unavailable, GameTexts.Get("crew.see_in_shop"), (int)StageHud.LineSize, true);
                SerializedProperty entry = specials.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("picture").objectReferenceValue = picture;
                entry.FindPropertyRelative("name").objectReferenceValue = name;
                entry.FindPropertyRelative("deed").objectReferenceValue = deed;
                entry.FindPropertyRelative("button").objectReferenceValue = button;
                entry.FindPropertyRelative("face").objectReferenceValue = button.GetComponent<Image>();
                entry.FindPropertyRelative("label").objectReferenceValue = label;
            }

            Set(data.FindProperty("lineUp"), figures);
            data.FindProperty("working").objectReferenceValue = working;
            SetThumbs(data.FindProperty("hats"), hats);
            data.ApplyModifiedPropertiesWithoutUndo();
            return page;
        }

        // The album (IR.15d): the grid of the nine paintings (the worlds in rows, the lights in columns) and, over it, the viewer of
        // one painting with the button that makes it the background. Both are built once; the screen switches between them.
        private static MenuScreen Album(Pieces build, Sheet screen)
        {
            RectTransform card = screen.Card;
            RectTransform grid = UiBuilder.Stretch("Grid", card);
            TMP_Text summary = build.Ui.Caption("Summary", grid, Top, new Vector2(0f, -170f), new Vector2(Inner, 60f), StageHud.LineSize,
                build.Colors.Ink, true);
            var cells = new AlbumScreen.Cell[PaintingCatalog.Count];
            const float step = 310f;
            for (int i = 0; i < cells.Length; i++)
            {
                int row = i / PaintingCatalog.Lights;
                int column = i % PaintingCatalog.Lights;
                float x = (column - 1) * step;
                float y = -(405f + row * 415f); // the top row starts under the header and the summary
                Image ring = UiBuilder.Image("Chosen" + i, grid, build.Pill, Top, new Vector2(x, y), new Vector2(AlbumCell.x + 20f, AlbumCell.y + 20f),
                    build.Colors.Primary);
                ClayUi.MakePill(ring, build.Pill, 60f);
                ring.raycastTarget = false;
                ring.gameObject.SetActive(false);
                (Button button, PaintingView view) = AlbumPicture(build, "Painting" + i, grid, new Vector2(x, y), AlbumCell, 50f);
                TMP_Text tag = build.Ui.Caption("Tag" + i, grid, Top, new Vector2(x, y - AlbumCell.y * 0.5f - 34f), new Vector2(step - 10f, 56f),
                    StageHud.LineSize, build.Colors.Ink, true);
                tag.enableAutoSizing = true;
                tag.fontSizeMin = StageHud.LineSize * 0.6f;
                cells[i] = new AlbumScreen.Cell { button = button, view = view, chosen = ring.gameObject, tag = tag };
            }

            RectTransform viewer = UiBuilder.Stretch("Viewer", card);
            TMP_Text viewerTitle = build.Ui.Caption("Name", viewer, Top, new Vector2(0f, -190f), new Vector2(Inner, 80f), StageHud.MoneySize,
                build.Colors.Ink, true);
            (Button bigButton, PaintingView viewerView) = AlbumPicture(build, "Big", viewer, new Vector2(0f, -250f - AlbumBig.y * 0.5f), AlbumBig, 70f);
            bigButton.interactable = false;
            TMP_Text note = build.Ui.Caption("Pieces", viewer, Top, new Vector2(0f, -250f - AlbumBig.y - 50f), new Vector2(Inner, 60f),
                StageHud.ButtonSize, build.Colors.Ink, true);
            (Button use, TMP_Text useLabel) = build.Ui.PillButton("Use", viewer, Top, new Vector2(0f, -250f - AlbumBig.y - 100f),
                new Vector2(Inner - 160f, 130f), build.Colors.Primary, GameTexts.Get("piece.use"), (int)StageHud.ButtonSize);
            (Button back, TMP_Text backLabel) = build.Ui.PillButton("Back", viewer, Top, new Vector2(0f, -250f - AlbumBig.y - 250f),
                new Vector2(420f, 110f), build.Colors.Unavailable, GameTexts.Get("album.back"), (int)StageHud.LineSize, true);
            viewer.gameObject.SetActive(false);

            var page = screen.Page.gameObject.AddComponent<AlbumScreen>();
            var data = new SerializedObject(page);
            SerializedProperty list = data.FindProperty("cells");
            list.arraySize = cells.Length;
            for (int i = 0; i < cells.Length; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("button").objectReferenceValue = cells[i].button;
                entry.FindPropertyRelative("view").objectReferenceValue = cells[i].view;
                entry.FindPropertyRelative("chosen").objectReferenceValue = cells[i].chosen;
                entry.FindPropertyRelative("tag").objectReferenceValue = cells[i].tag;
            }

            data.FindProperty("grid").objectReferenceValue = grid.gameObject;
            data.FindProperty("summary").objectReferenceValue = summary;
            data.FindProperty("viewer").objectReferenceValue = viewer.gameObject;
            data.FindProperty("viewerTitle").objectReferenceValue = viewerTitle;
            data.FindProperty("viewerView").objectReferenceValue = viewerView;
            data.FindProperty("viewerNote").objectReferenceValue = note;
            data.FindProperty("use").objectReferenceValue = use;
            data.FindProperty("useLabel").objectReferenceValue = useLabel;
            data.FindProperty("back").objectReferenceValue = back;
            data.FindProperty("backLabel").objectReferenceValue = backLabel;
            data.ApplyModifiedPropertiesWithoutUndo();
            return page;
        }

        // A painting's rounded frame with its picture, the covers of the pieces not earned and a button over all of it.
        private static (Button, PaintingView) AlbumPicture(Pieces build, string name, RectTransform parent, Vector2 position, Vector2 size, float round)
        {
            Image frame = UiBuilder.Image(name, parent, build.Pill, Top, position, size, Color.white);
            ClayUi.MakePill(frame, build.Pill, round);
            ClayUi.AddInkLine(frame, build.Colors.Ink, 4f);
            frame.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var button = frame.gameObject.AddComponent<Button>();
            button.targetGraphic = frame;
            Image picture = Picture("Picture", frame.rectTransform, Middle, Vector2.zero, size);
            picture.preserveAspect = false;
            return (button, StageHud.PaintingGrid(build.Ui, build.Colors, picture));
        }

        private static MenuScreen Settings(Pieces build, Sheet screen)
        {
            RectTransform card = screen.Card;
            string[] names = { "settings.music", "settings.sounds", "settings.vibration" };
            var page = screen.Page.gameObject.AddComponent<SettingsScreen>();
            var data = new SerializedObject(page);
            SerializedProperty switches = data.FindProperty("switches");
            switches.arraySize = names.Length;
            for (int i = 0; i < names.Length; i++)
            {
                Image row = build.Ui.Card("Row" + i, card, Top, new Vector2(0f, -260f - i * 170f), new Vector2(Inner, 144f));
                row.raycastTarget = false;
                TMP_Text name = build.Ui.Caption("Name", row.rectTransform, Middle, new Vector2(-190f, 0f), new Vector2(440f, 70f),
                    StageHud.ButtonSize, build.Colors.Ink, true);
                name.text = GameTexts.Get(names[i]);
                build.Fixed(name, names[i]);
                (Button button, TMP_Text label) = build.Ui.PillButton("Switch", row.rectTransform, Middle, new Vector2(280f, 0f),
                    new Vector2(300f, 100f), build.Colors.Primary, GameTexts.Get("settings.on"), (int)StageHud.ButtonSize);
                SerializedProperty entry = switches.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("button").objectReferenceValue = button;
                entry.FindPropertyRelative("face").objectReferenceValue = button.GetComponent<Image>();
                entry.FindPropertyRelative("label").objectReferenceValue = label;
            }

            (Button privacy, TMP_Text privacyLabel) = build.Ui.PillButton("PrivacyAds", card, Top, new Vector2(0f, -800f),
                new Vector2(Inner, 120f), build.Colors.Unavailable, GameTexts.Get("settings.privacy_ads"), (int)StageHud.ButtonSize, true);
            build.Fixed(privacyLabel, "settings.privacy_ads");
            (Button policy, TMP_Text policyLabel) = build.Ui.PillButton("Policy", card, Top, new Vector2(0f, -940f),
                new Vector2(Inner, 120f), build.Colors.Unavailable, GameTexts.Get("settings.privacy_policy"), (int)StageHud.ButtonSize, true);
            build.Fixed(policyLabel, "settings.privacy_policy");
            TMP_Text version = build.Ui.Caption("Version", card, Bottom, new Vector2(0f, 70f), new Vector2(Inner, 52f), StageHud.LineSize,
                build.Colors.Ink, true);
            // The music is AI-generated (D31): the credit says so, in the language chosen, above the version line.
            TMP_Text musicCredit = build.Ui.Caption("MusicCredit", card, Bottom, new Vector2(0f, 126f), new Vector2(Inner, 52f), StageHud.LineSize,
                build.Colors.Ink, true);
            build.Fixed(musicCredit, "settings.music_credit");
            data.FindProperty("privacyAds").objectReferenceValue = privacy;
            data.FindProperty("policy").objectReferenceValue = policy;
            data.FindProperty("policyUrl").stringValue = GameIdentity.PrivacyPolicyUrl;
            data.FindProperty("version").objectReferenceValue = version;
            data.ApplyModifiedPropertiesWithoutUndo();
            return page;
        }
    }
}
