using System;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The full-clock measurement of the gate (technique T21), in development and measurement builds only: with
    /// <see cref="Argument"/> N on the launch command the scene's camera draws the scene N − 1 more times each frame into a
    /// texture off the screen, at the size and multisampling of the step in use, and the frame rate cap is lifted, so the
    /// GPU stays busy and its clock goes up; the GPU's time divided by N is then the cost of one frame at that clock. N = 1
    /// only lifts the cap. A release build never reads it. Once, a few seconds in, the texture is written to
    /// <c>files/gpuload.png</c> to show that the extra passes draw the same scene.
    /// </summary>
    public sealed class GpuLoad : MonoBehaviour
    {
        public const string Argument = "-irGpuLoad";
        public const int MaxPasses = 32;

        /// <summary>The frame rate asked for while the load runs: the display's top rate (the system may give less).</summary>
        public const int UncappedFrameRate = 120;

        private const int ShotFrame = 300;

        /// <summary>
        /// The passes asked for by <paramref name="arguments"/>: the whole number after <see cref="Argument"/>, from 1 to
        /// <see cref="MaxPasses"/>; 0 when it is absent or the value is not one of those.
        /// </summary>
        public static int ReadPasses(string[] arguments)
        {
            if (arguments == null)
            {
                return 0;
            }

            for (int i = 0; i < arguments.Length - 1; i++)
            {
                if (arguments[i] == Argument
                    && int.TryParse(arguments[i + 1], NumberStyles.None, CultureInfo.InvariantCulture, out int passes)
                    && passes >= 1 && passes <= MaxPasses)
                {
                    return passes;
                }
            }

            return 0;
        }

#if (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && !UNITY_EDITOR
        private Camera view;
        private UniversalRenderPipelineAsset pipeline;
        private UniversalRenderPipeline.SingleCameraRequest request;
        private RenderTexture target;
        private int extraPasses;
        private int frames;

        /// <summary>Starts the load: <paramref name="passes"/> draws of the scene per frame in all.</summary>
        public void Begin(int passes)
        {
            extraPasses = passes - 1;
            Application.targetFrameRate = UncappedFrameRate;
            pipeline = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            PortraitFraming framing = FindAnyObjectByType<PortraitFraming>();
            view = framing != null ? framing.GetComponent<Camera>() : null;
            request = new UniversalRenderPipeline.SingleCameraRequest();
            Debug.Log("[GpuLoad] passes=" + passes + " camera=" + (view != null ? view.name : "none")
                + " targetFrameRate=" + Application.targetFrameRate);
        }

        private void LateUpdate()
        {
            if (extraPasses <= 0 || view == null || pipeline == null)
            {
                return;
            }

            int width = Mathf.Max(1, (int)(Screen.width * pipeline.renderScale));
            int height = Mathf.Max(1, (int)(Screen.height * pipeline.renderScale));
            if (target == null || target.width != width || target.height != height || target.antiAliasing != pipeline.msaaSampleCount)
            {
                if (target != null)
                {
                    target.Release();
                }

                // A changed step changes the size: measurement only, so one new texture then is fine.
                target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32)
                {
                    antiAliasing = pipeline.msaaSampleCount,
                    name = "GpuLoad",
                };
                target.Create();
                request.destination = target;
                Debug.Log("[GpuLoad] target " + width + "x" + height + " msaa=" + target.antiAliasing);
            }

            for (int i = 0; i < extraPasses; i++)
            {
                RenderPipeline.SubmitRenderRequest(view, request);
            }

            if (++frames == ShotFrame)
            {
                WriteShot();
            }
        }

        private void WriteShot()
        {
            RenderTexture active = RenderTexture.active;
            var copy = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            RenderTexture.active = target;
            copy.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            RenderTexture.active = active;
            string path = Path.Combine(Application.persistentDataPath, "gpuload.png");
            File.WriteAllBytes(path, copy.EncodeToPNG());
            Destroy(copy);
            Debug.Log("[GpuLoad] shot " + path);
        }

        private void OnDestroy()
        {
            if (target != null)
            {
                target.Release();
            }
        }
#endif
    }
}
