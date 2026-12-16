using System.Collections.Generic;
using System.Text.RegularExpressions;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The inner screens in the home panel's style B (IR.27): the shop, the album, the settings, the worlds, the crew and the
    /// cards of the offline notice, the park and a new piece. The screens are still built with the kit's pieces; this walks one
    /// built page and puts the style B plates on it: the card and the rows take the cream plate with its soft shadow, every
    /// pill button takes the green, gold or cream plate with the same press feedback as the home (one <see cref="HomeJuice"/>
    /// per page), and the notes take the body font (SemiBold). Pre-built objects only: nothing is created at run time.
    /// </summary>
    internal sealed class InnerSkin
    {
        private static readonly Regex BodyName = new Regex("^(Note|Deed|Tag\\d*|Version|MusicCredit|Pieces|Summary|Working|HatsTitle|SpecialsTitle|Caption\\d*|Line)$");
        private static readonly Regex RowName = new Regex("^(Special|Row)\\d*$");

        private static Dictionary<string, Sprite> cached;

        private readonly Dictionary<string, Sprite> sprites;
        private readonly UiRoleColors colors;
        private readonly StageFonts.Set fonts;

        public InnerSkin(UiRoleColors roleColors, StageFonts.Set typeface)
        {
            Dictionary<string, Sprite> made = HomeArt.Ensure(out StyleProof.HomeKit kit);
            if (cached == null || cached.ContainsValue(null))
            {
                cached = made;
            }

            Cream = kit.Colors.Cream;
            sprites = cached;
            colors = roleColors;
            fonts = typeface;
        }

        /// <summary>The plates a screen's buttons change between when their state changes (<see cref="MenuHud.Face"/>).</summary>
        public Sprite Action => sprites["SmallAction"];

        public Sprite Soft => sprites["SmallCream"];

        public Sprite Gold => sprites["SmallGold"];

        public Sprite Dark => sprites["GearPlate"];

        public Color Cream { get; }

        /// <summary>Styles a page built by the kit: <paramref name="page"/> is the page's root (its veil is on it).</summary>
        public void Apply(RectTransform page, HomePanelBuilder.Context frame = null)
        {
            // The frame's own plates (back) come first: their feedback is already bound to their index.
            List<HomeJuice.Plate> plates = frame != null ? frame.Plates : new List<HomeJuice.Plate>();
            List<PressFeedback> pressables = frame != null ? frame.Pressables : new List<PressFeedback>();
            RectTransform card = null;
            foreach (Image image in page.GetComponentsInChildren<Image>(true))
            {
                if (image.name == "Card" && card == null && image.GetComponent<Outline>() != null)
                {
                    card = image.rectTransform;
                    Cardify(image, "Card", "ShadowCard", Color.white, 36f);
                }
                else if (RowName.IsMatch(image.name) && image.GetComponent<Outline>() != null)
                {
                    Cardify(image, "SmallCream", null, new Color(0.96f, 0.9f, 0.78f, 1f), 0f);
                }
            }

            foreach (Button button in page.GetComponentsInChildren<Button>(true))
            {
                if (button.GetComponent<ClayPress>() != null)
                {
                    Platify(button, plates, pressables);
                }
            }

            foreach (TMP_Text text in page.GetComponentsInChildren<TMP_Text>(true))
            {
                if (BodyName.IsMatch(text.name) && text.GetComponentInParent<Button>() == null)
                {
                    text.font = fonts.SemiBold;
                    text.fontSharedMaterial = fonts.BodyOnCard;
                }
            }

            var group = page.gameObject.AddComponent<CanvasGroup>();
            var juice = page.gameObject.AddComponent<HomeJuice>();
            juice.Setup(plates.ToArray(), -1, System.Array.Empty<RectTransform>(), null, System.Array.Empty<Graphic>(), card, group);
            juice.BeginWhenShown();
            for (int i = 0; i < pressables.Count; i++)
            {
                pressables[i].Bind(juice, i);
            }
        }

        // A card or a row: the sliced plate in place of the pill and its ink line, and under it (a card) the soft shadow.
        private void Cardify(Image image, string plate, string shadow, Color tint, float grow)
        {
            Strip(image);
            image.sprite = sprites[plate];
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1f;
            image.color = tint;
            if (shadow != null)
            {
                Under(image.rectTransform, shadow, grow);
            }
        }

        // A pill button: the green plate (the main action), the gold one (the reward) or the cream one (the rest).
        private void Platify(Button button, List<HomeJuice.Plate> plates, List<PressFeedback> pressables)
        {
            Image face = button.GetComponent<Image>();
            Color was = face.color;
            string plate = Same(was, colors.Primary) ? "SmallAction" : Same(was, colors.Reward) ? "SmallGold" : "SmallCream";
            Strip(face);
            Object.DestroyImmediate(button.GetComponent<ClayPress>());
            face.sprite = sprites[plate];
            face.type = Image.Type.Sliced;
            face.pixelsPerUnitMultiplier = 1f;
            face.color = Color.white;
            button.transition = Selectable.Transition.None;
            Soften(face);
            plates.Add(new HomeJuice.Plate { face = face.rectTransform, shadow = null, drop = 8f });
            pressables.Add(button.gameObject.AddComponent<PressFeedback>());
        }

        // The kit's slab and ink line go: the sprite carries its own line and the shadow is a soft picture under it.
        private static void Strip(Graphic face)
        {
            foreach (Shadow effect in face.GetComponents<Shadow>())
            {
                Object.DestroyImmediate(effect);
            }
        }

        // A button's shadow is two faint copies of its own plate, one under the other: they follow the face (layout, hiding,
        // press) with no extra object; a card's is a soft picture beneath it (below).
        private static void Soften(Graphic face)
        {
            AddShadow(face, new Color(0.17f, 0.11f, 0.04f, 0.26f), -8f);
            AddShadow(face, new Color(0.17f, 0.11f, 0.04f, 0.12f), -16f);
        }

        private static void AddShadow(Graphic face, Color color, float drop)
        {
            Shadow effect = face.gameObject.AddComponent<Shadow>();
            effect.effectColor = color;
            effect.effectDistance = new Vector2(0f, drop);
            effect.useGraphicAlpha = false;
        }

        // The card's soft shadow is a sibling drawn just before it (a child would draw over the face), with its anchors.
        private Image Under(RectTransform face, string shadow, float grow)
        {
            var node = new GameObject(face.name + "Shadow", typeof(RectTransform), typeof(LayoutElement)).GetComponent<RectTransform>();
            node.SetParent(face.parent, false);
            node.SetSiblingIndex(face.GetSiblingIndex());
            node.GetComponent<LayoutElement>().ignoreLayout = true;
            node.anchorMin = face.anchorMin;
            node.anchorMax = face.anchorMax;
            node.pivot = face.pivot;
            node.anchoredPosition = face.anchoredPosition + new Vector2(0f, -10f);
            node.sizeDelta = face.sizeDelta + new Vector2(grow, grow);
            Image image = node.gameObject.AddComponent<Image>();
            image.sprite = sprites[shadow];
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = 1f;
            image.raycastTarget = false;
            return image;
        }

        private static bool Same(Color a, Color b) =>
            Mathf.Approximately(a.r, b.r) && Mathf.Approximately(a.g, b.g) && Mathf.Approximately(a.b, b.b);
    }
}
