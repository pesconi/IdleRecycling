using System;
using System.Globalization;
using JungleDegree.StudioKit.Ads;
using JungleDegree.StudioKit.DeviceRun;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// What the game sets once at launch: the frame rate of an idle game (decision T10: 30 fps, the gate's budget), a screen
    /// that does not sleep while the game is open and, in a
    /// development build on Android, the kit's frame timing probe for the device gate (it only exists in those builds).
    /// A development build also takes the gate's render settings from the launch command (<see cref="MsaaArgument"/>,
    /// <see cref="RenderScaleArgument"/>, passed as <c>am start ... -e unity "-irMsaa 2 -irRenderScale 0.85"</c>), so one
    /// install measures several settings; a release build never reads them. The quality itself is steered at run time by
    /// <see cref="AdaptiveQuality"/> on the same object, in every build (decision T16); a render scale given here turns it off.
    /// <para>On a device-farm run (the kit's <see cref="DeviceRunRecorder"/> opened by the farm's launch extras, decision T40) the
    /// ads' SDK stays off and the daily probes (frame timing log, memory, load) are not added: the recorder measures, and a
    /// log line every window would allocate in a frame it counts. It runs first (execution order) so that the ads' own
    /// <c>Start</c> finds the SDK off.</para>
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBoot : MonoBehaviour
    {
        public const int FrameRate = 30;
        public const string MsaaArgument = "-irMsaa";
        public const string RenderScaleArgument = "-irRenderScale";

        [Tooltip("The kit's device-run recorder: a farm run keeps the ads and the daily probes off.")]
        [SerializeField] private DeviceRunRecorder deviceRun;
        [Tooltip("The ads' service, kept off (its SDK never starts) while a farm run is on.")]
        [SerializeField] private RewardedAdService ads;

        private void Awake()
        {
            if (!Application.isEditor)
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = FrameRate;
            }

            // An idle game is watched, not touched: the screen stays on while the game is in front (Android lets it sleep
            // again as soon as the app leaves the foreground).
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
#if (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && UNITY_ANDROID && !UNITY_EDITOR
            ApplyRenderArguments(Environment.GetCommandLineArgs(), GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset);
#endif
        }

        // Start, not Awake: the recorder reads the launch extras in its own Awake.
        private void Start()
        {
            if (deviceRun != null && deviceRun.IsDeviceRun)
            {
                ads.enabled = false;
                Debug.Log("[Boot] device run: ads and daily probes off");
                return;
            }

#if (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && UNITY_ANDROID && !UNITY_EDITOR
            gameObject.AddComponent<JungleDegree.StudioKit.Crowd.DevFrameTimingProbe>();
            gameObject.AddComponent<MemoryReport>();
            int passes = GpuLoad.ReadPasses(Environment.GetCommandLineArgs());
            if (passes > 0)
            {
                gameObject.AddComponent<GpuLoad>().Begin(passes);
            }
#endif
        }

        /// <summary>
        /// Applies the gate's render arguments to <paramref name="pipeline"/>: multisampling 1, 2 or 4 and a render scale
        /// from 0.5 to 1; anything else is ignored. Returns the settings in use, for the log.
        /// </summary>
        public static string ApplyRenderArguments(string[] arguments, UniversalRenderPipelineAsset pipeline)
        {
            if (pipeline == null || arguments == null)
            {
                return "no pipeline";
            }

            for (int i = 0; i < arguments.Length - 1; i++)
            {
                string value = arguments[i + 1];
                if (arguments[i] == MsaaArgument && int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int msaa)
                    && (msaa == 1 || msaa == 2 || msaa == 4))
                {
                    pipeline.msaaSampleCount = msaa;
                }
                else if (arguments[i] == RenderScaleArgument
                    && float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float scale) && scale >= 0.5f && scale <= 1f)
                {
                    pipeline.renderScale = scale;
                }
            }

            string settings = "msaa=" + pipeline.msaaSampleCount + " renderScale=" + pipeline.renderScale.ToString("0.00", CultureInfo.InvariantCulture);
            Debug.Log("[Boot] " + settings);
            return settings;
        }
    }
}
