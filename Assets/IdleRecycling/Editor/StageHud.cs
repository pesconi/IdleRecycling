using System;
using System.IO;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.Incremental;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The stage's HUD (P2: money and the "terreno limpo" bar at the bottom, under the line), built from the kit's pieces
    /// (<see cref="UiBuilder"/>) in the game's font, on the screen's column: the money capsule, the bar with its line on an
    /// ink plate, and the upgrades in two rows (Funil, Esteira, Triturador; Prensa, the world's machine, Bibopzis), the one the
    /// money pays for in the main action's green, the others unavailable; over them the numbers off the pile, the park's button (in the
    /// bar's place at 100%), the park's card, a toast, and at the top the villain's tantrum: its banner and the "proteger"
    /// button in the danger colour (D4, IR.4c). The game writes them through <see cref="LineHud"/> (IR.4). Three text sizes only.
    /// </summary>
    public static partial class StageHud
    {
        public const string PillPath = "Assets/IdleRecycling/Art/UI/Pill.png";

        /// <summary>The three sizes of the standard: the money, the buttons, the bar's line.</summary>
        public const float MoneySize = 60f;
        public const float ButtonSize = 44f;
        public const float LineSize = 38f;

        /// <summary>The HUD's margin over the safe area's bottom.</summary>
        public const float BottomMargin = 2f * ScreenFit.Gap;
        public const float ButtonHeight = HudSkin.Touch; // 48 dp (IR.31)
        public const float BarHeight = 48f;
        public const float PlateHeight = 56f;
        public const float MoneyHeight = 92f;
        /// <summary>The money and the bar's line share one width (the sheet's dark capsules, one over the other).</summary>
        public const float CapsuleWidth = 520f;

        /// <summary>What the still HUD shows: a few coins, the first sliver of the lot cleaned.</summary>
        public const double StageMoney = 8d;
        public const int StageLayers = 8;
        public const int StageLayer = 1;
        public const float StageLayerShare = 0.4f;
        public const float StageCleaned = (StageLayer + StageLayerShare) / StageLayers;

        /// <summary>The game's colours by role: the studio's, with the sheet's green for the main action.</summary>
        public static UiRoleColors Colors => new UiRoleColors { Primary = UiRoleColors.Hex(0x3dbe6b), Ink = StageLook.Ink };

        /// <summary>The upgrades' names (text keys, T2), in <see cref="LineUpgrade"/> order.</summary>
        public static string[] UpgradeNames => LineHud.UpgradeNames;

        /// <summary>A still text of the language in use: <paramref name="key"/> with its placeholders filled (Editor only).</summary>
        public static string Sample(string key, params object[] values)
        {
            string text = GameTexts.Get(key);
            for (int i = 0; i < values.Length; i++)
            {
                text = text.Replace("{" + i + "}", Convert.ToString(values[i], System.Globalization.CultureInfo.InvariantCulture));
            }

            return text;
        }

        /// <summary>
        /// Puts a kit <see cref="TextBinding"/> on <paramref name="on"/> for the labels that only change with the language
        /// (D3): each label gets its key, and its text now.
        /// </summary>
        public static TextBinding Bind(GameObject on, TMP_Text[] labels, string[] keys)
        {
            var binding = on.AddComponent<TextBinding>();
            var data = new SerializedObject(binding);
            SerializedProperty labelList = data.FindProperty("labels");
            SerializedProperty keyList = data.FindProperty("keys");
            labelList.arraySize = labels.Length;
            keyList.arraySize = keys.Length;
            for (int i = 0; i < labels.Length; i++)
            {
                labels[i].text = GameTexts.Get(keys[i]);
                labelList.GetArrayElementAtIndex(i).objectReferenceValue = labels[i];
                keyList.GetArrayElementAtIndex(i).stringValue = keys[i];
            }

            data.ApplyModifiedPropertiesWithoutUndo();
            return binding;
        }

        /// <summary>The label of a kit pill button.</summary>
        public static TMP_Text LabelOf(Component button) => button.GetComponentInChildren<TMP_Text>(true);

        /// <summary>The highest point of the HUD over the bottom of the safe area, in canvas units (the framing keeps the line above it).</summary>
        public const float Top = BottomMargin + 2f * ButtonHeight + 3f * ScreenFit.Gap + BarHeight + PlateGap + PlateHeight + MoneyHeight;

        /// <summary>The bar's line sits just over the bar (they read as one piece).</summary>
        public const float PlateGap = 6f;

        /// <summary>Draws <paramref name="canvas"/> through <paramref name="camera"/>, as the captures need (the game's HUD is an overlay).</summary>
        public static void UseCamera(Canvas canvas, Camera camera)
        {
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = camera.nearClipPlane + 0.2f;
        }

        public static Canvas Build(StageFonts.Set fonts, LineGame game)
        {
            // Touches reach the buttons only through an event system; the project reads input with the Input System only.
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var root = new GameObject("Hud", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            // Overlay (IR.4d GPU gate, T15): the HUD is drawn over the finished scene at the screen's own resolution, outside
            // the scene's MSAA and render scale. Captures render to a texture, which an overlay never reaches: StageShots
            // switches its copy to the camera (UseCamera).
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(ScreenFit.Width, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0f;

            // D19: the lot's own taps (the junk in the air, the finds) on an invisible graphic behind every control, never drawn.
            RectTransform catcher = UiBuilder.Stretch("Taps", root.transform);
            var catcherImage = catcher.gameObject.AddComponent<Image>();
            catcherImage.color = new Color(1f, 1f, 1f, 0f);
            catcherImage.canvasRenderer.cullTransparentMesh = true;
            var taps = catcher.gameObject.AddComponent<TapCatcher>();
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
            var labels = new TMP_Text[upgrades.Length];
            for (int i = 0; i < upgrades.Length; i++)
            {
                int row = Array.IndexOf(LineHud.TopRow, (LineUpgrade)i) >= 0 ? 1 : 0;
                float y = BottomMargin + ButtonHeight * 0.5f + row * (ButtonHeight + ScreenFit.Gap);
                double price = upgrades[i].CostOfNext(0);
                bool affordable = price <= StageMoney;
                (Button button, TMP_Text label) = ui.PillButton("Upgrade" + (LineUpgrade)i, safe, bottom, new Vector2(0f, y),
                    new Vector2(400f, ButtonHeight), affordable ? colors.Primary : colors.Unavailable,
                    GameTexts.Get(UpgradeNames[i]) + "\n" + coin + " " + IncrementalNumberFormat.ToText(price), (int)ButtonSize, !affordable);
                buttons[i] = button;
                labels[i] = label;
            }

            for (int place = 0; place < LineHud.TopRow.Length; place++)
            {
                LineHud.PlaceInRow((RectTransform)buttons[(int)LineHud.TopRow[place]].transform, place, LineHud.TopRow.Length);
            }

            // Press and Bibopzis in halves; the world's own machine waits hidden, and LineHud splits the row in thirds where it is sold.
            LineHud.PlaceInRow((RectTransform)buttons[(int)LineUpgrade.Press].transform, 0, 2);
            LineHud.PlaceInRow((RectTransform)buttons[(int)LineUpgrade.Helpers].transform, 1, 2);
            var own = (RectTransform)buttons[(int)LineUpgrade.WorldMachine].transform;
            LineHud.PlaceInRow(own, 1, LineHud.BottomRow.Length);
            own.gameObject.SetActive(false);

            float barY = BottomMargin + 2f * ButtonHeight + 2f * ScreenFit.Gap + BarHeight * 0.5f;
            Sprite pill = EnsurePill();
            Image track = UiBuilder.Image("CleanBar", safe, pill, bottom, new Vector2(0f, barY), new Vector2(600f, BarHeight), colors.Ink);
            ClayUi.MakePill(track, pill, BarHeight);
            UiBuilder.Column(track.rectTransform);
            Image fill = UiBuilder.Image("Fill", track.rectTransform, pill, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero, colors.Primary);
            ClayUi.MakePill(fill, pill, BarHeight - 16f);
            RectTransform fillRect = fill.rectTransform;
            fillRect.anchorMin = new Vector2(0f, 0f);
            fillRect.anchorMax = new Vector2(StageLayerShare, 1f);
            fillRect.offsetMin = new Vector2(8f, 8f);
            fillRect.offsetMax = new Vector2(Mathf.Max(0f, BarHeight - 16f - 8f), -8f); // never thinner than a round dot
            ClayUi.AddGloss(fillRect, pill, BarHeight - 16f);

            float plateY = barY + BarHeight * 0.5f + PlateGap + PlateHeight * 0.5f;
            Image plate = ui.Plate("CleanPlate", safe, bottom, new Vector2(0f, plateY), new Vector2(CapsuleWidth, PlateHeight), 0.55f);
            TMP_Text line = ui.Caption("CleanLine", plate.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(CapsuleWidth - 40f, PlateHeight - 8f), LineSize, Color.white, false);
            line.text = Sample("hud.layer", StageLayer + 1, StageLayers, Mathf.RoundToInt(StageLayerShare * 100f));

            // IR.15c: the chip with the painting's pieces, beside the line's plate, and the modal of a new piece.
            (PaintingHud paintingHud, GameObject chip) = PaintingHudPieces(ui, safe, colors, fonts, root.transform,
                new Vector2(CapsuleWidth * 0.5f + ScreenFit.Gap + PieceChipWidth * 0.5f, plateY));

            float moneyY = plateY + PlateHeight * 0.5f + ScreenFit.Gap + MoneyHeight * 0.5f;
            // The sheet's money capsule: the kit's ink plate, nearly opaque, white numbers with the ink outline.
            Image capsule = ui.Plate("Money", safe, bottom, new Vector2(0f, moneyY), new Vector2(CapsuleWidth, MoneyHeight), 0.9f);
            TMP_Text money = ui.Caption("Amount", capsule.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(CapsuleWidth - 40f, MoneyHeight - 16f), MoneySize, Color.white, false);
            money.text = coin + " " + IncrementalNumberFormat.ToText(StageMoney);

            // At 100% the bar and its line give their place to the park's button (same rect, the main action's green).
            float parkY = (barY - BarHeight * 0.5f + plateY + PlateHeight * 0.5f) * 0.5f;
            (Button park, TMP_Text _) = ui.PillButton("ParkButton", safe, bottom, new Vector2(0f, parkY),
                new Vector2(600f, plateY + PlateHeight * 0.5f - (barY - BarHeight * 0.5f)), colors.Primary, GameTexts.Get("hud.view_park"), (int)ButtonSize);
            UiBuilder.Column((RectTransform)park.transform);

            TMP_Text[] gains = Gains(ui, safe, fonts);
            (GameObject toast, TMP_Text toastLine) = Toast(ui, safe);
            string seed = SdfFontFactory.IconTag(StageFonts.Seed);
            string adIcon = SdfFontFactory.IconTag(StageFonts.Ad);
            (GameObject card, TMP_Text cardTitle, TMP_Text cardLine, Button next, TMP_Text cardSeeds, TMP_Text cardNote, Button cardDouble) =
                ParkCard(ui, safe, colors, fonts, seed, adIcon);
            (Image banner, TMP_Text bannerLine, Button protect, Button unbury) = Tantrum(ui, safe, colors, (moneyY + plateY) * 0.5f);
            (RectTransform speech, TMP_Text speechLine) = Speech(ui, safe, colors);
            (GameObject strip, TMP_Text stripLine) = MissionStrip(ui, safe, fonts);
            RepairPieces repair = Repair(ui, safe, colors, fonts);
            RepairBoard board = Board(ui, safe, colors, fonts);
            (Button boost, TMP_Text boostLabel) = ui.PillButton("Boost", safe, bottom, new Vector2(BoostX, moneyY),
                new Vector2(BoostWidth, MoneyHeight), colors.Reward, adIcon + " 2×", (int)ButtonSize, true);
            boostLabel.spriteAsset = fonts.Icons;
            boost.gameObject.SetActive(false);
            (GameObject offline, TMP_Text offlineAmount, TMP_Text offlineLine, Button offlineDouble, Button offlineClose) =
                OfflineCard(ui, safe, colors, fonts, coin, adIcon);

            // IR.31 (D42): the play HUD in style B, over the pieces the kit built.
            var skin = new HudSkin(colors, fonts);
            for (int i = 0; i < buttons.Length; i++)
            {
                bool pays = upgrades[i].CostOfNext(0) <= StageMoney;
                skin.Button(buttons[i], labels[i], skin.Rest, pays ? PayFace : Color.white, false);
            }

            skin.Button(park, LabelOf(park), skin.Rest, PayFace, false);
            skin.Button(boost, boostLabel, skin.Gold, Color.white, false);
            skin.Button(protect, LabelOf(protect), skin.Rest, colors.Danger, true);
            skin.Button(unbury, LabelOf(unbury), skin.Rest, UnburyColor, true);
            foreach (GameObject cream in new[] { plate.gameObject, capsule.gameObject, toast, strip, chip })
            {
                skin.Plate(cream.GetComponent<Image>(), Color.white, false);
            }

            skin.Plate(banner, Color.white, true);
            skin.Balloon(speech);

            var hud = root.AddComponent<LineHud>();
            var data = new SerializedObject(hud);
            data.FindProperty("payFace").colorValue = PayFace;
            data.FindProperty("restPlate").objectReferenceValue = skin.Rest;
            data.FindProperty("money").objectReferenceValue = money;
            data.FindProperty("board").objectReferenceValue = board;
            data.FindProperty("barFill").objectReferenceValue = fillRect;
            data.FindProperty("barDot").floatValue = BarHeight - 16f;
            data.FindProperty("barLine").objectReferenceValue = line;
            SerializedProperty list = data.FindProperty("upgrades");
            list.arraySize = buttons.Length;
            for (int i = 0; i < buttons.Length; i++)
            {
                SerializedProperty entry = list.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("button").objectReferenceValue = buttons[i];
                entry.FindPropertyRelative("face").objectReferenceValue = buttons[i].GetComponent<Image>();
                entry.FindPropertyRelative("label").objectReferenceValue = labels[i];
            }

            data.FindProperty("ink").colorValue = colors.Ink;
            data.FindProperty("textOnColor").objectReferenceValue = fonts.OnColor;
            data.FindProperty("textOnCard").objectReferenceValue = fonts.OnCard;
            data.FindProperty("coinTag").stringValue = coin;
            data.FindProperty("parkButton").objectReferenceValue = park;
            SerializedProperty hidden = data.FindProperty("hiddenByPark");
            hidden.arraySize = 3;
            hidden.GetArrayElementAtIndex(0).objectReferenceValue = track.gameObject;
            hidden.GetArrayElementAtIndex(1).objectReferenceValue = plate.gameObject;
            hidden.GetArrayElementAtIndex(2).objectReferenceValue = chip;
            data.FindProperty("paintings").objectReferenceValue = paintingHud;
            data.FindProperty("card").objectReferenceValue = card;
            data.FindProperty("cardTitle").objectReferenceValue = cardTitle;
            data.FindProperty("cardLine").objectReferenceValue = cardLine;
            data.FindProperty("nextButton").objectReferenceValue = next;
            data.FindProperty("cardSeeds").objectReferenceValue = cardSeeds;
            data.FindProperty("cardNote").objectReferenceValue = cardNote;
            data.FindProperty("cardDouble").objectReferenceValue = cardDouble;
            data.FindProperty("seedTag").stringValue = seed;
            data.FindProperty("nextBeside").vector2Value = new Vector2(OfflineCloseX, OfflineButtonY);
            SerializedProperty gainList = data.FindProperty("gains");
            gainList.arraySize = gains.Length;
            for (int i = 0; i < gains.Length; i++)
            {
                gainList.GetArrayElementAtIndex(i).objectReferenceValue = gains[i];
            }

            data.FindProperty("gainColor").colorValue = Color.white;
            data.FindProperty("toast").objectReferenceValue = toast;
            data.FindProperty("toastLine").objectReferenceValue = toastLine;
            data.FindProperty("tantrumBanner").objectReferenceValue = banner;
            data.FindProperty("tantrumLine").objectReferenceValue = bannerLine;
            data.FindProperty("protectButton").objectReferenceValue = protect;
            data.FindProperty("unburyButton").objectReferenceValue = unbury;
            data.FindProperty("dangerBanner").colorValue = colors.Danger;
            data.FindProperty("goldBanner").colorValue = colors.Reward;
            data.FindProperty("repairBanner").colorValue = colors.Ink;
            data.FindProperty("goldGainColor").colorValue = colors.Reward;
            data.FindProperty("speech").objectReferenceValue = speech;
            data.FindProperty("speechLine").objectReferenceValue = speechLine;
            data.FindProperty("speechTail").objectReferenceValue = speech.Find("Tail");
            SerializedProperty underProtect = data.FindProperty("hiddenByProtect");
            Button seedsButton = MenuHudBuilder.Build(ui, safe, colors, fonts, seed, root, new Vector2(-BoostX, moneyY), game);
            skin.Button(seedsButton, LabelOf(seedsButton), skin.Rest, Color.white, false);
            underProtect.arraySize = 4;
            underProtect.GetArrayElementAtIndex(0).objectReferenceValue = capsule.gameObject;
            underProtect.GetArrayElementAtIndex(1).objectReferenceValue = plate.gameObject;
            underProtect.GetArrayElementAtIndex(2).objectReferenceValue = seedsButton.gameObject;
            underProtect.GetArrayElementAtIndex(3).objectReferenceValue = chip;
            data.FindProperty("boostButton").objectReferenceValue = boost;
            data.FindProperty("boostLabel").objectReferenceValue = boostLabel;
            data.FindProperty("adTag").stringValue = adIcon;
            data.FindProperty("offlineCard").objectReferenceValue = offline;
            data.FindProperty("offlineAmount").objectReferenceValue = offlineAmount;
            data.FindProperty("offlineLine").objectReferenceValue = offlineLine;
            data.FindProperty("offlineDouble").objectReferenceValue = offlineDouble;
            data.FindProperty("offlineClose").objectReferenceValue = offlineClose;
            data.FindProperty("closeBeside").vector2Value = new Vector2(OfflineCloseX, OfflineButtonY);
            data.FindProperty("missionStrip").objectReferenceValue = strip;
            data.FindProperty("missionLine").objectReferenceValue = stripLine;
            data.FindProperty("taps").objectReferenceValue = taps;
            data.FindProperty("repairPanel").objectReferenceValue = repair.Panel;
            data.FindProperty("repairTaps").objectReferenceValue = repair.Taps;
            data.FindProperty("repairTrack").objectReferenceValue = repair.Track;
            data.FindProperty("repairZone").objectReferenceValue = repair.Zone;
            data.FindProperty("repairMarker").objectReferenceValue = repair.Marker;
            SerializedProperty pips = data.FindProperty("repairPips");
            pips.arraySize = repair.Pips.Length;
            for (int i = 0; i < repair.Pips.Length; i++)
            {
                pips.GetArrayElementAtIndex(i).objectReferenceValue = repair.Pips[i];
            }

            data.FindProperty("repairGain").objectReferenceValue = repair.Gain;
            data.FindProperty("repairTrackColor").colorValue = colors.Ink;
            data.FindProperty("repairMissColor").colorValue = colors.Danger;
            data.FindProperty("pipOn").colorValue = colors.Primary;
            data.FindProperty("pipOff").colorValue = colors.Unavailable;
            TMP_Text offlineTitle = Array.Find(offline.GetComponentsInChildren<TMP_Text>(true), label => label.name == "Title");
            data.FindProperty("fixedTexts").objectReferenceValue = Bind(root,
                new[] { LabelOf(park), LabelOf(next), LabelOf(protect), LabelOf(offlineClose), offlineTitle, repair.Hint },
                new[] { "hud.view_park", "common.restart", "hud.protect", "common.ok", "offline.title", "hud.repair_hint" });
            // The park's and the offline cards block the menu and its bar.
            paintingHud.ModalRoot.transform.SetAsLastSibling();
            card.transform.SetAsLastSibling();
            offline.transform.SetAsLastSibling();
            data.ApplyModifiedPropertiesWithoutUndo();
            HidePlayUnderHome(safe, root.GetComponentInChildren<HomeScreen>(true), menuKeep: new Transform[] { paintingHud.ModalRoot.transform, card.transform, offline.transform });

            var wiring = new SerializedObject(game);
            wiring.FindProperty("hud").objectReferenceValue = hud;
            wiring.ApplyModifiedPropertiesWithoutUndo();
            return canvas;
        }

        // The home panel shows the factory behind it, so the play HUD's own pieces (the safe area's other children) fade out
        // while it is up (IR.26); the menu itself and the cards that must stay over it keep showing.
        private static void HidePlayUnderHome(RectTransform safe, HomeScreen home, Transform[] menuKeep)
        {
            var groups = new System.Collections.Generic.List<CanvasGroup>();
            foreach (Transform child in safe)
            {
                if (child.name == "Menu" || Array.IndexOf(menuKeep, child) >= 0)
                {
                    continue;
                }

                var group = child.GetComponent<CanvasGroup>();
                groups.Add(group != null ? group : child.gameObject.AddComponent<CanvasGroup>());
            }

            var data = new SerializedObject(home);
            SerializedProperty list = data.FindProperty("playLayer");
            list.arraySize = groups.Count;
            for (int i = 0; i < groups.Count; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = groups[i];
            }

            data.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>How many numbers can float off the pile at once.</summary>
        public const int GainLabels = 8;

        /// <summary>Where the numbers start: over the truck as it drives off with the bales (D5: left of the lower row, just
        /// above the HUD).</summary>
        public static readonly Vector2 GainHome = new Vector2(-300f, Top + 150f);

        private static TMP_Text[] Gains(UiBuilder ui, RectTransform safe, StageFonts.Set fonts)
        {
            var gains = new TMP_Text[GainLabels];
            for (int i = 0; i < gains.Length; i++)
            {
                gains[i] = ui.Label("Gain" + i, safe, new Vector2(0.5f, 0f), GainHome, LineSize, fonts.OnColor);
                gains[i].spriteAsset = fonts.Icons; // the kit's Label leaves it out; the gains carry the coin icon
                gains[i].gameObject.SetActive(false);
            }

            return gains;
        }

        /// <summary>The toast at the top: a line on an ink plate (the world's name).</summary>
        private static (GameObject, TMP_Text) Toast(UiBuilder ui, RectTransform safe)
        {
            Image plate = ui.Plate("Toast", safe, new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(CapsuleWidth, MoneyHeight), 0.85f);
            TMP_Text line = ui.Caption("Line", plate.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(CapsuleWidth - 40f, MoneyHeight - 16f), ButtonSize, Color.white, false);
            plate.gameObject.SetActive(false);
            return (plate.gameObject, line);
        }

        /// <summary>
        /// The tantrum's banner sits in the sky over the villain (under the top of the safe area), leaving the villain in
        /// view; the "proteger" button takes the place of the money and the bar's line while it shows, under the thumb (D5:
        /// over the HUD it would hide the line's lower row).
        /// </summary>
        public const float BannerY = -110f;

        /// <summary>The banner's bottom under the top of the safe area, canvas units (the framing keeps the villain under it).</summary>
        public const float BannerBottom = -BannerY + MoneyHeight * 0.5f;

        /// <summary>The dig-out button's colour (D13): the studio's orange, the villain's cone, apart from the danger red.</summary>
        public static readonly Color UnburyColor = UiRoleColors.Hex(0xff9f43);
        public static readonly Color PayFace = new Color(0.68f, 0.9f, 0.55f, 1f);

        /// <summary>The dig-out button's width (canvas units): its one word, short enough to stand over a machine.</summary>
        public const float UnburyWidth = 460f;

        /// <summary>
        /// The tantrum (D4) and what it leaves (D13): a banner at the top (the game colours it: danger, gold, ink), the button
        /// that sends the Bibopzis to cover, and the one that digs a buried machine out (the game stands it over the machine).
        /// </summary>
        private static (Image, TMP_Text, Button, Button) Tantrum(UiBuilder ui, RectTransform safe, UiRoleColors colors, float protectY)
        {
            var top = new Vector2(0.5f, 1f);
            Image plate = ui.Plate("TantrumBanner", safe, top, new Vector2(0f, BannerY), new Vector2(ScreenFit.Width - 2f * ScreenFit.SideMargin, MoneyHeight), 0.9f);
            plate.color = colors.Danger; // the kit's plate, in the warning colour
            UiBuilder.Column(plate.rectTransform);
            TMP_Text line = ui.Caption("Line", plate.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(ScreenFit.Width - 2f * ScreenFit.SideMargin - 40f, MoneyHeight - 16f), ButtonSize, Color.white, false);
            line.text = GameTexts.Get(VillainLines.Montao.Coming);
            (Button protect, TMP_Text _) = ui.PillButton("Protect", safe, new Vector2(0.5f, 0f), new Vector2(0f, protectY), new Vector2(560f, ButtonHeight),
                colors.Danger, GameTexts.Get("hud.protect"), (int)ButtonSize);
            // The game stands it over the buried machine (anchored at the middle, as the balloon).
            (Button unbury, TMP_Text _) = ui.PillButton("Unbury", safe, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(UnburyWidth, ButtonHeight), UnburyColor, GameTexts.Get(VillainLines.Montao.Fix), (int)ButtonSize);
            plate.gameObject.SetActive(false);
            protect.gameObject.SetActive(false);
            unbury.gameObject.SetActive(false);
            return (plate, line, protect, unbury);
        }

        /// <summary>The repair minigame's card (D22) and its bar, canvas units.</summary>
        public static readonly Vector2 RepairSize = new Vector2(640f, 250f);
        public const float RepairTrackWidth = 540f;
        public const float RepairTrackHeight = 64f;
        private const float RepairInset = 8f;

        private struct RepairPieces
        {
            public RectTransform Panel;
            public TapCatcher Taps;
            public TMP_Text Hint;
            public Image Track;
            public RectTransform Zone;
            public RectTransform Marker;
            public Image[] Pips;
            public TMP_Text Gain;
        }

        /// <summary>
        /// The repair minigame (D22), hidden until "desentupir!": an invisible catcher over everything above the bottom HUD
        /// (the finger anywhere on the lot counts), the light card the game stands over the buried machine with its hint, the
        /// ink bar with the green zone and the white marker, a pip per hit; and the coins' label that rises over it.
        /// </summary>
        private static RepairPieces Repair(UiBuilder ui, RectTransform safe, UiRoleColors colors, StageFonts.Set fonts)
        {
            var pieces = new RepairPieces();
            Sprite pill = EnsurePill();
            var center = new Vector2(0.5f, 0.5f);

            RectTransform catcher = UiBuilder.Stretch("RepairTaps", safe);
            catcher.offsetMin = new Vector2(0f, Top + ScreenFit.Gap);
            var catcherImage = catcher.gameObject.AddComponent<Image>();
            catcherImage.color = new Color(1f, 1f, 1f, 0f);
            catcherImage.canvasRenderer.cullTransparentMesh = true;
            pieces.Taps = catcher.gameObject.AddComponent<TapCatcher>();

            var root = new GameObject("Repair", typeof(RectTransform));
            pieces.Panel = root.GetComponent<RectTransform>();
            pieces.Panel.SetParent(safe, false);
            pieces.Panel.anchorMin = pieces.Panel.anchorMax = pieces.Panel.pivot = center;
            pieces.Panel.sizeDelta = RepairSize;
            Image card = ui.Card("Card", pieces.Panel, center, Vector2.zero, RepairSize);
            pieces.Hint = ui.Caption("Hint", card.rectTransform, center, new Vector2(0f, 74f), new Vector2(RepairSize.x - 60f, 60f),
                ButtonSize, colors.Ink, true);
            pieces.Hint.text = GameTexts.Get("hud.repair_hint");

            pieces.Track = UiBuilder.Image("Track", card.rectTransform, pill, center, new Vector2(0f, -8f),
                new Vector2(RepairTrackWidth, RepairTrackHeight), colors.Ink);
            ClayUi.MakePill(pieces.Track, pill, RepairTrackHeight);
            RectTransform lane = UiBuilder.Stretch("Lane", pieces.Track.rectTransform);
            lane.offsetMin = new Vector2(RepairInset, RepairInset);
            lane.offsetMax = new Vector2(-RepairInset, -RepairInset);
            Image zone = UiBuilder.Image("Zone", lane, pill, center, Vector2.zero, Vector2.zero, colors.Primary);
            ClayUi.MakePill(zone, pill, 24f);
            pieces.Zone = zone.rectTransform;
            pieces.Zone.anchorMin = new Vector2(0.55f, 0f);
            pieces.Zone.anchorMax = new Vector2(0.85f, 1f);
            pieces.Zone.offsetMin = pieces.Zone.offsetMax = Vector2.zero;
            Image marker = UiBuilder.Image("Marker", lane, pill, center, Vector2.zero, new Vector2(26f, RepairTrackHeight + 30f), Color.white);
            ClayUi.MakePill(marker, pill, 26f);
            ClayUi.AddInkLine(marker, colors.Ink, 5f);
            pieces.Marker = marker.rectTransform;

            pieces.Pips = new Image[new LineTuning().RepairHits];
            for (int i = 0; i < pieces.Pips.Length; i++)
            {
                float x = (i - (pieces.Pips.Length - 1) * 0.5f) * 64f;
                Image pip = UiBuilder.Image("Pip" + i, card.rectTransform, pill, center, new Vector2(x, -84f), new Vector2(36f, 36f), colors.Unavailable);
                ClayUi.MakePill(pip, pill, 36f);
                ClayUi.AddInkLine(pip, colors.Ink, 4f);
                pieces.Pips[i] = pip;
            }

            // Nothing of the card takes the finger: it goes through to the catcher.
            foreach (Graphic graphic in root.GetComponentsInChildren<Graphic>(true))
            {
                graphic.raycastTarget = false;
            }

            pieces.Gain = ui.Label("RepairGain", safe, center, Vector2.zero, ButtonSize, fonts.OnColor);
            pieces.Gain.spriteAsset = fonts.Icons;
            pieces.Gain.raycastTarget = false;
            pieces.Gain.gameObject.SetActive(false);
            root.SetActive(false);
            catcher.gameObject.SetActive(false);
            return pieces;
        }

        /// <summary>The mission strip (D19): thin, at the top of the sky where the tantrum's banner comes (which takes its place).</summary>
        public const float MissionY = -96f;
        public const float MissionHeight = 64f;

        private static (GameObject, TMP_Text) MissionStrip(UiBuilder ui, RectTransform safe, StageFonts.Set fonts)
        {
            float width = ScreenFit.Width - 2f * ScreenFit.SideMargin;
            Image plate = ui.Plate("MissionStrip", safe, new Vector2(0.5f, 1f), new Vector2(0f, MissionY), new Vector2(width, MissionHeight), 0.72f);
            UiBuilder.Column(plate.rectTransform);
            plate.raycastTarget = false;
            TMP_Text line = ui.Caption("Line", plate.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(width - 48f, MissionHeight - 10f), LineSize, Color.white, false);
            line.spriteAsset = fonts.Icons;
            line.raycastTarget = false;
            line.text = Sample("mission.line", Sample("mission.buy_level.other", 2, GameTexts.Get(UpgradeNames[0]))) + "  0/2";
            return (plate.gameObject, line);
        }

        /// <summary>The balloon's size (canvas units): two short lines of the bar's size.</summary>
        public static readonly Vector2 SpeechSize = new Vector2(620f, 150f);

        /// <summary>
        /// The villain's speech balloon (D14): the kit's light card with the ink line, and a tail under it pointing down at the
        /// villain (a square turned 45°, in the card's colour and ink, half hidden by the card). The game places it over the
        /// villain and writes the line; two lines at most, in sentence case, the bar's size.
        /// </summary>
        private static (RectTransform, TMP_Text) Speech(UiBuilder ui, RectTransform safe, UiRoleColors colors)
        {
            var root = new GameObject("Speech", typeof(RectTransform));
            var rect = root.GetComponent<RectTransform>();
            rect.SetParent(safe, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = SpeechSize;
            Image tail = UiBuilder.Image("Tail", rect, null, new Vector2(0.5f, 0.5f), new Vector2(0f, -SpeechSize.y * 0.5f + 4f),
                new Vector2(46f, 46f), colors.Card);
            tail.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            ClayUi.AddInkLine(tail, colors.Ink, 5f);
            Image card = ui.Card("Balloon", rect, new Vector2(0.5f, 0.5f), Vector2.zero, SpeechSize);
            card.raycastTarget = false;
            tail.raycastTarget = false;
            TMP_Text line = ui.Caption("Line", card.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(SpeechSize.x - 70f, SpeechSize.y - 30f), LineSize, colors.Ink, true);
            line.textWrappingMode = TMPro.TextWrappingModes.Normal;
            line.text = GameTexts.Get(VillainLines.Montao.Warning[0]);
            root.SetActive(false);
            return (rect, line);
        }

        /// <summary>The park card's page, whose image is the veil behind the card (left out on the last quality step, T19).</summary>
        public const string ParkCardName = "ParkCard";

        /// <summary>The veil behind the park's card in a built HUD.</summary>
        public static Image ParkCardVeil(Canvas hud)
        {
            foreach (RectTransform child in hud.GetComponentsInChildren<RectTransform>(true))
            {
                if (child.name == ParkCardName)
                {
                    return child.GetComponent<Image>();
                }
            }

            return null;
        }

        /// <summary>The park card's height (canvas units): the title, the count, the seeds, the note and the two buttons.</summary>
        public const float ParkCardHeight = 740f;

        /// <summary>
        /// The park's card (D18): a veil, a light card with the title and the count, the seeds the park gives (the seed icon), the
        /// note on the factory starting anew, the ad that doubles the seeds (the reward's gold) and "recomeçar" (the main action).
        /// </summary>
        private static (GameObject, TMP_Text, TMP_Text, Button, TMP_Text, TMP_Text, Button) ParkCard(UiBuilder ui, RectTransform safe,
            UiRoleColors colors, StageFonts.Set fonts, string seed, string adIcon)
        {
            RectTransform content = ui.MenuPage(ParkCardName, safe, 0.35f, out RectTransform page);
            var center = new Vector2(0.5f, 0.5f);
            float inner = ScreenFit.Width - 2f * ScreenFit.SideMargin - 80f;
            Image card = ui.Card("Card", content, center, new Vector2(0f, 40f), new Vector2(ScreenFit.Width - 2f * ScreenFit.SideMargin, ParkCardHeight));
            UiBuilder.Column(card.rectTransform);
            var top = new Vector2(0.5f, 1f);
            TMP_Text title = ui.Caption("Title", card.rectTransform, top, new Vector2(0f, -110f), new Vector2(inner, 150f), MoneySize, colors.Ink, true);
            title.text = Sample("card.park", GameTexts.Get(WorldsScreen.WorldNames[0]));
            TMP_Text line = ui.Caption("Line", card.rectTransform, top, new Vector2(0f, -70f), new Vector2(inner, 60f), LineSize, colors.Ink, true);
            line.text = Sample("card.items", "24K");
            TMP_Text seeds = ui.Caption("Seeds", card.rectTransform, top, new Vector2(0f, -165f), new Vector2(inner, 90f), MoneySize, colors.Ink, true);
            seeds.spriteAsset = fonts.Icons;
            seeds.text = Sample("card.seeds", seed, 10);
            TMP_Text note = ui.Caption("Note", card.rectTransform, top, new Vector2(0f, -290f), new Vector2(inner, 120f), LineSize, colors.Ink, true);
            note.textWrappingMode = TMPro.TextWrappingModes.Normal;
            note.text = GameTexts.Get("card.record_new") + "\n" + Sample("card.per_seed", 2);
            (Button twice, TMP_Text twiceLabel) = ui.PillButton("Double", (RectTransform)card.transform, new Vector2(0.5f, 0f),
                new Vector2(OfflineDoubleX, OfflineDoubleY), new Vector2(OfflineDoubleWidth, ButtonHeight), colors.Reward,
                adIcon + " " + GameTexts.Get("ad.double"), (int)ButtonSize, true);
            twiceLabel.spriteAsset = fonts.Icons;
            (Button next, TMP_Text _) = ui.PillButton("Next", (RectTransform)card.transform, new Vector2(0.5f, 0f),
                new Vector2(OfflineCloseX, OfflineButtonY), new Vector2(OfflineCloseWidth, ButtonHeight), colors.Primary, GameTexts.Get("common.restart"), (int)ButtonSize);
            new InnerSkin(colors, fonts).Apply(page);
            InnerModal.Crown(card.rectTransform, title, fonts, 100f);
            page.gameObject.SetActive(false);
            return (page.gameObject, title, line, next, seeds, note, twice);
        }

        /// <summary>The rewarded ad's button (IR.6): beside the money capsule, inside the column, as tall as the capsule.</summary>
        public const float BoostWidth = 180f;
        public const float BoostX = CapsuleWidth * 0.5f + ScreenFit.Gap + BoostWidth * 0.5f;

        /// <summary>The offline card's size and its two buttons (the ad's, wide, and OK), canvas units.</summary>
        public const float PieceChipWidth = 190f;
        public const float PieceModalHeight = 1090f;
        public const float PieceModalPicture = 780f;
        public const float OfflineCardHeight = 600f;
        public const float OfflineButtonY = 130f;
        public const float OfflineDoubleY = 300f;
        public const float OfflineDoubleWidth = 760f;
        public const float OfflineCloseWidth = 760f;
        public const float OfflineDoubleX = 0f;
        public const float OfflineCloseX = 0f;

        /// <summary>
        /// The card on coming back (IR.6): a veil, the light card with "enquanto você estava fora...", the money the line made
        /// meanwhile and how long the Bibopzis worked, the ad that doubles it (the reward's gold) and OK (the main action).
        /// </summary>
        private static (GameObject, TMP_Text, TMP_Text, Button, Button) OfflineCard(UiBuilder ui, RectTransform safe, UiRoleColors colors,
            StageFonts.Set fonts, string coin, string adIcon)
        {
            RectTransform content = ui.MenuPage("OfflineCard", safe, 0.35f, out RectTransform page);
            float inner = ScreenFit.Width - 2f * ScreenFit.SideMargin - 80f;
            Image card = ui.Card("Card", content, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f),
                new Vector2(ScreenFit.Width - 2f * ScreenFit.SideMargin, OfflineCardHeight));
            UiBuilder.Column(card.rectTransform);
            TMP_Text title = ui.Caption("Title", card.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -110f),
                new Vector2(inner, 150f), MoneySize, colors.Ink, true);
            title.textWrappingMode = TMPro.TextWrappingModes.Normal;
            title.text = GameTexts.Get("offline.title");
            TMP_Text amount = ui.Caption("Amount", card.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -85f), new Vector2(inner, 90f), MoneySize, colors.Ink, true);
            amount.spriteAsset = fonts.Icons;
            amount.text = "+" + coin + " " + IncrementalNumberFormat.ToText(1234d);
            TMP_Text line = ui.Caption("Line", card.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -170f), new Vector2(inner, 60f), LineSize, colors.Ink, true);
            line.text = Sample("offline.worked", Sample("time.hours", 2));
            (Button twice, TMP_Text twiceLabel) = ui.PillButton("Double", (RectTransform)card.transform, new Vector2(0.5f, 0f),
                new Vector2(OfflineDoubleX, OfflineDoubleY), new Vector2(OfflineDoubleWidth, ButtonHeight), colors.Reward,
                adIcon + " " + GameTexts.Get("ad.double"), (int)ButtonSize, true);
            twiceLabel.spriteAsset = fonts.Icons;
            (Button close, TMP_Text _) = ui.PillButton("Close", (RectTransform)card.transform, new Vector2(0.5f, 0f),
                new Vector2(OfflineCloseX, OfflineButtonY), new Vector2(OfflineCloseWidth, ButtonHeight), colors.Primary, GameTexts.Get("common.ok"), (int)ButtonSize);
            new InnerSkin(colors, fonts).Apply(page);
            InnerModal.Crown(card.rectTransform, title, fonts, 100f);
            page.gameObject.SetActive(false);
            return (page.gameObject, amount, line, twice, close);
        }

        /// <summary>
        /// The painting's HUD (IR.15c): the chip (a 2×4 thumbnail of the pieces and "3/8") to the right of the layer line, and the
        /// modal of a new piece: a veil, the card with its title, the painting with its covers and the buttons (OK, or
        /// USAR DE FUNDO and VER NO ÁLBUM when the painting is complete). The modal starts hidden.
        /// </summary>
        private static (PaintingHud, GameObject) PaintingHudPieces(UiBuilder ui, RectTransform safe, UiRoleColors colors, StageFonts.Set fonts, Transform root,
            Vector2 chipPosition)
        {
            var bottom = new Vector2(0.5f, 0f);
            var middle = new Vector2(0.5f, 0.5f);
            Image chip = ui.Plate("PaintingChip", safe, bottom, chipPosition, new Vector2(PieceChipWidth, PlateHeight), 0.55f);
            const float cellWidth = 14f;
            const float cellHeight = 9f;
            const float cellGap = 3f;
            var cells = new Image[PaintingCatalog.PiecesPerPainting];
            float gridWidth = 2f * cellWidth + cellGap;
            float gridHeight = 4f * cellHeight + 3f * cellGap;
            for (int slot = 0; slot < cells.Length; slot++)
            {
                float x = -PieceChipWidth * 0.5f + 34f + (slot % 2) * (cellWidth + cellGap) - gridWidth * 0.5f + cellWidth * 0.5f;
                float y = gridHeight * 0.5f - cellHeight * 0.5f - (slot / 2) * (cellHeight + cellGap);
                cells[slot] = UiBuilder.Image("Piece" + slot, chip.rectTransform, null, middle, new Vector2(x, y),
                    new Vector2(cellWidth, cellHeight), Color.white);
            }

            TMP_Text count = ui.Caption("Count", chip.rectTransform, middle, new Vector2(30f, 0f),
                new Vector2(PieceChipWidth - 80f, PlateHeight - 8f), LineSize, Color.white, false);
            count.text = "3/" + PaintingCatalog.PiecesPerPainting;

            RectTransform content = ui.MenuPage("PieceModal", safe, 0.6f, out RectTransform page);
            float inner = ScreenFit.Width - 2f * ScreenFit.SideMargin - 80f;
            Image card = ui.Card("Card", content, middle, Vector2.zero, new Vector2(ScreenFit.Width - 2f * ScreenFit.SideMargin, PieceModalHeight));
            UiBuilder.Column(card.rectTransform);
            TMP_Text title = ui.Caption("Title", card.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -100f),
                new Vector2(inner, 130f), MoneySize, colors.Ink, true);
            title.text = Sample("piece.new", 4, PaintingCatalog.PiecesPerPainting);
            Vector2 pictureSize = new Vector2(PieceModalPicture * StageShots.PaintingWidth / StageShots.PaintingHeight, PieceModalPicture);
            Image picture = UiBuilder.Image("Picture", card.rectTransform, null, new Vector2(0.5f, 1f),
                new Vector2(0f, -50f - PieceModalPicture * 0.5f), pictureSize, Color.white);
            picture.preserveAspect = true;
            PaintingView view = PaintingGrid(ui, colors, picture, HomeArt.Ensure(out _)["Question"]);
            const float pairOffset = 222f;
            (Button primary, TMP_Text primaryLabel) = ui.PillButton("Primary", (RectTransform)card.transform, bottom,
                new Vector2(-pairOffset, OfflineButtonY), new Vector2(420f, ButtonHeight), colors.Primary, GameTexts.Get("piece.use"),
                (int)ButtonSize);
            (Button secondary, TMP_Text secondaryLabel) = ui.PillButton("Secondary", (RectTransform)card.transform, bottom,
                new Vector2(pairOffset, OfflineButtonY), new Vector2(420f, ButtonHeight), colors.Card, GameTexts.Get("piece.album"),
                (int)ButtonSize, true);
            new InnerSkin(colors, fonts).Apply(page);
            InnerModal.Crown(card.rectTransform, title, fonts, 96f);
            page.gameObject.SetActive(false);

            var holder = new GameObject("PaintingHud", typeof(RectTransform));
            holder.transform.SetParent(root, false);
            var hud = holder.AddComponent<PaintingHud>();
            var data = new SerializedObject(hud);
            SerializedProperty cellList = data.FindProperty("chipCells");
            cellList.arraySize = cells.Length;
            for (int i = 0; i < cells.Length; i++)
            {
                cellList.GetArrayElementAtIndex(i).objectReferenceValue = cells[i];
            }

            data.FindProperty("chipText").objectReferenceValue = count;
            data.FindProperty("cellOn").colorValue = colors.Reward;
            data.FindProperty("cellOff").colorValue = new Color(1f, 1f, 1f, 0.25f);
            data.FindProperty("modal").objectReferenceValue = page.gameObject;
            data.FindProperty("title").objectReferenceValue = title;
            data.FindProperty("view").objectReferenceValue = view;
            data.FindProperty("primary").objectReferenceValue = primary;
            data.FindProperty("primaryLabel").objectReferenceValue = primaryLabel;
            data.FindProperty("secondary").objectReferenceValue = secondary;
            data.FindProperty("secondaryLabel").objectReferenceValue = secondaryLabel;
            data.FindProperty("pairOffset").floatValue = pairOffset;
            data.ApplyModifiedPropertiesWithoutUndo();
            return (hud, chip.gameObject);
        }

        /// <summary>
        /// The covers over a painting's picture (IR.15c): a 2×4 grid of ink squares, each with a "?" and a canvas group to fade;
        /// the <see cref="PaintingView"/> goes on the picture. Shared by the home panel and the new-piece modal.
        /// </summary>
        public static PaintingView PaintingGrid(UiBuilder ui, UiRoleColors colors, Image picture, Sprite question)
        {
            const float inset = 0f; // the covers meet edge to edge: a gap would let the picture show through as a coloured hairline
            Vector2 size = picture.rectTransform.sizeDelta;
            float markSize = Mathf.Clamp(size.y * 0.25f * 0.62f, 36f, 140f); // the "?" icon of the family on each cover (IR.28)
            var covers = new Image[PaintingCatalog.PiecesPerPainting];
            for (int slot = 0; slot < covers.Length; slot++)
            {
                int column = slot % 2;
                int row = slot / 2;
                Image cover = UiBuilder.Image("Cover" + slot, picture.rectTransform, null, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero,
                    new Color(0.55f, 0.38f, 0.22f, 0.97f));
                RectTransform rect = cover.rectTransform;
                rect.anchorMin = new Vector2(column * 0.5f, 1f - (row + 1) * 0.25f);
                rect.anchorMax = new Vector2(column * 0.5f + 0.5f, 1f - row * 0.25f);
                rect.offsetMin = new Vector2(inset, inset);
                rect.offsetMax = new Vector2(-inset, -inset);
                cover.gameObject.AddComponent<CanvasGroup>();
                Image mark = UiBuilder.Image("Mark", rect, question, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(markSize, markSize), Color.white);
                mark.preserveAspect = true;
                mark.raycastTarget = false;
                covers[slot] = cover;
            }

            var view = picture.gameObject.AddComponent<PaintingView>();
            var data = new SerializedObject(view);
            data.FindProperty("picture").objectReferenceValue = picture;
            SerializedProperty list = data.FindProperty("covers");
            list.arraySize = covers.Length;
            for (int i = 0; i < covers.Length; i++)
            {
                list.GetArrayElementAtIndex(i).objectReferenceValue = covers[i];
            }

            data.ApplyModifiedPropertiesWithoutUndo();
            return view;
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
