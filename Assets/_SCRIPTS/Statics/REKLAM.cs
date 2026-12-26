using System;
using UnityEngine;

// Ödüllü reklamın TEK kapısı: bütün reklam düğmeleri buraya sorar ve buradan izletir.
// Reklam paketi eklenince yalnız işaretli iki yer değişir, düğmelere dokunulmaz.
public static class REKLAM
{
    // Sahte reklam ve sahte satın alma yalnız editörde ve deneme (Development) sürümünde çalışır.
    // Google Play'e giden sürümde kapalıdır: kimse bedava ödül alamaz.
    public static bool TestModu => Application.isEditor || Debug.isDebugBuild;

    // false iken oyuncu reklamla ilgili hiçbir düğme görmez
    public static bool Var => TestModu; // BAĞLANACAK: || paketin "reklam hazır" cevabı

    // odul yalnız reklam sonuna kadar izlenince çağrılır. Reklamları kaldıran oyuncu izlemeden alır.
    public static void Izlet(Action odul)
    {
        if (!Var) return;
        if (SATIS.Reklamsiz) odul();
        else if (TestModu) TEST_EKRANI.Ac("TEST AD", 2, odul);
        // BAĞLANACAK: else paketin reklamını göster, ödül onayında odul()
    }
}
