using UnityEngine;

// Oyun her sahnede 60 kare hedefler; ayar verilmezse Android 30'da çalışır.
// Uygulama açılırken, ilk sahneden önce bir kez kurulur; ayarlardaki GRAPHICS değişince yeniden uygulanır.
public static class AKICILIK
{
    public const int KARE = 60;
    // Project Settings > Quality sırası. FAST: gölge ve kenar yumuşatma yok, 3B görüntü %80 çözünürlükte (yazılar tam)
    const int HIZLI = 0, TAM = 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Baslat()
    {
        Uygula();
        if (Debug.isDebugBuild && !Application.isEditor) KARE_SAYACI.Ac();
    }

    public static void Uygula()
    {
        QualitySettings.SetQualityLevel(KYTAyar.HizliGrafik ? HIZLI : TAM, true);
        // Kalite düzeyi kendi vSync ayarını getirir; açık kalırsa hedef kare hızı yok sayılır
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = KARE;
    }
}
