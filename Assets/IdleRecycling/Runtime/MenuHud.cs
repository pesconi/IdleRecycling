using System;
using System.Collections.Generic;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.UI;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace JungleDegree.IdleRecycling
{
    /// <summary>The menu's five screens (D23, the album IR.15d), reached from the home panel's shortcuts and gear.</summary>
    public enum MenuPage
    {
        Worlds,
        Shop,
        Crew,
        Settings,
        Album,
    }

    /// <summary>The look of a plate button: <c>Action</c> green, <c>Soft</c> cream, <c>Gold</c> reward and the chosen tab, <c>Dark</c> the other tabs, <c>Muted</c> a shut offer.</summary>
    public enum PlateKind { Action, Soft, Gold, Dark, Muted }

    /// <summary>
    /// The game's menu (D23; the home panel replaces the corner's list, IR.15a), built by the Editor from the kit's pieces: the
    /// home panel (<see cref="HomeScreen"/>), which comes up at every launch, the five screens (<see cref="MenuScreen"/>)
    /// over the factory, which keeps running, and the seeds' button left of the money, a shortcut to the shop. A screen opened
    /// from the home panel gives it back when it closes; JOGAR, "X" and the phone's back close what is up one step at a time.
    /// The pictures stay in memory only while the menu is up.
    /// </summary>
    public sealed class MenuHud : MonoBehaviour
    {
        private const int PageCount = 5;

        public static readonly string[] PageNames = { "menu.worlds", "menu.shop", "menu.crew", "menu.settings", "menu.album" };

        [SerializeField] private Button menuButton;
        [Tooltip("The menu button's label: MENU, or EXIT once the lot is clean and the park is being enjoyed (IR.34).")]
        [SerializeField] private TMP_Text menuLabel;
        [SerializeField] private string seedTag = "";
        [Tooltip("The labels that only change with the language, with their text keys.")]
        [SerializeField] private TextBinding fixedTexts;
        [SerializeField] private HomeScreen home;
        [SerializeField] private MenuScreen[] screens = new MenuScreen[PageCount];
        [SerializeField] private Button[] closeButtons = new Button[PageCount];
        [SerializeField] private TMP_Text[] seedCounts = new TMP_Text[PageCount];
        [SerializeField] private Sprite actionPlate;
        [SerializeField] private Sprite softPlate;
        [SerializeField] private Sprite goldPlate;
        [SerializeField] private Sprite darkPlate;
        [SerializeField] private Color cream = Color.white;
        [SerializeField] private Color ink = Color.black;
        [SerializeField] private Material textOnColor;
        [SerializeField] private Material textOnCard;

        private readonly HudText countText = new HudText(32);
        private readonly Dictionary<string, Sprite> pictures = new Dictionary<string, Sprite>(32);
        private int open = -1;
        private bool backToHome;
        private bool exitShown;
        private int exitVersion = -1;
        private bool showcase;
        private Vector2 restPosition;
        private Vector2 restSize;

        /// <summary>The HUD's "MENU" button: back to the home panel (IR.32).</summary>
        public event Action MenuPressed;
        /// <summary>The shop's shortcut (the home panel's seeds chip and shop button).</summary>
        public event Action SeedsPressed;
        /// <summary>A tab, or a choice inside a screen, was tapped (the game plays the tap).</summary>
        public event Action Tapped;
        public event Action<MenuPage> PagePressed;
        public event Action ClosePressed;
        public event Action<SeedItem> BuyPressed;
        /// <summary>The machines are to wear paint <c>k</c> (0 their own).</summary>
        public event Action<int> WearPressed;
        /// <summary>The crew is to wear hat <c>k</c> (0 none).</summary>
        public event Action<int> HatPressed;
        /// <summary>A world's "jogar" (D19): the factory, fresh, starts there.</summary>
        public event Action<int> WorldPressed;
        public event Action PrivacyPressed;

        /// <summary>What the screens read.</summary>
        public LineSession Session { get; private set; }
        public int OpenWorlds { get; private set; }
        public string SeedTag => seedTag;
        public bool PrivacyOptionsRequired { get; private set; }

        /// <summary>A screen is up.</summary>
        public bool IsOpen => open >= 0;
        public bool IsHomeOpen => home.gameObject.activeSelf;
        /// <summary>The home panel is up, or a screen opened from it (the home's music plays under both).</summary>
        public bool InHome => IsHomeOpen || (open >= 0 && backToHome);
        public MenuPage Page => (MenuPage)Math.Max(0, open);

        public T Screen<T>() where T : MenuScreen
        {
            foreach (MenuScreen screen in screens)
            {
                if (screen is T found)
                {
                    return found;
                }
            }

            return null;
        }

        public string Validate()
        {
            if (home == null || menuButton == null || menuLabel == null || fixedTexts == null || textOnColor == null || textOnCard == null || actionPlate == null || softPlate == null || goldPlate == null || darkPlate == null)
            {
                return "a piece of the menu is missing";
            }

            int count = PageNames.Length;
            if (screens.Length != count || closeButtons.Length != count || seedCounts.Length != count)
            {
                return "the menu needs its five screens";
            }

            string error = home.Validate();
            if (error != null)
            {
                return error;
            }

            for (int i = 0; i < count; i++)
            {
                if (screens[i] == null || closeButtons[i] == null || seedCounts[i] == null)
                {
                    return "menu page " + (MenuPage)i + " is missing a piece";
                }

                error = screens[i].Validate();
                if (error != null)
                {
                    return error;
                }
            }

            return null;
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[MenuHud] " + error, this);
                enabled = false;
                return;
            }

            fixedTexts.Bind(GameTexts.Set);
            menuButton.onClick.AddListener(() => MenuPressed?.Invoke());
            home.Wire(this);
            home.gameObject.SetActive(false);
            for (int i = 0; i < screens.Length; i++)
            {
                closeButtons[i].onClick.AddListener(() => ClosePressed?.Invoke());
                screens[i].Wire(this);
                screens[i].gameObject.SetActive(false);
            }

            open = -1;
        }

        private void Update()
        {
            // Android's back key reaches the Input System as Escape.
            if ((open >= 0 || IsHomeOpen) && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                ClosePressed?.Invoke();
            }
        }

        /// <summary>What the screens read, before any of them opens.</summary>
        public void Bind(LineSession session, int openWorlds)
        {
            Session = session;
            OpenWorlds = openWorlds;
        }

        /// <summary>Whether Google asks for a way back into the ads' privacy choices (the settings show the button then).</summary>
        public void SetPrivacyOptions(bool required)
        {
            PrivacyOptionsRequired = required;
            Refresh();
        }

        /// <summary>Refreshes, while it is up, the panel or the screen (the game calls it when the loop changed).</summary>
        public void Show(LineSession session)
        {
            Session = session;
            Refresh();
        }

        /// <summary>
        /// The HUD button reads EXIT while the park is clean (it then leaves for the dashboard of worlds) and MENU otherwise;
        /// written only when the state or the language changed (IR.34).
        /// </summary>
        public void ShowExit(bool exit)
        {
            if (exit == exitShown && GameTexts.Set.Version == exitVersion)
            {
                return;
            }

            exitShown = exit;
            exitVersion = GameTexts.Set.Version;
            menuLabel.text = GameTexts.Get(exit ? "hud.exit" : "hud.menu");
        }

        /// <summary>The exit button's size and its distance from the screen's bottom in the showcase (canvas units; 132 is over 48 dp on a 1080-wide canvas).</summary>
        public static readonly Vector2 ShowcaseExitSize = new Vector2(420f, 132f);
        public const float ShowcaseExitBottom = 48f;

        /// <summary>
        /// The clean park is the whole screen (IR.34b, D47): the exit stands alone at the bottom, in the middle, bigger than
        /// the strip's button; false puts it back in the strip. Moves a rectangle on a change only.
        /// </summary>
        public void SetShowcase(bool on)
        {
            if (on == showcase)
            {
                return;
            }

            var rect = (RectTransform)menuButton.transform;
            if (on)
            {
                restPosition = rect.anchoredPosition;
                restSize = rect.sizeDelta;
                rect.sizeDelta = ShowcaseExitSize;
                rect.anchoredPosition = new Vector2(0f, ShowcaseExitBottom + ShowcaseExitSize.y * 0.5f);
            }
            else
            {
                rect.sizeDelta = restSize;
                rect.anchoredPosition = restPosition;
            }

            showcase = on;
        }

        /// <summary>Brings the home panel up (every launch, after the time away was paid).</summary>
        public void OpenHome()
        {
            backToHome = false;
            home.gameObject.SetActive(true);
            home.Opened();
            Refresh();
        }

        /// <summary>Brings <paramref name="page"/>'s screen up, in place of the one up; from the home panel, which waits behind it.</summary>
        public void Open(MenuPage page)
        {
            if (IsHomeOpen)
            {
                backToHome = true;
                home.gameObject.SetActive(false);
            }

            int next = (int)page;
            if (open >= 0 && open != next)
            {
                screens[open].gameObject.SetActive(false);
            }

            open = next;
            screens[open].gameObject.SetActive(true);
            screens[open].Opened();
            Refresh();
        }

        /// <summary>One step back: a screen opened from the home panel gives it back; anything else closes the menu.</summary>
        public void Back()
        {
            if (open >= 0 && backToHome)
            {
                screens[open].gameObject.SetActive(false);
                open = -1;
                backToHome = false;
                OpenHome();
                return;
            }

            Close();
        }

        /// <summary>Closes the panel and the screen, whichever is up, and lets the pictures go.</summary>
        public void Close()
        {
            backToHome = false;
            home.gameObject.SetActive(false);
            if (open >= 0)
            {
                screens[open].gameObject.SetActive(false);
                open = -1;
            }

            home.ReleasePictures();
            foreach (MenuScreen screen in screens)
            {
                screen.ReleasePictures();
            }

            foreach (Sprite sprite in pictures.Values)
            {
                Resources.UnloadAsset(sprite.texture);
            }

            pictures.Clear();
        }

        private void Refresh()
        {
            if (Session == null)
            {
                return;
            }

            if (IsHomeOpen)
            {
                home.Refresh();
            }

            if (open < 0)
            {
                return;
            }

            countText.Clear().AppendShort(Math.Floor(Session.Loop.Seeds)).WriteTo(seedCounts[open]);
            screens[open].Refresh();
        }

        /// <summary>A picture under Resources, kept while the menu is up (null when there is none).</summary>
        public Sprite Picture(string resource)
        {
            if (string.IsNullOrEmpty(resource))
            {
                return null;
            }

            if (!pictures.TryGetValue(resource, out Sprite sprite))
            {
                sprite = Resources.Load<Sprite>(resource);
                if (sprite != null)
                {
                    pictures.Add(resource, sprite);
                }
            }

            return sprite;
        }

        /// <summary>A button's face and text (IR.27, style B): the main action's green plate with white text, or the cream plate with ink.</summary>
        public void Face(Image face, TMP_Text label, bool strong) => Face(face, label, strong ? PlateKind.Action : PlateKind.Soft);

        /// <summary>A button's face and text by kind: the contrast of each pair is fixed here (ink on cream and gold, white or cream with the
        /// outline on green and the dark plate; never light text on a light plate).</summary>
        public void Face(Image face, TMP_Text label, PlateKind kind)
        {
            face.sprite = kind == PlateKind.Action ? actionPlate : kind == PlateKind.Gold ? goldPlate : kind == PlateKind.Dark ? darkPlate : softPlate;
            face.color = kind == PlateKind.Muted ? new Color(0.84f, 0.8f, 0.74f, 1f) : Color.white;
            bool onColor = kind == PlateKind.Action || kind == PlateKind.Dark;
            label.fontSharedMaterial = onColor ? textOnColor : textOnCard;
            label.color = kind == PlateKind.Action ? Color.white : kind == PlateKind.Dark ? cream : kind == PlateKind.Muted ? Color.Lerp(ink, cream, 0.35f) : ink;
        }

        public void RaiseTapped() => Tapped?.Invoke();
        public void RaisePage(MenuPage page) => PagePressed?.Invoke(page);
        public void RaiseSeeds() => SeedsPressed?.Invoke();
        public void RaiseClose() => ClosePressed?.Invoke();
        public void RaiseBuy(SeedItem item) => BuyPressed?.Invoke(item);
        public void RaiseWear(int paint) => WearPressed?.Invoke(paint);
        public void RaiseHat(int hat) => HatPressed?.Invoke(hat);
        public void RaiseWorld(int world) => WorldPressed?.Invoke(world);
        public void RaisePrivacy() => PrivacyPressed?.Invoke();
    }
}
