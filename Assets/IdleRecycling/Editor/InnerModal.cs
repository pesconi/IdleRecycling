using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The three notices of the game (the park, the return after being away and a new piece) in the composition of the inner
    /// screens (IR.27d, style B): a cream card with a gold rim and its soft shadow, and the title hung over the dark veil above
    /// the card in the 3D gold of the home (shadow, rim, ink and a gradient face). Run on a page after <see cref="InnerSkin.Apply"/>.
    /// </summary>
    internal static class InnerModal
    {
        /// <summary>How far above the card's top edge the title's centre sits.</summary>
        public const float TitleLift = 104f;

        public static void Crown(RectTransform card, TMP_Text title, StageFonts.Set fonts, float fontSize)
        {
            var sprites = HomeArt.Ensure(out StyleProof.HomeKit kit);
            Rim(card, sprites["SmallGold"]);

            RectTransform at = title.rectTransform;
            at.anchoredPosition = new Vector2(0f, TitleLift);
            at.sizeDelta = new Vector2(ScreenFit.Width - 2f * ScreenFit.SideMargin + 40f, 170f);
            title.textWrappingMode = TextWrappingModes.Normal;
            title.enableAutoSizing = true;
            title.fontSizeMax = fontSize;
            title.fontSizeMin = fontSize * 0.55f;
            title.font = fonts.Font;
            title.fontSharedMaterial = fonts.OnCard;
            title.color = Color.white;
            title.enableVertexGradient = true;
            title.colorGradient = new VertexGradient(kit.TitleTop, kit.TitleTop, kit.TitleBottom, kit.TitleBottom);

            // Layers behind the face, in the order shadow, rim, ink (the home's title); TextEcho keeps their words equal.
            TMP_Text shadow = Layer(title, "TitleShadow", fonts.TitleShadow, new Color(0.05f, 0.03f, 0f, 0.55f), new Vector2(3f, TitleLift - 9f));
            TMP_Text rim = Layer(title, "TitleRim", fonts.TitleRim, kit.Colors.Cream, new Vector2(0f, TitleLift));
            TMP_Text ink = Layer(title, "TitleInk", fonts.TitleInk, kit.Colors.Ink, new Vector2(0f, TitleLift));
            int index = title.transform.GetSiblingIndex();
            shadow.transform.SetSiblingIndex(index);
            rim.transform.SetSiblingIndex(index + 1);
            ink.transform.SetSiblingIndex(index + 2);
            title.gameObject.AddComponent<TextEcho>().Setup(title, new[] { shadow, rim, ink });
        }

        private static TMP_Text Layer(TMP_Text face, string name, Material material, Color color, Vector2 position)
        {
            GameObject copy = Object.Instantiate(face.gameObject, face.transform.parent);
            copy.name = name;
            var text = copy.GetComponent<TMP_Text>();
            text.fontSharedMaterial = material;
            text.enableVertexGradient = false;
            text.color = color;
            text.raycastTarget = false;
            text.rectTransform.anchoredPosition = position;
            return text;
        }

        // The gold rim: a sliced plate a little bigger than the card, drawn just under it (over its shadow).
        private static void Rim(RectTransform card, Sprite gold)
        {
            var node = new GameObject("CardRim", typeof(RectTransform), typeof(LayoutElement)).GetComponent<RectTransform>();
            node.SetParent(card.parent, false);
            node.SetSiblingIndex(card.GetSiblingIndex());
            node.GetComponent<LayoutElement>().ignoreLayout = true;
            node.anchorMin = card.anchorMin;
            node.anchorMax = card.anchorMax;
            node.pivot = card.pivot;
            node.anchoredPosition = card.anchoredPosition;
            node.sizeDelta = card.sizeDelta + new Vector2(30f, 30f);
            Image image = node.gameObject.AddComponent<Image>();
            image.sprite = gold;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1f;
            image.raycastTarget = false;
        }
    }
}
