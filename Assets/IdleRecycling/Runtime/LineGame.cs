using System;
using System.Globalization;
using JungleDegree.IdleRecycling.Economy;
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
    /// the player reveals the park (the villain sinks, the pond comes where it stood, the crew cheers, confetti, the
    /// fanfare, the park's card) and opens the next terrain. Saved under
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
        public const string FreshArgument = "-irFresh";
        public const string AutoplayArgument = "-irAutoplay";
        public const string CleanedArgument = "-irCleaned";
        public const string ButterfliesArgument = "-irButterflies";
        public const string RevealAtArgument = "-irRevealAt";
        public const float ShowcasePartySeconds = 2f;
        public const float CasualLookSeconds = 20f;

        [SerializeField] private LineTuning tuning = new LineTuning();
        [SerializeField] private LineFlow flow;
        [SerializeField] private LineMachines machines;
        [SerializeField] private MontaoView villain;
        [SerializeField] private HelperCrew crew;
        [SerializeField] private TantrumView tantrum;
        [SerializeField] private TerrainAreas areas;
        [SerializeField] private TerrainRevival revival;
        [SerializeField] private TruckView truck;
        [SerializeField] private LineHud hud;
        [SerializeField] private LineAudio sound;
        [SerializeField] private ParticleSystem confetti;
        [SerializeField] private ParticleSystem puff;
        [Tooltip("Where the confetti bursts (over the villain's place).")]
        [SerializeField] private Vector3 confettiPoint = new Vector3(0f, 2f, -5f);
        [SerializeField, Min(1)] private int confettiCount = 140;
        [Tooltip("Each belt model makes everything move this much faster (0.2 = 20%).")]
        [SerializeField, Min(0f)] private float speedPerBeltModel = 0.2f;
        [SerializeField, Min(1f)] private float saveSeconds = 10f;
        [Tooltip("Seconds from the reveal to the park's card.")]
        [SerializeField, Min(0f)] private float cardDelay = 1.1f;

        private LineSession session;
        private int shownRevision = int.MinValue;
        private float saveLeft;
        private bool party;
        private float cardLeft = -1f;
        private bool autoplay;
        private float cleanedShown = -1f;
        private bool butterfliesShown;
        private float partiesLeft;
        private float revealAt = -1f;
        private float lookLeft;
        private float nextLeft = -1f;
        private float logLeft;
        private double activeSeconds;
        private int shownCrewRevision = int.MinValue;
        private int shownHelpers;
        private TantrumPhase hudPhase;
        private int thudsHeard;

        public LineSession Session => session;
        public bool PartyRunning => party;
        public double ActiveSeconds => activeSeconds;

        public string Validate()
        {
            if (flow == null || machines == null || villain == null || crew == null || tantrum == null || areas == null || revival == null || truck == null
                || hud == null || sound == null || confetti == null || puff == null)
            {
                return "a piece of the lot is missing";
            }

            if (!tuning.IsValid(out string problem))
            {
                return "line tuning: " + problem;
            }

            return flow.Validate() ?? machines.Validate() ?? villain.Validate() ?? crew.Validate() ?? tantrum.Validate() ?? areas.Validate() ?? revival.Validate()
                ?? truck.Validate() ?? hud.Validate();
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
            ReadArguments(Environment.GetCommandLineArgs());
            Load();
            ShowCleaned();
            hud.BuyPressed += Buy;
            hud.ParkPressed += RevealPark;
            hud.NextPressed += OpenNextTerrain;
            hud.ProtectPressed += Protect;
            saveLeft = saveSeconds;
            lookLeft = CasualLookSeconds;
        }

        private void Start()
        {
            Refresh(false);
        }

        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD"), System.Diagnostics.Conditional("UNITY_EDITOR")]
        private void ReadArguments(string[] arguments)
        {
            if (Array.IndexOf(arguments, FreshArgument) >= 0)
            {
                PlayerPrefs.DeleteKey(SaveKey);
            }

            int cleaned = Array.IndexOf(arguments, CleanedArgument);
            if (cleaned >= 0 && cleaned + 1 < arguments.Length
                && float.TryParse(arguments[cleaned + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out float fraction)
                && fraction >= 0f && fraction <= 1f)
            {
                cleanedShown = fraction;
            }

            butterfliesShown = Array.IndexOf(arguments, ButterfliesArgument) >= 0;
            int reveal = Array.IndexOf(arguments, RevealAtArgument);
            if (reveal >= 0 && reveal + 1 < arguments.Length
                && float.TryParse(arguments[reveal + 1], NumberStyles.Float, CultureInfo.InvariantCulture, out float seconds)
                && seconds >= 0f && seconds <= 3600f)
            {
                revealAt = seconds;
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
            if (cleanedShown >= 0f && session.Terrain.TryRestore(session.Terrain.Stage, cleanedShown * session.Terrain.Goal))
            {
                Debug.Log("[LineGame] terrain shown " + cleanedShown.ToString("0.00", CultureInfo.InvariantCulture) + " clean; the save is left as it was");
            }
        }

        /// <summary>A development build's worst moment to measure: every area's party in the air, and the park revealed at a set time.</summary>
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

            if (!session.TryLoad(text, out _))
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
            if (cleanedShown >= 0f)
            {
                return; // a development build showing another terrain keeps the player's save (CleanedArgument)
            }

            PlayerPrefs.SetString(SaveKey, session.Save(DateTime.UtcNow.Ticks));
            PlayerPrefs.Save();
            saveLeft = saveSeconds;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && session != null)
            {
                Save();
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
            double sold = LinePlay.Step(dt, session, party, BeltSpeed(machines.Shown(1)), crew, tantrum, flow, machines, truck);
            ShowTantrum();
            if (sold > 0d)
            {
                hud.ShowGain(session.Deliver(sold));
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

            if (cardLeft > 0f)
            {
                cardLeft -= dt;
                if (cardLeft <= 0f)
                {
                    hud.ShowCard(session.Terrain.Stage + 1, session.Terrain.Goal);
                }
            }

            if (autoplay)
            {
                Autoplay(dt);
            }

            Showcase(dt);

            saveLeft -= dt;
            if (saveLeft <= 0f)
            {
                Save();
            }
        }

        /// <summary>Shows the state on every view; <paramref name="effects"/> plays the arrivals (not on load).</summary>
        private void Refresh(bool effects)
        {
            for (int machine = 0; machine < LineMachines.Count; machine++)
            {
                if (machines.SetTier(machine, session.Tier((LineUpgrade)machine)) && effects)
                {
                    sound.ModelArrived();
                    hud.ShowWord("MODELO NOVO!");
                    Puff(machines.Top(machine), 16);
                }
            }

            ShowLifts(machines, flow, crew);
            if (crew.SetCount(session.Helpers) && effects)
            {
                sound.HelperArrived();
                hud.ShowWord("+1 BIBOPZI");
                Puff(crew.Spot(crew.Shown - 1) + Vector3.up * 0.5f, 14);
            }
            else if (effects && session.Helpers > crew.Shown && session.Helpers > crew.Most && shownHelpers < session.Helpers)
            {
                sound.HelperArrived();
                hud.ShowWord("+1 BIBOPZI");
            }

            shownHelpers = session.Helpers;

            float cleaned = session.Terrain.Fraction;
            areas.SetCleaned(cleaned);
            if (revival.SetCleaned(cleaned, party, effects) > 0 && effects)
            {
                sound.AreaBloomed(); // an area all clean: its party (D11)
            }
            if (!party && villain.SetCleaned(cleaned) && effects)
            {
                sound.VillainGrumbles();
            }

            hud.Show(session, party);
            shownRevision = session.Revision;
        }

        /// <summary>How much faster everything on the line moves with the belt's model <paramref name="beltModel"/> (0 to 3).</summary>
        public float BeltSpeed(int beltModel) => 1f + speedPerBeltModel * Mathf.Max(0, beltModel);

        /// <summary>The machines' models raise the line where they carry it, and the funnel's mouth the Bibopzis throw into.</summary>
        public static void ShowLifts(LineMachines machines, LineFlow flow, HelperCrew crew)
        {
            for (int segment = 0; segment < flow.SegmentCount; segment++)
            {
                flow.SetLift(segment, machines.Lift(flow.MachineOf(segment)));
            }

            crew.SetMouth(flow.Mouth + Vector3.up * machines.Lift(0));
        }

        /// <summary>The tantrum on the villain, the HUD and in sound: what changed since the last frame.</summary>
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

            if (bibopzis.Revision == shownCrewRevision)
            {
                return;
            }

            if (!party && phase != hudPhase)
            {
                if (phase == TantrumPhase.Warning)
                {
                    sound.TantrumComing();
                }
                else if (phase == TantrumPhase.Throwing)
                {
                    sound.VillainThrows();
                }
            }

            hudPhase = phase;
            shownCrewRevision = bibopzis.Revision;
            hud.ShowTantrum(phase, bibopzis.Covering);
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
            if (upgrade != LineUpgrade.Helpers)
            {
                machines.Squash((int)upgrade);
            }

            Refresh(true);
            Save();
        }

        /// <summary>The terrain is clean and the player asks to see the park: the villain sinks, confetti, fanfare, the card.</summary>
        public void RevealPark()
        {
            if (party || !session.IsParkReady)
            {
                return;
            }

            party = true;
            sound.Tap();
            crew.SetParty(true);
            tantrum.Clear();
            shownCrewRevision = int.MinValue;
            ShowTantrum();
            villain.Leave();
            revival.SetCleaned(session.Terrain.Fraction, true, true);
            confetti.transform.position = confettiPoint;
            confetti.Emit(confettiCount);
            sound.Park();
            cardLeft = cardDelay;
            hud.Show(session, party);
        }

        /// <summary>From the park's card: the next terrain starts (empty bar, the villain back, the workshop groove).</summary>
        public void OpenNextTerrain()
        {
            if (!party || !session.TryOpenNextTerrain())
            {
                return;
            }

            party = false;
            crew.SetParty(false);
            cardLeft = -1f;
            sound.Tap();
            sound.Work();
            hud.HideCard();
            villain.Return();
            hud.ShowToast("TERRENO ", session.Terrain.Stage + 1);
            Refresh(false);
            Save();
        }

        private void Puff(Vector3 at, int count)
        {
            puff.transform.position = at;
            puff.Emit(count);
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
            }

            logLeft -= dt;
            if (logLeft <= 0f)
            {
                logLeft = 60f;
                Debug.Log(string.Format(CultureInfo.InvariantCulture,
                    "[Autoplay] t={0:0}s terrain={1} cleaned={2:0.0}% money={3:0} items/s={4:0.0} levels={5}/{6}/{7}/{8}",
                    activeSeconds, session.Terrain.Stage + 1, session.Terrain.Fraction * 100f, session.Money, session.ItemsPerSecond,
                    session.Level(LineUpgrade.Hopper), session.Level(LineUpgrade.Belt), session.Level(LineUpgrade.Crusher),
                    session.Level(LineUpgrade.Helpers)));
            }

            if (session.IsParkReady && !party)
            {
                Debug.Log(string.Format(CultureInfo.InvariantCulture, "[Autoplay] park {0} at {1:0.0} s ({2:0.00} min) levels={3}/{4}/{5}/{6}",
                    session.Terrain.Stage + 1, activeSeconds, activeSeconds / 60d, session.Level(LineUpgrade.Hopper),
                    session.Level(LineUpgrade.Belt), session.Level(LineUpgrade.Crusher), session.Level(LineUpgrade.Helpers)));
                RevealPark();
                nextLeft = 4f;
            }

            if (nextLeft > 0f)
            {
                nextLeft -= dt;
                if (nextLeft <= 0f && hud.CardShown)
                {
                    OpenNextTerrain();
                }
            }
        }
    }
}
