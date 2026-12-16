using System;
using JungleDegree.IdleRecycling;
using JungleDegree.StudioKit.Editor;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static JungleDegree.IdleRecycling.Editor.HomePanelBuilder;

namespace JungleDegree.IdleRecycling.Editor
{
    /// <summary>
    /// The frame every inner screen shares (IR.27c, style B): the veil over the factory, the header with the back plate, the
    /// 3D title and the seeds chip, and under it the kraft panel that holds the screen's own content. The kraft panel and every
    /// plate keep their shadow as a sibling UNDER the face (a shadow on the face's own node would be drawn over it).
    /// </summary>
    internal static class InnerFrame
    {
        /// <summary>The header's height: the kraft panel starts under it.</summary>
        public const float HeaderHeight = 212f;
        public const float PanelWidth = 1000f;
        public const float PanelFoot = 44f;

        /// <summary>What the page's own builders get: the body (the panel's inside, its top 190 above the panel's top edge so the
        /// builders' old coordinates still land under the header), the close button and the seeds count.</summary>
        internal struct Frame
        {
            public RectTransform Page;
            public RectTransform Panel;
            public RectTransform Body;
            public Button Close;
            public TMP_Text Seeds;
            public Context Cx;
        }

        public static Frame Build(RectTransform menu, StageFonts.Set fonts, Action<TMP_Text, string> fixedText, string name, string titleKey)
        {
            var sprites = HomeArt.Ensure(out StyleProof.HomeKit kit);
            var cx = new Context { Fonts = fonts, Sprites = sprites, Kit = kit, Fixed = fixedText };
            StyleProof.Palette c = kit.Colors;

            RectTransform page = UiBuilder.Stretch(name, menu);
            page.offsetMin = new Vector2(0f, -400f);
            page.offsetMax = new Vector2(0f, 400f);
            Picture(page.gameObject, null, new Color(0.13f, 0.09f, 0.05f, 0.88f), false).raycastTarget = true;
            RectTransform content = UiBuilder.Stretch("Content", page);
            content.offsetMin = new Vector2(0f, 400f);
            content.offsetMax = new Vector2(0f, -400f);
            // a solid band behind the title: the HUD's mission line under the veil must not show through the header
            RectTransform band = Node("HeaderBand", content, TopCenter, TopCenter, Vector2.zero, new Vector2(0f, HeaderHeight));
            band.anchorMin = new Vector2(0f, 1f);
            band.anchorMax = new Vector2(1f, 1f);
            band.sizeDelta = new Vector2(0f, HeaderHeight);
            Picture(band.gameObject, null, new Color(0.13f, 0.09f, 0.05f, 1f), false).raycastTarget = false;
            Fade("TopFade", content, sprites["Top"], new Vector2(0f, 1f), new Vector2(1f, 1f), TopCenter, 420f);

            // the kraft panel: shadow under, face over, the body inside
            RectTransform panel = Node("Panel", content, Middle, Middle, Vector2.zero, new Vector2(PanelWidth, 0f));
            panel.anchorMin = new Vector2(0.5f, 0f);
            panel.anchorMax = new Vector2(0.5f, 1f);
            panel.offsetMin = new Vector2(-PanelWidth * 0.5f, PanelFoot);
            panel.offsetMax = new Vector2(PanelWidth * 0.5f, -HeaderHeight);
            RectTransform under = Node("Shadow", panel, Middle, Middle, new Vector2(0f, -12f), Vector2.zero);
            under.anchorMin = Vector2.zero;
            under.anchorMax = Vector2.one;
            under.offsetMin = new Vector2(-18f, -18f);
            under.offsetMax = new Vector2(18f, 18f);
            Picture(under.gameObject, sprites["ShadowBar"], Color.white, true);
            FaceLayer(panel, sprites["NavBar"]);
            RectTransform body = Node("Body", panel, Middle, Middle, Vector2.zero, Vector2.zero);
            body.anchorMin = Vector2.zero;
            body.anchorMax = Vector2.one;
            body.offsetMin = new Vector2(0f, 36f);
            body.offsetMax = new Vector2(0f, -24f);

            // the header
            Button back = Plate(cx, "Close", content, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(60f, -56f), new Vector2(136f, 136f),
                "GearPlate", "ShadowGear", new Vector2(32f, 32f), 10f, 8f);
            Art((RectTransform)back.transform, "Back", sprites["Back"], Middle, new Vector2(0f, 2f), new Vector2(100f, 100f), Color.white, false);
            Title(cx, content, GameTexts.Get(titleKey), titleKey, new Vector2(-70f, -44f), new Vector2(480f, 150f), 124f, kit.TitleTop, kit.TitleBottom);
            // on the dark veil the home drop reads as a ghost copy: a short one here
            content.Find("Title-" + titleKey + "/Shadow").GetComponent<RectTransform>().anchoredPosition = new Vector2(3f, -9f);

            RectTransform chip = Node("Seeds", content, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-60f, -64f), new Vector2(264f, 120f));
            Art(chip, "Shadow", sprites["ShadowChip"], Middle, new Vector2(0f, -10f), new Vector2(296f, 152f), Color.white, true);
            FaceLayer(chip, sprites["ChipPlate"]);
            Art(chip, "Seed", sprites["Seed"], new Vector2(0f, 0.5f), new Vector2(64f, 4f), new Vector2(88f, 88f), Color.white, false);
            TMP_Text seeds = Words(chip, "Count", fonts.Font, fonts.OnCard, "0", 68f, c.Ink, TextAlignmentOptions.Right, new Vector2(1f, 0.5f), new Vector2(-30f, 2f), new Vector2(140f, 90f));
            seeds.enableAutoSizing = true;
            seeds.fontSizeMax = 68f;
            seeds.fontSizeMin = 32f;

            page.gameObject.SetActive(false);
            return new Frame { Page = page, Panel = panel, Body = body, Close = back, Seeds = seeds, Cx = cx };
        }
    }
}
