using System;
using JungleDegree.StudioKit.DeviceRun;
using System.Globalization;
using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Ads;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The playable lot (IR.4, loop of D4 in IR.4c, the U line of D5 in IR.4d): one <see cref="LineSession"/> (economy,
    /// terrain, the Bibopzis and the villain's tantrum, save) and the views it drives. Each frame runs one
    /// <see cref="LinePlay.Step"/>: the Bibopzis walk their trips and throw their loads into the funnel, the line takes them
    /// at what the machines carry, the bales go onto the truck, and what the truck takes away is sold as it drives off (money
    /// and cleaning, with a number, a puff and a sound); the tantrum shows its warning, its
    /// throw and the junk it threw (<see cref="TantrumView"/>, the villain, the HUD's banner and "proteger" button). When the
    /// state changed, the machines show their model, the crew its count, the lot and the villain the cleaning, and the HUD the
    /// money, the bar and the prices, and the lot comes back to life area by area (<see cref="TerrainRevival"/>, IR.4b). At 100%
    /// the park reveals itself (IR.34, D46: the villain sinks, the pond comes where it stood, the crew cheers, confetti, the
    /// fanfare, the Bibopzis play until the player leaves) and the exit button's card (seeds, D18) finishes the world: the factory starts anew in the next
    /// open world (<see cref="OpenWorlds"/>; <see cref="AllWorldsArgument"/> opens them all in a development build), and the
    /// menu (<see cref="MenuHud"/>, D23) holds the worlds, the shop, the crew and the settings. Saved under
    /// <see cref="SaveKey"/> on every purchase, every <see cref="saveSeconds"/> and when the app pauses.
    /// <para>A development build reads <see cref="FreshArgument"/> (start from nothing) and <see cref="AutoplayArgument"/>
    /// (the economy's casual player: every 20 s it buys the cheapest upgrades it can, never takes cover; it reveals each park
    /// and logs when it came), so the first park is timed on the phone, and <see cref="CleanedArgument"/> followed by a
    /// fraction (0–1: the terrain shown that clean over the save loaded, which is then never written, so a phone keeps its
    /// player's save while the revived lot is measured). To measure the worst moment, <see cref="ButterfliesArgument"/> keeps
    /// every area's party in the air (all at once, every 2 s) and <see cref="RevealAtArgument"/> followed by seconds reveals
    /// the park then, once the terrain is clean.</para>
    /// </summary>
    public sealed class LineGame : MonoBehaviour
    {
        public const string SaveKey = "IdleRecycling.Line";
        /// <summary>The rewarded ad's pacing (<see cref="AdOffers"/>, IR.6), saved apart so the line's save keeps its format.</summary>
        public const string AdsKey = "IdleRecycling.Ads";
        /// <summary>How often the ad's button and the offline card's ad are checked (the clock and the ad's state).</summary>
        public const float AdCheckSeconds = 0.5f;
        public const string FreshArgument = "-irFresh";
        public const string AutoplayArgument = "-irAutoplay";
        public const string CleanedArgument = "-irCleaned";
        /// <summary>A development build on layer N of the pile (D26 C): <c>-irLayer 5 0.15</c> shows layer 5 15% clean, the save left as it was.</summary>
        public const string LayerArgument = "-irLayer";
        /// <summary>
        /// A development build with a painting at a given number of pieces (IR.15c): <c>-irPainting 0 3</c> shows the Lixão's morning
        /// painting with 3 of 8; a third word (<c>announce</c>) also raises the new-piece modal. The save is left as it was.
        /// </summary>
        public const string PaintingArgument = "-irPainting";
        public const string AnnounceWord = "announce";
        /// <summary>A development build with the painting of <see cref="PaintingArgument"/> (complete) as the background, and with the album open (IR.15d); neither is saved.</summary>
        public const string BackdropArgument = "-irBackdrop";
        public const string AlbumArgument = "-irAlbum";
        public const string ButterfliesArgument = "-irButterflies";
        public const string RevealAtArgument = "-irRevealAt";
        public const string TroubleArgument = "-irTrouble";
        /// <summary>A development build that opens every world of the tuning (D18), art or not, to play the loop through.</summary>
        public const string AllWorldsArgument = "-irAllWorlds";
        /// <summary>With <see cref="CleanedArgument"/>, a development build showing world N (0 = Lixão) instead of the save's (never saved).</summary>
        public const string WorldArgument = "-irWorld";
        /// <summary>A development build that never starts the ads' SDK, to measure the game's memory without it (IR.5c).</summary>
        public const string NoAdsArgument = "-irNoAds";
        public const float ShowcasePartySeconds = 2f;
        public const float CasualLookSeconds = 20f;
        public const float TroubleCalmSeconds = 6f;
        private const int ShowcaseMostPurchases = 200;
        /// <summary>How clean the lot is when a farm run starts: none, so the run cleans it with the world's last machine model (T40).</summary>
        private const float FarmCleanedFraction = 0f;

        [SerializeField] private LineTuning tuning = new LineTuning();
        [SerializeField] private LineFlow flow;
        [SerializeField] private LineMachines machines;
        [SerializeField] private HelperCrew crew;
        [SerializeField] private TantrumView tantrum;
        [SerializeField] private BuriedView buried;
        [Tooltip("The rare find on the belt or the lot (D19).")]
        [SerializeField] private FindView finds;
        [Tooltip("How near a tap must land to a piece in the air or a find, as a share of the screen's height (D19).")]
        [SerializeField, Range(0.02f, 0.2f)] private float tapRadius = 0.075f;
        [Tooltip("The camera the lot is seen through (the balloon and the dig-out button stand over what it shows).")]
        [SerializeField] private Camera view;
        [Tooltip("The painting chosen as the background, behind the stage (IR.15d); optional.")]
        [SerializeField] private StageBackdrop backdrop;
        [SerializeField] private TerrainAreas areas;
        [Tooltip("Each world's ground, backdrop, park, villain, light and palette (D18, IR.5b).")]
        [SerializeField] private WorldScenery scenery;
        [SerializeField] private TruckView truck;
        [SerializeField] private LineHud hud;
        [Tooltip("The menu (D23) and the seeds' button.")]
        [SerializeField] private MenuHud menu;
        [Tooltip("Worlds whose art is ready, in the tuning's order (D18): the loop goes through these and comes back to the first. "
                 + "The Praia and the Ferro-velho open with their art (IR.5b, IR.5c).")]
        [SerializeField, Min(1)] private int worldsWithArt = 1;
        [SerializeField] private LineAudio sound;
        [Tooltip("The kit's rewarded ad (Google's test unit until the store's units are set, IR.7).")]
        [SerializeField] private RewardedAdService ads;
        [Tooltip("The kit's device-run recorder: when the farm opens the app with its extras, the casual player plays by itself and is measured.")]
        [SerializeField] private DeviceRunRecorder deviceRun;
        [SerializeField] private ParticleSystem confetti;
        [SerializeField] private ParticleSystem puff;
        [Tooltip("Where the confetti bursts (over the villain's place).")]
        [SerializeField] private Vector3 confettiPoint = new Vector3(0f, 2f, -5f);
        [SerializeField, Min(1)] private int confettiCount = 140;
        [Tooltip("Each belt model makes everything move this much faster (0.2 = 20%).")]
        [SerializeField, Min(0f)] private float speedPerBeltModel = 0.2f;
        [SerializeField, Min(1f)] private float saveSeconds = 10f;
        [Tooltip("Seconds a line of the villain stays in its balloon (D14).")]
        [SerializeField, Min(0.5f)] private float speechSeconds = 3.2f;
        [Tooltip("Seconds from the reveal to the flower bed's line (after it grew where the villain sank).")]
        [SerializeField, Min(0f)] private float parkLineDelay = 1.9f;

        private LineSession session;
        private int shownRevision = int.MinValue;
        private float saveLeft;
        private bool party;
        private PortraitFraming framing;
        private readonly ParkFlow park = new ParkFlow();
        private bool autoplay;
        private bool farmRun;
        private float cleanedShown = -1f;
        private int paintingShown = -1;
        private int paintingPieces;
        private bool paintingAnnounce;
        private bool backdropShown;
        private bool albumShown;
        private int worldShown = -1;
        private bool butterfliesShown;
        private float partiesLeft;
        private float revealAt = -1f;
        private float lookLeft;
        private float nextLeft = -1f;
        private float logLeft;
        private double activeSeconds;
        private int shownCrewRevision = int.MinValue;
        private TantrumPhase hudPhase;
        private int thudsHeard;
        private int shownTrouble = int.MinValue;
        private bool trouble;
        private bool parkSpoken;
        private float parkLineLeft = -1f;
        private AdOffers offers;
        private long loadedSavedAt;
        private float adCheckLeft;
        private bool boostShownActive;
        private bool adShowing;
        private double offlinePaid;
        private long lastSavedAt;
        private bool allWorlds;
        private int shownMissionsPaid;
        private int shownPaint = -1;
        private int shownBackpack = -1;
        private int shownShoes = -1;
        private double shownBoostFactor = 1d;
        private MontaoView villain;
        private TerrainRevival revival;
        private VillainLines lines = VillainLines.Montao;
        private int shownWorld = -1;
        private double repairAim = -1d;

        public LineSession Session => session;
        public bool PartyRunning => party;
        public double ActiveSeconds => activeSeconds;

        public string Validate()
        {
            if (flow == null || machines == null || scenery == null || crew == null || tantrum == null || buried == null || view == null || areas == null || truck == null
                || hud == null || menu == null || sound == null || ads == null || confetti == null || puff == null || finds == null)
            {
                return "a piece of the lot is missing";
            }

            if (!tuning.IsValid(out string problem))
            {
                return "line tuning: " + problem;
            }

            return flow.Validate() ?? machines.Validate() ?? scenery.Validate() ?? crew.Validate() ?? tantrum.Validate() ?? buried.Validate() ?? areas.Validate()
                ?? truck.Validate() ?? hud.Validate() ?? menu.Validate() ?? finds.Validate() ?? ShopLooks.Validate(tuning);
        }

        private void Awake()
        {
            string error = Validate();
            if (error != null)
            {
                Debug.LogError("[LineGame] " + error, this);
                enabled = false;
                return;
            }

            session = new LineSession(tuning);
            offers = tuning.CreateAdOffers();
            ReadArguments(Environment.GetCommandLineArgs());
            Load();
            LoadAds();
            ShowCleaned();
            hud.BuyPressed += Buy;
            hud.CardClosed += hud.HideCard;
            hud.NextPressed += FinishWorld;
            hud.ProtectPressed += Protect;
            hud.UnburyPressed += StartRepair;
            hud.RepairTapped += TapRepair;
            hud.BoostPressed += WatchBoostAd;
            hud.OfflineDoublePressed += WatchOfflineAd;
            hud.OfflineClosePressed += CloseOffline;
            hud.AlbumRequested += OpenAlbum;
            hud.SeedsDoublePressed += WatchSeedsAd;
            menu.Bind(session, OpenWorlds);
            menu.SeedsPressed += OpenShop;
            menu.MenuPressed += OpenMenu;
            menu.PagePressed += OpenPage;
            menu.ClosePressed += CloseMenu;
            menu.BuyPressed += BuySeedItem;
            menu.WorldPressed += ChooseWorld;
            menu.WearPressed += Wear;
            menu.HatPressed += WearHat;
            menu.PrivacyPressed += ads.ShowPrivacyOptionsForm;
            menu.Tapped += sound.Tap;
            ads.PrivacyOptionsRequirementChanged += menu.SetPrivacyOptions;
            menu.SetPrivacyOptions(ads.PrivacyOptionsRequired);
            hud.LotTapped += TapLot;
            saveLeft = saveSeconds;
            lookLeft = CasualLookSeconds;
        }

        private void Start()
        {
            // The recorder read the farm's launch extras in its own Awake. A farm run plays the economy's casual player at the
            // worst moments the development builds can stage (tantrums and parties, as the daily measure does), and never
            // touches the player's save (decision T40); the ads are off since GameBoot's Start.
            farmRun = deviceRun != null && deviceRun.IsDeviceRun;
            if (farmRun)
            {
                autoplay = true;
                butterfliesShown = true;
                cleanedShown = FarmCleanedFraction;
                worldShown = 0;
                ShowCleaned(); // the world's last machine model over a lot partly clean: never saved
            }

            ShowWorld(); // after every applier's own first light (OnEnable)
            Refresh(false);
            if (ShowPainting())
            {
                Refresh(false); // after the first one: the HUD has seen the pieces, and the announced one is news
            }

            ComeBack(loadedSavedAt);
            if (!farmRun)
            {
                menu.OpenHome(); // IR.15a: every launch starts at the home panel; the farm measures the line itself
                if (albumShown)
                {
                    menu.Open(MenuPage.Album); // a development build's argument, for measuring the album's memory
                }
            }
        }

        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD"), System.Diagnostics.Conditional("UNITY_EDITOR")]
        private void ReadArguments(string[] arguments)
        {
            if (Array.IndexOf(arguments, FreshArgument) >= 0)
            {
                PlayerPrefs.DeleteKey(SaveKey);
                PlayerPrefs.DeleteKey(AdsKey);
            }

            int cleaned = Array.IndexOf(arguments, CleanedArgument);
            if (cleaned >= 0 && cleaned + 1 < arguments.Length
                && float.TryParse(arguments[cleaned + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out float fraction)
                && fraction >= 0f && fraction <= 1f)
            {
                cleanedShown = fraction;
            }

            int world = Array.IndexOf(arguments, WorldArgument);
            if (world >= 0 && world + 1 < arguments.Length && int.TryParse(arguments[world + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int index)
                && index >= 0 && index < tuning.WorldCount)
            {
                worldShown = index;
            }

            // -irLayer N [share]: the world (-irWorld, the Lixão by default) with its layer N (1 = the first) cleaned up to share (half by default).
            int layer = Array.IndexOf(arguments, LayerArgument);
            if (layer >= 0 && layer + 1 < arguments.Length && int.TryParse(arguments[layer + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
            {
                int shownWorld = worldShown >= 0 ? worldShown : 0;
                int layers = tuning.WorldLayers(shownWorld);
                float share = 0.5f;
                if (layer + 2 < arguments.Length && float.TryParse(arguments[layer + 2], NumberStyles.Float, CultureInfo.InvariantCulture, out float given)
                    && given >= 0f && given <= 1f)
                {
                    share = given;
                }

                if (number >= 1 && number <= layers)
                {
                    worldShown = shownWorld;
                    cleanedShown = (number - 1 + share) / layers;
                }
            }

            // -irPainting <painting 0..8> <pieces 0..8> [announce]: out of range, nothing happens (the save is never touched).
            int painting = Array.IndexOf(arguments, PaintingArgument);
            if (painting >= 0 && painting + 2 < arguments.Length
                && int.TryParse(arguments[painting + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int paintingIndex)
                && int.TryParse(arguments[painting + 2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int pieces)
                && paintingIndex >= 0 && paintingIndex < PaintingCatalog.Count && pieces >= 0 && pieces <= PaintingCatalog.PiecesPerPainting)
            {
                paintingShown = paintingIndex;
                paintingPieces = pieces;
                paintingAnnounce = painting + 3 < arguments.Length && arguments[painting + 3] == AnnounceWord;
            }

            backdropShown = Array.IndexOf(arguments, BackdropArgument) >= 0;
            albumShown = Array.IndexOf(arguments, AlbumArgument) >= 0;
            butterfliesShown = Array.IndexOf(arguments, ButterfliesArgument) >= 0;
            allWorlds = Array.IndexOf(arguments, AllWorldsArgument) >= 0;
            trouble = Array.IndexOf(arguments, TroubleArgument) >= 0;
            int reveal = Array.IndexOf(arguments, RevealAtArgument);
            if (reveal >= 0 && reveal + 1 < arguments.Length
                && float.TryParse(arguments[reveal + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out float seconds)
                && seconds >= 0f && seconds <= 3600f)
            {
                revealAt = seconds;
            }

            if (Debug.isDebugBuild && Array.IndexOf(arguments, NoAdsArgument) >= 0)
            {
                ads.enabled = false; // before its Start: the SDK is never initialised, so its share of memory stays out
                Debug.Log("[Ads] off for this run");
            }

            autoplay = Array.IndexOf(arguments, AutoplayArgument) >= 0;
            if (autoplay)
            {
                Debug.Log("[Autoplay] casual player on");
            }
        }

        /// <summary>A development build showing the terrain <see cref="CleanedArgument"/> clean (never saved).</summary>
        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD"), System.Diagnostics.Conditional("UNITY_EDITOR")]
        private void ShowCleaned()
        {
            if (cleanedShown >= 0f && worldShown >= 0 && session.TryJumpTo(worldShown))
            {
                // The worst moment: the world's own machine in its last model (bought with money made up, never saved). The
                // upgrade has no top level, so the loop stops at the model, with a cap in case a purchase is refused.
                for (int bought = 0; bought < ShowcaseMostPurchases && session.Tier(LineUpgrade.WorldMachine) < LineMachines.LastModel
                     && !session.IsMaxed(LineUpgrade.WorldMachine); bought++)
                {
                    session.Economy.Earn(LineTuning.MoneyCurrency, session.Price(LineUpgrade.WorldMachine));
                    session.TryBuy(LineUpgrade.WorldMachine);
                }

                Debug.Log("[LineGame] world " + worldShown + " shown; the save is left as it was");
            }

            if (cleanedShown >= 0f && session.Terrain.TryRestore(0, cleanedShown * session.Terrain.Goal))
            {
                Debug.Log("[LineGame] terrain shown " + cleanedShown.ToString("0.00", CultureInfo.InvariantCulture) + " clean; the save is left as it was");
            }
        }

        /// <summary>A development build showing a painting at N pieces (<see cref="PaintingArgument"/>), never saved; true when it changed something.</summary>
        private bool ShowPainting()
        {
            if (paintingShown < 0)
            {
                return false; // only a development build's argument sets it
            }

            int world = paintingShown / PaintingCatalog.Lights;
            if (cleanedShown < 0f && session.Loop.World != world && !session.TryJumpTo(world))
            {
                return false;
            }

            Debug.Log("[LineGame] painting " + paintingShown + " shown with " + paintingPieces + " pieces; the save is left as it was");
            bool set = session.Paintings.TrySet(paintingShown, paintingPieces, paintingAnnounce);
            if (backdropShown)
            {
                set |= session.Paintings.TryChoose(paintingShown); // only a complete one
            }

            return set;
        }

        /// <summary>
        /// A development build's worst moment to measure: every area's party in the air, the park revealed at a set time, and
        /// (<see cref="TroubleArgument"/>) a tantrum every few seconds over a buried machine and gold junk.
        /// </summary>
        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD"), System.Diagnostics.Conditional("UNITY_EDITOR")]
        private void Showcase(float dt)
        {
            if (butterfliesShown)
            {
                partiesLeft -= dt;
                if (partiesLeft <= 0f)
                {
                    partiesLeft = ShowcasePartySeconds;
                    for (int area = 0; area < revival.AreaCount; area++)
                    {
                        revival.Celebrate(area);
                    }
                }
            }

            LineCrew bibopzis = session.Crew;
            if (trouble && !party && bibopzis.Phase == TantrumPhase.Calm && bibopzis.Buried == LineCrew.NoMachine)
            {
                // Everything a tantrum leaves at once, and the next one soon: every other one dodged (its junk gold), the
                // others striking (Bibopzis to the workshop).
                bibopzis.Stage(bibopzis.Tantrums % LineCrew.Machines, session.Tuning.GoldSeconds, TroubleCalmSeconds);
            }

            if (trouble && !party && bibopzis.Phase == TantrumPhase.Warning && bibopzis.Tantrums % 2 == 0)
            {
                Protect();
            }

            if (revealAt >= 0f && activeSeconds >= revealAt && session.IsParkReady && !party)
            {
                revealAt = -1f;
                Debug.Log("[LineGame] park revealed for the measure");
                RevealPark();
            }
        }

        private void Load()
        {
            string text = PlayerPrefs.GetString(SaveKey, null);
            if (string.IsNullOrEmpty(text))
            {
                return;
            }

            if (!session.TryLoad(text, out loadedSavedAt))
            {
                Debug.LogWarning("[LineGame] the save could not be read; starting a new line");
            }
        }

        /// <summary>
        /// Writes the session to disk (decision T11): on every purchase, every <see cref="saveSeconds"/> and when the app
        /// pauses or quits, so a killed process loses at most those seconds. Never per frame.
        /// </summary>
        private void Save()
        {
            if (cleanedShown >= 0f || farmRun || paintingShown >= 0)
            {
                return; // a development build showing another terrain, or a farm run, keeps the player's save (CleanedArgument)
            }

            lastSavedAt = DateTime.UtcNow.Ticks;
            PlayerPrefs.SetString(SaveKey, session.Save(lastSavedAt));
            PlayerPrefs.Save();
            saveLeft = saveSeconds;
        }

        private void OnApplicationPause(bool paused)
        {
            if (session == null || adShowing)
            {
                return; // a rewarded ad on screen pauses the app too: that is not time away
            }

            if (paused)
            {
                Save();
            }
            else
            {
                ComeBack(lastSavedAt); // an app left in the background for long: the time away pays as a closed one
            }
        }

        private void OnApplicationQuit()
        {
            if (session != null)
            {
                Save();
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            activeSeconds += dt;
            sound.SetHome(menu.InHome);
            double sold = LinePlay.Step(dt, session, party, BeltSpeed(machines.Shown(1)), crew, tantrum, buried, flow, machines, truck);
            ShowTantrum();
            ShowRepairBoard(dt);
            if (!party)
            {
                session.TickFinds(dt);
            }

            finds.Run(dt, session.Finds, machines.Lift(1));
            ShowMissionPaid();
            if (sold > 0d)
            {
                double earned = session.Deliver(sold, session.BoostFactor); // the ad's 2× while it runs (IR.6, T7)
                hud.ShowGain(earned);
                sound.Sold();
                Puff(truck.SalePoint, 8);
                if (!party)
                {
                    villain.Shudder();
                }
            }

            if (session.Revision != shownRevision)
            {
                Refresh(true);
            }

            session.TickBoost(dt);
            ShowAds(dt);

            if (parkLineLeft > 0f)
            {
                parkLineLeft -= dt;
                if (parkLineLeft <= 0f)
                {
                    Say(lines.Park);
                }
            }

            if (!farmRun) // a farm run stays in its lot: no world change inside the measure
            {
                TickPark(dt);
            }

            if (autoplay)
            {
                Autoplay(dt);
            }

            Showcase(dt);

            if (farmRun && deviceRun.IsDeviceRun && deviceRun.SessionSeconds >= deviceRun.Settings.MaxSeconds)
            {
                deviceRun.Finish(); // the session is over: the result is written now (the saves stay off for the rest of the process)
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "[Autoplay] farm run over: t={0:0}s world={1} cleaned={2:0.0}% levels={3}",
                    activeSeconds, session.Loop.World + 1, session.Terrain.Fraction * 100f, Levels()));
            }

            saveLeft -= dt;
            if (saveLeft <= 0f)
            {
                Save();
            }
        }

        private void LoadAds()
        {
            string text = PlayerPrefs.GetString(AdsKey, null);
            if (!string.IsNullOrEmpty(text) && !offers.TryRead(text))
            {
                Debug.LogWarning("[LineGame] the ads' pacing could not be read; starting it anew");
            }
        }

        private void SaveAds()
        {
            PlayerPrefs.SetString(AdsKey, offers.Write());
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Back after the line was saved at <paramref name="savedAtUtcTicks"/> (a cold start or a long pause, IR.6, T6): the
        /// time away is paid now, and the card shows it with the ad that doubles it.
        /// </summary>
        private void ComeBack(long savedAtUtcTicks)
        {
            if (savedAtUtcTicks <= 0L || cleanedShown >= 0f || paintingShown >= 0)
            {
                return;
            }

            double paid = session.ComeBack(savedAtUtcTicks, DateTime.UtcNow.Ticks, out double seconds);
            if (!(paid > 0d))
            {
                return;
            }

            offlinePaid = paid;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "[Ads] offline {0:0} s away paid {1:0.0}", seconds, paid));
            hud.ShowOffline(paid, seconds, ads.Status == RewardedAdStatus.Ready);
            Refresh(false);
            Save();
        }

        /// <summary>
        /// Every <see cref="AdCheckSeconds"/>: the "2×" button (offered when the pacing allows, the ad is loaded and no boost
        /// runs; the countdown while it runs) and the offline card's ad as soon as one is loaded. When the boost starts or ends,
        /// the HUD's "+X/s" are written again.
        /// </summary>
        private void ShowAds(float dt)
        {
            bool boosting = session.Boost.IsActive;
            if (boosting != boostShownActive || session.BoostFactor != shownBoostFactor)
            {
                boostShownActive = boosting;
                shownBoostFactor = session.BoostFactor; // the ad's or a find's 2× (D19): the "+X/s" follow it
                adCheckLeft = 0f;
                ShowHud();
            }

            adCheckLeft -= dt;
            if (adCheckLeft > 0f)
            {
                return;
            }

            adCheckLeft = AdCheckSeconds;

            bool ready = ads.Status == RewardedAdStatus.Ready && !adShowing;
            bool offered = ready && !party && !boosting && offers.CanOffer(DateTime.UtcNow.Ticks);
            hud.ShowBoost(offered, session.Boost.RemainingSeconds);
            if (hud.CardShown && !session.Loop.SeedsDoubled)
            {
                hud.OfferSeedsDouble(ready);
            }

            if (offlinePaid > 0d)
            {
                hud.OfferOfflineDouble(ready);
            }
        }

        /// <summary>The "2×" button: the rewarded ad, and the boost when it was watched to the end (IR.6).</summary>
        public void WatchBoostAd()
        {
            if (adShowing || party || session.Boost.IsActive || !offers.CanOffer(DateTime.UtcNow.Ticks))
            {
                return;
            }

            sound.Tap();
            adShowing = true;
            ads.ShowRewardedAd(result =>
            {
                adShowing = false;
                if (result != RewardedAdResult.Earned || !session.ActivateBoost())
                {
                    Debug.Log("[Ads] boost ad " + result);
                    return;
                }

                offers.RecordWatched(DateTime.UtcNow.Ticks);
                SaveAds();
                Debug.Log("[Ads] boost earned: 2x for " + session.Boost.RemainingSeconds.ToString("0", CultureInfo.InvariantCulture) + " s");
                sound.Rewarded();
                hud.ShowWord("word.boost");
                adCheckLeft = 0f;
            });
        }

        /// <summary>The offline card's ad: the time away pays twice when it was watched to the end (IR.6).</summary>
        public void WatchOfflineAd()
        {
            if (adShowing || !(offlinePaid > 0d))
            {
                return;
            }

            sound.Tap();
            adShowing = true;
            ads.ShowRewardedAd(result =>
            {
                adShowing = false;
                if (result != RewardedAdResult.Earned || !(offlinePaid > 0d))
                {
                    Debug.Log("[Ads] offline ad " + result);
                    return;
                }

                double extra = session.MultiplyComeBack(offlinePaid);
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "[Ads] offline doubled: +{0:0.0}", extra));
                hud.ShowOfflineDoubled(offlinePaid + extra);
                offlinePaid = 0d;
                sound.Rewarded();
                Refresh(false);
                Save();
            });
        }

        private void CloseOffline()
        {
            offlinePaid = 0d;
            sound.Tap();
            hud.HideOffline();
        }

        /// <summary>Shows the state on every view; <paramref name="effects"/> plays the arrivals (not on load).</summary>
        private void Refresh(bool effects)
        {
            for (int machine = 0; machine < LineMachines.Count; machine++)
            {
                bool present = LineMachines.Present(machine, session.Run.Machine); // the world's own machine (the Praia's washer) only in its world
                if (machines.SetTier(machine, present ? session.Tier(LineMachines.UpgradeOf(machine)) : 0, present) && effects)
                {
                    sound.ModelArrived();
                    hud.ShowWord("word.model");
                    Puff(machines.Top(machine), 16);
                }
            }

            if (ShowBales(session, flow, truck) && effects)
            {
                Puff(truck.SalePoint, 16);
            }

            ShowLifts(machines, flow, crew);
            LineRates rates = session.Rates;
            crew.SetCrew(rates, session.Run.Specials, tuning);
            if (crew.SetCount(session.Helpers) && effects)
            {
                sound.HelperArrived();
                hud.ShowWord("word.bibopzi");
                Puff(crew.Spot(crew.Shown - 1) + Vector3.up * 0.5f, 14);
            }
            else if (effects && (rates.Backpack > shownBackpack || rates.Shoes > shownShoes))
            {
                // Past the 8th (D19): the crew's gear grows, the backpack and the shoes in turn.
                sound.HelperArrived();
                hud.ShowWord(rates.Backpack > shownBackpack ? "word.backpack" : "word.shoes");
                Puff(crew.Spot(0) + Vector3.up * 0.5f, 10);
            }

            shownBackpack = rates.Backpack;
            shownShoes = rates.Shoes;
            if (session.Loop.Paint != shownPaint)
            {
                shownPaint = session.Loop.Paint;
                ShopLooks.Wear(shownPaint); // the machines' paint (D19): one global, on a change only
            }

            if (crew.Wear(session.Loop.Hat) && effects)
            {
                Puff(crew.Spot(0) + Vector3.up * 0.5f, 10); // the crew's hat (K.27): its stage, on a change only
            }

            float cleaned = session.Terrain.Fraction;
            areas.SetCleaned(cleaned);
            bool phaseQuiet = session.Crew.Phase == TantrumPhase.Calm; // the tantrum's own lines come first
            if (revival.SetCleaned(cleaned, party, effects) > 0 && effects)
            {
                sound.AreaBloomed(); // an area all clean: its party (D11)
            }
            if (!party && villain.SetCleaned(cleaned) && effects)
            {
                sound.VillainGrumbles();
                string grumble = lines.Mood[Mathf.Clamp(villain.Mood, 0, lines.Mood.Length - 1)];
                if (grumble != null && phaseQuiet)
                {
                    Say(grumble);
                }
            }

            if (effects && !party && !parkSpoken && session.IsParkReady)
            {
                parkSpoken = true;
                Say(lines.ParkReady);
            }

            ShowHud();
            menu.Show(session);
            if (backdrop != null)
            {
                backdrop.Choose(session.Paintings.Chosen);
            }

            shownRevision = session.Revision;
        }

        /// <summary>
        /// Shows the world the session plays (D18, IR.5b), on a change only: its scenery, light and villain, its junk on the
        /// lot, the line, in the tantrum, the heap and the finds, its tantrum's kind (the Praia's wave), its words and its music.
        /// </summary>
        private void ShowWorld()
        {
            int world = session.Loop.World;
            if (world == shownWorld)
            {
                return;
            }

            shownWorld = world;
            if (scenery.Show(world) && Debug.isDebugBuild)
            {
                Debug.Log($"[World] shown {world} in {scenery.LastChangeMs:0} ms");
            }

            WorldSet set = scenery.Set;
            villain = set.Villain;
            revival = set.Revival;
            machines.AttachWorld(set);
            lines = VillainLines.For(world);
            areas.SetWorld(world, tuning.WorldLayers(world));
            flow.SetWorld(world);
            tantrum.SetWorld(world, tuning.TantrumOf(world), set);
            buried.SetWorld(world);
            finds.SetWorld(world);
            hud.SetVillain(lines);
            sound.SetWorld(tuning.TantrumOf(world), set.Music, set.MusicVolume);
        }

        /// <summary>How much faster everything on the line moves with the belt's model <paramref name="beltModel"/> (0 to 3).</summary>
        public float BeltSpeed(int beltModel) => 1f + speedPerBeltModel * Mathf.Max(0, beltModel);

        /// <summary>The bales and the truck of the press's model (D22); true when they changed.</summary>
        public static bool ShowBales(LineSession session, LineFlow flow, TruckView truck)
        {
            int tier = session.Tier(LineUpgrade.Press);
            flow.SetBaleTier(tier);
            return truck.SetTier(tier);
        }

        /// <summary>The machines' models raise the line where they carry it, and the funnel's mouth the Bibopzis throw into.</summary>
        public static void ShowLifts(LineMachines machines, LineFlow flow, HelperCrew crew)
        {
            for (int segment = 0; segment < flow.SegmentCount; segment++)
            {
                flow.SetLift(segment, machines.Lift(flow.MachineOf(segment)));
            }

            crew.SetMouth(flow.Mouth + Vector3.up * machines.Lift(0));
        }

        private readonly RepairWatch repairWatch = new RepairWatch(RepairBoard.Slots);
        private readonly Vector2[] repairPoints = new Vector2[RepairBoard.Slots];
        private readonly int[] repairLooks = new int[RepairBoard.Slots];

        /// <summary>
        /// The tantrum and what it left on the villain, the HUD and in sound (D4, D13, D14): what changed since the last frame;
        /// the banner's seconds once a second; the dig-out button over the buried machine; the villain's lines in its balloon.
        /// </summary>
        private void ShowTantrum()
        {
            LineCrew bibopzis = session.Crew;
            TantrumPhase phase = party ? TantrumPhase.Calm : bibopzis.Phase;
            float length = (float)(phase == TantrumPhase.Warning ? session.Tuning.TantrumWarningSeconds : session.Tuning.TantrumThrowSeconds);
            villain.SetTantrum(phase, (float)bibopzis.PhaseLeft, length);
            if (tantrum.Thuds != thudsHeard)
            {
                thudsHeard = tantrum.Thuds;
                sound.BibopziHit();
            }

            int buriedShown = party ? LineCrew.NoMachine : bibopzis.Buried;
            if (buriedShown != LineCrew.NoMachine)
            {
                hud.PlaceOverBuried(view.WorldToScreenPoint(machines.Top(buriedShown)), null);
            }

            hud.ShowRepair(party ? null : bibopzis.Repair);

            double goldLeft = party ? 0d : bibopzis.GoldLeft;
            int second = Mathf.CeilToInt((float)goldLeft);
            if (bibopzis.Revision == shownCrewRevision && second == shownTrouble)
            {
                return;
            }

            if (!party && phase != hudPhase)
            {
                if (phase == TantrumPhase.Warning)
                {
                    sound.TantrumComing();
                    Say(VillainLines.Pick(lines.Warning, bibopzis.Tantrums));
                }
                else if (phase == TantrumPhase.Throwing)
                {
                    sound.VillainThrows();
                }
                else if (hudPhase == TantrumPhase.Throwing)
                {
                    Say(VillainLines.Pick(bibopzis.LastCovered ? lines.Missed : lines.Hit, bibopzis.Tantrums));
                }
            }

            hudPhase = phase;
            shownCrewRevision = bibopzis.Revision;
            shownTrouble = second;
            int repairing = 0;
            int helpers = Mathf.Min(session.Helpers, bibopzis.Tracked);
            for (int i = 0; i < helpers && !party; i++)
            {
                repairing += bibopzis.InRepair(i) ? 1 : 0;
            }

            hud.ShowTrouble(phase, bibopzis.Covering, buriedShown, bibopzis.Repair.Open, goldLeft, session.Tuning.GoldValue, repairing);
        }

        /// <summary>
        /// The Bibopzis away in repair (D25, IR.11): every frame, since the clocks follow the figures; nothing but arrays made once.
        /// </summary>
        private void ShowRepairBoard(float deltaTime)
        {
            int shown = party ? 0 : Mathf.Min(Mathf.Min(session.Helpers, crew.Shown), repairWatch.Capacity);
            repairWatch.Refresh(session.Crew, shown);
            for (int i = 0; i < shown; i++)
            {
                if (repairWatch.InRepair(i))
                {
                    repairPoints[i] = view.WorldToScreenPoint(crew.Spot(i));
                    repairLooks[i] = RepairBoard.LookOf(crew.WornHat, crew.BodyOf(i));
                }
            }

            hud.ShowRepairBoard(repairWatch, repairPoints, repairLooks, null, deltaTime);
        }

        /// <summary>The villain says the line of text key <paramref name="key"/> in its balloon (over its head, or its flower bed's in the park).</summary>
        private void Say(string key)
        {
            Vector3 from = villain.Gone ? villain.BedHead : villain.Head;
            hud.ShowSpeech(GameTexts.Get(key), view.WorldToScreenPoint(from), null, speechSeconds);
        }

        /// <summary>The HUD's "desentupir!": the repair minigame opens over the buried machine (D22).</summary>
        public void StartRepair()
        {
            if (party || !session.StartRepair())
            {
                return;
            }

            sound.Tap();
            hud.HideSpeech(); // the bar takes the villain's balloon's room
            ShowTantrum();
        }

        /// <summary>A finger down while the repair's bar is up: aimed at what the player sees.</summary>
        public void TapRepair()
        {
            if (!party)
            {
                TapRepair(session.Crew.Repair.Elapsed);
            }
        }

        // A hit tears a piece off (the dig-out's sound, coins), the last one frees the machine; a miss only blinks.
        private void TapRepair(double at)
        {
            int machine = session.Crew.Buried;
            RepairTap tap = session.TapRepair(at, out double money);
            if (tap == RepairTap.Miss)
            {
                sound.Refuse();
                return;
            }

            if (tap == RepairTap.None)
            {
                return;
            }

            bool cleared = tap == RepairTap.Cleared;
            sound.MachineFreed();
            if (cleared)
            {
                sound.Rewarded();
            }
            else
            {
                sound.Sold();
            }

            hud.ShowRepairGain(money);
            Puff(machines.Top(machine), cleared ? 16 : 8);
            ShowTantrum();
        }

        /// <summary>The HUD's "proteger": the Bibopzis take cover from the tantrum (only while it warns or throws).</summary>
        public void Protect()
        {
            if (party || !session.Protect())
            {
                return;
            }

            sound.Tap();
            ShowTantrum();
        }

        /// <summary>Buys a level of <paramref name="upgrade"/> (the HUD's buttons); a tap the money does not pay is refused.</summary>
        public void Buy(LineUpgrade upgrade)
        {
            if (party || !session.TryBuy(upgrade))
            {
                sound.Refuse();
                return;
            }

            sound.Bought();
            int machine = LineMachines.MachineOf(upgrade, session.Run.Machine);
            if (machine >= 0)
            {
                machines.Squash(machine);
            }

            Refresh(true);
            Save();
        }

        // IR.34 (D46): the clean lot reveals the park by itself (a beat, then the cheering, then the Bibopzis play until the
        // player leaves); no button. A save that loads on a clean lot goes the same way.
        private void TickPark(float dt)
        {
            switch (park.Step(dt, session.IsParkReady, ReduceMotion.Active))
            {
                case ParkStep.Reveal:
                    StartPark();
                    break;
                case ParkStep.Play:
                    crew.SetParty(false); // the cheering is over; the lot stays a park (party), the Bibopzis play
                    break;
            }
        }

        /// <summary>The terrain is clean: the park is revealed now, without waiting for the beat (the exit pressed early, a measure).</summary>
        public void RevealPark()
        {
            park.Skip(ReduceMotion.Active);
            StartPark();
        }

        // The villain sinks, the Bibopzis cheer, confetti, fanfare, the flower bed's line.
        private void StartPark()
        {
            if (party || !session.IsParkReady)
            {
                return;
            }

            party = true;
            crew.SetParty(true);
            tantrum.Clear();
            finds.Clear();
            buried.Clear();
            shownCrewRevision = int.MinValue;
            ShowTantrum();
            villain.Leave();
            revival.SetCleaned(session.Terrain.Fraction, true, true);
            if (!ReduceMotion.Active)
            {
                confetti.transform.position = confettiPoint;
                confetti.Emit(confettiCount);
            }

            sound.Park();
            parkLineLeft = parkLineDelay;
            hud.HideSpeech();
            ShowHud();
        }

        // The HUD's pieces follow the park: a clean lot has the exit instead of the menu (IR.34).
        private void ShowHud()
        {
            hud.Show(session, party);
            menu.ShowExit(session.IsParkReady || party);
            ShowShowcase(park.Showcase);
        }

        // IR.34b (D47): the revealed park is the whole screen: the camera glides to the world's showcase framing, the HUD keeps
        // the exit alone at the bottom. A new visit gives the line its framing and its strip back.
        private void ShowShowcase(bool on)
        {
            if (framing == null && view != null)
            {
                framing = view.GetComponent<PortraitFraming>();
            }

            WorldSet set = scenery.Set;
            if (framing != null && set != null)
            {
                framing.SetShowcase(on, set.ShowcaseBottom, set.ShowcaseTop);
            }

            hud.SetShowcase(on);
            menu.SetShowcase(on);
        }

        // The park's card (seeds, record, the ad that doubles them) and its way out to the worlds' dashboard.
        private void ShowParkCard()
        {
            hud.ShowCard(WorldName(session.Loop.World), session.Terrain.Goal, session.Loop.ParkSeeds, tuning.MoneyPerSeed,
                ads.Status == RewardedAdStatus.Ready && !session.Loop.SeedsDoubled,
                session.Loop.VisitSeconds, session.Loop.Record(session.Loop.World), session.Loop.BeatsRecord, session.Loop.RecordBonus);
        }

        // The exit on a clean lot (IR.34): the park is shown if it was not yet, and its card offers the way out.
        private void ExitPark()
        {
            sound.Tap();
            RevealPark();
            ShowParkCard();
        }

        /// <summary>The worlds the loop goes through (D18): the ones with art, or every one in a development build asked to.</summary>
        public int OpenWorlds => allWorlds ? tuning.WorldCount : Mathf.Clamp(worldsWithArt, 1, tuning.WorldCount);

        /// <summary>The world's name as the player reads it.</summary>
        public static string WorldName(int world) => GameTexts.Get(WorldsScreen.WorldNames[Mathf.Clamp(world, 0, WorldsScreen.WorldNames.Length - 1)]);

        /// <summary>
        /// From the park's card, "recomeçar" (D18): the park's seeds are earned, its postcard goes to the gallery and the factory
        /// starts anew in the next world (empty bar, the villain back, the first models, the starting Bibopzis).
        /// </summary>
        public void FinishWorld()
        {
            if (!party)
            {
                return;
            }

            double earned = session.FinishWorld(OpenWorlds);
            if (!(earned > 0d))
            {
                return;
            }

            Debug.Log(string.Format(CultureInfo.InvariantCulture, "[Loop] park done: +{0:0} seeds ({1:0} earned), now world {2} cycle {3}",
                earned, session.Loop.SeedsEarned, session.Loop.World + 1, session.Loop.Cycle));
            party = false;
            crew.SetParty(false);
            sound.Tap();
            sound.Work();
            hud.HideCard();
            EnterWorld();
            if (Choices() > 1)
            {
                menu.Open(MenuPage.Worlds); // D19: the worlds' menu, before anything is played
            }
        }

        /// <summary>The worlds' menu (D19 item 2): the factory, fresh after a park, starts in <paramref name="world"/> instead.</summary>
        public void ChooseWorld(int world)
        {
            if (!session.ChooseWorld(world, OpenWorlds))
            {
                sound.Refuse();
                return;
            }

            sound.Tap();
            menu.Close();
            flow.Clear();
            truck.Clear();
            EnterWorld();
        }

        // Worlds the menu may start now.
        private int Choices()
        {
            int count = 0;
            for (int i = 0; i < OpenWorlds; i++)
            {
                count += session.Loop.CanPlay(i, OpenWorlds) ? 1 : 0;
            }

            return count;
        }

        // A visit starts (a park done, or a world chosen): the world's scenery and villain, the lot clean of the last one's leftovers.
        private void EnterWorld()
        {
            ShowWorld();
            villain.Return();
            park.Reset();
            parkSpoken = false;
            finds.Clear();
            parkLineLeft = -1f;
            buried.Clear();
            Say(lines.Back);
            hud.ShowWorldToast(WorldName(session.Loop.World), session.Loop.Cycle);
            Refresh(false);
            Save();
        }

        /// <summary>The park card's ad (D18): the park's seeds count twice when it was watched to the end.</summary>
        public void WatchSeedsAd()
        {
            if (adShowing || !party || session.Loop.SeedsDoubled)
            {
                return;
            }

            sound.Tap();
            adShowing = true;
            ads.ShowRewardedAd(result =>
            {
                adShowing = false;
                if (result != RewardedAdResult.Earned || !session.DoubleParkSeeds())
                {
                    Debug.Log("[Ads] seeds ad " + result);
                    return;
                }

                Debug.Log(string.Format(CultureInfo.InvariantCulture, "[Ads] seeds doubled: {0:0}", session.Loop.ParkSeeds));
                hud.ShowCardSeeds(session.Loop.ParkSeeds);
                hud.SetSeedsDouble(false);
                sound.Rewarded();
                Save();
            });
        }

        private void OpenMenu()
        {
            if (session.IsParkReady)
            {
                ExitPark();
                return;
            }

            sound.Tap();
            menu.OpenHome();
        }

        private void OpenShop()
        {
            sound.Tap();
            menu.Screen<ShopScreen>().Show(ShopTab.Hats);
            menu.Open(MenuPage.Shop);
        }

        private void OpenAlbum()
        {
            sound.Tap();
            menu.Open(MenuPage.Album);
        }

        private void OpenPage(MenuPage page)
        {
            sound.Tap();
            menu.Open(page);
        }

        private void CloseMenu()
        {
            sound.Tap();
            menu.Back(); // a screen opened from the home panel gives it back; JOGAR and the rest close the menu
        }

        /// <summary>The seed shop's buttons (D18): a level bought with seeds; a tap the seeds do not pay is refused.</summary>
        public void BuySeedItem(SeedItem item)
        {
            if (!session.TryBuySeedItem(item))
            {
                sound.Refuse();
                return;
            }

            sound.Bought();
            int paint = (int)item - (int)SeedItem.FirstPaint + 1;
            if (paint > 0)
            {
                session.Loop.TryWear(paint); // a paint bought is worn at once
            }
            else if (item == SeedItem.Hat)
            {
                session.Loop.TryWearHat(session.Loop.Level(SeedItem.Hat)); // a hat bought is worn at once
            }
            else if (item >= SeedItem.Runner && item <= SeedItem.Tough)
            {
                hud.ShowWord("word.special");
            }

            Refresh(true);
            Save();
        }

        /// <summary>The paints' tab: the machines wear paint <paramref name="paint"/> (their own, or one bought).</summary>
        public void Wear(int paint)
        {
            if (!session.Loop.TryWear(paint))
            {
                sound.Refuse();
                return;
            }

            sound.Bought();
            Refresh(false);
            Save();
        }

        /// <summary>The hats' tab: the crew wears hat <paramref name="hat"/> (0: none, or one bought).</summary>
        public void WearHat(int hat)
        {
            if (!session.Loop.TryWearHat(hat))
            {
                sound.Refuse();
                return;
            }

            sound.Bought();
            Refresh(true);
            Save();
        }

        /// <summary>
        /// A tap on the lot (D19): during a throw, the piece in the air nearest the finger is knocked aside for coins; otherwise
        /// the find, when the finger is on it, pays (money or a short 2×).
        /// </summary>
        private void TapLot(Vector2 point)
        {
            if (party)
            {
                return;
            }

            float radius = Screen.height * tapRadius;
            if (session.Crew.Phase == TantrumPhase.Throwing && tantrum.TryDeflect(view, point, radius, out Vector3 hit))
            {
                double coins = session.Deflect();
                if (coins > 0d)
                {
                    sound.Tap();
                    hud.ShowGain(coins);
                    Puff(hit, 10);
                }

                return;
            }

            if (!finds.Showing)
            {
                return;
            }

            Vector3 screen = view.WorldToScreenPoint(finds.Point);
            if (screen.z <= 0f || (new Vector2(screen.x, screen.y) - point).sqrMagnitude > radius * radius
                || !session.TapFind(out FindKind kind, out double money))
            {
                return;
            }

            Puff(finds.Point, 14);
            finds.Take();
            sound.Rewarded();
            if (kind == FindKind.Boost)
            {
                hud.ShowWord("word.find_boost");
                adCheckLeft = 0f;
            }
            else
            {
                hud.ShowWord("word.find");
                hud.ShowGain(money);
            }
        }

        // A mission done (D19) pays by itself in the session: the word, the reward off the pile, and a save.
        private void ShowMissionPaid()
        {
            if (session.MissionsPaid == shownMissionsPaid)
            {
                return;
            }

            shownMissionsPaid = session.MissionsPaid;
            sound.Rewarded();
            hud.ShowWord("word.mission");
            if (session.LastMissionSeeds > 0d)
            {
                hud.ShowSeedGain(session.LastMissionSeeds);
            }
            else
            {
                hud.ShowGain(session.LastMissionMoney);
            }

            Save();
        }

        private void Puff(Vector3 at, int count)
        {
            puff.transform.position = at;
            puff.Emit(count);
        }

        // Every upgrade's level, in LineUpgrade's order (funnel/belt/crusher/Bibopzis/world's machine/press).
        private string Levels()
        {
            return string.Join("/", session.Level(LineUpgrade.Hopper), session.Level(LineUpgrade.Belt), session.Level(LineUpgrade.Crusher),
                session.Level(LineUpgrade.Helpers), session.Level(LineUpgrade.WorldMachine), session.Level(LineUpgrade.Press));
        }

        // The open repair as the scripted player plays it: it reads the bar a moment, then taps with the marker mid-zone.
        private void AutoplayRepair()
        {
            RepairGame repair = session.Crew.Repair;
            if (party || !repair.Open)
            {
                repairAim = -1d;
                return;
            }

            if (repairAim < 0d)
            {
                repairAim = repair.NextCentre(repair.Elapsed + tuning.RepairPlayerHitSeconds);
            }
            else if (repair.Elapsed >= repairAim)
            {
                double at = repairAim;
                repairAim = -1d;
                TapRepair(at);
                if (!repair.Open)
                {
                    Debug.Log(string.Format(CultureInfo.InvariantCulture, "[Autoplay] machine repaired in {0:0.0} s", at));
                }
            }
        }

        // The economy's casual player (docs/economia.md): looks every 20 s and buys the cheapest upgrades it can afford.
        private void Autoplay(float dt)
        {
            lookLeft -= dt;
            if (lookLeft <= 0f)
            {
                lookLeft += CasualLookSeconds;
                if (!party && session.BuyCheapest() > 0)
                {
                    sound.Bought();
                    Refresh(true);
                    Save();
                }

                StartRepair(); // nothing happens unless a machine is buried
            }

            AutoplayRepair();

            logLeft -= dt;
            if (logLeft <= 0f)
            {
                logLeft = 60f;
                if (!farmRun) // the line allocates: not in a frame the farm run counts
                {
                    Debug.Log(string.Format(CultureInfo.InvariantCulture,
                        "[Autoplay] t={0:0}s world={1} cleaned={2:0.0}% money={3:0} items/s={4:0.0} levels={5}",
                        activeSeconds, session.Loop.World + 1, session.Terrain.Fraction * 100f, session.Money, session.ItemsPerSecond,
                        Levels()));
                }
            }

            if (session.IsParkReady && !party && !farmRun) // a farm run stays in its lot: no world change inside the measure
            {
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "[Autoplay] park of world {0} at {1:0.0} s ({2:0.00} min) levels={3}",
                    session.Loop.World + 1, activeSeconds, activeSeconds / 60d, Levels()));
                RevealPark();
                nextLeft = 4f;
            }

            if (nextLeft > 0f)
            {
                nextLeft -= dt;
                if (nextLeft <= 0f && party)
                {
                    FinishWorld();
                }
            }
        }
    }
}
