using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Core;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The line's sounds through the kit's <see cref="GameAudio"/> (voices, mute switch, pauses): the music (IR.16c, D31:
    /// the world's own track while the line works, the home track under the home panel and on the park's card, crossfaded by
    /// two sources of this component, not by the kit's single music source), the kit's roles for a sale,
    /// a tap and the park's fanfare, and the game's extra sounds (purchase, new model, new Bibopzi, the villain's grumble,
    /// a refused tap, the dig-out of a buried machine in each world's voice (IR.7), the villain's tantrum of D4: its warning, its throw and the bonk of junk on a Bibopzi, and the rustle of an
    /// area turning to park, IR.4b). The phase the kit's audio follows is this component's: playing, won (the fanfare), then the park.
    /// </summary>
    [RequireComponent(typeof(GameAudio))]
    public sealed class LineAudio : RunPhaseSource
    {
        public const string Buy = "Buy";
        public const string NewModel = "NewModel";
        public const string NewHelper = "NewHelper";
        public const string Grumble = "Grumble";
        public const string Refused = "Refused";
        public const string Tantrum = "Tantrum";
        public const string Throw = "Throw";
        public const string Bonk = "Bonk";
        public const string Bloom = "Bloom";
        /// <summary>The beach's (IR.5b): the Marolão's warning, its wave and its grumble.</summary>
        public const string Tide = "Tide";
        public const string Wave = "Wave";
        public const string Gurgle = "Gurgle";
        /// <summary>The scrapyard's (IR.5c): the Ferrugão's warning, its rolling scrap and its grumble.</summary>
        public const string ScrapRumble = "ScrapRumble";
        public const string ScrapRoll = "ScrapRoll";
        public const string ScrapGrumble = "ScrapGrumble";
        /// <summary>The dig-out of a buried machine, one per world (IR.7): the dump's shovel, the beach's shake, the scrapyard's hammer.</summary>
        public const string DigOut = "DigOut";
        public const string ShakeDry = "ShakeDry";
        public const string HammerOut = "HammerOut";
        public static readonly string[] Extras =
            { Buy, NewModel, NewHelper, Grumble, Refused, Tantrum, Throw, Bonk, Bloom, Tide, Wave, Gurgle, ScrapRumble, ScrapRoll, ScrapGrumble, DigOut, ShakeDry, HammerOut };

        [SerializeField] private ThemeAudio theme = new ThemeAudio();
        [Tooltip("The two sources the music plays from, looped: one fades out as the other fades in (the kit's switch for music applies).")]
        [SerializeField] private AudioSource[] music = new AudioSource[2];
        [Tooltip("The home panel's track (it plays under the panel and on the park's card) and its volume; each world's own comes with it (WorldSet).")]
        [SerializeField] private AudioClip homeMusic;
        [SerializeField, Range(0f, 1f)] private float homeVolume = 0.5f;
        [Tooltip("Seconds a track takes to fade in or out when the music changes.")]
        [SerializeField, Min(0.05f)] private float fadeSeconds = 1.2f;

        private RunPhase phase = RunPhase.Playing;
        private int buy = -1;
        private int newModel = -1;
        private int newHelper = -1;
        private int grumble = -1;
        private int refused = -1;
        private int tantrum = -1;
        private int toss = -1;
        private int bonk = -1;
        private int bloom = -1;
        private int tide = -1;
        private int wave = -1;
        private int gurgle = -1;
        private int rumble = -1;
        private int roll = -1;
        private int creak = -1;
        private int digOut = -1;
        private int shakeDry = -1;
        private int hammerOut = -1;
        private TantrumKind kind;
        private AudioClip worldMusic;
        private float worldVolume;
        private bool inHome;
        private readonly float[] aim = new float[2];
        private bool fading;

        public override RunPhase CurrentPhase => phase;

        public ThemeAudio Theme => theme;

        private void Awake()
        {
            if (music == null || music.Length != 2 || music[0] == null || music[1] == null || homeMusic == null)
            {
                Debug.LogError("[LineAudio] the music needs its two sources and the home track", this);
                return;
            }

            if (!theme.TryValidate(out string error))
            {
                Debug.LogError("[LineAudio] " + error, this);
                return;
            }

            GetComponent<GameAudio>().Configure(this, theme);
            buy = theme.FindExtraSound(Buy);
            newModel = theme.FindExtraSound(NewModel);
            newHelper = theme.FindExtraSound(NewHelper);
            grumble = theme.FindExtraSound(Grumble);
            refused = theme.FindExtraSound(Refused);
            tantrum = theme.FindExtraSound(Tantrum);
            toss = theme.FindExtraSound(Throw);
            bonk = theme.FindExtraSound(Bonk);
            bloom = theme.FindExtraSound(Bloom);
            tide = theme.FindExtraSound(Tide);
            wave = theme.FindExtraSound(Wave);
            gurgle = theme.FindExtraSound(Gurgle);
            rumble = theme.FindExtraSound(ScrapRumble);
            roll = theme.FindExtraSound(ScrapRoll);
            creak = theme.FindExtraSound(ScrapGrumble);
            digOut = theme.FindExtraSound(DigOut);
            shakeDry = theme.FindExtraSound(ShakeDry);
            hammerOut = theme.FindExtraSound(HammerOut);
            GameAudio.SettingsChanged += ShowMusic;
        }

        public void Sold() => GameAudio.Play(GameSound.Coin);
        public void Bought() => GameAudio.PlayExtra(buy);
        public void ModelArrived() => GameAudio.PlayExtra(newModel);
        public void HelperArrived() => GameAudio.PlayExtra(newHelper);
        public void VillainGrumbles() => GameAudio.PlayExtra(ByKind(grumble, gurgle, creak));
        public void Refuse() => GameAudio.PlayExtra(refused);
        public void TantrumComing() => GameAudio.PlayExtra(ByKind(tantrum, tide, rumble));
        public void VillainThrows() => GameAudio.PlayExtra(ByKind(toss, wave, roll));
        public void BibopziHit() => GameAudio.PlayExtra(bonk);
        public void AreaBloomed() => GameAudio.PlayExtra(bloom);
        public void MachineFreed() => GameAudio.PlayExtra(ByKind(digOut, shakeDry, hammerOut));
        public void Tap() => GameAudio.Play(GameSound.ButtonClick);
        public void Rewarded() => GameAudio.Play(GameSound.AdReward);

        /// <summary>The park is revealed: the fanfare, then the home track.</summary>
        public void Park()
        {
            SetPhase(RunPhase.Won);
            SetPhase(RunPhase.Menu);
        }

        /// <summary>
        /// The world played now (D18): its <paramref name="track"/> at <paramref name="volume"/> while the line works (from the
        /// world's own objects, so it leaves memory with them), and its villain's sounds by the kind of its tantrum.
        /// </summary>
        public void SetWorld(TantrumKind tantrumKind, AudioClip track, float volume)
        {
            kind = tantrumKind;
            worldMusic = track;
            worldVolume = volume;
            ShowMusic();
        }

        /// <summary>The home panel (the one the game opens on, and what it opens from) is up: its track plays under it.</summary>
        public void SetHome(bool open)
        {
            if (inHome == open)
            {
                return;
            }

            inHome = open;
            ShowMusic();
        }

        // The villain's sound of the world's kind: the Montão's, the Marolão's (wave), the Ferrugão's (rolling scrap).
        private int ByKind(int dump, int beach, int scrapyard) =>
            kind == TantrumKind.Wave ? beach : kind == TantrumKind.Roll ? scrapyard : dump;

        private void OnDestroy()
        {
            GameAudio.SettingsChanged -= ShowMusic;
        }

        // What plays now: nothing with music off or while the fanfare plays; the home track under the home panel and on the park's
        // card; the world's track while the line works.
        private void ShowMusic()
        {
            if (music == null || music.Length != 2 || music[0] == null)
            {
                return;
            }

            AudioClip wanted = null;
            float volume = 0f;
            if (!GameAudio.MusicMuted && phase != RunPhase.Won)
            {
                bool home = inHome || phase == RunPhase.Menu;
                wanted = home ? homeMusic : worldMusic;
                volume = home ? homeVolume : worldVolume;
            }

            int slot = -1;
            for (int i = 0; wanted != null && i < music.Length; i++)
            {
                if (music[i].clip == wanted)
                {
                    slot = i;
                }
            }

            if (wanted != null && slot < 0)
            {
                slot = FreeSlot();
                music[slot].Stop();
                music[slot].clip = wanted;
                music[slot].volume = 0f;
                music[slot].Play();
            }

            for (int i = 0; i < music.Length; i++)
            {
                aim[i] = i == slot ? volume : 0f;
            }

            if (slot >= 0 && !music[slot].isPlaying)
            {
                music[slot].Play();
            }

            fading = true;
        }

        // The source with no clip, else the quieter of the two (a quick change over a fade in progress).
        private int FreeSlot()
        {
            if (music[0].clip == null)
            {
                return 0;
            }

            if (music[1].clip == null)
            {
                return 1;
            }

            return music[0].volume <= music[1].volume ? 0 : 1;
        }

        // Moves each source to its aim at the fade's pace, and lets go of a clip once its source is silent (so a world's track can leave memory).
        private void Update()
        {
            if (!fading)
            {
                return;
            }

            float step = Time.unscaledDeltaTime / fadeSeconds;
            bool moving = false;
            for (int i = 0; i < music.Length; i++)
            {
                AudioSource source = music[i];
                if (source.clip == null)
                {
                    continue;
                }

                source.volume = Mathf.MoveTowards(source.volume, aim[i], step);
                if (aim[i] <= 0f && source.volume <= 0f)
                {
                    source.Stop();
                    source.clip = null;
                }
                else if (!Mathf.Approximately(source.volume, aim[i]))
                {
                    moving = true;
                }
            }

            fading = moving;
        }

        /// <summary>Back to work on a new terrain: the world's music.</summary>
        public void Work() => SetPhase(RunPhase.Playing);

        private void SetPhase(RunPhase next)
        {
            if (phase == next)
            {
                return;
            }

            phase = next;
            RaisePhaseChanged(next);
            ShowMusic();
        }
    }
}
