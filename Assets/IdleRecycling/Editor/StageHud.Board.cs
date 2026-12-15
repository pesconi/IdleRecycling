using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    public static partial class StageHud
    {
        public const int BoardSlots = RepairBoard.Slots;

        public const float ClockSize = 104f;
        public const float ChipSize = 104f;
        public const float ChipPitch = 112f;
        /// <summary>The strip's middle, down from the top of the safe area: under the banner, with a gap.</summary>
        public const float StripY = -(BannerBottom + ScreenFit.Gap + ChipSize * 0.5f + 8f);

        /// <summary>
        /// The repair board (D25, IR.11): a clock for each Bibopzi the boss hit that follows it over the lot, and under the banner a
        /// strip of their portraits with the seconds each is still away. Fixed pieces, hidden until a Bibopzi is hit.
        /// </summary>
        private static RepairBoard Board(UiBuilder ui, RectTransform safe, UiRoleColors colors, StageFonts.Set fonts)
        {
            Sprite pill = EnsurePill();
            var center = new Vector2(0.5f, 0.5f);
            RectTransform root = UiBuilder.Stretch("RepairBoard", safe);
            var board = root.gameObject.AddComponent<RepairBoard>();

            var top = new Vector2(0.5f, 1f);
            var stripRoot = new GameObject("Strip", typeof(RectTransform)).GetComponent<RectTransform>();
            stripRoot.SetParent(root, false);
            stripRoot.anchorMin = stripRoot.anchorMax = stripRoot.pivot = top;
            stripRoot.anchoredPosition = new Vector2(0f, StripY);
            stripRoot.sizeDelta = new Vector2(BoardSlots * ChipPitch, ChipSize);

            var data = new SerializedObject(board);
            SerializedProperty markerList = data.FindProperty("markers");
            SerializedProperty chipList = data.FindProperty("chips");
            markerList.arraySize = BoardSlots;
            chipList.arraySize = BoardSlots;
            Color lightCard = colors.Card;
            for (int i = 0; i < BoardSlots; i++)
            {
                // The clock over the Bibopzi: the flash under it, an ink disc, the pie of what is left, a face with the seconds.
                Image flash = UiBuilder.Image("Flash" + i, root, pill, center, Vector2.zero, new Vector2(ClockSize * 1.7f, ClockSize * 1.7f),
                    new Color(1f, 1f, 1f, 0f));
                flash.raycastTarget = false;
                flash.gameObject.SetActive(false);

                RectTransform clock = Disc("Clock" + i, root, pill, center, ClockSize, colors.Ink).rectTransform;
                Image pie = Pie("Pie", clock, pill, ClockSize - 14f, colors.Primary);
                Disc("Face", clock, pill, center, ClockSize - 44f, colors.Ink);
                TMP_Text seconds = ui.Label("Seconds", clock, center, Vector2.zero, LineSize, fonts.OnColor);
                clock.gameObject.SetActive(false);

                SerializedProperty marker = markerList.GetArrayElementAtIndex(i);
                marker.FindPropertyRelative("root").objectReferenceValue = clock;
                marker.FindPropertyRelative("pie").objectReferenceValue = pie;
                seconds.spriteAsset = fonts.Icons;
                marker.FindPropertyRelative("seconds").objectReferenceValue = seconds;
                marker.FindPropertyRelative("flash").objectReferenceValue = flash;

                // The portrait in the strip: a glow, the ink disc, the pie, the head on a light disc, and the seconds on an ink pill.
                RectTransform chip = new GameObject("Chip" + i, typeof(RectTransform)).GetComponent<RectTransform>();
                chip.SetParent(stripRoot, false);
                chip.anchorMin = chip.anchorMax = chip.pivot = center;
                chip.sizeDelta = new Vector2(ChipSize, ChipSize);
                Image glow = UiBuilder.Image("Glow", chip, pill, center, Vector2.zero, new Vector2(ChipSize * 1.3f, ChipSize * 1.3f),
                    new Color(1f, 1f, 1f, 0f));
                glow.raycastTarget = false;
                Disc("Back", chip, pill, center, ChipSize, colors.Ink);
                Image chipPie = Pie("Pie", chip, pill, ChipSize - 10f, colors.Primary);
                Disc("Plate", chip, pill, center, ChipSize - 26f, lightCard);
                Image head = UiBuilder.Image("Head", chip, null, center, Vector2.zero, new Vector2(ChipSize - 22f, ChipSize - 22f), Color.white);
                head.raycastTarget = false;
                head.preserveAspect = true;
                Image tag = UiBuilder.Image("Tag", chip, pill, center, new Vector2(0f, -ChipSize * 0.5f + 4f), new Vector2(76f, 40f), colors.Ink);
                ClayUi.MakePill(tag, pill, 40f);
                tag.raycastTarget = false;
                TMP_Text chipSeconds = ui.Label("Seconds", tag.rectTransform, center, Vector2.zero, LineSize - 6f, fonts.OnColor);
                chip.gameObject.SetActive(false);

                SerializedProperty entry = chipList.GetArrayElementAtIndex(i);
                entry.FindPropertyRelative("root").objectReferenceValue = chip;
                entry.FindPropertyRelative("head").objectReferenceValue = head;
                entry.FindPropertyRelative("pie").objectReferenceValue = chipPie;
                chipSeconds.spriteAsset = fonts.Icons;
                entry.FindPropertyRelative("seconds").objectReferenceValue = chipSeconds;
                entry.FindPropertyRelative("flash").objectReferenceValue = glow;
            }

            data.FindProperty("strip").objectReferenceValue = stripRoot;
            data.FindProperty("pieColor").colorValue = colors.Primary;
            data.FindProperty("soonColor").colorValue = colors.Reward;
            data.ApplyModifiedPropertiesWithoutUndo();
            stripRoot.gameObject.SetActive(false);
            return board;
        }

        private static Image Disc(string name, Transform parent, Sprite pill, Vector2 anchor, float size, Color color)
        {
            Image disc = UiBuilder.Image(name, parent, pill, anchor, Vector2.zero, new Vector2(size, size), color);
            disc.raycastTarget = false;
            return disc;
        }

        // A disc that fills round from the top as the share left falls: what is left of the repair.
        private static Image Pie(string name, Transform parent, Sprite pill, float size, Color color)
        {
            Image pie = Disc(name, parent, pill, new Vector2(0.5f, 0.5f), size, color);
            pie.type = Image.Type.Filled;
            pie.fillMethod = Image.FillMethod.Radial360;
            pie.fillOrigin = (int)Image.Origin360.Top;
            pie.fillClockwise = false;
            pie.fillAmount = 1f;
            return pie;
        }
    }
}
