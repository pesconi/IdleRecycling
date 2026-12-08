using System;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The seeds on the HUD (D18, IR.5a), built by the Editor from the kit's pieces (StageHud): the seeds' button left of the
    /// money (the seed and how many there are to spend), the seed shop's page (the seeds, the money every seed earned adds for
    /// ever, the items with their level and price in seeds, and the parks' button) and the gallery of parks (a postcard per
    /// world the game shows: the park's picture once it was cleaned, how many times). The hats of the shop wait for the kit's
    /// (K.27) and are not shown. Texts are written from fixed buffers and only when they change; nothing is created at run time.
    /// </summary>
    public sealed class SeedsHud : MonoBehaviour
    {
        /// <summary>The worlds as the player reads them (D18), in the tuning's order.</summary>
        public static readonly string[] WorldNames = { "LIXÃO", "PRAIA", "FERRO-VELHO" };

        /// <summary>What the shop shows, in its buttons' order: the hats come with the kit's (K.27).</summary>
        public static readonly SeedItem[] ShownItems = { SeedItem.ExtraHelper, SeedItem.Multiplier };

        [Serializable]
        public struct Postcard
        {
            public GameObject root;
            public Image picture;
            public TMP_Text caption;
        }

        [SerializeField] private Button seedsButton;
        [SerializeField] private TMP_Text seedsLabel;
        [SerializeField] private string seedTag = "";
        [SerializeField] private GameObject shopPage;
        [SerializeField] private TMP_Text shopLine;
        [SerializeField] private LineHud.UpgradeButton[] items = new LineHud.UpgradeButton[2];
        [SerializeField] private Button galleryButton;
        [SerializeField] private Button shopClose;
        [SerializeField] private GameObject galleryPage;
        [Tooltip("The gallery's card: its height follows the postcards shown.")]
        [SerializeField] private RectTransform galleryCard;
        [SerializeField] private float galleryCardTop = 240f;
        [SerializeField] private float galleryCardBottom = 250f;
        [SerializeField] private float postcardStep = 420f;
        [SerializeField] private Postcard[] postcards = Array.Empty<Postcard>();
        [Tooltip("A postcard of a world not cleaned yet: its picture darkened by this.")]
        [SerializeField] private Color unseenTint = new Color(0.22f, 0.2f, 0.26f, 1f);
        [SerializeField] private Button galleryClose;
        [SerializeField] private Color available = Color.green;
        [SerializeField] private Color unavailable = Color.gray;
        [SerializeField] private Color ink = Color.black;
        [SerializeField] private Material textOnColor;
        [SerializeField] private Material textOnCard;

        private readonly HudText seedsText = new HudText(32);
        private readonly HudText lineText = new HudText(64);
        private readonly HudText[] itemTexts = { new HudText(), new HudText() };
        private readonly HudText[] postcardTexts = { new HudText(48), new HudText(48), new HudText(48) };
        private readonly int[] faceState = { -1, -1 };

        public event Action SeedsPressed;
        public event Action<SeedItem> BuyPressed;
        public event Action GalleryPressed;
        public event Action ClosePressed;

        /// <summary>True while the shop or the gallery is up.</summary>
        public bool IsOpen => shopPage != null && (shopPage.activeSelf || galleryPage.activeSelf);
        public bool ShopShown => shopPage != null && shopPage.activeSelf;
        public bool GalleryShown => galleryPage != null && galleryPage.activeSelf;

        public string Validate()
        {
            if (seedsButton == null || seedsLabel == null || shopPage == null || shopLine == null || galleryButton == null
                || shopClose == null || galleryPage == null || galleryCard == null || galleryClose == null || textOnColor == null || textOnCard == null)
            {
                return "a piece of the seeds' HUD is missing";
            }

            if (items == null || items.Length != ShownItems.Length)
            {
                return "the seed shop needs its items";
            }

            foreach (LineHud.UpgradeButton item in items)
            {
                if (item.button == null || item.face == null || item.label == null)
                {
                    return "a seed shop button is missing a piece";
                }
            }

            if (postcards == null || postcards.Length != WorldNames.Length)
            {
                return "the gallery needs a postcard per world";
            }

            foreach (Postcard postcard in postcards)
            {
                if (postcard.root == null || postcard.picture == null || postcard.caption == null)
                {
                    return "a postcard is missing a piece";
                }
            }

            return null;
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[SeedsHud] " + error, this);
                enabled = false;
                return;
            }

            seedsButton.onClick.AddListener(() => SeedsPressed?.Invoke());
            for (int i = 0; i < items.Length; i++)
            {
                SeedItem item = ShownItems[i];
                items[i].button.onClick.AddListener(() => BuyPressed?.Invoke(item));
            }

            galleryButton.onClick.AddListener(() => GalleryPressed?.Invoke());
            shopClose.onClick.AddListener(() => ClosePressed?.Invoke());
            galleryClose.onClick.AddListener(() => ClosePressed?.Invoke());
            shopPage.SetActive(false);
            galleryPage.SetActive(false);
        }

        /// <summary>Writes the seeds' button and, while it is up, the shop (the game calls it when the loop changed).</summary>
        public void Show(WorldLoop loop)
        {
            seedsText.Clear().Append(seedTag).Append(' ').AppendShort(Math.Floor(loop.Seeds)).WriteTo(seedsLabel);
            if (!ShopShown)
            {
                return;
            }

            lineText.Clear().Append(seedTag).Append(' ').AppendShort(Math.Floor(loop.Seeds)).Append("   DINHEIRO +")
                .AppendShort(Math.Round((loop.MoneyMultiplier - 1d) * 100d)).Append("% PARA SEMPRE").WriteTo(shopLine);
            for (int i = 0; i < items.Length; i++)
            {
                SeedItem item = ShownItems[i];
                bool maxed = loop.IsMaxed(item);
                HudText text = itemTexts[i].Clear();
                if (item == SeedItem.ExtraHelper)
                {
                    text.Append("+1 BIBOPZI NO COMEÇO");
                }
                else
                {
                    text.Append("DINHEIRO +").AppendShort(Math.Round(loop.ShopMultiplierStep * 100d)).Append('%');
                }

                text.Append("  <size=70%>NV ").Append(loop.Level(item)).Append("</size>\n");
                if (maxed)
                {
                    text.Append("MÁX");
                }
                else
                {
                    text.Append(seedTag).Append(' ').AppendShort(Math.Ceiling(loop.Price(item)));
                }

                text.WriteTo(items[i].label);
                SetFace(i, !maxed && loop.CanBuy(item));
            }
        }

        public void OpenShop(WorldLoop loop)
        {
            galleryPage.SetActive(false);
            shopPage.SetActive(true);
            Show(loop);
        }

        /// <summary>The gallery: a postcard per world the game shows (<paramref name="openWorlds"/>), its picture once cleaned.</summary>
        public void OpenGallery(WorldLoop loop, int openWorlds)
        {
            shopPage.SetActive(false);
            int shown = Mathf.Clamp(openWorlds, 1, postcards.Length);
            for (int i = 0; i < postcards.Length; i++)
            {
                Postcard postcard = postcards[i];
                bool open = i < shown;
                postcard.root.SetActive(open);
                if (!open)
                {
                    continue;
                }

                int parks = i < loop.WorldCount ? loop.Parks(i) : 0;
                postcard.picture.enabled = postcard.picture.sprite != null;
                postcard.picture.color = parks > 0 ? Color.white : unseenTint;
                HudText text = postcardTexts[i].Clear().Append(WorldNames[i]).Append("  <size=70%>");
                if (parks > 0)
                {
                    text.Append("VIROU PARQUE ").Append(parks).Append(parks == 1 ? " VEZ" : " VEZES");
                }
                else
                {
                    text.Append("AINDA NÃO LIMPO");
                }

                text.Append("</size>").WriteTo(postcard.caption);
            }

            galleryCard.sizeDelta = new Vector2(galleryCard.sizeDelta.x, galleryCardTop + shown * postcardStep + galleryCardBottom);
            galleryPage.SetActive(true);
        }

        public void Close()
        {
            shopPage.SetActive(false);
            galleryPage.SetActive(false);
        }

        // 1: the seeds pay (green, white text); 0: unavailable (light face, ink text), as the line's buttons.
        private void SetFace(int index, bool affordable)
        {
            int state = affordable ? 1 : 0;
            if (faceState[index] == state)
            {
                return;
            }

            faceState[index] = state;
            LineHud.UpgradeButton item = items[index];
            Color face = affordable ? available : unavailable;
            item.face.color = face;
            Shadow slab = item.face.GetComponent<Shadow>();
            if (slab != null)
            {
                slab.effectColor = ClayUi.SlabColor(face);
            }

            item.label.fontSharedMaterial = affordable ? textOnColor : textOnCard;
            item.label.color = affordable ? Color.white : ink;
        }
    }
}
