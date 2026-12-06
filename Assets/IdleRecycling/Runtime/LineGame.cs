using System;
using System.Globalization;
using JungleDegree.IdleRecycling.Economy;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The playable lot (IR.4): one <see cref="LineSession"/> (economy, terrain, save) and the views it drives. Each frame the
    /// line runs at the economy's rate (<see cref="LineFlow"/>), what reaches the pile is sold (money and cleaning, with a
    /// number, a puff and a sound) and, when the state changed, the machines show their model, the Bibopzis their count, the
    /// lot and the villain the cleaning, and the HUD the money, the bar and the prices. At 100% the player reveals the park
    /// (the villain sinks, confetti, the fanfare, the park's card) and opens the next terrain. Saved under
    /// <see cref="SaveKey"/> on every purchase, every <see cref="saveSeconds"/> and when the app pauses.
    /// <para>A development build reads <see cref="FreshArgument"/> (start from nothing) and <see cref="AutoplayArgument"/>
    /// (the economy's casual player: every 20 s it buys the cheapest upgrades it can; it reveals each park and logs when it
    /// came), so the first park is timed on the phone.</para>
    /// </summary>
    public sealed class LineGame : MonoBehaviour
    {
        public const string SaveKey = "IdleRecycling.Line";
        public const string FreshArgument = "-irFresh";
        public const string AutoplayArgument = "-irAutoplay";
        public const float CasualLookSeconds = 20f;

        [SerializeField] private LineTuning tuning = new LineTuning();
        [SerializeField] private LineFlow flow;
        [SerializeField] private LineMachines machines;
        [SerializeField] private MontaoView villain;
        [SerializeField] private HelperCrew crew;
        [SerializeField] private TerrainAreas areas;
        [SerializeField] private LineHud hud;
        [SerializeField] private LineAudio sound;
        [SerializeField] private ParticleSystem confetti;
        [SerializeField] private ParticleSystem puff;
        [Tooltip("Where the confetti bursts (over the villain's place).")]
        [SerializeField] private Vector3 confettiPoint = new Vector3(0f, 2f, -5f);
        [SerializeField, Min(1)] private int confettiCount = 140;
        [Tooltip("Each belt model makes everything move this much faster (0.2 = 20%).")]
        [SerializeField, Min(0f)] private float speedPerBeltModel = 0.2f;
        [Tooltip("Seconds between two numbers off the pile (the sales in between add up).")]
        [SerializeField, Min(0.1f)] private float gainSeconds = 0.6f;
        [SerializeField, Min(1f)] private float saveSeconds = 10f;
        [Tooltip("Seconds from the reveal to the park's card.")]
        [SerializeField, Min(0f)] private float cardDelay = 1.1f;

        private LineSession session;
        private int shownRevision = int.MinValue;
        private double pendingGain;
        private float gainLeft;
        private float saveLeft;
        private bool party;
        private float cardLeft = -1f;
        private bool autoplay;
        private float lookLeft;
        private float nextLeft = -1f;
        private float logLeft;
        private double activeSeconds;

        public LineSession Session => session;
        public bool PartyRunning => party;
        public double ActiveSeconds => activeSeconds;

        public string Validate()
        {
            if (flow == null || machines == null || villain == null || crew == null || areas == null || hud == null || sound == null
                || confetti == null || puff == null)
            {
                return "a piece of the lot is missing";
            }

            if (!tuning.IsValid(out string problem))
            {
                return "line tuning: " + problem;
            }

            return flow.Validate() ?? machines.Validate() ?? villain.Validate() ?? crew.Validate() ?? areas.Validate() ?? hud.Validate();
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
            hud.BuyPressed += Buy;
            hud.ParkPressed += RevealPark;
            hud.NextPressed += OpenNextTerrain;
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

            autoplay = Array.IndexOf(arguments, AutoplayArgument) >= 0;
            if (autoplay)
            {
                Debug.Log("[Autoplay] casual player on");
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

        private void Save()
        {
            PlayerPrefs.SetString(SaveKey, session.Save(DateTime.UtcNow.Ticks));
            saveLeft = saveSeconds;
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && session != null)
            {
                Save();
                PlayerPrefs.Save();
            }
        }

        private void OnApplicationQuit()
        {
            if (session != null)
            {
                Save();
                PlayerPrefs.Save();
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            activeSeconds += dt;
            float speed = 1f + speedPerBeltModel * machines.Shown(1);
            flow.Run(dt, party ? 0d : session.Rates.ItemsPerSecond, speed); // the villain is gone: no more junk comes
            double items = flow.StepItems;
            if (items > 0d)
            {
                pendingGain += session.Deliver(items);
                sound.Sold();
                if (!party)
                {
                    villain.Shudder();
                }
            }

            gainLeft -= dt;
            if (gainLeft <= 0f && pendingGain > 0d)
            {
                hud.ShowGain(pendingGain);
                Puff(flow.SellPoint, 6);
                pendingGain = 0d;
                gainLeft = gainSeconds;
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

            for (int segment = 0; segment < flow.SegmentCount; segment++)
            {
                flow.SetLift(segment, machines.Lift(flow.MachineOf(segment)));
            }

            int helpers = session.Level(LineUpgrade.Helpers);
            if (crew.SetCount(helpers) && effects)
            {
                sound.HelperArrived();
                hud.ShowWord("+1 BIBOPZI");
                Puff(crew.Spot(helpers - 1) + Vector3.up * 0.5f, 14);
            }

            float cleaned = session.Terrain.Fraction;
            areas.SetCleaned(cleaned);
            if (!party && villain.SetCleaned(cleaned) && effects)
            {
                sound.VillainGrumbles();
            }

            hud.Show(session, party);
            shownRevision = session.Revision;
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
            villain.Leave();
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
                    activeSeconds, session.Terrain.Stage + 1, session.Terrain.Fraction * 100f, session.Money, session.Rates.ItemsPerSecond,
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
