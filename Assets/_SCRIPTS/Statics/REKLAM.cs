using System;
using UnityEngine;

// Ödüllü reklamın TEK kapısı: bütün reklam düğmeleri buraya sorar ve buradan izletir.
// Editörde sahte ekran, deneme sürümünde Google'ın deneme reklamı, yayında gerçek reklam (ADMOB).
public static class REKLAM
{
    // Sahte satın alma yalnız editörde ve deneme (Development) sürümünde çalışır.
    // Google Play'e giden sürümde kapalıdır: kimse bedava ödül alamaz.
    public static bool TestModu => Application.isEditor || Debug.isDebugBuild;

    // false iken oyuncu reklamla ilgili hiçbir düğme görmez
    public static bool Var => Application.isEditor || SATIS.Reklamsiz || ADMOB.Hazir;

    // odul yalnız reklam sonuna kadar izlenince çağrılır. Reklamları kaldıran oyuncu izlemeden alır.
    public static void Izlet(Action odul)
    {
        if (SATIS.Reklamsiz) odul();
        else if (Application.isEditor) TEST_EKRANI.Ac("TEST AD", 2, odul);
        else if (ADMOB.Hazir) ADMOB.Goster(odul);
        else SoundBox.instance.PlayOneShot(NamesOfSound.fail); // düğme görünürken reklam bayatladı
    }
}
