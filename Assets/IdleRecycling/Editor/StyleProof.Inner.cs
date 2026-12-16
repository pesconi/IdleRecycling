using System;
using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The A/B proof of the inner screens (IR.27b): the shop (hats tab) and the album, built on the system of
    /// docs/style-guide.md section 11 (park under a warm veil, header with back, 3D gold title and seeds, kraft panel,
    /// gold tabs, cream list cards with every state, a vitrine where the screen is tall enough), 4 shapes by language.
    /// </summary>
    public static partial class StyleProof
    {
        private const float Margin = 60f;
        private const float Gap = 24f;
        private const float HeaderBottom = 232f;

        private static readonly string[] Screens = { "shop", "album" };

        public static void RunInnerAndQuit()
        {
            try
            {
                string folder = ReadFolder(Environment.GetCommandLineArgs(), @"C:\temp\idlerecycling\shots-ir27b");
                List<string> problems = RunInner(folder);
                foreach (string problem in problems)
                {
                    Debug.LogError("[IdleRecycling] inner proof: " + problem);
                }

                Debug.Log("[IdleRecycling] " + (problems.Count == 0 ? "PASS" : "FAIL") + " inner proof");
                EditorApplication.Exit(problems.Count == 0 ? 0 : 1);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL inner proof");
                EditorApplication.Exit(1);
            }
        }

        public static List<string> RunInner(string folder)
        {
            Directory.CreateDirectory(folder);
            Texture2D[] parks = Parks();
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath) ?? throw new InvalidOperationException("no font at " + FontPath);
            var problems = new List<string>();
            ScreenFit.CheckEveryLanguage(GameTexts.Set, (language, found) =>
            {
                foreach (string screen in Screens)
                {
                    foreach (Look look in Enum.GetValues(typeof(Look)))
                    {
                        Texture2D sheet = ScreenFit.NewSheet(SheetGap);
                        sheet.hideFlags = HideFlags.HideAndDontSave;
                        for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
                        {
                            Texture2D park = parks[shape];
                            Skin skin = Skin.Of(look);
                            Action<RectTransform> build = screen == "shop"
                                ? (Action<RectTransform>)(root => BuildShop(root, skin, park))
                                : root => BuildAlbum(root, skin, park);
                            string where = screen + " " + look + " " + ScreenFit.ShapeNames[shape];
                            RenderTexture target = Render(ScreenFit.Heights[shape], build, true, found, where);
                            ScreenFit.Paste(target, sheet, shape, SheetGap);
                            Save(target, Path.Combine(folder, $"{screen}-{look}-{language}-{ScreenFit.ShapeNames[shape]}.jpg"));
                            target.Release();
                        }

                        File.WriteAllBytes(Path.Combine(folder, $"{screen}-{look}-{language}-sheet.jpg"), sheet.EncodeToJPG(90));
                        UnityEngine.Object.DestroyImmediate(sheet);
                    }
                }
            }, problems);
            return problems;
        }

        // ---- the frame every inner screen shares: park, veil, header ----

        private static void Backdrop(RectTransform root, Skin skin, Texture2D park)
        {
            RawImage scene = Stretch("Park", root).gameObject.AddComponent<RawImage>();
            scene.texture = park;
            scene.raycastTarget = false;
            Picture(Stretch("Veil", root), null, skin.Rich ? new Color(0.16f, 0.10f, 0.04f, 0.42f) : new Color(0.13f, 0.09f, 0.05f, 0.55f), false);
            RectTransform top = Stretch("TopFade", root);
            top.anchorMin = new Vector2(0f, 1f);
            top.pivot = new Vector2(0.5f, 1f);
            top.sizeDelta = new Vector2(0f, 420f);
            Picture(top, skin.Top, Color.white, false);
            if (skin.Rich)
            {
                Picture(Node("TitleGlow", root, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -130f), new Vector2(1100f, 520f)), skin.Glow, new Color(1f, 0.94f, 0.66f, 0.5f), false);
            }
        }

        private static void Header(RectTransform root, Skin skin, string titleKey, bool seeds)
        {
            RectTransform back = PlateButton("Back", root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(Margin, -64f), new Vector2(144f, 144f), skin.GearPlate, skin.ShadowGear, new Vector2(32f, 32f), 10f);
            Icon(back, skin.Back, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), 104f);
            float titleWidth = seeds ? 400f : 640f;
            float titleX = 0f;
            Title(root, skin, GameTexts.Get(titleKey), new Vector2(titleX, -48f), new Vector2(titleWidth, 176f), 136f, skin.TitleTop, skin.TitleBottom);
            if (seeds)
            {
                RectTransform chip = PlateButton("Seeds", root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-Margin, -76f), new Vector2(280f, 120f), skin.ChipPlate, skin.ShadowChip, new Vector2(32f, 32f), 10f);
                Icon(chip, skin.Seed, new Vector2(0f, 0.5f), new Vector2(64f, 4f), 92f);
                RectTransform count = Node("Count", chip, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-32f, 2f), new Vector2(140f, 90f));
                Words(count, "41", 76f, skin.Colors.Ink, TextAlignmentOptions.Right);
            }

            if (skin.Rich)
            {
                Icon(root, skin.Star, new Vector2(0.5f, 1f), new Vector2(seeds ? -330f : -360f, -70f), 56f);
                Icon(root, skin.Leaf, new Vector2(0.5f, 1f), new Vector2(seeds ? 150f : 330f, -200f), 72f);
            }
        }

        // A sliced plate with its soft shadow, not pressable (panels, cards, strips).
        private static RectTransform Slab(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size, Sprite face, Sprite shadow, float grow, float drop)
        {
            RectTransform holder = Node(name, parent, anchor, pivot, position, size);
            if (shadow != null)
            {
                Picture(Node("Shadow", holder, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -drop), size + new Vector2(grow, grow)), shadow, Color.white, true);
            }

            Picture(Stretch("Face", holder), face, Color.white, true);
            return holder;
        }

        private static RectTransform Label(Transform parent, string content, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size, float fontSize, Color color, TextAlignmentOptions alignment, float outline = 0f, Color? outlineColor = null)
        {
            RectTransform node = Node("Words", parent, anchor, pivot, position, size);
            Words(node, content, fontSize, color, alignment, outline, outlineColor);
            return node;
        }

        // ---- the shop: hats tab ----

        private enum Offer { Owned, Worn, Buy, Locked }

        private static void BuildShop(RectTransform root, Skin skin, Texture2D park)
        {
            Palette c = skin.Colors;
            Backdrop(root, skin, park);
            Header(root, skin, "menu.shop", true);
            float height = root.rect.height;

            // the list, from the bottom: kraft panel with five cards and the tab's note, the tabs on its top edge
            const float cardHeight = 216f;
            const float noteHeight = 96f;
            float inner = 5f * cardHeight + 4f * Gap + Gap + noteHeight;
            float panelHeight = inner + 2f * 32f;
            RectTransform panel = Slab("Panel", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, Margin), new Vector2(960f, panelHeight), skin.NavBar, skin.ShadowBar, 36f, 12f);
            string[] names = { "hat.none", "hat.hardhat", "hat.cap", "hat.miner", "hat.straw" };
            Offer[] offers = { Offer.Owned, Offer.Worn, Offer.Owned, Offer.Buy, Offer.Locked };
            int[] prices = { 0, 6, 9, 14, 20 };
            for (int i = 0; i < names.Length; i++)
            {
                float y = -32f - i * (cardHeight + Gap);
                string after = i > 0 ? GameTexts.Get(names[i - 1]) : string.Empty;
                ShopCard(panel, skin, new Vector2(0f, y), new Vector2(896f, cardHeight), i, names[i], offers[i], prices[i], after);
            }

            RectTransform note = Slab("Note", panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 32f), new Vector2(896f, noteHeight), skin.MissionPlate, null, 0f, 0f);
            note.Find("Face").GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.92f);
            Icon(note, skin.Leaf, new Vector2(0f, 0.5f), new Vector2(56f, 0f), 60f);
            Label(note, GameTexts.Get("shop.note.hat"), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(30f, 0f), new Vector2(760f, 56f), 38f, Color.Lerp(c.Ink, c.KraftBase, 0.3f), TextAlignmentOptions.Left);

            float tabsBottom = Margin + panelHeight + 12f;
            string[] tabs = ShopCatalog.TabNames;
            float tabWidth = (960f - 3f * Gap) / 4f;
            for (int i = 0; i < tabs.Length; i++)
            {
                bool chosen = i == 0;
                float x = -480f + tabWidth / 2f + i * (tabWidth + Gap);
                Vector2 size = new Vector2(tabWidth, chosen ? 128f : 120f);
                RectTransform tab = PlateButton("Tab-" + tabs[i], root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(x, tabsBottom), size, chosen ? skin.SmallGold : skin.GearPlate, skin.ShadowChip, new Vector2(24f, 24f), 8f);
                Words(tab, GameTexts.Get(tabs[i]), 44f, chosen ? c.Ink : c.Cream, TextAlignmentOptions.Center, chosen ? 0f : 0.22f, c.Ink).margin = new Vector4(16f, 0f, 16f, 6f);
            }

            // the vitrine: the crew's current hat, big, where the screen is tall enough for it
            float tabsTop = tabsBottom + 128f;
            float room = height - HeaderBottom - tabsTop - Gap;
            if (room >= 300f)
            {
                float size = Mathf.Min(room - 40f, 560f);
                float centre = tabsTop + room / 2f;
                if (skin.Rich)
                {
                    Picture(Node("Glow", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, centre), new Vector2(size * 1.8f, size * 1.3f)), skin.Glow, new Color(1f, 0.95f, 0.7f, 0.55f), false);
                }

                Picture(Node("Floor", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, centre - size * 0.42f), new Vector2(size * 0.9f, size * 0.22f)), skin.ShadowChip, new Color(1f, 1f, 1f, 0.9f), true);
                RawImage figure = Node("Figure", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, centre), new Vector2(size, size)).gameObject.AddComponent<RawImage>();
                figure.texture = Resources.Load<Texture2D>(ShopCatalog.Figure(1, 0));
                figure.raycastTarget = false;
            }
        }

        private static void ShopCard(RectTransform panel, Skin skin, Vector2 position, Vector2 size, int hat, string nameKey, Offer offer, int price, string after)
        {
            Palette c = skin.Colors;
            bool worn = offer == Offer.Worn;
            bool locked = offer == Offer.Locked;
            RectTransform card = Slab("Card-" + nameKey, panel, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), position, size, skin.Card, null, 0f, 0f);
            if (worn)
            {
                Image rim = Picture(Node("Rim", card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size + new Vector2(20f, 20f)), skin.SmallGold, Color.white, true);
                rim.transform.SetAsFirstSibling();
            }

            // the well: a darker cream pocket that holds the figure
            RectTransform well = Node("Well", card, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(20f, 0f), new Vector2(184f, 184f));
            Picture(well, skin.SmallCream, new Color(0.86f, 0.74f, 0.55f, 1f), true);
            RawImage figure = Node("Figure", well, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 4f), new Vector2(184f, 184f)).gameObject.AddComponent<RawImage>();
            figure.texture = Resources.Load<Texture2D>(ShopCatalog.Figure(hat, 0));
            figure.raycastTarget = false;
            if (locked)
            {
                figure.color = new Color(0.25f, 0.2f, 0.16f, 0.85f);
                Icon(well, skin.Lock, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), 88f);
            }

            Color ink = c.Ink;
            Color soft = Color.Lerp(c.Ink, c.KraftBase, 0.35f);
            Label(card, GameTexts.Get(nameKey), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(228f, -30f), new Vector2(380f, 66f), 54f, locked ? soft : ink, TextAlignmentOptions.Left);
            RectTransform line = Node("Line", card, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(228f, 34f), new Vector2(380f, 64f));
            switch (offer)
            {
                case Offer.Buy:
                case Offer.Locked:
                    RectTransform pill = Slab("Price", line, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(176f, 64f), skin.PillGold, null, 0f, 0f);
                    if (locked)
                    {
                        pill.Find("Face").GetComponent<Image>().color = new Color(0.8f, 0.76f, 0.7f, 1f);
                    }

                    Icon(pill, skin.Seed, new Vector2(0f, 0.5f), new Vector2(36f, 2f), 56f);
                    Label(pill, price.ToString(), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-20f, 2f), new Vector2(100f, 54f), 46f, ink, TextAlignmentOptions.Right);
                    break;
                case Offer.Worn:
                    Label(line, GameTexts.Get("seeds.worn"), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(380f, 56f), 44f, c.LeafBase, TextAlignmentOptions.Left);
                    break;
                default:
                    Label(line, GameTexts.Get("shop.owned"), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(380f, 56f), 44f, soft, TextAlignmentOptions.Left);
                    break;
            }

            // the action on the right, a full 120 touch target
            Vector2 actionSize = new Vector2(232f, 120f);
            Vector2 actionAt = new Vector2(-24f, 0f);
            switch (offer)
            {
                case Offer.Buy:
                {
                    RectTransform buy = PlateButton("Buy", card, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), actionAt, actionSize, skin.SmallAction, skin.ShadowChip, new Vector2(24f, 24f), 8f);
                    Words(buy, GameTexts.Get("shop.buy"), 48f, Color.white, TextAlignmentOptions.Center, 0.24f, ink).margin = new Vector4(14f, 0f, 14f, 6f);
                    break;
                }
                case Offer.Owned:
                {
                    RectTransform use = PlateButton("Use", card, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), actionAt, actionSize, skin.SmallCream, skin.ShadowChip, new Vector2(24f, 24f), 8f);
                    Words(use, GameTexts.Get("seeds.use"), 48f, ink, TextAlignmentOptions.Center).margin = new Vector4(14f, 0f, 14f, 6f);
                    break;
                }
                case Offer.Worn:
                {
                    RectTransform seal = Slab("Seal", card, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), actionAt, new Vector2(120f, 120f), skin.SmallAction, null, 0f, 0f);
                    Icon(seal, skin.Check, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), 92f);
                    break;
                }
                default:
                {
                    RectTransform shut = Node("After", card, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), actionAt, actionSize);
                    Words(shut, string.Format(GameTexts.Get("seeds.after"), after), 36f, soft, TextAlignmentOptions.Center).textWrappingMode = TextWrappingModes.Normal;
                    break;
                }
            }
        }

        // ---- the album ----

        private static readonly string[] PaintingWorlds = { "Lixao", "Praia", "FerroVelho" };
        private static readonly string[] PaintingTimes = { "Morning", "Dusk", "Night" };
        private static readonly string[] WorldKeys = { "world.dump", "world.beach", "world.scrapyard" };

        private static void BuildAlbum(RectTransform root, Skin skin, Texture2D park)
        {
            Palette c = skin.Colors;
            Backdrop(root, skin, park);
            Header(root, skin, "menu.album", false);
            float height = root.rect.height;

            // the progress card under the header
            const float progressHeight = 152f;
            RectTransform progress = Slab("Progress", root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -HeaderBottom - 8f), new Vector2(960f, progressHeight), skin.Card, skin.ShadowCard, 36f, 10f);
            Icon(progress, skin.Album, new Vector2(0f, 0.5f), new Vector2(84f, 4f), 104f);
            Label(progress, Format("album.done", 4, 9), new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(160f, -18f), new Vector2(740f, 60f), 50f, c.Ink, TextAlignmentOptions.Left);
            RectTransform track = Node("Track", progress, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(160f, 30f), new Vector2(760f, 40f));
            Picture(track, skin.TrackPlate, Color.white, true);
            Picture(Node("Fill", track, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(760f * 4f / 9f, 40f)), skin.FillPlate, Color.white, true);

            // the footer action
            const float footerHeight = 160f;
            RectTransform remove = PlateButton("Remove", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, Margin), new Vector2(960f, footerHeight), skin.Card, skin.ShadowCard, new Vector2(36f, 36f), 10f);
            Words(remove, GameTexts.Get("album.remove"), 60f, c.Ink, TextAlignmentOptions.Center).margin = new Vector4(40f, 0f, 40f, 8f);

            // the kraft panel between them: a scroll list of the three worlds, three paintings each
            float panelTop = HeaderBottom + 8f + progressHeight + Gap;
            float panelBottom = Margin + footerHeight + Gap + 8f;
            float panelHeight = height - panelTop - panelBottom;
            RectTransform panel = Slab("Panel", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, panelBottom), new Vector2(960f, panelHeight), skin.NavBar, skin.ShadowBar, 36f, 12f);
            RectTransform viewport = Node("Viewport", panel, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(912f, panelHeight - 48f));
            viewport.gameObject.AddComponent<RectMask2D>();
            const float stripHeight = 96f;
            float frameWidth = (896f - 2f * Gap) / 3f;
            float fixedPart = 3f * (stripHeight + 16f) + 2f * Gap + 16f;
            float frameHeight = Mathf.Clamp((viewport.rect.height - fixedPart) / 3f, 340f, frameWidth * 1.5f);
            float sectionGap = Mathf.Max(Gap, (viewport.rect.height - fixedPart + 2f * Gap - 3f * frameHeight) / 2f);
            float contentHeight = 3f * (stripHeight + 16f + frameHeight) + 2f * sectionGap + 16f;
            RectTransform content = Node("Content", viewport, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(896f, contentHeight));
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = false;

            for (int world = 0; world < 3; world++)
            {
                float top = -8f - world * (stripHeight + 16f + frameHeight + sectionGap);
                WorldStrip(content, skin, WorldKeys[world], top, stripHeight, world == 2);
                for (int time = 0; time < 3; time++)
                {
                    int index = world * 3 + time;
                    float x = -448f + frameWidth / 2f + time * (frameWidth + Gap);
                    Frame(content, skin, new Vector2(x, top - stripHeight - 16f), new Vector2(frameWidth, frameHeight), world, time, index);
                }
            }

            if (contentHeight > viewport.rect.height + 1f)
            {
                RectTransform fade = Node("More", panel, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 24f), new Vector2(912f, 120f));
                Picture(fade, FadeFor(skin), Color.white, false);
            }
        }

        private static void WorldStrip(RectTransform content, Skin skin, string key, float top, float height, bool unknown)
        {
            Palette c = skin.Colors;
            string label = unknown ? GameTexts.Get("album.locked") : GameTexts.Get(key);
            if (skin.Rich)
            {
                RectTransform strip = Slab("Strip-" + key, content, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, top), new Vector2(560f, height), skin.SmallGold, skin.ShadowChip, 20f, 6f);
                Icon(strip, unknown ? skin.Lock : skin.Worlds, new Vector2(0f, 0.5f), new Vector2(52f, 2f), 72f);
                Label(strip, label, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(28f, 2f), new Vector2(420f, 64f), 54f, c.Ink, TextAlignmentOptions.Center);
                return;
            }

            RectTransform plain = Node("Strip-" + key, content, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, top), new Vector2(896f, height));
            Icon(plain, unknown ? skin.Lock : skin.Worlds, new Vector2(0f, 0.5f), new Vector2(44f, 2f), 72f);
            Label(plain, label, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(100f, 2f), new Vector2(600f, 68f), 58f, c.Cream, TextAlignmentOptions.Left, 0.24f, c.Ink);
        }

        // One painting: done (the picture in a cream mat), the chosen one (gold rim and ribbon), or still in pieces.
        private static void Frame(RectTransform content, Skin skin, Vector2 position, Vector2 size, int world, int time, int index)
        {
            Palette c = skin.Colors;
            bool done = index < 4;
            bool chosen = index == 1;
            bool unknownWorld = world == 2;
            RectTransform frame = PlateButton("Frame-" + index, content, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), position, size, chosen ? skin.SmallGold : skin.SmallCream, skin.ShadowChip, new Vector2(24f, 24f), 8f);
            RectTransform picture = Node("Picture", frame, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), size - new Vector2(36f, 36f));
            RawImage image = picture.gameObject.AddComponent<RawImage>();
            image.texture = Resources.Load<Texture2D>($"Paintings/Painting_{PaintingWorlds[world]}_{PaintingTimes[time]}_Small");
            image.raycastTarget = false;
            float aspect = 2f / 3f;
            Rect rect = picture.rect;
            image.uvRect = rect.width / rect.height < aspect
                ? new Rect((1f - rect.width / rect.height / aspect) / 2f, 0f, rect.width / rect.height / aspect, 1f)
                : new Rect(0f, (1f - aspect * rect.height / rect.width) / 2f, 1f, aspect * rect.height / rect.width);
            if (done)
            {
                if (chosen)
                {
                    RectTransform ribbon = Slab("Chosen", frame, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, -10f), new Vector2(size.x + 8f, 72f), skin.PillAction, null, 0f, 0f);
                    Label(ribbon, GameTexts.Get("album.chosen"), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(size.x - 24f, 56f), 40f, Color.white, TextAlignmentOptions.Center, 0.24f, c.Ink);
                }

                return;
            }

            image.color = unknownWorld ? new Color(0.12f, 0.1f, 0.08f, 1f) : new Color(0.32f, 0.27f, 0.22f, 1f);
            Icon(frame, skin.Lock, new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), 112f);
            if (unknownWorld)
            {
                Label(frame, GameTexts.Get("album.locked"), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(size.x - 48f, 60f), 54f, c.Cream, TextAlignmentOptions.Center, 0.24f, c.Ink);
                return;
            }

            RectTransform pill = Slab("Pieces", frame, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 36f), new Vector2(size.x - 48f, 64f), skin.PillCream, null, 0f, 0f);
            Label(pill, Format("album.pieces", index == 4 ? 4 : 1, 6), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(size.x - 72f, 52f), 38f, c.Ink, TextAlignmentOptions.Center);
        }

        // The kraft fade at the bottom of a list that goes on: tells the eye to scroll.
        private static Sprite FadeFor(Skin skin)
        {
            Color kraft = skin.Colors.KraftMid;
            kraft.a = 0.95f;
            return FadeSprite(kraft, false);
        }
    }
}
