using System;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// One step of the adaptive quality (decision D8): the share of the screen's resolution the scene is drawn at and the
    /// details it leaves out. Multisampling is never a step (changing it reallocates the render targets) and the HUD is
    /// drawn over the scene at the screen's full resolution, so neither appears here.
    /// </summary>
    [Serializable]
    public struct QualityTier
    {
        [UnityEngine.Tooltip("Share of the screen's resolution the scene is drawn at, from 1 down to the floor (0.7).")]
        public float renderScale;
        [UnityEngine.Tooltip("The scenery's projected shadows are left out (characters, machines and pieces keep theirs).")]
        public bool simpleShadows;
        [UnityEngine.Tooltip("The ink of the scenery and of the small pieces drawn in batches is left out (characters and machines keep theirs).")]
        public bool simpleOutlines;
        [UnityEngine.Tooltip("The revived lot's ground cover (grass tufts and flower beds) is left out (IR.4b).")]
        public bool sparseGround;
        [UnityEngine.Tooltip("The park's card is shown without the veil that darkens the screen behind it (a full-screen layer at the HUD's full resolution).")]
        public bool plainCard;
        [UnityEngine.Tooltip("The paintings (the album's, the background behind the stage) are loaded at half size: the weak tiers keep less in memory (T53).")]
        public bool smallPaintings;

        public QualityTier(float renderScale, bool simpleShadows = false, bool simpleOutlines = false, bool sparseGround = false,
            bool plainCard = false, bool smallPaintings = false)
        {
            this.renderScale = renderScale;
            this.simpleShadows = simpleShadows;
            this.simpleOutlines = simpleOutlines;
            this.sparseGround = sparseGround;
            this.plainCard = plainCard;
            this.smallPaintings = smallPaintings;
        }
    }

    /// <summary>
    /// When the ladder moves (decision T16). Frames are judged in windows: the window's p95 of the GPU's time when the device
    /// reports it, otherwise of the whole frame's time. Down is quick (a short hold on each step), up is slow (a long calm
    /// first) and every step up that has to come back down soon doubles the calm the next one needs.
    /// </summary>
    [Serializable]
    public struct QualitySteering
    {
        [UnityEngine.Tooltip("Seconds of frames judged together.")]
        public float windowSeconds;
        [UnityEngine.Tooltip("Seconds ignored at the start and after each step (loading, the render targets' reallocation).")]
        public float settleSeconds;
        [UnityEngine.Tooltip("GPU p95 above this (ms): the window is over budget.")]
        public float gpuDownAboveMs;
        [UnityEngine.Tooltip("GPU p95 below this (ms): the window has room for the step above. Low enough that the step above still stays under gpuDownAboveMs.")]
        public float gpuUpBelowMs;
        [UnityEngine.Tooltip("Without a GPU signal: frame p95 above this (ms) is over budget (frames are being missed).")]
        public float frameDownAboveMs;
        [UnityEngine.Tooltip("Without a GPU signal: frame p95 at or below this (ms) is a calm window.")]
        public float frameUpBelowMs;
        [UnityEngine.Tooltip("Least seconds on a step before stepping down.")]
        public float downHoldSeconds;
        [UnityEngine.Tooltip("Seconds of calm windows in a row before stepping up (with a GPU signal).")]
        public float upHoldSeconds;
        [UnityEngine.Tooltip("Without a GPU signal the headroom cannot be seen: seconds of calm before trying a step up.")]
        public float blindUpHoldSeconds;
        [UnityEngine.Tooltip("A step down within this many seconds of a step up means that step up failed: the calm needed doubles.")]
        public float failSeconds;
        [UnityEngine.Tooltip("The most the doubled calm can reach (s).")]
        public float upHoldMaxSeconds;
    }

    /// <summary>
    /// The adaptive quality's decision (decision T16), pure and allocation-free after construction: <see cref="Sample"/> once
    /// per frame with the frame's time and the GPU's (0 when the device gave none); it returns true when the step changed.
    /// Step 0 is the best quality, the last the least. <see cref="Pin"/> holds one step (the gate measures both ends).
    /// </summary>
    public sealed class QualityLadder
    {
        /// <summary>The scene is never drawn below this share of the screen's resolution (decision D8).</summary>
        public const float RenderScaleFloor = 0.7f;

        /// <summary>The percentile judged in each window (the gate's own).</summary>
        public const float Percentile = 0.95f;

        private const int MostSamples = 512;

        private readonly QualityTier[] tiers;
        private readonly QualitySteering steering;
        private readonly float[] frames = new float[MostSamples];
        private readonly float[] gpus = new float[MostSamples];
        private readonly float[] sorting = new float[MostSamples];
        private int frameCount;
        private int gpuCount;
        private float windowElapsed;
        private float settleLeft;
        private float onTier;
        private float calm;
        private float sinceUp = float.MaxValue;
        private float upHold;

        public QualityLadder(QualityTier[] tiers, QualitySteering steering)
        {
            string problem = Problem(tiers, steering);
            if (problem != null)
            {
                throw new ArgumentException("quality ladder: " + problem);
            }

            this.tiers = (QualityTier[])tiers.Clone();
            this.steering = steering;
            upHold = steering.upHoldSeconds;
            settleLeft = steering.settleSeconds;
        }

        public int Tier { get; private set; }
        public int TierCount => tiers.Length;
        public int LowestTier => tiers.Length - 1;
        public QualityTier Current => tiers[Tier];
        public bool Pinned { get; private set; }

        /// <summary>Whether the last judged window had the GPU's time (otherwise it judged the frame's time).</summary>
        public bool GpuSignal { get; private set; }

        /// <summary>The last judged window's p95 of the GPU's and of the frame's time (ms; 0 before the first).</summary>
        public float LastGpuP95 { get; private set; }
        public float LastFrameP95 { get; private set; }

        /// <summary>The calm a step up now needs (s): the steering's, doubled by each failed step up.</summary>
        public float UpHoldSeconds => GpuSignal ? upHold : Math.Max(upHold, steering.blindUpHoldSeconds);

        /// <summary>Holds <paramref name="tier"/> (clamped to the ladder) until <see cref="Unpin"/>.</summary>
        public void Pin(int tier)
        {
            Tier = Math.Max(0, Math.Min(LowestTier, tier));
            Pinned = true;
            Restart();
        }

        public void Unpin()
        {
            Pinned = false;
            Restart();
        }

        /// <summary>
        /// One frame: its whole time and the GPU's, in ms (<paramref name="gpuMs"/> 0 or less, or not a number, when the device
        /// gave none for it). Returns true when the step changed (read <see cref="Tier"/> and <see cref="Current"/>).
        /// </summary>
        public bool Sample(float frameMs, float gpuMs)
        {
            if (!(frameMs > 0f))
            {
                return false;
            }

            float seconds = frameMs * 0.001f;
            if (settleLeft > 0f)
            {
                settleLeft -= seconds;
                return false;
            }

            frames[frameCount++] = frameMs;
            if (gpuMs > 0f)
            {
                gpus[gpuCount++] = gpuMs;
            }

            windowElapsed += seconds;
            if (windowElapsed < steering.windowSeconds && frameCount < MostSamples)
            {
                return false;
            }

            return Judge();
        }

        private bool Judge()
        {
            float window = windowElapsed;
            GpuSignal = gpuCount * 2 >= frameCount;
            LastFrameP95 = P95(frames, frameCount);
            LastGpuP95 = gpuCount > 0 ? P95(gpus, gpuCount) : 0f;
            frameCount = 0;
            gpuCount = 0;
            windowElapsed = 0f;
            onTier += window;
            sinceUp += window;
            if (Pinned)
            {
                return false;
            }

            bool over = GpuSignal ? LastGpuP95 > steering.gpuDownAboveMs : LastFrameP95 > steering.frameDownAboveMs;
            bool roomy = GpuSignal ? LastGpuP95 < steering.gpuUpBelowMs : LastFrameP95 <= steering.frameUpBelowMs;
            if (over)
            {
                calm = 0f;
                if (onTier < steering.downHoldSeconds || Tier == LowestTier)
                {
                    return false;
                }

                if (sinceUp < steering.failSeconds)
                {
                    upHold = Math.Min(upHold * 2f, steering.upHoldMaxSeconds);
                }

                Step(Tier + 1);
                return true;
            }

            if (!roomy || Tier == 0)
            {
                calm = 0f;
                return false;
            }

            calm += window;
            if (calm < UpHoldSeconds)
            {
                return false;
            }

            Step(Tier - 1);
            sinceUp = 0f;
            return true;
        }

        private void Step(int tier)
        {
            Tier = tier;
            Restart();
        }

        private void Restart()
        {
            frameCount = 0;
            gpuCount = 0;
            windowElapsed = 0f;
            onTier = 0f;
            calm = 0f;
            settleLeft = steering.settleSeconds;
        }

        // Insertion sort into the scratch buffer: Array.Sort allocates on the device's runtime (seen in the IR.4g gate), and a
        // window holds a few dozen samples (at most MostSamples), sorted once a second.
        private float P95(float[] values, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float value = values[i];
                int j = i - 1;
                while (j >= 0 && sorting[j] > value)
                {
                    sorting[j + 1] = sorting[j];
                    j--;
                }

                sorting[j + 1] = value;
            }

            int index = (int)Math.Ceiling(count * Percentile) - 1;
            return sorting[Math.Max(0, Math.Min(count - 1, index))];
        }

        /// <summary>
        /// What is wrong with a ladder, or null: at least one step; each step's render scale from the floor to 1 and never
        /// above the step before; a detail once left out stays out further down; the steering's times positive and its
        /// thresholds in order (room below over budget).
        /// </summary>
        public static string Problem(QualityTier[] tiers, QualitySteering steering)
        {
            if (tiers == null || tiers.Length == 0)
            {
                return "no steps";
            }

            for (int i = 0; i < tiers.Length; i++)
            {
                QualityTier tier = tiers[i];
                if (!(tier.renderScale >= RenderScaleFloor && tier.renderScale <= 1f))
                {
                    return $"step {i}: render scale {tier.renderScale} outside {RenderScaleFloor}..1";
                }

                if (i == 0)
                {
                    continue;
                }

                QualityTier above = tiers[i - 1];
                if (tier.renderScale > above.renderScale || (above.simpleShadows && !tier.simpleShadows)
                    || (above.simpleOutlines && !tier.simpleOutlines) || (above.sparseGround && !tier.sparseGround)
                    || (above.plainCard && !tier.plainCard) || (above.smallPaintings && !tier.smallPaintings))
                {
                    return $"step {i} is better than step {i - 1}";
                }
            }

            if (!(steering.windowSeconds > 0f) || !(steering.settleSeconds >= 0f) || !(steering.downHoldSeconds >= 0f)
                || !(steering.upHoldSeconds > 0f) || !(steering.blindUpHoldSeconds > 0f) || !(steering.failSeconds >= 0f)
                || !(steering.upHoldMaxSeconds >= steering.upHoldSeconds))
            {
                return "steering times must be positive (and the most calm at least the calm)";
            }

            if (!(steering.gpuUpBelowMs > 0f && steering.gpuUpBelowMs < steering.gpuDownAboveMs))
            {
                return "the GPU's room must be below its budget";
            }

            if (!(steering.frameUpBelowMs > 0f && steering.frameUpBelowMs < steering.frameDownAboveMs))
            {
                return "the frame's calm must be below its budget";
            }

            return null;
        }
    }
}
