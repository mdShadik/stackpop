using UnityEngine;

namespace StackPop
{
    /// <summary>
    /// Native Android haptic feedback wrapper using Android Vibrator / VibrationEffect (API 26+).
    /// Safely no-ops on non-Android platforms or when haptics are disabled in settings.
    /// </summary>
    public static class HapticsManager
    {
        public static void LightPop() => Vibrate(12, 85);
        public static void MediumCollapse() => Vibrate(28, 175);
        public static void HeavyPenalty() => Vibrate(50, 230);

        private static void Vibrate(long milliseconds, int amplitude)
        {
            if (!SaveManager.HapticsEnabled) return;

#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                using (AndroidJavaObject vibrator = currentActivity.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                {
                    if (vibrator == null) return;
                    using (AndroidJavaClass version = new AndroidJavaClass("android.os.Build$VERSION"))
                    {
                        int sdkInt = version.GetStatic<int>("SDK_INT");
                        if (sdkInt >= 26)
                        {
                            using (AndroidJavaClass vibrationEffect = new AndroidJavaClass("android.os.VibrationEffect"))
                            using (AndroidJavaObject effect = vibrationEffect.CallStatic<AndroidJavaObject>("createOneShot", milliseconds, amplitude))
                            {
                                vibrator.Call("vibrate", effect);
                            }
                        }
                        else
                        {
                            vibrator.Call("vibrate", milliseconds);
                        }
                    }
                }
            }
            catch
            {
                // Ignore devices without vibrator permission/hardware
            }
#endif
        }
    }
}
