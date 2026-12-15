using System;
using System.Globalization;
using JungleDegree.StudioKit.DeviceRun;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The adaptive quality (decision D8, technique T16): each frame it hands the frame's time and the GPU's (from
    /// <see cref="FrameTimingManager"/>, "Frame Timing Stats" on in every build) to a <see cref="QualityLadder"/> and, when
    /// the step changes, applies it: the pipeline's render scale, and the details the lower steps leave out (the scenery's
    /// ink and projected shadows, listed here, and the ink of the pieces drawn in batches, <see cref="StageDetail"/>).
    /// Runs in every player build, the store's included; in the Editor it stays off (the pipeline asset would keep the
    /// change). Nothing is allocated per frame.
    /// <para>Development and measurement builds read <see cref="QualityArgument"/> from the launch command
    /// (<c>-e unity "-irQuality min"</c>: <c>max</c>, <c>min</c>, <c>auto</c> or a step's number) to hold one step for the
    /// gate; anything else is ignored. A render scale given by <see cref="GameBoot.RenderScaleArgument"/> turns it off.</para>
    /// </summary>
    public sealed class AdaptiveQuality : MonoBehaviour
    {
        public const string QualityArgument = "-irQuality";

        /// <summary><see cref="ReadPin"/>'s answer for "decide by itself".</summary>
        public const int Auto = -1;

        /// <summary><see cref="ReadPin"/>'s answer when a render scale was given by hand: the ladder stays off.</summary>
        public const int Manual = -2;

        private const string LogPrefix = "[Quality] ";

        [SerializeField] private QualityTier[] tiers;
        [SerializeField] private QualitySteering steering;
        [Tooltip("The scenery's ink: off on the steps with simple outlines.")]
        [SerializeField] private Renderer[] detailOutlines;
        [Tooltip("The scenery's projected shadows: off on the steps with simple shadows.")]
        [SerializeField] private Renderer[] detailShadows;
        [Tooltip("The HUD's veils (the park card's): off on the steps with a plain card.")]
        [SerializeField] private Behaviour[] detailVeils;
        [Tooltip("Measurement builds: seconds between status lines in the log (0: only the changes).")]
        [SerializeField] private float statusSeconds = 30f;
        [Tooltip("The kit's device-run recorder: on a farm run it takes the frame timings itself and the status line stays off.")]
        [SerializeField] private DeviceRunRecorder deviceRun;

        private readonly FrameTiming[] latest = new FrameTiming[1];
        private QualityLadder ladder;
        private UniversalRenderPipelineAsset pipeline;
        private ulong lastFrameStart;
        private bool capture = true;
        private bool timings;
        private float statusLeft;
        private bool farmRun;
        private bool farmReported;
        private int changes;

        public QualityLadder Ladder => ladder;
        public QualityTier[] Tiers => tiers;
        public QualitySteering Steering => steering;
        public Renderer[] DetailOutlines => detailOutlines;
        public Renderer[] DetailShadows => detailShadows;
        public Behaviour[] DetailVeils => detailVeils;

        private void Awake()
        {
            if (Application.isEditor)
            {
                enabled = false;
                return;
            }

            pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            string problem = QualityLadder.Problem(tiers, steering);
            if (pipeline == null || problem != null)
            {
                Debug.LogWarning(LogPrefix + "off: " + (problem ?? "no URP pipeline"));
                enabled = false;
                return;
            }

            ladder = new QualityLadder(tiers, steering);
            timings = FrameTimingManager.IsFeatureEnabled();
            statusLeft = statusSeconds;
#if (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && !UNITY_EDITOR
            int pin = ReadPin(Environment.GetCommandLineArgs(), ladder.TierCount);
            if (pin == Manual)
            {
                Debug.Log(LogPrefix + "off: render scale set by hand");
                enabled = false;
                return;
            }

            if (pin != Auto)
            {
                ladder.Pin(pin);
            }
#endif
            Apply();
        }

        private void Start()
        {
            // The kit's development probe captures the timings in its own Update: this reads its capture instead of taking
            // another one (two captures in a frame could leave the second with nothing).
#if (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && UNITY_ANDROID && !UNITY_EDITOR
            capture = GetComponent<JungleDegree.StudioKit.Crowd.DevFrameTimingProbe>() == null;
#endif
            // The recorder captures in its own Update and this reads what it captured; the status line would allocate in a frame
            // the run counts (a tier change still logs, once).
            farmRun = deviceRun != null && deviceRun.IsDeviceRun;
            if (farmRun)
            {
                capture = false;
                statusSeconds = 0f;
            }
        }

        private void LateUpdate()
        {
            float gpuMs = 0f;
            if (timings)
            {
                if (capture)
                {
                    FrameTimingManager.CaptureFrameTimings();
                }

                if (FrameTimingManager.GetLatestTimings(1, latest) > 0 && latest[0].frameStartTimestamp != lastFrameStart)
                {
                    lastFrameStart = latest[0].frameStartTimestamp;
                    gpuMs = (float)latest[0].gpuFrameTime;
                }
            }

            float frameMs = Time.unscaledDeltaTime * 1000f;
            if (ladder.Sample(frameMs, gpuMs))
            {
                Apply();
            }

            ReportStatus(frameMs);
            if (farmRun && !farmReported && !deviceRun.IsDeviceRun)
            {
                farmReported = true;
                Debug.Log(LogPrefix + "farm run over, " + changes + " steps changed: " + Describe());
            }
        }

        private void OnDestroy()
        {
            StageDetail.SimpleOutlines = false;
            StageDetail.SimpleShadows = false;
            StageDetail.SparseGround = false;
            StageDetail.SmallPaintings = false;
        }

        private void Apply()
        {
            QualityTier tier = ladder.Current;
            pipeline.renderScale = tier.renderScale;
            SetEnabled(detailOutlines, !tier.simpleOutlines);
            SetEnabled(detailShadows, !tier.simpleShadows);
            SetEnabled(detailVeils, !tier.plainCard);
            StageDetail.SimpleOutlines = tier.simpleOutlines;
            StageDetail.SimpleShadows = tier.simpleShadows;
            StageDetail.SparseGround = tier.sparseGround;
            StageDetail.SmallPaintings = tier.smallPaintings;
            changes++;
            if (!farmRun || deviceRun.SessionSeconds < deviceRun.Settings.WarmupSeconds)
            {
                Debug.Log(LogPrefix + Describe()); // a farm run counts frames that allocate: after its warm-up the step is reported at the end
            }
        }

        private static void SetEnabled(Behaviour[] behaviours, bool on)
        {
            if (behaviours == null)
            {
                return;
            }

            foreach (Behaviour behaviour in behaviours)
            {
                if (behaviour != null)
                {
                    behaviour.enabled = on;
                }
            }
        }

        private static void SetEnabled(Renderer[] renderers, bool on)
        {
            if (renderers == null)
            {
                return;
            }

            foreach (Renderer renderer in renderers)
            {
                if (renderer != null)
                {
                    renderer.enabled = on;
                }
            }
        }

        [System.Diagnostics.Conditional("DEVELOPMENT_BUILD"), System.Diagnostics.Conditional("RELEASE_MEASUREMENT")]
        private void ReportStatus(float frameMs)
        {
            if (statusSeconds <= 0f)
            {
                return;
            }

            statusLeft -= frameMs * 0.001f;
            if (statusLeft > 0f)
            {
                return;
            }

            statusLeft = statusSeconds;
            Debug.Log(LogPrefix + "status " + Describe());
        }

        private string Describe()
        {
            QualityTier tier = ladder.Current;
            return string.Format(CultureInfo.InvariantCulture,
                "t={0:0} tier={1}/{2}{3} scale={4:0.00} shadows={5} outlines={6} ground={11} card={12} paintings={13} signal={7} gpu p95={8:0.0} frame p95={9:0.0} upHold={10:0}",
                Time.realtimeSinceStartup, ladder.Tier, ladder.LowestTier, ladder.Pinned ? " pinned" : string.Empty, tier.renderScale,
                tier.simpleShadows ? "simple" : "full", tier.simpleOutlines ? "simple" : "full",
                !timings ? "frame (no timing stats)" : ladder.GpuSignal ? "gpu" : "frame", ladder.LastGpuP95, ladder.LastFrameP95,
                ladder.UpHoldSeconds, tier.sparseGround ? "sparse" : "full", tier.plainCard ? "plain" : "veiled", tier.smallPaintings ? "small" : "full");
        }

        /// <summary>
        /// The step <see cref="QualityArgument"/> holds: <c>max</c> (0), <c>min</c> (the last), a step's number within
        /// <paramref name="tierCount"/>, or <see cref="Auto"/> (<c>auto</c>, missing or not valid). <see cref="Manual"/> when
        /// <see cref="GameBoot.RenderScaleArgument"/> is present.
        /// </summary>
        public static int ReadPin(string[] arguments, int tierCount)
        {
            if (arguments == null || tierCount <= 0)
            {
                return Auto;
            }

            int pin = Auto;
            for (int i = 0; i < arguments.Length; i++)
            {
                if (arguments[i] == GameBoot.RenderScaleArgument)
                {
                    return Manual;
                }

                if (arguments[i] != QualityArgument || i + 1 >= arguments.Length)
                {
                    continue;
                }

                string value = arguments[i + 1];
                if (value == "max")
                {
                    pin = 0;
                }
                else if (value == "min")
                {
                    pin = tierCount - 1;
                }
                else if (value == "auto")
                {
                    pin = Auto;
                }
                else if (int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int tier) && tier < tierCount)
                {
                    pin = tier;
                }
            }

            return pin;
        }
    }

    /// <summary>
    /// The details the adaptive quality's lower steps leave out of the pieces drawn in batches (decision T16): read by
    /// <see cref="InstancedBatches.Draw"/> and <see cref="TerrainRevival.Frame"/>, set only by <see cref="AdaptiveQuality"/>.
    /// </summary>
    public static class StageDetail
    {
        /// <summary>The small pieces' ink is not drawn (the pieces themselves and their contact shadows are).</summary>
        public static bool SimpleOutlines { get; set; }

        /// <summary>The revived lot's pieces cast no projected shadow (IR.4b; the scenery's shadow sheet goes on the same step).</summary>
        public static bool SimpleShadows { get; set; }

        /// <summary>The revived lot's grass tufts and flower beds are not drawn (IR.4b, the last step: the density step).</summary>
        public static bool SparseGround { get; set; }

        /// <summary>The paintings (album, background behind the stage) are loaded at half size: the weak steps keep less in memory (T53).</summary>
        public static bool SmallPaintings { get; set; }
    }
}
