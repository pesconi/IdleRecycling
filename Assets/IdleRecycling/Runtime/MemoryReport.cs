using System.Globalization;
using System.Text;
using Unity.Profiling;
using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// The gate's memory line (technique T21), in development and measurement builds only: Unity's own view of its memory
    /// (managed heap, graphics, textures, meshes, all of it), logged as <c>[Memory]</c> a few times, so the PSS that
    /// <c>dumpsys meminfo</c> reports can be split into what the game holds and what the system adds (the screen's buffers,
    /// the driver). Nothing is read per frame: one timer, and the counters only when a line is written.
    /// </summary>
    public sealed class MemoryReport : MonoBehaviour
    {
        private static readonly string[] Counters =
        {
            "Total Reserved Memory", "Total Used Memory", "GC Reserved Memory", "GC Used Memory", "Gfx Reserved Memory",
            "Gfx Used Memory", "Texture Memory", "Mesh Memory", "Audio Used Memory", "Texture Count", "Mesh Count",
            "Material Count",
        };

        private static readonly float[] ReportSeconds = { 20f, 45f, 75f };

        private ProfilerRecorder[] recorders;
        private int next;

        private void Start()
        {
            recorders = new ProfilerRecorder[Counters.Length];
            for (int i = 0; i < Counters.Length; i++)
            {
                recorders[i] = ProfilerRecorder.StartNew(ProfilerCategory.Memory, Counters[i]);
            }
        }

        private void Update()
        {
            if (next >= ReportSeconds.Length || Time.realtimeSinceStartup < ReportSeconds[next])
            {
                return;
            }

            next++;
            var line = new StringBuilder("[Memory] t=").Append(Mathf.RoundToInt(Time.realtimeSinceStartup));
            for (int i = 0; i < recorders.Length; i++)
            {
                long value = recorders[i].Valid ? recorders[i].LastValue : -1;
                string name = Counters[i].Replace(" Memory", string.Empty).Replace(" ", string.Empty);
                line.Append(' ').Append(name).Append('=');
                line.Append(Counters[i].EndsWith("Count") || value < 0
                    ? value.ToString(CultureInfo.InvariantCulture)
                    : (value / 1048576.0).ToString("0.0", CultureInfo.InvariantCulture) + "MB");
            }

            line.Append(" screen=").Append(Screen.width).Append('x').Append(Screen.height);
            Debug.Log(line.ToString());
        }

        private void OnDestroy()
        {
            if (recorders == null)
            {
                return;
            }

            for (int i = 0; i < recorders.Length; i++)
            {
                recorders[i].Dispose();
            }
        }
    }
}
