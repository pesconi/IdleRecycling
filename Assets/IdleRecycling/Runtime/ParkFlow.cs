namespace JungleDegree.IdleRecycling
{
    /// <summary>Where a clean lot is on its way to the park (IR.34, D46).</summary>
    public enum ParkPhase
    {
        /// <summary>The lot still has junk.</summary>
        Working,

        /// <summary>The last junk is gone: a short beat, the Bibopzis already play, before the villain turns.</summary>
        Beat,

        /// <summary>The villain left and the Bibopzis cheer (confetti, fanfare).</summary>
        Celebrating,

        /// <summary>The Bibopzis play in the park until the player leaves; no time limit.</summary>
        Playing,
    }

    /// <summary>What a step of <see cref="ParkFlow"/> asks the game to do now.</summary>
    public enum ParkStep
    {
        None,

        /// <summary>Do what the old "VER O PARQUE" button did (the villain leaves, confetti, fanfare, the line's end).</summary>
        Reveal,

        /// <summary>The cheering is over: the Bibopzis go back to playing.</summary>
        Play,
    }

    /// <summary>
    /// The clean lot's sequence without the park button (IR.34, D46): the lot is clean, a beat passes, the park is revealed by
    /// itself, the Bibopzis cheer a while and then play until the player leaves. Pure logic (no Unity): the game feeds it the
    /// time and whether the lot is clean and acts on what it answers; it allocates nothing.
    /// </summary>
    public sealed class ParkFlow
    {
        /// <summary>The beat between the last junk and the villain's turn (seconds), and in reduced motion.</summary>
        public const float BeatSeconds = 1.4f;
        public const float ReducedBeatSeconds = 0.3f;

        /// <summary>How long the Bibopzis cheer before they play (seconds), and in reduced motion.</summary>
        public const float CelebrateSeconds = 4.5f;
        public const float ReducedCelebrateSeconds = 1.5f;

        private float left;

        public ParkPhase Phase { get; private set; }

        /// <summary>The park was revealed (cheering or playing).</summary>
        public bool Revealed => Phase >= ParkPhase.Celebrating;

        /// <summary>
        /// The park is the whole screen (IR.34b, D47): from the reveal on, the camera glides to the showcase framing and the HUD
        /// keeps only the way out. The beat before the reveal still shows the line.
        /// </summary>
        public bool Showcase => Revealed;

        /// <summary>
        /// Advances by <paramref name="deltaTime"/>; <paramref name="clean"/> is whether the lot has no junk left. A lot that
        /// is not clean (a new world, a save without a park) puts the flow back to work.
        /// </summary>
        public ParkStep Step(float deltaTime, bool clean, bool reducedMotion)
        {
            if (!clean)
            {
                Phase = ParkPhase.Working;
                return ParkStep.None;
            }

            switch (Phase)
            {
                case ParkPhase.Working:
                    Phase = ParkPhase.Beat;
                    left = reducedMotion ? ReducedBeatSeconds : BeatSeconds;
                    return ParkStep.None;
                case ParkPhase.Beat:
                    left -= deltaTime;
                    if (left > 0f)
                    {
                        return ParkStep.None;
                    }

                    Phase = ParkPhase.Celebrating;
                    left = reducedMotion ? ReducedCelebrateSeconds : CelebrateSeconds;
                    return ParkStep.Reveal;
                case ParkPhase.Celebrating:
                    left -= deltaTime;
                    if (left > 0f)
                    {
                        return ParkStep.None;
                    }

                    Phase = ParkPhase.Playing;
                    return ParkStep.Play;
                default:
                    return ParkStep.None;
            }
        }

        /// <summary>
        /// The park is revealed now, without waiting for the beat (the exit pressed early, a measure run). Returns false when
        /// it was already revealed. The caller reveals it itself.
        /// </summary>
        public bool Skip(bool reducedMotion)
        {
            if (Revealed)
            {
                return false;
            }

            Phase = ParkPhase.Celebrating;
            left = reducedMotion ? ReducedCelebrateSeconds : CelebrateSeconds;
            return true;
        }

        /// <summary>A new visit starts: the flow is back to work.</summary>
        public void Reset()
        {
            Phase = ParkPhase.Working;
            left = 0f;
        }
    }
}
