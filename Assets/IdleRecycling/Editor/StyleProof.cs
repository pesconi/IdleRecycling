using System;
using System.Collections.Generic;
using System.IO;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// IR.25: the style proof of the main menu, in two looks (A restrained, B richer), both in the studio's art standard v2.
    /// The kit's pieces for it (K.35 skin, K.37 title, K.38 juice) are still specifications, so the proof is built here with
    /// uGUI and TextMeshPro over sprites painted by code (<see cref="PlateSprite"/>, <see cref="Icon"/>); nothing of it
    /// reaches the shipped game. The park behind comes from the game's own scene. Batchmode:
    ///   -buildTarget Android -executeMethod JungleDegree.IdleRecycling.Editor.StyleProof.RunAndQuit [-idleRecyclingShots folder]
    /// </summary>
    public static partial class StyleProof
    {
        public const string FolderArgument = "-idleRecyclingShots";
        private const string FontPath = "Assets/IdleRecycling/Fonts/Baloo2-ExtraBold SDF.asset";
        private const int SheetGap = 24;

        public enum Look { A, B }

        private static readonly StageShots.Pose HomePose = new StageShots.Pose("home", 31, 27, 24, 7, 0.55f);

        private static TMP_FontAsset font;

        public static void RunAndQuit()
        {
            try
            {
                string folder = ReadFolder(Environment.GetCommandLineArgs());
                List<string> problems = Run(folder);
                foreach (string problem in problems)
                {
                    Debug.LogError("[IdleRecycling] style proof: " + problem);
                }

                Debug.Log("[IdleRecycling] " + (problems.Count == 0 ? "PASS" : "FAIL") + " style proof");
                EditorApplication.Exit(problems.Count == 0 ? 0 : 1);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Debug.LogError("[IdleRecycling] FAIL style proof");
                EditorApplication.Exit(1);
            }
        }

        private static string ReadFolder(string[] arguments, string fallback = @"C:\temp\idlerecycling\shots-ir25")
        {
            for (int i = 0; i < arguments.Length - 1; i++)
            {
                if (arguments[i] == FolderArgument)
                {
                    return arguments[i + 1];
                }
            }

            return fallback;
        }

        public static List<string> Run(string folder)
        {
            Directory.CreateDirectory(folder);
            Texture2D[] parks = Parks();
            font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath) ?? throw new InvalidOperationException("no font at " + FontPath);
            var problems = new List<string>();
            ScreenFit.CheckEveryLanguage(GameTexts.Set, (language, found) =>
            {
                foreach (Look look in Enum.GetValues(typeof(Look)))
                {
                    Texture2D sheet = ScreenFit.NewSheet(SheetGap);
                    sheet.hideFlags = HideFlags.HideAndDontSave;
                    for (int shape = 0; shape < ScreenFit.Heights.Length; shape++)
                    {
                        int height = ScreenFit.Heights[shape];
                        string where = look + " " + ScreenFit.ShapeNames[shape];
                        Texture2D park = parks[shape];
                        RenderTexture target = Render(height, root => BuildHome(root, Skin.Of(look), park, look), true, found, where);
                        ScreenFit.Paste(target, sheet, shape, SheetGap);
                        Save(target, Path.Combine(folder, $"{look}-{language}-{ScreenFit.ShapeNames[shape]}.jpg"));
                        target.Release();
                    }

                    File.WriteAllBytes(Path.Combine(folder, $"{look}-{language}-sheet.jpg"), sheet.EncodeToJPG(90));
                    UnityEngine.Object.DestroyImmediate(sheet);
                }
            }, problems);
            foreach (Look look in Enum.GetValues(typeof(Look)))
            {
                RenderTexture states = Render(1920, root => BuildStates(root, Skin.Of(look)), false, problems, look + " states");
                Save(states, Path.Combine(folder, $"{look}-states.jpg"));
                states.Release();
            }

            return problems;
        }

        // The park of the game's own scene, drawn once per screen shape (no HUD): the background of every capture.
        private static Texture2D[] Parks()
        {
            var parks = new Texture2D[ScreenFit.Heights.Length];
            using (var stage = new StageShots.Stage())
            {
                stage.Show(HomePose);
                stage.Canvas.enabled = false;
                for (int shape = 0; shape < parks.Length; shape++)
                {
                    RenderTexture park = stage.Draw(ScreenFit.Width, ScreenFit.Heights[shape]);
                    parks[shape] = Read(park);
                    stage.Release(park);
                }
            }

            return parks;
        }

        private static Texture2D Read(RenderTexture target)
        {
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = target;
            var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false) { hideFlags = HideFlags.HideAndDontSave };
            image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            image.Apply();
            RenderTexture.active = previous;
            return image;
        }

        private static void Save(RenderTexture target, string path)
        {
            Texture2D image = Read(target);
            File.WriteAllBytes(path, image.EncodeToJPG(92));
            UnityEngine.Object.DestroyImmediate(image);
        }

        // ---- one capture: a fresh scene with a camera and the canvas, rendered to a texture ----

        private static RenderTexture Render(int height, Action<RectTransform> build, bool check, List<string> problems, string where)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Camera");
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            cameraObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.magenta;
            var target = new RenderTexture(ScreenFit.Width, height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = ProjectSetup.Msaa };
            camera.targetTexture = target;
            var canvasObject = new GameObject("Canvas", typeof(RectTransform));
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 10f;
            camera.Render();
            var root = (RectTransform)canvas.transform;
            build(root);

            Canvas.ForceUpdateCanvases();
            foreach (TMP_Text text in canvas.GetComponentsInChildren<TMP_Text>(false))
            {
                text.ForceMeshUpdate();
            }

            Canvas.ForceUpdateCanvases();
            if (check)
            {
                ScreenFit.CheckButtons(root, where, problems);
                ScreenFit.CheckGrid(root, where, problems);
                ScreenFit.CheckTexts(root, where, problems);
            }

            camera.Render();
            return target;
        }

        // ---- the skins: the sprites of one look, painted once ----

        private sealed class Skin
        {
            private static readonly Dictionary<Look, Skin> Cache = new Dictionary<Look, Skin>();

            public Palette Colors;
            public Plate Action, Kraft, Cream, Gold;
            public Sprite Main, ChipPlate, GearPlate, NavBar, Card, MissionPlate, TrackPlate, FillPlate, ShadowMain, ShadowChip, ShadowBar, ShadowCard, ShadowGear;
            public Sprite Worlds, Shop, Crew, Album, Seed, Gear, Plus, Lock, Star, Leaf, Glow, Dot, Top, Bottom;
            public Sprite Music, Sound, Vibration, Shield, Hat, Brush, Sparkle, Gift, Coin, Flag, Question, CrewBonus, CoinBonus;
            public Sprite SmallAction, SmallCream, SmallGold, PillAction, PillCream, PillGold, Back, Check;
            public Look Look;
            public bool Rich;
            public Color TitleTop, TitleBottom, ParkTop, ParkBottom;

            public static Skin Of(Look look)
            {
                if (!Cache.TryGetValue(look, out Skin skin))
                {
                    skin = Paint(look);
                    Cache[look] = skin;
                }

                return skin;
            }

            private static Color Hex(string html)
            {
                ColorUtility.TryParseHtmlString(html, out Color color);
                return color;
            }

            private static Skin Paint(Look look)
            {
                bool rich = look == Look.B;
                var colors = new Palette
                {
                    Ink = Hex("#2B2620"), Cream = Hex("#FFF4D8"), CreamShade = Hex("#E7CB92"),
                    KraftTop = Hex("#EDBB7C"), KraftMid = Hex("#D79C5C"), KraftBase = Hex("#A96B3C"),
                    LeafTop = Hex("#93EA62"), LeafMid = Hex("#4CC14B"), LeafBase = Hex("#2B8A3B"),
                    GoldTop = Hex("#FFE788"), GoldMid = Hex("#FFC83A"), GoldBase = Hex("#D9921D"),
                };
                float line = rich ? 9f : 6f;
                float rim = rich ? 0.75f : 0.4f;
                float gloss = rich ? 0.55f : 0.28f;
                float grain = rich ? 0.035f : 0.02f;
                var skin = new Skin
                {
                    Look = look,
                    Rich = rich,
                    Colors = colors,
                    Action = new Plate(colors.LeafTop, colors.LeafMid, Color.Lerp(colors.LeafMid, colors.LeafBase, 0.35f), colors.LeafBase, rich ? 0.17f : 0.13f, colors.Ink, line + 1f, 72f, gloss, rich, rim, grain, false),
                    Kraft = new Plate(colors.KraftTop, colors.KraftMid, Color.Lerp(colors.KraftMid, colors.KraftBase, 0.3f), colors.KraftBase, rich ? 0.14f : 0.10f, colors.Ink, line, 56f, gloss * 0.7f, rich, rim, grain * 1.5f, rich),
                    Cream = new Plate(colors.Cream, Color.Lerp(colors.Cream, colors.CreamShade, 0.25f), colors.CreamShade, Color.Lerp(colors.CreamShade, colors.KraftMid, 0.35f), rich ? 0.14f : 0.10f, colors.Ink, line - 1f, 48f, gloss * 0.5f, false, rim * 0.8f, grain, false),
                    Gold = new Plate(colors.GoldTop, colors.GoldMid, Color.Lerp(colors.GoldMid, colors.GoldBase, 0.3f), colors.GoldBase, 0.12f, colors.Ink, line - 1f, 40f, gloss, rich, rim, grain, false),
                    TitleTop = rich ? Hex("#FFF0A0") : Hex("#FFE27A"),
                    TitleBottom = rich ? Hex("#FF9A2A") : Hex("#F2A431"),
                    ParkTop = rich ? Hex("#C4F57A") : Hex("#9DEB6B"),
                    ParkBottom = rich ? Hex("#2FB04A") : Hex("#3DAE4A"),
                };
                skin.Main = PlateSprite(skin.Action, 232);
                skin.SmallAction = PlateSprite(skin.Action, 96);
                skin.ChipPlate = PlateSprite(skin.Cream, 120);
                skin.SmallCream = PlateSprite(skin.Cream, 96);
                skin.SmallGold = PlateSprite(skin.Gold, 96);
                skin.PillAction = PlateSprite(skin.Action.WithRadius(30f), 72);
                skin.PillCream = PlateSprite(skin.Cream.WithRadius(28f), 64);
                skin.PillGold = PlateSprite(skin.Gold.WithRadius(28f), 64);
                skin.GearPlate = PlateSprite(new Plate(colors.KraftTop, colors.KraftMid, Color.Lerp(colors.KraftMid, colors.KraftBase, 0.3f), colors.KraftBase, 0.12f, colors.Ink, line, 60f, gloss * 0.7f, rich, rim, grain, false), 120);
                skin.NavBar = PlateSprite(skin.Kraft, 176);
                skin.Card = PlateSprite(skin.Cream, 168);
                skin.MissionPlate = PlateSprite(skin.Cream, 96);
                var track = new Plate(Color.Lerp(colors.Ink, colors.KraftBase, 0.35f), Color.Lerp(colors.Ink, colors.KraftBase, 0.25f), Color.Lerp(colors.Ink, colors.KraftBase, 0.15f), Color.Lerp(colors.Ink, colors.KraftBase, 0.15f), 0f, colors.Ink, 5f, 20f, 0f, false, 0.2f, 0f, false);
                skin.TrackPlate = PlateSprite(track, 40);
                skin.FillPlate = PlateSprite(new Plate(colors.LeafTop, colors.LeafMid, colors.LeafBase, colors.LeafBase, 0f, colors.Ink, 5f, 20f, rich ? 0.5f : 0.3f, rich, 0.6f, 0f, false), 40);
                skin.ShadowMain = ShadowSprite(72f, 22f, 232 + 44);
                skin.ShadowChip = ShadowSprite(52f, 16f, 120 + 32);
                skin.ShadowBar = ShadowSprite(56f, 18f, 176 + 36);
                skin.ShadowCard = ShadowSprite(48f, 18f, 168 + 36);
                skin.ShadowGear = ShadowSprite(60f, 16f, 120 + 32);
                float iconLine = rich ? 6f : 5f;
                skin.Worlds = Icon(IconKind.Worlds, colors, iconLine);
                skin.Shop = Icon(IconKind.Shop, colors, iconLine);
                skin.Crew = Icon(IconKind.Crew, colors, iconLine);
                skin.Album = Icon(IconKind.Album, colors, iconLine);
                skin.Seed = Icon(IconKind.Seed, colors, iconLine);
                skin.Gear = Icon(IconKind.Gear, colors, iconLine);
                skin.Plus = Icon(IconKind.Plus, colors, iconLine);
                skin.Lock = Icon(IconKind.Lock, colors, iconLine);
                skin.Star = Icon(IconKind.Star, colors, iconLine);
                skin.Leaf = Icon(IconKind.Leaf, colors, iconLine);
                skin.Back = Icon(IconKind.Back, colors, iconLine);
                skin.Music = Icon(IconKind.Music, colors, iconLine);
                skin.Sound = Icon(IconKind.Sound, colors, iconLine);
                skin.Vibration = Icon(IconKind.Vibration, colors, iconLine);
                skin.Shield = Icon(IconKind.Shield, colors, iconLine);
                skin.Hat = Icon(IconKind.Hat, colors, iconLine);
                skin.Brush = Icon(IconKind.Brush, colors, iconLine);
                skin.Sparkle = Icon(IconKind.Sparkle, colors, iconLine);
                skin.Gift = Icon(IconKind.Gift, colors, iconLine);
                skin.Coin = Icon(IconKind.Coin, colors, iconLine);
                skin.Flag = Icon(IconKind.Flag, colors, iconLine);
                skin.Question = Icon(IconKind.Question, colors, iconLine);
                skin.CrewBonus = Icon(IconKind.CrewBonus, colors, iconLine);
                skin.CoinBonus = Icon(IconKind.CoinBonus, colors, iconLine);
                skin.Check = Icon(IconKind.Check, colors, iconLine);
                skin.Glow = GlowSprite(256, 1.6f);
                skin.Top = FadeSprite(new Color(0.10f, 0.12f, 0.06f, 0.45f), true);
                skin.Bottom = FadeSprite(new Color(0.16f, 0.10f, 0.04f, 0.62f), false);
                return skin;
            }
        }

        // ---- building blocks ----

        private static RectTransform Node(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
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

        private static RectTransform Stretch(string name, Transform parent)
        {
            var node = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            node.SetParent(parent, false);
            node.anchorMin = Vector2.zero;
            node.anchorMax = Vector2.one;
            node.offsetMin = Vector2.zero;
            node.offsetMax = Vector2.zero;
            return node;
        }

        private static Image Picture(RectTransform node, Sprite sprite, Color tint, bool sliced)
        {
            Image image = node.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = tint;
            image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            image.raycastTarget = false;
            return image;
        }

        private static TextMeshProUGUI Words(Transform parent, string content, float size, Color color, TextAlignmentOptions alignment, float outline = 0f, Color? outlineColor = null, bool fit = true)
        {
            var node = new GameObject("Text", typeof(RectTransform)).GetComponent<RectTransform>();
            node.SetParent(parent, false);
            node.anchorMin = Vector2.zero;
            node.anchorMax = Vector2.one;
            node.offsetMin = Vector2.zero;
            node.offsetMax = Vector2.zero;
            TextMeshProUGUI text = node.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = font;
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            text.enableAutoSizing = fit;
            text.fontSizeMax = size;
            text.fontSizeMin = size * 0.5f;
            if (outline > 0f)
            {
                text.outlineWidth = outline;
                text.outlineColor = (Color32)(outlineColor ?? Color.black);
            }

            return text;
        }

        // A pressable plate: shadow under, the sliced face, and the caller's content on top. Returns the face.
        private static RectTransform PlateButton(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size, Sprite face, Sprite shadow, Vector2 shadowGrow, float shadowDrop)
        {
            RectTransform holder = Node(name, parent, anchor, pivot, position, size);
            if (shadow != null)
            {
                RectTransform under = Node("Shadow", holder, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -shadowDrop), size + shadowGrow);
                Picture(under, shadow, Color.white, true);
            }

            // the face is its own child, after the shadow, so the shadow never darkens it
            Image image = Picture(Stretch("Face", holder), face, Color.white, true);
            image.raycastTarget = true;
            var button = holder.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            return holder;
        }

        private static void Icon(Transform parent, Sprite sprite, Vector2 anchor, Vector2 position, float size)
        {
            RectTransform node = Node("Icon", parent, anchor, new Vector2(0.5f, 0.5f), position, new Vector2(size, size));
            Picture(node, sprite, Color.white, false);
        }

        private static string Format(string key, params object[] values) => string.Format(GameTexts.Get(key), values);

        // ---- the home ----

        private static void BuildHome(RectTransform root, Skin skin, Texture2D park, Look look)
        {
            Palette c = skin.Colors;
            var ink = c.Ink;
            RectTransform back = Stretch("Park", root);
            RawImage scene = back.gameObject.AddComponent<RawImage>();
            scene.texture = park;
            scene.raycastTarget = false;
            Picture(Stretch("TopFade", root), skin.Top, Color.white, false).rectTransform.anchorMax = new Vector2(1f, 1f);
            var topFade = root.Find("TopFade").GetComponent<RectTransform>();
            topFade.anchorMin = new Vector2(0f, 1f);
            topFade.pivot = new Vector2(0.5f, 1f);
            topFade.sizeDelta = new Vector2(0f, 420f);
            topFade.anchoredPosition = Vector2.zero;
            Picture(Stretch("BottomFade", root), skin.Bottom, Color.white, false);
            var bottomFade = root.Find("BottomFade").GetComponent<RectTransform>();
            bottomFade.anchorMax = new Vector2(1f, 0f);
            bottomFade.pivot = new Vector2(0.5f, 0f);
            bottomFade.sizeDelta = new Vector2(0f, 900f);
            bottomFade.anchoredPosition = Vector2.zero;
            if (skin.Rich)
            {
                RectTransform glow = Node("TitleGlow", root, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, -470f), new Vector2(1400f, 1000f));
                Picture(glow, skin.Glow, new Color(1f, 0.96f, 0.72f, 0.55f), false);
                Scatter(root, skin);
            }

            // the title: JUNK over TO PARK, face gradient, ink outline and an offset shadow (a cream rim as well in the rich look)
            Title(root, skin, "JUNK", new Vector2(0f, -110f), new Vector2(960f, 400f), 400f, skin.TitleTop, skin.TitleBottom);
            Title(root, skin, "TO PARK", new Vector2(0f, -400f), new Vector2(960f, 250f), 250f, skin.ParkTop, skin.ParkBottom);
            if (skin.Rich)
            {
                Icon(root, skin.Leaf, new Vector2(0.5f, 1f), new Vector2(396f, -462f), 120f);
                Icon(root, skin.Star, new Vector2(0.5f, 1f), new Vector2(-436f, -276f), 72f);
                Icon(root, skin.Star, new Vector2(0.5f, 1f), new Vector2(452f, -250f), 56f);
            }

            // the resource bar: seeds with a "+" that opens the shop, and the settings gear
            RectTransform seeds = PlateButton("Seeds", root, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -64f), new Vector2(360f, 120f), skin.ChipPlate, skin.ShadowChip, new Vector2(32f, 32f), 10f);
            Icon(seeds, skin.Seed, new Vector2(0f, 0.5f), new Vector2(68f, 4f), 96f);
            RectTransform seedsText = Node("Count", seeds, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), new Vector2(150f, 90f));
            Words(seedsText, "41", 76f, ink, TextAlignmentOptions.Center);
            Icon(seeds, skin.Plus, new Vector2(1f, 0.5f), new Vector2(-62f, 2f), 84f);
            RectTransform gear = PlateButton("Settings", root, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-60f, -64f), new Vector2(120f, 120f), skin.GearPlate, skin.ShadowGear, new Vector2(32f, 32f), 10f);
            Icon(gear, skin.Gear, new Vector2(0.5f, 0.5f), new Vector2(0f, 2f), 96f);

            // the bottom stack, from the bottom: nav bar, mission, JOGAR, layer card
            RectTransform nav = PlateButton("Nav", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 40f), new Vector2(960f, 176f), skin.NavBar, skin.ShadowBar, new Vector2(36f, 36f), 12f);
            nav.GetComponent<Button>().interactable = false;
            Destroy(nav.GetComponent<Button>());
            Navigate(nav, skin, 0, skin.Worlds, "menu.worlds", false);
            Navigate(nav, skin, 1, skin.Shop, "menu.shop", false);
            Navigate(nav, skin, 2, skin.Crew, "menu.crew", false);
            Navigate(nav, skin, 3, skin.Album, "menu.album", true);

            RectTransform mission = Node("Mission", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 240f), new Vector2(960f, 96f));
            Picture(Node("Shadow", mission, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -8f), new Vector2(992f, 128f)), skin.ShadowChip, Color.white, true);
            Picture(mission, skin.MissionPlate, Color.white, true);
            Icon(mission, skin.Leaf, new Vector2(0f, 0.5f), new Vector2(64f, 2f), 64f);
            RectTransform missionText = Node("Line", mission, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(28f, 0f), new Vector2(800f, 64f));
            Words(missionText, Format("mission.line", Format("mission.buy_level.other", 3, "FUNIL")), 44f, ink, TextAlignmentOptions.Left);

            RectTransform play = PlateButton("Play", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 360f), new Vector2(960f, 232f), skin.Main, skin.ShadowMain, new Vector2(40f, 40f), 18f);
            RectTransform playText = Node("Label", play, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 14f), new Vector2(780f, 150f));
            TextMeshProUGUI shadowText = Words(playText, GameTexts.Get("common.play"), 128f, new Color(0.1f, 0.3f, 0.1f, 0.85f), TextAlignmentOptions.Center, 0.22f, new Color(0.1f, 0.3f, 0.1f, 0.85f));
            shadowText.rectTransform.anchoredPosition = new Vector2(0f, -8f);
            Words(playText, GameTexts.Get("common.play"), 128f, Color.white, TextAlignmentOptions.Center, 0.24f, ink);

            RectTransform card = Node("Layer", root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 616f), new Vector2(960f, 168f));
            Picture(Node("Shadow", card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(996f, 204f)), skin.ShadowCard, Color.white, true);
            Picture(card, skin.Card, Color.white, true);
            RectTransform layerText = Node("Layer", card, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(40f, -22f), new Vector2(520f, 64f));
            Words(layerText, Format("home.layer", 8, 24), 52f, ink, TextAlignmentOptions.Left);
            RectTransform noteText = Node("Note", card, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-40f, -28f), new Vector2(360f, 52f));
            Words(noteText, Format("home.note", 1, 12), 40f, Color.Lerp(ink, c.KraftBase, 0.35f), TextAlignmentOptions.Right);
            RectTransform track = Node("Track", card, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 28f), new Vector2(880f, 40f));
            Picture(track, skin.TrackPlate, Color.white, true);
            RectTransform fill = Node("Fill", track, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), Vector2.zero, new Vector2(272f, 40f));
            Picture(fill, skin.FillPlate, Color.white, true);
            RectTransform percent = Node("Percent", card, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-40f, 76f), new Vector2(0f, 0f));
            percent.gameObject.SetActive(false);
        }

        private static void Destroy(UnityEngine.Object target) => UnityEngine.Object.DestroyImmediate(target);

        // One nav item: icon over a label, a button of at least 120 units; "new" puts a gold star badge on its corner.
        private static void Navigate(RectTransform bar, Skin skin, int index, Sprite icon, string key, bool news)
        {
            float width = 216f;
            float x = 24f + width / 2f + index * (width + 24f) - 480f;
            RectTransform item = Node("Item-" + key, bar, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(x, 2f), new Vector2(width, 144f));
            Image hit = item.gameObject.AddComponent<Image>();
            hit.color = new Color(1f, 1f, 1f, 0f);
            var button = item.gameObject.AddComponent<Button>();
            button.targetGraphic = hit;
            button.transition = Selectable.Transition.None;
            Icon(item, icon, new Vector2(0.5f, 1f), new Vector2(0f, -52f), 96f);
            RectTransform label = Node("Label", item, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 2f), new Vector2(206f, 44f));
            Words(label, GameTexts.Get(key), 38f, skin.Colors.Cream, TextAlignmentOptions.Center, 0.2f, skin.Colors.Ink);
            if (news)
            {
                Icon(item, skin.Star, new Vector2(1f, 1f), new Vector2(-34f, -22f), 64f);
            }
        }

        private static void Title(RectTransform root, Skin skin, string content, Vector2 position, Vector2 size, float fontSize, Color top, Color bottom)
        {
            Palette c = skin.Colors;
            RectTransform group = Node("Title-" + content, root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), position, size);
            TextMeshProUGUI shadow = Words(group, content, fontSize, new Color(0.05f, 0.03f, 0.0f, 0.55f), TextAlignmentOptions.Center, skin.Rich ? 0.42f : 0.34f, new Color(0.05f, 0.03f, 0.0f, 0.55f));
            shadow.rectTransform.anchoredPosition = new Vector2(8f, -22f);
            if (skin.Rich)
            {
                Words(group, content, fontSize, c.Cream, TextAlignmentOptions.Center, 0.46f, c.Cream);
            }

            Words(group, content, fontSize, ink(c), TextAlignmentOptions.Center, skin.Rich ? 0.36f : 0.32f, c.Ink);
            TextMeshProUGUI face = Words(group, content, fontSize, Color.white, TextAlignmentOptions.Center, 0.0f, null);
            face.enableVertexGradient = true;
            face.colorGradient = new VertexGradient(top, top, bottom, bottom);
        }

        private static Color ink(Palette c) => c.Ink;

        // Floating leaves and sparkles over the park in the rich look (a fixed seed: the same capture every time).
        private static void Scatter(RectTransform root, Skin skin)
        {
            var random = new System.Random(25);
            for (int i = 0; i < 9; i++)
            {
                float x = (float)(random.NextDouble() * 1000.0) - 500f;
                float y = -700f - (float)(random.NextDouble() * 520.0);
                float size = 44f + (float)(random.NextDouble() * 36.0);
                RectTransform leaf = Node("Leaf", root, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(size, size));
                leaf.localRotation = Quaternion.Euler(0f, 0f, (float)(random.NextDouble() * 360.0));
                Picture(leaf, skin.Leaf, new Color(1f, 1f, 1f, 0.9f), false);
            }
        }

        // ---- the states board (P13): normal, pressed, disabled, new, locked, by shape and not only by colour ----

        private static void BuildStates(RectTransform root, Skin skin)
        {
            Palette c = skin.Colors;
            Image ground = Stretch("Ground", root).gameObject.AddComponent<Image>();
            ground.color = Color.Lerp(c.Cream, c.KraftTop, 0.35f);
            string[] names = { "normal", "pressed", "disabled", "new", "locked" };
            for (int i = 0; i < names.Length; i++)
            {
                float y = -120f - i * 280f;
                RectTransform cell = PlateButton(names[i], root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(640f, 232f), skin.Main, i == 1 ? null : skin.ShadowMain, new Vector2(40f, 40f), i == 1 ? 0f : 18f);
                Image face = (Image)cell.GetComponent<Button>().targetGraphic;
                Color shade = Color.white;
                if (i == 1)
                {
                    cell.localScale = new Vector3(0.94f, 0.94f, 1f);
                    cell.anchoredPosition += new Vector2(0f, -10f);
                    shade = new Color(0.86f, 0.86f, 0.86f, 1f);
                }

                if (i == 2 || i == 4)
                {
                    shade = new Color(0.62f, 0.64f, 0.62f, 1f);
                }

                face.color = shade;
                RectTransform text = Node("Label", cell, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(i == 4 ? 40f : 0f, 14f), new Vector2(i == 4 ? 440f : 520f, 120f));
                Words(text, GameTexts.Get("common.play"), 96f, i == 2 || i == 4 ? new Color(0.9f, 0.9f, 0.88f) : Color.white, TextAlignmentOptions.Center, 0.24f, c.Ink);
                if (i == 3)
                {
                    Icon(cell, skin.Star, new Vector2(1f, 1f), new Vector2(-24f, -12f), 104f);
                }

                if (i == 4)
                {
                    Icon(cell, skin.Lock, new Vector2(0f, 0.5f), new Vector2(110f, 6f), 108f);
                }

                RectTransform tag = Node("Tag", root, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, y - 238f), new Vector2(640f, 40f));
                Words(tag, names[i].ToUpperInvariant(), 34f, c.Ink, TextAlignmentOptions.Center);
            }
        }
    }
}
