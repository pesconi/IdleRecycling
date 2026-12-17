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

        private const float CardWidth = InnerFrame.PanelWidth;
        private const float Inner = CardWidth - 120f;
        private const float CardTop = 16f;
        private const float CardBottom = 16f;
        private const float HeaderY = -90f;
        private const float ThumbSize = 156f;
        private static readonly Vector2 AlbumCell = new Vector2(230f, 345f);
        private static readonly Vector2 AlbumBig = new Vector2(560f, 840f);
        private const float ThumbStep = 172f;
        // The album painting is portrait 2:3 (IR.15b); the frame keeps that shape at the band's height and sits in the middle of the page.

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
            public HomePanelBuilder.Context Cx;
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
                screens[i] = NewScreen(build, menu, ((MenuPage)i).ToString(), MenuHud.PageNames[i]);
            }

            HomeScreen homeScreen = HomePanelBuilder.Build(menu, fonts, build.Fixed);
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
            var inner = new InnerSkin(colors, fonts);
            foreach (Sheet sheet in screens)
            {
                inner.Apply(sheet.Page, sheet.Cx);
                // Every text of the screen can print the coin tag, the cards' captions included.
                foreach (TMP_Text text in sheet.Page.GetComponentsInChildren<TMP_Text>(true))
                {
                    text.spriteAsset = fonts.Icons;
                }

            }

            data.FindProperty("actionPlate").objectReferenceValue = inner.Action;
            data.FindProperty("softPlate").objectReferenceValue = inner.Soft;
            data.FindProperty("goldPlate").objectReferenceValue = inner.Gold;
            data.FindProperty("darkPlate").objectReferenceValue = inner.Dark;
            data.FindProperty("cream").colorValue = inner.Cream;
            data.FindProperty("ink").colorValue = colors.Ink;
            data.FindProperty("textOnColor").objectReferenceValue = fonts.OnColor;
            data.FindProperty("textOnCard").objectReferenceValue = fonts.OnCard;
            data.ApplyModifiedPropertiesWithoutUndo();

            var wiring = new SerializedObject(game);
            wiring.FindProperty("menu").objectReferenceValue = hud;
            wiring.ApplyModifiedPropertiesWithoutUndo();
            return seedsButton;
        }

        private static void Set(SerializedProperty list, Object[] values)
        {
            list.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }
        }

        // A screen: the shared frame (veil, header with back, title and seeds, kraft panel); the page's content goes in its body.
        private static Sheet NewScreen(Pieces build, RectTransform menu, string name, string titleKey)
        {
            InnerFrame.Frame frame = InnerFrame.Build(menu, build.Fonts, build.Fixed, name, titleKey);
            return new Sheet { Page = frame.Page, Card = frame.Body, Close = frame.Close, Seeds = frame.Seeds, Cx = frame.Cx };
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
            // IR.31: the veil of a closed world carries the padlock of the icon family, as the cards' wells do.
            Image padlock = UiBuilder.Image("Lock", locked.rectTransform, HomeArt.Ensure(out _)["Lock"], Middle, Vector2.zero,
                new Vector2(ThumbSize * 0.5f, ThumbSize * 0.5f), Color.white);
            padlock.raycastTarget = false;
            TMP_Text tag = build.Ui.Caption("Tag", rect, Middle, new Vector2(0f, -ThumbSize * 0.5f - 34f), new Vector2(ThumbSize, 46f),
                StageHud.LineSize, build.Colors.Ink, true);
            tag.spriteAsset = build.Fonts.Icons;
            tag.enableAutoSizing = true;
            tag.fontSizeMin = StageHud.LineSize * 0.55f;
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
            HomePanelBuilder.Context cx = screen.Cx;
            const float cardHeight = 500f;
            const float cardStep = 528f;
            int count = WorldsScreen.WorldNames.Length;
            var postcards = new WorldsScreen.Postcard[count];
            var cardRects = new RectTransform[count];
            for (int i = 0; i < count; i++)
            {
                // One cream card per world: the postcard big on top, the words and the play plate under it.
                RectTransform card = HomePanelBuilder.Node("World" + i, screen.Card, Top, Top, new Vector2(0f, -12f - i * cardStep),
                    new Vector2(InnerCards.CardWidth, cardHeight));
                HomePanelBuilder.Art(card, "Shadow", cx.Sprites["ShadowCard"], Middle, new Vector2(0f, -10f),
                    new Vector2(InnerCards.CardWidth + 48f, cardHeight + 48f), Color.white, true).raycastTarget = false;
                HomePanelBuilder.FaceLayer(card, cx.Sprites["SmallCream"]).raycastTarget = false;
                RectTransform frame = Frame(build, "Frame" + i, card, Color.white);
                frame.anchorMin = frame.anchorMax = Top;
                frame.sizeDelta = new Vector2(InnerCards.CardWidth - 48f, 250f);
                frame.anchoredPosition = new Vector2(0f, -24f - 125f);
                Image picture = Picture("Picture", frame, Middle, Vector2.zero, frame.sizeDelta);
                picture.preserveAspect = false;
                TMP_Text caption = build.Ui.Caption("Caption" + i, card, Bottom, new Vector2(-440f + 24f + 285f, 30f + 75f), new Vector2(570f, 150f),
                    StageHud.ButtonSize, build.Colors.Ink, true);
                caption.spriteAsset = build.Fonts.Icons;
                caption.enableAutoSizing = true;
                caption.fontSizeMin = StageHud.LineSize * 0.6f;
                caption.text = GameTexts.Get(WorldsScreen.WorldNames[i]);
                Button play = HomePanelBuilder.Plate(cx, "Play" + i, card, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-24f, 26f),
                    new Vector2(264f, 136f), "SmallAction", "ShadowChip", new Vector2(32f, 32f), 10f, 8f);
                TMP_Text playLabel = InnerCards.Label(cx, (RectTransform)play.transform, 50f);
                playLabel.text = GameTexts.Get("common.play");
                build.Fixed(playLabel, "common.play");
                play.gameObject.SetActive(false);
                // a world not open: a shut plate in the same place, so the card shows what it is by shape
                Button shut = HomePanelBuilder.Plate(cx, "Shut" + i, card, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-24f, 26f),
                    new Vector2(264f, 136f), "GearPlate", "ShadowChip", new Vector2(32f, 32f), 10f, 8f);
                shut.interactable = false;
                HomePanelBuilder.Art((RectTransform)shut.transform, "Lock", cx.Sprites["Lock"], new Vector2(0f, 0.5f), new Vector2(54f, 4f),
                    new Vector2(64f, 64f), Color.white, false).raycastTarget = false;
                TMP_Text shutLabel = InnerCards.Label(cx, (RectTransform)shut.transform, 40f);
                shutLabel.rectTransform.offsetMin = new Vector2(92f, shutLabel.rectTransform.offsetMin.y);
                shutLabel.text = GameTexts.Get("worlds.soon");
                build.Fixed(shutLabel, "worlds.soon");
                shut.gameObject.SetActive(false);
                cardRects[i] = card;
                postcards[i] = new WorldsScreen.Postcard { picture = picture, caption = caption, play = play, locked = shut.gameObject, resource = ResourceName(PostcardPaths[i]) };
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
                entry.FindPropertyRelative("locked").objectReferenceValue = postcards[i].locked;
                entry.FindPropertyRelative("resource").stringValue = postcards[i].resource;
            }

            Spread(screen.Card, cardRects, 28f, 130f, 0f);
            data.FindProperty("unseenTint").colorValue = Color.Lerp(build.Colors.Ink, Color.white, 0.25f);
            data.ApplyModifiedPropertiesWithoutUndo();
            return page;
        }

        // The icon of each shop tab, in the order of ShopCatalog.TabNames.
        private static readonly string[] TabIcons = { "Hat", "Brush", "Sparkle", "Gift" };

        private static MenuScreen Shop(Pieces build, Sheet screen, string seed)
        {
            HomePanelBuilder.Context cx = screen.Cx;
            RectTransform body = screen.Card;
            int count = ShopCatalog.TabNames.Length;
            const float tabGap = 14f;
            float tabWidth = (InnerCards.CardWidth - (count - 1) * tabGap) / count;
            RectTransform tabRow = HomePanelBuilder.Node("Tabs", body, Top, Top, new Vector2(0f, -12f), new Vector2(InnerCards.CardWidth, 124f));
            var tabs = new Button[count];
            var faces = new Image[count];
            var labels = new TMP_Text[count];
            for (int i = 0; i < count; i++)
            {
                Button tab = HomePanelBuilder.Plate(cx, "Tab" + (ShopTab)i, tabRow, Top, Top,
                    new Vector2(-InnerCards.CardWidth * 0.5f + tabWidth * 0.5f + i * (tabWidth + tabGap), 0f), new Vector2(tabWidth, 124f),
                    "GearPlate", "ShadowChip", new Vector2(24f, 24f), 8f, 6f);
                tabs[i] = tab;
                faces[i] = (Image)tab.targetGraphic;
                labels[i] = InnerCards.Label(cx, (RectTransform)tab.transform, 40f);
                // the tab's icon over its word (IR.28): the family's hat, palette, sparkle and gift
                HomePanelBuilder.Art((RectTransform)tab.transform, "Icon", cx.Sprites[TabIcons[i]], Top, new Vector2(0f, -34f), new Vector2(60f, 60f),
                    Color.white, false).raycastTarget = false;
                labels[i].rectTransform.offsetMin = new Vector2(8f, 6f);
                labels[i].rectTransform.offsetMax = new Vector2(-8f, -66f);
                InnerCards.Fit(labels[i], 36f, 22f);
            }

            var cards = new InnerCards.Card[ShopCatalog.Slots];
            for (int i = 0; i < cards.Length; i++)
            {
                cards[i] = InnerCards.NewCard(cx, body, "Item" + i, new Vector2(0f, -(12f + 124f + 28f) - i * InnerCards.CardStep),
                    InnerCards.CardHeight, true);
                InnerCards.Texts(cx, ref cards[i], 70f, 36f, InnerCards.CardWidth - InnerCards.TextLeft - InnerCards.ActionWidth - 44f, 84f);
                InnerCards.Pill(cx, ref cards[i], new Vector2(0f, -78f));
            }

            var spread = new RectTransform[cards.Length + 1];
            spread[0] = tabRow;
            for (int i = 0; i < cards.Length; i++)
            {
                spread[i + 1] = cards[i].Root;
            }

            Spread(body, spread, 28f, 120f, 0f);

            var page = screen.Page.gameObject.AddComponent<ShopScreen>();
            var data = new SerializedObject(page);
            Set(data.FindProperty("tabs"), tabs);
            Set(data.FindProperty("tabFaces"), faces);
            Set(data.FindProperty("tabLabels"), labels);
            SerializedProperty list = data.FindProperty("cards");
            list.arraySize = cards.Length;
            for (int i = 0; i < cards.Length; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("root").objectReferenceValue = cards[i].Root;
                entry.FindPropertyRelative("rim").objectReferenceValue = cards[i].Rim.gameObject;
                entry.FindPropertyRelative("picture").objectReferenceValue = cards[i].Picture;
                entry.FindPropertyRelative("locked").objectReferenceValue = cards[i].Locked;
                entry.FindPropertyRelative("name").objectReferenceValue = cards[i].Name;
                entry.FindPropertyRelative("note").objectReferenceValue = cards[i].Note;
                entry.FindPropertyRelative("pill").objectReferenceValue = cards[i].Pill.gameObject;
                entry.FindPropertyRelative("pillFace").objectReferenceValue = cards[i].PillFace;
                entry.FindPropertyRelative("price").objectReferenceValue = cards[i].Price;
                entry.FindPropertyRelative("action").objectReferenceValue = cards[i].Action;
                entry.FindPropertyRelative("face").objectReferenceValue = cards[i].Face;
                entry.FindPropertyRelative("label").objectReferenceValue = cards[i].Label;
            }

            SerializedProperty bonusIcons = data.FindProperty("bonusIcons");
            bonusIcons.arraySize = 2;
            bonusIcons.GetArrayElementAtIndex(0).objectReferenceValue = cx.Sprites["CrewBonus"];
            bonusIcons.GetArrayElementAtIndex(1).objectReferenceValue = cx.Sprites["CoinBonus"];
            data.FindProperty("brick").colorValue = new Color(0.62f, 0.16f, 0.1f, 1f);
            data.FindProperty("ink").colorValue = build.Colors.Ink;
            data.ApplyModifiedPropertiesWithoutUndo();
            return page;
        }

        private static MenuScreen Crew(Pieces build, Sheet screen)
        {
            HomePanelBuilder.Context cx = screen.Cx;
            RectTransform card = screen.Card;
            // From the bottom up: the specials' cards, their title, the hats' cream card, the count, and the stage over all the rest.
            const float specialStep = 210f;
            const float specialHeight = 190f;
            const float specialsBottom = 20f;
            float specialsTop = specialsBottom + ShopLooks.SpecialNames.Length * specialStep - (specialStep - specialHeight);
            const float hatsHeight = 310f;
            float hatsBottom = specialsTop + 92f;
            float hatsTop = hatsBottom + hatsHeight;
            RectTransform frame = Frame(build, "LineUp", card, Backdrop);
            Stretch(frame, InnerCards.CardWidth, 10f, hatsTop + 112f);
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

            TMP_Text working = build.Ui.Caption("Working", card, Bottom, new Vector2(0f, hatsTop + 56f), new Vector2(Inner, 56f), StageHud.ButtonSize,
                build.Colors.Ink, true);
            RectTransform hatsCard = HomePanelBuilder.Node("HatsCard", card, Bottom, Bottom, new Vector2(0f, hatsBottom),
                new Vector2(InnerCards.CardWidth, hatsHeight));
            HomePanelBuilder.Art(hatsCard, "Shadow", cx.Sprites["ShadowCard"], Middle, new Vector2(0f, -10f),
                new Vector2(InnerCards.CardWidth + 48f, hatsHeight + 48f), Color.white, true).raycastTarget = false;
            HomePanelBuilder.FaceLayer(hatsCard, cx.Sprites["SmallCream"]).raycastTarget = false;
            TMP_Text hatsTitle = build.Ui.Caption("HatsTitle", card, Bottom, new Vector2(0f, hatsTop - 38f), new Vector2(Inner, 52f), StageHud.LineSize,
                build.Colors.Ink, true);
            hatsTitle.text = GameTexts.Get("crew.hats");
            build.Fixed(hatsTitle, "crew.hats");
            var hats = new ShopScreen.Thumb[ShopCatalog.Slots];
            for (int i = 0; i < hats.Length; i++)
            {
                hats[i] = Thumb(build, "Hat" + i, card, (i - (hats.Length - 1) * 0.5f) * ThumbStep, hatsTop - 84f - ThumbSize * 0.5f);
            }

            TMP_Text specialsTitle = build.Ui.Caption("SpecialsTitle", card, Bottom, new Vector2(0f, specialsTop + 46f), new Vector2(Inner, 52f),
                StageHud.LineSize, build.Colors.Ink, true);
            specialsTitle.text = GameTexts.Get("crew.specials");
            build.Fixed(specialsTitle, "crew.specials");
            RectTransform list = HomePanelBuilder.Node("Specials", card, Bottom, Bottom, new Vector2(0f, specialsBottom),
                new Vector2(InnerCards.CardWidth, specialsTop - specialsBottom));
            var page = screen.Page.gameObject.AddComponent<CrewScreen>();
            var data = new SerializedObject(page);
            SerializedProperty specials = data.FindProperty("specials");
            specials.arraySize = ShopLooks.SpecialNames.Length;
            for (int i = 0; i < specials.arraySize; i++)
            {
                InnerCards.Card row = InnerCards.NewCard(cx, list, "Special" + i, new Vector2(0f, -i * specialStep), specialHeight, true);
                row.Rim.gameObject.SetActive(false);
                row.Locked.SetActive(false);
                InnerCards.Texts(cx, ref row, 40f, 8f, InnerCards.CardWidth - InnerCards.TextLeft - InnerCards.ActionWidth - 44f, 60f);
                SerializedProperty entry = specials.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("picture").objectReferenceValue = row.Picture;
                entry.FindPropertyRelative("name").objectReferenceValue = row.Name;
                entry.FindPropertyRelative("deed").objectReferenceValue = row.Note;
                entry.FindPropertyRelative("button").objectReferenceValue = row.Action;
                entry.FindPropertyRelative("face").objectReferenceValue = row.Face;
                entry.FindPropertyRelative("label").objectReferenceValue = row.Label;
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
            // The progress card: a cream plate with a seed-gold ring, the count in big letters.
            HomePanelBuilder.Context cx = screen.Cx;
            RectTransform progress = HomePanelBuilder.Node("Progress", grid, Top, Top, new Vector2(0f, -12f), new Vector2(InnerCards.CardWidth, 150f));
            HomePanelBuilder.Art(progress, "Shadow", cx.Sprites["ShadowCard"], Middle, new Vector2(0f, -10f), new Vector2(InnerCards.CardWidth + 48f, 198f), Color.white, true);
            HomePanelBuilder.FaceLayer(progress, cx.Sprites["SmallCream"]);
            HomePanelBuilder.Art(progress, "Album", cx.Sprites["Album"], Middle, new Vector2(-InnerCards.CardWidth * 0.5f + 100f, 0f), new Vector2(96f, 96f), Color.white, false);
            TMP_Text summary = HomePanelBuilder.Words(progress, "Summary", cx.Fonts.Font, cx.Fonts.OnCard, string.Empty, 56f, build.Colors.Ink,
                TextAlignmentOptions.Center, Middle, new Vector2(60f, 0f), new Vector2(InnerCards.CardWidth - 260f, 110f));
            var cells = new AlbumScreen.Cell[PaintingCatalog.Count];
            const float step = 310f;
            for (int i = 0; i < cells.Length; i++)
            {
                int row = i / PaintingCatalog.Lights;
                int column = i % PaintingCatalog.Lights;
                float x = (column - 1) * step;
                float y = -(12f + 150f + 44f + AlbumCell.y * 0.5f + row * 440f); // centre of the painting, under the progress card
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
            TMP_Text viewerTitle = build.Ui.Caption("Name", viewer, Top, new Vector2(0f, -40f), new Vector2(Inner, 80f), StageHud.MoneySize,
                build.Colors.Ink, true);
            (Button bigButton, PaintingView viewerView) = AlbumPicture(build, "Big", viewer, new Vector2(0f, -130f - AlbumBig.y * 0.5f), AlbumBig, 70f);
            bigButton.interactable = false;
            TMP_Text note = build.Ui.Caption("Pieces", viewer, Top, new Vector2(0f, -130f - AlbumBig.y - 50f), new Vector2(Inner, 60f),
                StageHud.ButtonSize, build.Colors.Ink, true);
            (Button use, TMP_Text useLabel) = build.Ui.PillButton("Use", viewer, Top, new Vector2(0f, -130f - AlbumBig.y - 100f),
                new Vector2(Inner - 160f, 130f), build.Colors.Primary, GameTexts.Get("piece.use"), (int)StageHud.ButtonSize);
            (Button back, TMP_Text backLabel) = build.Ui.PillButton("Back", viewer, Top, new Vector2(0f, -130f - AlbumBig.y - 250f),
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
            return (button, StageHud.PaintingGrid(build.Ui, build.Colors, picture, HomeArt.Ensure(out _)["Question"]));
        }

        private static MenuScreen Settings(Pieces build, Sheet screen)
        {
            HomePanelBuilder.Context cx = screen.Cx;
            RectTransform card = screen.Card;
            string[] names = { "settings.music", "settings.sounds", "settings.vibration" };
            var page = screen.Page.gameObject.AddComponent<SettingsScreen>();
            var data = new SerializedObject(page);
            SerializedProperty switches = data.FindProperty("switches");
            switches.arraySize = names.Length;
            const float rowHeight = 240f;
            const float rowStep = 264f;
            for (int i = 0; i < names.Length; i++)
            {
                RectTransform row = HomePanelBuilder.Node("Group" + i, card, Top, Top, new Vector2(0f, -(12f + i * rowStep)),
                    new Vector2(InnerCards.CardWidth, rowHeight));
                HomePanelBuilder.Art(row, "Shadow", cx.Sprites["ShadowCard"], Middle, new Vector2(0f, -10f),
                    new Vector2(InnerCards.CardWidth + 48f, rowHeight + 48f), Color.white, true);
                HomePanelBuilder.FaceLayer(row, cx.Sprites["SmallCream"]);
                // the well with the leaf, so the row has a picture like the shop's
                RectTransform well = HomePanelBuilder.Node("Well", row, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(24f, 0f),
                    new Vector2(rowHeight - 48f, rowHeight - 48f));
                HomePanelBuilder.Picture(well.gameObject, cx.Sprites["SmallCream"], InnerCards.WellTint, true);
                HomePanelBuilder.Art(well, "Icon", cx.Sprites[i == 0 ? "Music" : i == 1 ? "Sound" : "Vibration"], Middle, Vector2.zero,
                    new Vector2(110f, 110f), Color.white, false);
                TMP_Text name = HomePanelBuilder.Words(row, "Name", cx.Fonts.Font, cx.Fonts.OnCard, GameTexts.Get(names[i]), 60f, build.Colors.Ink,
                    TextAlignmentOptions.Left, new Vector2(0f, 0.5f), new Vector2(rowHeight, 0f), new Vector2(330f, 120f));
                InnerCards.Fit(name, 60f, 34f);
                build.Fixed(name, names[i]);
                Button button = HomePanelBuilder.Plate(cx, "Switch", row, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-28f, 0f),
                    new Vector2(300f, 140f), "GearPlate", "ShadowChip", new Vector2(24f, 24f), 8f, 6f);
                TMP_Text label = InnerCards.Label(cx, (RectTransform)button.transform, 46f);
                SerializedProperty entry = switches.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("button").objectReferenceValue = button;
                entry.FindPropertyRelative("face").objectReferenceValue = button.targetGraphic;
                entry.FindPropertyRelative("label").objectReferenceValue = label;
            }

            var spread = new RectTransform[names.Length + 2];
            for (int i = 0; i < names.Length; i++)
            {
                spread[i] = (RectTransform)card.Find("Group" + i);
            }

            float below = 0f;
            Button privacy = InfoPlate(cx, build, card, "PrivacyAds", "settings.privacy_ads", below, "Shield");
            Button policy = InfoPlate(cx, build, card, "Policy", "settings.privacy_policy", below, "Shield");
            spread[names.Length] = (RectTransform)privacy.transform;
            spread[names.Length + 1] = (RectTransform)policy.transform;
            Spread(card, spread, 24f, 110f, 190f);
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

        // The items of an inner screen spread down its body on the tall phones (ListSpread).
        private static void Spread(RectTransform body, RectTransform[] items, float gap, float extra, float reserve)
        {
            body.gameObject.AddComponent<ListSpread>().Setup(items, gap, extra, reserve, 12f);
        }

        // A full-width cream plate with ink words, for the links of the settings.
        private static Button InfoPlate(HomePanelBuilder.Context cx, Pieces build, RectTransform parent, string name, string key, float y, string icon)
        {
            Button plate = HomePanelBuilder.Plate(cx, name, parent, Top, Top, new Vector2(0f, y), new Vector2(InnerCards.CardWidth, 132f),
                "SmallCream", "ShadowChip", new Vector2(24f, 24f), 8f, 6f);
            TMP_Text label = InnerCards.Label(cx, (RectTransform)plate.transform, 50f);
            label.color = build.Colors.Ink;
            label.rectTransform.offsetMin = new Vector2(120f, label.rectTransform.offsetMin.y);
            HomePanelBuilder.Art((RectTransform)plate.transform, "Icon", cx.Sprites[icon], new Vector2(0f, 0.5f), new Vector2(76f, 2f), new Vector2(84f, 84f),
                Color.white, false).raycastTarget = false;
            label.text = GameTexts.Get(key);
            build.Fixed(label, key);
            return plate;
        }
    }
}
