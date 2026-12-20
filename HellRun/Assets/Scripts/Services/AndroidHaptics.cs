using System;
using UnityEngine;

public class AndroidHaptics : IHapticsService, IDisposable
{
#if UNITY_ANDROID && !UNITY_EDITOR
    private AndroidJavaObject vibrator;
    private AndroidJavaClass effects;
    private int sdk;

    public AndroidHaptics()
    {
        try
        {
            using var version = new AndroidJavaClass("android.os.Build$VERSION");
            sdk = version.GetStatic<int>("SDK_INT");
            vibrator = UnityEngine.Android.AndroidApplication.currentActivity
                .Call<AndroidJavaObject>("getSystemService", "vibrator");
            effects = new AndroidJavaClass("android.os.VibrationEffect");
        }
        catch (AndroidJavaException e)
        {
            Debug.LogWarning($"Haptics unavailable: {e.Message}");
            Dispose();
        }
    }
#endif

    public void Play(Haptic kind)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (!Services.Settings.VibrationOn || vibrator == null || !vibrator.Call<bool>("hasVibrator")) return;
        try
        {
            using var effect = CreateEffect(kind);
            vibrator.Call("vibrate", effect);
        }
        catch (AndroidJavaException e)
        {
            Debug.LogWarning($"Haptic unavailable: {e.Message}");
        }
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private AndroidJavaObject CreateEffect(Haptic kind)
    {
        if (sdk >= 29)
        {
            string name = kind == Haptic.Upgrade ? "EFFECT_HEAVY_CLICK"
                : kind == Haptic.Unlock ? "EFFECT_DOUBLE_CLICK" : "EFFECT_CLICK";
            return effects.CallStatic<AndroidJavaObject>("createPredefined", effects.GetStatic<int>(name));
        }
        // The LG Q7 uses older Android; VibrationEffect itself is available from API 26.
        if (kind == Haptic.Unlock)
            return effects.CallStatic<AndroidJavaObject>("createWaveform", new long[] { 0, 20, 40, 20 }, -1);
        return effects.CallStatic<AndroidJavaObject>("createOneShot", kind == Haptic.Upgrade ? 45L : 15L, -1);
    }
#endif

    public void Dispose()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        vibrator?.Dispose();
        effects?.Dispose();
        vibrator = null;
        effects = null;
#endif
    }
}
