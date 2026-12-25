using UnityEngine;

// Kısa dokunuş titreşimi. Android'in kendi "dokunma geri bildirimi" kullanılır:
// ek izin istemez, telefonun titreşim ayarı kapalıysa titremez.
public static class STTitresim
{
    const int YERLESME = 1; // HapticFeedbackConstants.VIRTUAL_KEY
    const int YIKILIS = 0;  // HapticFeedbackConstants.LONG_PRESS

    public static void Yerlesme() { Titret(YERLESME); }
    public static void Yikilis() { Titret(YIKILIS); }

    static void Titret(int tur)
    {
        if (!KYTAyar.Titresim) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            activity.Call("runOnUiThread", new AndroidJavaRunnable(() =>
            {
                using (var window = activity.Call<AndroidJavaObject>("getWindow"))
                using (var view = window.Call<AndroidJavaObject>("getDecorView"))
                    view.Call<bool>("performHapticFeedback", tur);
                activity.Dispose();
                player.Dispose();
            }));
        }
        catch (System.Exception e) { Debug.LogWarning("Titreşim çalışmadı: " + e.Message); }
#endif
    }
}
