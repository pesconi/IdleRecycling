using JungleDegree.StudioKit.Core;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The line's sounds through the kit's <see cref="GameAudio"/> (voices, mute switch, pauses): the workshop groove while
    /// the line works (the run music), the lighter park loop on the park's card (the menu music), the kit's roles for a sale,
    /// a tap and the park's fanfare, and the game's extra sounds (purchase, new model, new Bibopzi, the villain's grumble,
    /// a refused tap, the villain's tantrum of D4: its warning, its throw and the bonk of junk on a Bibopzi, and the rustle of an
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
        public static readonly string[] Extras = { Buy, NewModel, NewHelper, Grumble, Refused, Tantrum, Throw, Bonk, Bloom, Tide, Wave, Gurgle };

        [SerializeField] private ThemeAudio theme = new ThemeAudio();
        [Tooltip("Per world (D18), a layer looped over the line's groove while it works (none: the groove alone). The kit's theme has one run music; the beach's tone is this layer.")]
        [SerializeField] private AudioClip[] worldLayers = System.Array.Empty<AudioClip>();
        [SerializeField, Range(0f, 1f)] private float layerVolume = 0.5f;
        [Tooltip("The source the layer plays from (looped; the kit's switch for music and its pauses apply).")]
        [SerializeField] private AudioSource layer;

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
        private int world;

        private bool Wet { get; set; }

        public override RunPhase CurrentPhase => phase;

        public ThemeAudio Theme => theme;

        private void Awake()
        {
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
            GameAudio.SettingsChanged += ShowLayer;
        }

        public void Sold() => GameAudio.Play(GameSound.Coin);
        public void Bought() => GameAudio.PlayExtra(buy);
        public void ModelArrived() => GameAudio.PlayExtra(newModel);
        public void HelperArrived() => GameAudio.PlayExtra(newHelper);
        public void VillainGrumbles() => GameAudio.PlayExtra(Wet ? gurgle : grumble);
        public void Refuse() => GameAudio.PlayExtra(refused);
        public void TantrumComing() => GameAudio.PlayExtra(Wet ? tide : tantrum);
        public void VillainThrows() => GameAudio.PlayExtra(Wet ? wave : toss);
        public void BibopziHit() => GameAudio.PlayExtra(bonk);
        public void AreaBloomed() => GameAudio.PlayExtra(bloom);
        public void Tap() => GameAudio.Play(GameSound.ButtonClick);
        public void Rewarded() => GameAudio.Play(GameSound.AdReward);

        /// <summary>The park is revealed: the fanfare, then the park's loop.</summary>
        public void Park()
        {
            SetPhase(RunPhase.Won);
            SetPhase(RunPhase.Menu);
        }

        /// <summary>
        /// The world played now (D18): its layer over the groove while the line works, and its villain's sounds (<paramref name="wet"/>:
        /// the beach's Marolão, whose tantrum is a wave).
        /// </summary>
        public void SetWorld(int next, bool wet)
        {
            world = next;
            Wet = wet;
            ShowLayer();
        }

        private void OnDestroy()
        {
            GameAudio.SettingsChanged -= ShowLayer;
        }

        // The world's layer plays with the groove (the line working), never over the park's loop, and not with music off.
        private void ShowLayer()
        {
            if (layer == null)
            {
                return;
            }

            AudioClip clip = world >= 0 && world < worldLayers.Length ? worldLayers[world] : null;
            bool on = clip != null && phase == RunPhase.Playing && !GameAudio.MusicMuted;
            if (!on)
            {
                layer.Stop();
                return;
            }

            layer.volume = layerVolume;
            if (layer.clip != clip)
            {
                layer.Stop();
                layer.clip = clip;
            }

            if (!layer.isPlaying)
            {
                layer.Play();
            }
        }

        /// <summary>Back to work on a new terrain: the workshop groove.</summary>
        public void Work() => SetPhase(RunPhase.Playing);

        private void SetPhase(RunPhase next)
        {
            if (phase == next)
            {
                return;
            }

            phase = next;
            RaisePhaseChanged(next);
            ShowLayer();
        }
    }
}
