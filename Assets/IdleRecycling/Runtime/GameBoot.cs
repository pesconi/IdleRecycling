using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// What the game sets once at launch: the frame rate of an idle game (decision T10: 30 fps, the gate's budget) and, in a
    /// development build on Android, the kit's frame timing probe for the device gate (it only exists in those builds).
    /// </summary>
    public sealed class GameBoot : MonoBehaviour
    {
        public const int FrameRate = 30;

        private void Awake()
        {
            if (!Application.isEditor)
            {
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = FrameRate;
            }
#if (DEVELOPMENT_BUILD || RELEASE_MEASUREMENT) && UNITY_ANDROID && !UNITY_EDITOR
            gameObject.AddComponent<JungleDegree.StudioKit.Crowd.DevFrameTimingProbe>();
#endif
        }
    }
}
