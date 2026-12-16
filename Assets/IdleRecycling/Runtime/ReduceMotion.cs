using UnityEngine;

namespace JungleDegree.IdleRecycling
{
    /// <summary>
    /// Reduce motion (P12, IR.26): on when the phone's animations are turned off (Android's "remove animations", the animator
    /// duration scale at 0). Read once, when the home panel opens; the decorative motion (breathing, floating leaves, pulses,
    /// the camera's ease) then stops and a press only shows its state. The state of a press itself (scale, drop) stays, as it
    /// is the answer to the touch. An in-game switch comes with the settings screen (IR.27), which needs a save key.
    /// </summary>
    public static class ReduceMotion
    {
        /// <summary>Set by tests and captures; otherwise read from the phone by <see cref="Refresh"/>.</summary>
        public static bool Forced;

        public static bool Active { get; private set; }

        /// <summary>Reads the phone's setting (a few calls into Android; never per frame).</summary>
        public static void Refresh()
        {
            Active = Forced || FromPhone();
        }

        private static bool FromPhone()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
                using (AndroidJavaObject resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
                using (var settings = new AndroidJavaClass("android.provider.Settings$Global"))
                {
                    return settings.CallStatic<float>("getFloat", resolver, "animator_duration_scale", 1f) <= 0f;
                }
            }
            catch (System.Exception)
            {
                return false;
            }
#else
            return false;
#endif
        }
    }
}
