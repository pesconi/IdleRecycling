using JungleDegree.IdleRecycling.Economy;
using JungleDegree.StudioKit.Core;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The line's sounds through the kit's <see cref="GameAudio"/> (voices, mute switch, pauses): the workshop groove while
    /// the line works (the run music), the lighter park loop on the park's card (the menu music), the kit's roles for a sale,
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
        [Tooltip("The layer over the groove comes with each world (WorldSet, IR.5c: only the shown world's sound is loaded); its volume.")]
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
        private int rumble = -1;
        private int roll = -1;
        private int creak = -1;
        private int digOut = -1;
        private int shakeDry = -1;
        private int hammerOut = -1;
        private TantrumKind kind;
        private AudioClip worldLayer;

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
            rumble = theme.FindExtraSound(ScrapRumble);
            roll = theme.FindExtraSound(ScrapRoll);
            creak = theme.FindExtraSound(ScrapGrumble);
            digOut = theme.FindExtraSound(DigOut);
            shakeDry = theme.FindExtraSound(ShakeDry);
            hammerOut = theme.FindExtraSound(HammerOut);
            GameAudio.SettingsChanged += ShowLayer;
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

        /// <summary>The park is revealed: the fanfare, then the park's loop.</summary>
        public void Park()
        {
            SetPhase(RunPhase.Won);
            SetPhase(RunPhase.Menu);
        }

        /// <summary>
        /// The world played now (D18): its <paramref name="layer"/> over the groove while the line works (from the world's own
        /// objects, so it leaves memory with them), and its villain's sounds by the kind of its tantrum.
        /// </summary>
        public void SetWorld(TantrumKind tantrumKind, AudioClip layer)
        {
            kind = tantrumKind;
            worldLayer = layer;
            ShowLayer();
        }

        // The villain's sound of the world's kind: the Montão's, the Marolão's (wave), the Ferrugão's (rolling scrap).
        private int ByKind(int dump, int beach, int scrapyard) =>
            kind == TantrumKind.Wave ? beach : kind == TantrumKind.Roll ? scrapyard : dump;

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

            AudioClip clip = worldLayer;
            bool on = clip != null && phase == RunPhase.Playing && !GameAudio.MusicMuted;
            if (!on)
            {
                layer.Stop();
                layer.clip = clip; // never keeps the world shown before's sound (it leaves memory with the world)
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
