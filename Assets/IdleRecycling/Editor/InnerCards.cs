using JungleDegree.StudioKit.Editor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static JungleDegree.IdleRecycling.Editor.HomePanelBuilder;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The pieces the inner screens share (IR.27c, the composition of the B proof): the list card (a cream plate with a soft shadow, a
    /// well for the figure, a gold ring that shows when the item is in use), the action plate that rides on its right, the gold
    /// price pill, the tab plate and the text helpers. Everything is built once here; at run time the screens only write into them.
    /// </summary>
    internal static class InnerCards
    {
        public const float CardWidth = 880f;
        public const float CardHeight = 248f;
        public const float CardStep = 268f;
        public const float WellSize = 200f;
        public const float ActionWidth = 224f;
        public const float ActionHeight = 124f;
        public const float TextLeft = 244f;
        public static readonly Color WellTint = new Color(0.86f, 0.74f, 0.55f, 1f);

        /// <summary>The pieces of one list card.</summary>
        public struct Card
        {
            public RectTransform Root;
            public RectTransform Well;
            public Image Rim;
            public Image Picture;
            public GameObject Locked;
            public TMP_Text Name;
            public TMP_Text Note;
            public RectTransform Pill;
            public Image PillFace;
            public TMP_Text Price;
            public Button Action;
            public Image Face;
            public TMP_Text Label;
        }

        /// <summary>A card at <paramref name="position"/> (top centre of the parent) with the shadow, ring, face and well.</summary>
        public static Card NewCard(Context cx, RectTransform parent, string name, Vector2 position, float height, bool withAction)
        {
            var card = new Card();
            var size = new Vector2(CardWidth, height);
            card.Root = Node(name, parent, TopCenter, TopCenter, position, size);
            card.Rim = Art(card.Root, "Rim", cx.Sprites["SmallGold"], Middle, Vector2.zero, size + new Vector2(24f, 24f), Color.white, true);
            card.Rim.raycastTarget = false;
            Art(card.Root, "Shadow", cx.Sprites["ShadowCard"], Middle, new Vector2(0f, -10f), size + new Vector2(48f, 48f), Color.white, true).raycastTarget = false;
            FaceLayer(card.Root, cx.Sprites["SmallCream"]).raycastTarget = false;
            card.Well = Node("Well", card.Root, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(22f, 0f), new Vector2(WellSize, height - 48f));
            Picture(card.Well.gameObject, cx.Sprites["SmallCream"], WellTint, true).raycastTarget = false;
            Image picture = Art(card.Well, "Picture", null, Middle, Vector2.zero, new Vector2(WellSize - 12f, height - 60f), Color.white, false);
            picture.preserveAspect = true;
            picture.raycastTarget = false;
            card.Picture = picture;
            Image veil = Art(card.Well, "Locked", cx.Sprites["SmallCream"], Middle, Vector2.zero, new Vector2(WellSize, height - 48f),
                new Color(0.17f, 0.11f, 0.04f, 0.6f), true);
            veil.raycastTarget = false;
            Art(veil.rectTransform, "Lock", cx.Sprites["Lock"], Middle, Vector2.zero, new Vector2(84f, 84f), Color.white, false).raycastTarget = false;
            card.Locked = veil.gameObject;
            if (withAction)
            {
                card.Action = Plate(cx, "Action", card.Root, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-22f, 0f),
                    new Vector2(ActionWidth, ActionHeight), "SmallCream", "ShadowChip", new Vector2(32f, 32f), 10f, 8f);
                card.Face = (Image)card.Action.targetGraphic;
                card.Label = Label(cx, (RectTransform)card.Action.transform, 46f);
            }

            return card;
        }

        /// <summary>The card's name (bold, over the well's right) and one note line under it.</summary>
        public static void Texts(Context cx, ref Card card, float nameY, float noteY, float width, float noteHeight)
        {
            StyleProof.Palette c = cx.Kit.Colors;
            card.Name = Words(card.Root, "Name", cx.Fonts.Font, cx.Fonts.OnCard, "Name", 54f, c.Ink, TextAlignmentOptions.Left,
                new Vector2(0f, 0.5f), new Vector2(TextLeft + width * 0.5f - width * 0.5f, nameY), new Vector2(width, 70f));
            card.Name.rectTransform.pivot = new Vector2(0f, 0.5f);
            Fit(card.Name, 54f, 32f);
            card.Note = Words(card.Root, "Caption", cx.Fonts.SemiBold, cx.Fonts.BodyOnCard, "Note", 34f, c.Ink, TextAlignmentOptions.TopLeft,
                new Vector2(0f, 0.5f), new Vector2(TextLeft, noteY), new Vector2(width, noteHeight));
            card.Note.rectTransform.pivot = new Vector2(0f, 1f);
            card.Note.textWrappingMode = TextWrappingModes.Normal;
            Fit(card.Note, 34f, 22f);
        }

        /// <summary>The gold price pill with the seed icon, bottom left of the text column.</summary>
        public static void Pill(Context cx, ref Card card, Vector2 position)
        {
            StyleProof.Palette c = cx.Kit.Colors;
            var size = new Vector2(196f, 66f);
            card.Pill = Node("Pill", card.Root, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(TextLeft, position.y), size);
            card.PillFace = Picture(card.Pill.gameObject, cx.Sprites["PillGold"], Color.white, true);
            card.PillFace.raycastTarget = false;
            Art(card.Pill, "Seed", cx.Sprites["Seed"], new Vector2(0f, 0.5f), new Vector2(38f, 2f), new Vector2(54f, 54f), Color.white, false).raycastTarget = false;
            card.Price = Words(card.Pill, "Price", cx.Fonts.Font, cx.Fonts.OnCard, "0", 44f, c.Ink, TextAlignmentOptions.Right,
                new Vector2(1f, 0.5f), new Vector2(-20f, 2f), new Vector2(120f, 60f));
            Fit(card.Price, 44f, 26f);
        }

        /// <summary>The label of a plate: its text fills the plate, bold, on the plate's outline material.</summary>
        public static TMP_Text Label(Context cx, RectTransform plate, float size)
        {
            TMP_Text text = Words(plate, "Label", cx.Fonts.Font, cx.Fonts.OnColor, "Label", size, Color.white, TextAlignmentOptions.Center, Middle, Vector2.zero, Vector2.zero);
            Stretch(text.rectTransform);
            text.rectOffsetFill(22f);
            Fit(text, size, size * 0.6f);
            return text;
        }

        public static void Fit(TMP_Text text, float max, float min)
        {
            text.enableAutoSizing = true;
            text.fontSizeMax = max;
            text.fontSizeMin = min;
        }

        private static void rectOffsetFill(this TMP_Text text, float margin)
        {
            text.rectTransform.offsetMin = new Vector2(margin, 0f);
            text.rectTransform.offsetMax = new Vector2(-margin, 0f);
        }
    }
}
