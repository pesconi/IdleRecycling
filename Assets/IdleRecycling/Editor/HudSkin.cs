using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The play HUD in style B (IR.31, D42): the money, the layer line, the mission strip, the toast, the tantrum's banner, the
    /// painting's chip, the villain's balloon and the buttons of the line take the plates, the palette and the soft shadows of the
    /// home panel and the inner screens, as <see cref="InnerSkin"/> gives them to the cards. The HUD is still built by the kit's
    /// pieces (<see cref="StageHud"/>); this walks what it built. Pre-built objects only: nothing is created at run time, and the
    /// state changes of the game (a button that can be paid, a banner's danger) swap a plate or a tint, as the menu does.
    /// </summary>
    internal sealed class HudSkin
    {
        /// <summary>The least side of a touch target, canvas units of the 1080-wide column (48 dp on a phone of 360 to 400 dp).</summary>
        public const float Touch = 136f;

        private readonly InnerSkin inner;
        private readonly UiRoleColors colors;
        private readonly StageFonts.Set fonts;
        private readonly Sprite card;
        private readonly Sprite shadow;

        public HudSkin(UiRoleColors roleColors, StageFonts.Set typeface)
        {
            colors = roleColors;
            fonts = typeface;
            inner = new InnerSkin(roleColors, typeface);
            System.Collections.Generic.Dictionary<string, Sprite> sprites = HomeArt.Ensure(out _);
            card = sprites["SmallCream"];
            shadow = sprites["ShadowChip"];
        }

        /// <summary>The cream plate of the upgrade buttons; the tint says whether the money pays.</summary>
        public Sprite Rest => inner.Soft;

        /// <summary>A plate with text in the HUD's ink: the cream plate, or <paramref name="tint"/> over it (the banner's colour).</summary>
        public void Plate(Image plate, Color tint, bool lightText)
        {
            Dress(plate, card, tint);
            foreach (TMP_Text text in plate.GetComponentsInChildren<TMP_Text>(true))
            {
                text.fontSharedMaterial = lightText ? fonts.OnColor : fonts.OnCard;
                text.color = lightText ? Color.white : colors.Ink;
            }
        }

        /// <summary>
        /// An information strip (IR.32): the soft ink pill with light text, no bevel, edge or drop shadow, so that what is only to be
        /// read does not look like a button.
        /// </summary>
        public void Info(Image strip)
        {
            foreach (Shadow effect in strip.GetComponents<Shadow>())
            {
                Object.DestroyImmediate(effect);
            }

            foreach (Outline outline in strip.GetComponents<Outline>())
            {
                Object.DestroyImmediate(outline);
            }

            strip.sprite = UnityEditor.AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"); // a flat rounded rectangle: no bevel
            strip.type = Image.Type.Sliced;
            strip.pixelsPerUnitMultiplier = 1f;
            strip.color = new Color(colors.Ink.r, colors.Ink.g, colors.Ink.b, 0.80f);
            strip.raycastTarget = false;
            foreach (TMP_Text text in strip.GetComponentsInChildren<TMP_Text>(true))
            {
                text.fontSharedMaterial = fonts.OnColor;
                text.color = Color.white;
            }
        }

        /// <summary>The balloon: the cream plate, and its tail in the plate's colour.</summary>
        public void Balloon(RectTransform root)
        {
            Image tail = root.Find("Tail").GetComponent<Image>();
            foreach (Outline ring in tail.GetComponents<Outline>())
            {
                Object.DestroyImmediate(ring);
            }

            tail.color = inner.Cream;
            Image balloon = root.Find("Balloon").GetComponent<Image>();
            Dress(balloon, card, Color.white);
            TMP_Text line = balloon.GetComponentInChildren<TMP_Text>(true);
            line.font = fonts.SemiBold;
            line.fontSharedMaterial = fonts.BodyOnCard;
            line.color = colors.Ink;
        }

        /// <summary>A pill button of the line: green for the main action, gold for the reward, cream for the rest; a button in a
        /// warning colour is the cream plate tinted, with light text.</summary>
        public void Button(Button button, TMP_Text label, Sprite plate, Color tint, bool lightText)
        {
            Image face = button.GetComponent<Image>();
            Dress(face, plate, tint);
            Object.DestroyImmediate(button.GetComponent<ClayPress>());
            button.transition = Selectable.Transition.None;
            button.gameObject.AddComponent<HudPress>();
            label.fontSharedMaterial = lightText ? fonts.OnColor : fonts.OnCard;
            label.color = lightText ? Color.white : colors.Ink;
            Reach(face);
        }

        public Sprite Gold => inner.Gold;

        // Plate + the two faint copies of its own shape under it, as the inner screens' buttons.
        private void Dress(Image face, Sprite sprite, Color tint)
        {
            foreach (Shadow effect in face.GetComponents<Shadow>())
            {
                Object.DestroyImmediate(effect);
            }

            foreach (Outline outline in face.GetComponents<Outline>())
            {
                Object.DestroyImmediate(outline);
            }

            face.sprite = sprite;
            face.type = Image.Type.Sliced;
            face.pixelsPerUnitMultiplier = 1f;
            face.color = tint;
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

        // A button that draws smaller than the touch size answers a touch beyond its plate (the plate keeps its look).
        private static void Reach(Graphic face)
        {
            Rect rect = face.rectTransform.rect;
            RectTransform own = face.rectTransform;
            bool fixedWidth = own.anchorMin.x == own.anchorMax.x;
            bool fixedHeight = own.anchorMin.y == own.anchorMax.y;
            float width = fixedWidth ? own.sizeDelta.x : rect.width;
            float height = fixedHeight ? own.sizeDelta.y : rect.height;
            float growX = fixedWidth ? Mathf.Max(0f, (Touch - width) * 0.5f) : 0f;
            float growY = fixedHeight ? Mathf.Max(0f, (Touch - height) * 0.5f) : 0f;
            face.raycastPadding = new Vector4(-growX, -growY, -growX, -growY);
        }
    }
}
