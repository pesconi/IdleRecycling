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
        public static readonly string[] Extras = { Buy, NewModel, NewHelper, Grumble, Refused, Tantrum, Throw, Bonk, Bloom };

        [SerializeField] private ThemeAudio theme = new ThemeAudio();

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
        }

        public void Sold() => GameAudio.Play(GameSound.Coin);
        public void Bought() => GameAudio.PlayExtra(buy);
        public void ModelArrived() => GameAudio.PlayExtra(newModel);
        public void HelperArrived() => GameAudio.PlayExtra(newHelper);
        public void VillainGrumbles() => GameAudio.PlayExtra(grumble);
        public void Refuse() => GameAudio.PlayExtra(refused);
        public void TantrumComing() => GameAudio.PlayExtra(tantrum);
        public void VillainThrows() => GameAudio.PlayExtra(toss);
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
        }
    }
}
