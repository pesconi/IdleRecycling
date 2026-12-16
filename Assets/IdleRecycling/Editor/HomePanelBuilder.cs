using System;
using System.Collections.Generic;
using JungleDegree.StudioKit.Editor;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// Builds the home panel in style B (IR.26): the layout the A/B proof settled on, with the proof's painted sprites baked by
    /// <see cref="HomeArt"/>, the Baloo 2 body font, the title block and the press / gain / entry feel of <see cref="HomeJuice"/>.
    /// All coordinates are canvas units on the 1080-wide canvas (margin 60, gap 24, touch targets of at least 120).
    /// </summary>
    internal static class HomePanelBuilder
    {
        internal static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
        internal static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
        internal static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

        internal static readonly string[] NavKeys = { "menu.worlds", "menu.shop", "menu.crew", "home.album" };
        private const int SparkCount = 6;
        private const int LeafCount = 9;

        internal sealed class Context
        {
            public StageFonts.Set Fonts;
            public Dictionary<string, Sprite> Sprites;
            public StyleProof.HomeKit Kit;
            public Action<TMP_Text, string> Fixed;
            public readonly List<HomeJuice.Plate> Plates = new List<HomeJuice.Plate>();
            public readonly List<PressFeedback> Pressables = new List<PressFeedback>();
        }

        public static HomeScreen Build(RectTransform menu, StageFonts.Set fonts, Action<TMP_Text, string> fixedText)
        {
            Dictionary<string, Sprite> sprites = HomeArt.Ensure(out StyleProof.HomeKit kit);
            var cx = new Context { Fonts = fonts, Sprites = sprites, Kit = kit, Fixed = fixedText };
            StyleProof.Palette c = kit.Colors;

            RectTransform page = UiBuilder.Stretch("Home", menu);
            // The page reaches past the safe area (over the notches); the content sits inside it again.
            page.offsetMin = new Vector2(0f, -400f);
            page.offsetMax = new Vector2(0f, 400f);

            // The world's own park shows behind; a faint painting the player picked sits over it, and the fades give the text ground.
            Image backdrop = UiBuilder.Image("Backdrop", page, null, Middle, Vector2.zero, new Vector2(1080f, 1620f), new Color(1f, 1f, 1f, 0.22f));
            backdrop.preserveAspect = true;
            backdrop.raycastTarget = false;
            backdrop.enabled = false;
            
            

            RectTransform content = UiBuilder.Stretch("Content", page);
            content.offsetMin = new Vector2(0f, 400f);
            content.offsetMax = new Vector2(0f, -400f);
            CanvasGroup group = content.gameObject.AddComponent<CanvasGroup>();
            Fade("TopFade", content, cx.Sprites["Top"], new Vector2(0f, 1f), new Vector2(1f, 1f), TopCenter, 420f);
            Fade("BottomFade", content, cx.Sprites["Bottom"], new Vector2(0f, 0f), new Vector2(1f, 0f), BottomCenter, 900f);

            RectTransform decor = UiBuilder.Stretch("Decor", content);
            RectTransform[] leaves = Scatter(decor, cx.Sprites["Leaf"]);

            // One node holds the title so a short screen (16:9) shrinks it whole (HomeLayout.TitleScale).
            RectTransform titleArea = Node("TitleArea", content, TopCenter, TopCenter, Vector2.zero, new Vector2(1080f, 10f));
            Art(titleArea, "TitleGlow", cx.Sprites["Glow"], TopCenter, new Vector2(0f, -470f), new Vector2(1400f, 1000f), new Color(1f, 0.96f, 0.72f, 0.55f), false);
            Title(cx, titleArea, "JUNK", "home.title_top", new Vector2(0f, -110f), new Vector2(960f, 400f), 400f, kit.TitleTop, kit.TitleBottom);
            Title(cx, titleArea, "TO PARK", "home.title_bottom", new Vector2(0f, -400f), new Vector2(960f, 250f), 250f, kit.ParkTop, kit.ParkBottom);
            Art(titleArea, "TitleLeaf", cx.Sprites["Leaf"], TopCenter, new Vector2(396f, -462f), new Vector2(120f, 120f), Color.white, false);
            Art(titleArea, "TitleStarA", cx.Sprites["Star"], TopCenter, new Vector2(-436f, -276f), new Vector2(72f, 72f), Color.white, false);
            Art(titleArea, "TitleStarB", cx.Sprites["Star"], TopCenter, new Vector2(452f, -250f), new Vector2(56f, 56f), Color.white, false);

            // The top bar: the seeds chip (it opens the shop) and the settings gear.
            Button chip = Plate(cx, "Seeds", content, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -64f), new Vector2(360f, 120f),
                "ChipPlate", "ShadowChip", new Vector2(32f, 32f), 10f, 8f);
            RectTransform chipRect = (RectTransform)chip.transform;
            Art(chipRect, "Seed", cx.Sprites["Seed"], new Vector2(0f, 0.5f), new Vector2(68f, 4f), new Vector2(96f, 96f), Color.white, false);
            TMP_Text seeds = Words(chipRect, "Count", cx.Fonts.Font, cx.Fonts.OnCard, "0", 76f, c.Ink, TextAlignmentOptions.Center, Middle, new Vector2(0f, 2f), new Vector2(150f, 90f));
            seeds.enableAutoSizing = true;
            seeds.fontSizeMax = 76f;
            seeds.fontSizeMin = 36f;
            Art(chipRect, "Plus", cx.Sprites["Plus"], new Vector2(1f, 0.5f), new Vector2(-62f, 2f), new Vector2(84f, 84f), Color.white, false);
            Graphic[] sparks = Sparks(chipRect, cx.Sprites["Star"], c.GoldMid);

            Button settings = Plate(cx, "Settings", content, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-60f, -64f), new Vector2(120f, 120f),
                "GearPlate", "ShadowGear", new Vector2(32f, 32f), 10f, 8f);
            Art((RectTransform)settings.transform, "Gear", cx.Sprites["Gear"], Middle, new Vector2(0f, 2f), new Vector2(96f, 96f), Color.white, false);

            // The bottom stack, from the bottom: the nav bar, the mission, PLAY, the layer card.
            RectTransform stack = UiBuilder.Stretch("Stack", content);
            Button[] nav = NavBar(cx, stack);

            RectTransform mission = Node("Mission", stack, BottomCenter, BottomCenter, new Vector2(0f, 240f), new Vector2(960f, 96f));
            Art(mission, "Shadow", cx.Sprites["ShadowChip"], Middle, new Vector2(0f, -8f), new Vector2(992f, 128f), Color.white, true);
            FaceLayer(mission, cx.Sprites["MissionPlate"]);
            Art(mission, "Flag", cx.Sprites["Flag"], new Vector2(0f, 0.5f), new Vector2(64f, 2f), new Vector2(64f, 64f), Color.white, false);
            TMP_Text missionLine = Words(mission, "Line", cx.Fonts.SemiBold, cx.Fonts.BodyOnCard, "", 44f, c.Ink, TextAlignmentOptions.Left, Middle, new Vector2(28f, 0f), new Vector2(800f, 64f));
            missionLine.spriteAsset = cx.Fonts.Icons;

            Button play = Plate(cx, "Play", stack, BottomCenter, BottomCenter, new Vector2(0f, 360f), new Vector2(960f, 232f),
                "Main", "ShadowMain", new Vector2(40f, 40f), 18f, 10f);
            RectTransform playRect = (RectTransform)play.transform;
            RectTransform playText = Node("Label", playRect, Middle, Middle, new Vector2(0f, 14f), new Vector2(780f, 150f));
            TMP_Text playShadow = Words(playText, "Shadow", cx.Fonts.Font, cx.Fonts.PlayShadow, "", 128f, new Color(0.1f, 0.3f, 0.1f, 0.85f),
                TextAlignmentOptions.Center, Middle, new Vector2(0f, -8f), Vector2.zero);
            Stretch(playShadow.rectTransform);
            playShadow.rectTransform.anchoredPosition = new Vector2(0f, -8f);
            TMP_Text playLabel = Words(playText, "Text", cx.Fonts.Font, cx.Fonts.OnColor, "", 128f, Color.white, TextAlignmentOptions.Center, Middle, Vector2.zero, Vector2.zero);
            Stretch(playLabel.rectTransform);
            cx.Fixed(playShadow, "common.play");
            cx.Fixed(playLabel, "common.play");

            RectTransform card = Node("Layer", stack, BottomCenter, BottomCenter, new Vector2(0f, 616f), new Vector2(960f, 168f));
            Art(card, "Shadow", cx.Sprites["ShadowCard"], Middle, new Vector2(0f, -10f), new Vector2(996f, 204f), Color.white, true);
            FaceLayer(card, cx.Sprites["Card"]);
            TMP_Text layerTitle = Words(card, "Title", cx.Fonts.Font, cx.Fonts.OnCard, "", 52f, c.Ink, TextAlignmentOptions.Left,
                new Vector2(0f, 1f), new Vector2(40f, -22f), new Vector2(520f, 64f));
            TMP_Text layerNote = Words(card, "Note", cx.Fonts.Medium, cx.Fonts.BodyOnCard, "", 40f, Color.Lerp(c.Ink, c.KraftBase, 0.35f), TextAlignmentOptions.Right,
                new Vector2(1f, 1f), new Vector2(-40f, -28f), new Vector2(360f, 52f));
            layerNote.spriteAsset = cx.Fonts.Icons;
            RectTransform track = Node("Track", card, BottomCenter, BottomCenter, new Vector2(0f, 28f), new Vector2(880f, 40f));
            Picture(track.gameObject, cx.Sprites["TrackPlate"], Color.white, true);
            RectTransform fill = Node("Fill", track, new Vector2(0f, 0f), new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
            fill.anchorMin = new Vector2(0f, 0f);
            fill.anchorMax = new Vector2(0.3f, 1f);
            fill.offsetMin = new Vector2(4f, 4f);
            fill.offsetMax = new Vector2(0f, -4f);
            Picture(fill.gameObject, cx.Sprites["FillPlate"], Color.white, true);
            TMP_Text barText = Words(track, "Percent", cx.Fonts.SemiBold, cx.Fonts.BodyOnColor, "", 30f, c.Cream, TextAlignmentOptions.Center, Middle, Vector2.zero, new Vector2(200f, 40f));

            // The juice: one component moves every plate, leaf and spark.
            var juice = page.gameObject.AddComponent<HomeJuice>();
            // Plates: PLAY first (it breathes), then the chip, the gear and the four nav items (registered by Plate / NavBar).
            juice.Setup(cx.Plates.ToArray(), PlayIndex(cx.Plates, playRect), leaves, chipRect, sparks, stack, group);
            for (int i = 0; i < cx.Pressables.Count; i++)
            {
                cx.Pressables[i].Bind(juice, i);
            }

            var home = page.gameObject.AddComponent<HomeScreen>();
            var data = new SerializedObject(home);
            data.FindProperty("backdrop").objectReferenceValue = backdrop;
            data.FindProperty("layerTitle").objectReferenceValue = layerTitle;
            data.FindProperty("layerNote").objectReferenceValue = layerNote;
            data.FindProperty("barFill").objectReferenceValue = fill;
            data.FindProperty("barDot").floatValue = 40f;
            data.FindProperty("barText").objectReferenceValue = barText;
            data.FindProperty("seeds").objectReferenceValue = seeds;
            data.FindProperty("seedsChip").objectReferenceValue = chip;
            data.FindProperty("juice").objectReferenceValue = juice;
            data.FindProperty("titleArea").objectReferenceValue = titleArea;
            data.FindProperty("mission").objectReferenceValue = missionLine;
            data.FindProperty("coinTag").stringValue = SdfFontFactory.IconTag(StageFonts.Coin);
            data.FindProperty("play").objectReferenceValue = play;
            data.FindProperty("settings").objectReferenceValue = settings;
            SerializedProperty shortcuts = data.FindProperty("shortcuts");
            shortcuts.arraySize = 3;
            for (int i = 0; i < 3; i++)
            {
                shortcuts.GetArrayElementAtIndex(i).objectReferenceValue = nav[i];
            }

            data.FindProperty("album").objectReferenceValue = nav[3];
            data.ApplyModifiedPropertiesWithoutUndo();
            // Every text of the page can print the coin tag, the title's layers and the play shadow included.
            foreach (TMP_Text text in page.GetComponentsInChildren<TMP_Text>(true))
            {
                text.spriteAsset = fonts.Icons;
            }

            page.gameObject.SetActive(false);
            return home;
        }

        internal static int PlayIndex(List<HomeJuice.Plate> plates, RectTransform play)
        {
            for (int i = 0; i < plates.Count; i++)
            {
                if (plates[i].face == play)
                {
                    return i;
                }
            }

            return -1;
        }

        // ---- pieces ----

        internal static Button[] NavBar(Context cx, RectTransform parent)
        {
            // The bar is a corrugated cardboard strip (P17): only its items are buttons.
            RectTransform bar = Node("Nav", parent, BottomCenter, BottomCenter, new Vector2(0f, 40f), new Vector2(960f, 176f));
            Art(bar, "Shadow", cx.Sprites["ShadowBar"], Middle, new Vector2(0f, -12f), new Vector2(996f, 212f), Color.white, true);
            FaceLayer(bar, cx.Sprites["NavBar"]);
            Sprite[] icons = { cx.Sprites["Worlds"], cx.Sprites["Shop"], cx.Sprites["Crew"], cx.Sprites["Album"] };
            var buttons = new Button[NavKeys.Length];
            const float width = 216f;
            for (int i = 0; i < NavKeys.Length; i++)
            {
                float x = 24f + width / 2f + i * (width + 24f) - 480f;
                RectTransform item = Node("Item" + i, bar, Middle, Middle, new Vector2(x, 2f), new Vector2(width, 144f));
                Image hit = item.gameObject.AddComponent<Image>();
                hit.color = new Color(1f, 1f, 1f, 0f);
                buttons[i] = item.gameObject.AddComponent<Button>();
                buttons[i].targetGraphic = hit;
                buttons[i].transition = Selectable.Transition.None;
                Art(item, "Icon", icons[i], TopCenter, new Vector2(0f, -52f), new Vector2(96f, 96f), Color.white, false);
                TMP_Text label = Words(item, "Label", cx.Fonts.SemiBold, cx.Fonts.BodyOnColor, "", 38f, cx.Kit.Colors.Cream, TextAlignmentOptions.Center,
                    BottomCenter, new Vector2(0f, 2f), new Vector2(206f, 44f));
                label.enableAutoSizing = true;
                label.fontSizeMax = 38f;
                label.fontSizeMin = 26f;
                cx.Fixed(label, NavKeys[i]);
                if (i == 3)
                {
                    Art(item, "News", cx.Sprites["Star"], new Vector2(1f, 1f), new Vector2(-34f, -22f), new Vector2(64f, 64f), Color.white, false);
                }

                Register(cx, item, null, 6f, buttons[i]);
            }

            return buttons;
        }

        // A pressable plate: its soft shadow under, the sliced face (the button), and the press feedback.
        internal static Button Plate(Context cx, string name, RectTransform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size,
            string face, string shadow, Vector2 grow, float drop, float press)
        {
            RectTransform holder = Node(name, parent, anchor, pivot, position, size);
            Image under = Art(holder, "Shadow", cx.Sprites[shadow], Middle, new Vector2(0f, -drop), size + grow, Color.white, true);
            // The face is its own node ABOVE the shadow: a shadow that is a child of the face's own node would be drawn over it.
            Image image = FaceLayer(holder, cx.Sprites[face]);
            image.raycastTarget = true;
            var button = holder.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            Register(cx, holder, under, press, button);
            return button;
        }

        // A sliced face that fills its holder, added after the shadow so it is drawn over it.
        internal static Image FaceLayer(RectTransform holder, Sprite sprite)
        {
            RectTransform node = Node("Face", holder, Middle, Middle, Vector2.zero, Vector2.zero);
            Stretch(node);
            return Picture(node.gameObject, sprite, Color.white, true);
        }

        internal static void Register(Context cx, RectTransform face, Graphic shadow, float drop, Button button)
        {
            cx.Plates.Add(new HomeJuice.Plate { face = face, shadow = shadow, drop = drop });
            cx.Pressables.Add(button.gameObject.AddComponent<PressFeedback>());
        }

        // The title block: the offset shadow, the cream rim, the ink line and the gradient face, each its own text over the same box.
        internal static void Title(Context cx, RectTransform parent, string content, string key, Vector2 position, Vector2 size, float fontSize, Color top, Color bottom)
        {
            StyleProof.Palette c = cx.Kit.Colors;
            RectTransform group = Node("Title-" + key, parent, TopCenter, TopCenter, position, size);
            TMP_Text shadow = Layer(cx, group, "Shadow", cx.Fonts.TitleShadow, content, fontSize, new Color(0.05f, 0.03f, 0f, 0.55f));
            shadow.rectTransform.anchoredPosition = new Vector2(8f, -22f);
            Layer(cx, group, "Rim", cx.Fonts.TitleRim, content, fontSize, c.Cream);
            Layer(cx, group, "Ink", cx.Fonts.TitleInk, content, fontSize, c.Ink);
            TMP_Text face = Layer(cx, group, "Face", cx.Fonts.OnCard, content, fontSize, Color.white);
            face.enableVertexGradient = true;
            face.colorGradient = new VertexGradient(top, top, bottom, bottom);
            cx.Fixed(shadow, key);
            cx.Fixed(group.Find("Rim").GetComponent<TMP_Text>(), key);
            cx.Fixed(group.Find("Ink").GetComponent<TMP_Text>(), key);
            cx.Fixed(face, key);
        }

        internal static TMP_Text Layer(Context cx, RectTransform group, string name, Material material, string content, float fontSize, Color color)
        {
            TMP_Text text = Words(group, name, cx.Fonts.Font, material, content, fontSize, color, TextAlignmentOptions.Center, Middle, Vector2.zero, Vector2.zero);
            Stretch(text.rectTransform);
            text.enableAutoSizing = true;
            text.fontSizeMax = fontSize;
            text.fontSizeMin = fontSize * 0.5f;
            return text;
        }

        internal static RectTransform[] Scatter(RectTransform parent, Sprite leaf)
        {
            // A fixed seed: the same leaves in every build.
            var random = new System.Random(25);
            var leaves = new RectTransform[LeafCount];
            for (int i = 0; i < LeafCount; i++)
            {
                float x = (float)(random.NextDouble() * 1000.0) - 500f;
                float y = -700f - (float)(random.NextDouble() * 520.0);
                float size = 44f + (float)(random.NextDouble() * 36.0);
                RectTransform node = Node("Leaf" + i, parent, TopCenter, Middle, new Vector2(x, y), new Vector2(size, size));
                node.localRotation = Quaternion.Euler(0f, 0f, (float)(random.NextDouble() * 360.0));
                Picture(node.gameObject, leaf, new Color(1f, 1f, 1f, 0.9f), false);
                leaves[i] = node;
            }

            return leaves;
        }

        internal static Graphic[] Sparks(RectTransform chip, Sprite star, Color gold)
        {
            var sparks = new Graphic[SparkCount];
            for (int i = 0; i < SparkCount; i++)
            {
                RectTransform node = Node("Spark" + i, chip, Middle, Middle, Vector2.zero, new Vector2(32f, 32f));
                Image image = Picture(node.gameObject, star, new Color(gold.r, gold.g, gold.b, 0f), false);
                sparks[i] = image;
            }

            return sparks;
        }

        internal static void Fade(string name, RectTransform parent, Sprite sprite, Vector2 min, Vector2 max, Vector2 pivot, float height)
        {
            RectTransform node = Node(name, parent, min, pivot, Vector2.zero, new Vector2(0f, height));
            node.anchorMax = max;
            node.sizeDelta = new Vector2(0f, height);
            Picture(node.gameObject, sprite, Color.white, false);
        }

        // ---- primitives ----

        internal static RectTransform Node(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
        {
            var node = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            node.SetParent(parent, false);
            node.anchorMin = anchor;
            node.anchorMax = anchor;
            node.pivot = pivot;
            node.anchoredPosition = position;
            node.sizeDelta = size;
            return node;
        }

        internal static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        internal static Image Picture(GameObject node, Sprite sprite, Color tint, bool sliced)
        {
            Image image = node.AddComponent<Image>();
            image.sprite = sprite;
            image.color = tint;
            image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            image.raycastTarget = false;
            return image;
        }

        internal static Image Art(RectTransform parent, string name, Sprite sprite, Vector2 anchor, Vector2 position, Vector2 size, Color tint, bool sliced)
        {
            RectTransform node = Node(name, parent, anchor, Middle, position, size);
            return Picture(node.gameObject, sprite, tint, sliced);
        }

        internal static TMP_Text Words(RectTransform parent, string name, TMP_FontAsset font, Material material, string content, float size, Color color,
            TextAlignmentOptions alignment, Vector2 anchor, Vector2 position, Vector2 box)
        {
            RectTransform node = Node(name, parent, anchor, anchor, position, box);
            TextMeshProUGUI text = node.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.fontSharedMaterial = material;
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            return text;
        }
    }
}
