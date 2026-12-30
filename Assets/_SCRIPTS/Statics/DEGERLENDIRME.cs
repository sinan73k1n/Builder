using System;
using UnityEngine;

// Google Play'in kendi yıldız penceresi. Yalnız mutlu anda (yükseklik rekoru) ve seyrek istenir.
// Pencerenin gerçekten çıkıp çıkmayacağına Google karar verir ve söylemez; oyuncuya önden soru sorulmaz (Google yasaklıyor).
// Anahtar metinleri yayına çıktıktan sonra DEĞİŞMEZ.
public static class DEGERLENDIRME
{
    const string OYUN = "games finished", GUN = "review asked day";
    const int EN_AZ_OYUN = 6, EN_AZ_KAT = 12, ARA_GUN = 45;

    public static void OyunBitti() { PlayerPrefs.SetInt(OYUN, PlayerPrefs.GetInt(OYUN, 0) + 1); }

    public static bool Zamani(int yukseklik, bool rekor) => rekor && yukseklik >= EN_AZ_KAT &&
        PlayerPrefs.GetInt(OYUN, 0) >= EN_AZ_OYUN && (!PlayerPrefs.HasKey(GUN) || KYTGunluk.Bugun - PlayerPrefs.GetInt(GUN) >= ARA_GUN);

    public static void Iste()
    {
        PlayerPrefs.SetInt(GUN, KYTGunluk.Bugun);
        PlayerPrefs.Save();
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            var fabrika = new AndroidJavaClass("com.google.android.play.core.review.ReviewManagerFactory");
            var yonetici = fabrika.CallStatic<AndroidJavaObject>("create", activity);
            yonetici.Call<AndroidJavaObject>("requestReviewFlow").Call<AndroidJavaObject>("addOnCompleteListener", new Dinleyici(is_ =>
            {
                if (!is_.Call<bool>("isSuccessful")) { Yaz("pencere bilgisi gelmedi"); return; }
                var bilgi = is_.Call<AndroidJavaObject>("getResult");
                yonetici.Call<AndroidJavaObject>("launchReviewFlow", activity, bilgi).Call<AndroidJavaObject>("addOnCompleteListener", new Dinleyici(_ => Yaz("akış bitti")));
            }));
        }
        catch (Exception e) { Debug.LogWarning("Değerlendirme istenemedi: " + e.Message); }
#else
        Yaz("istendi (editörde pencere yok)");
#endif
    }

    static void Yaz(string s) { if (Debug.isDebugBuild) Debug.Log("DEGERLENDIRME " + s); }

#if UNITY_ANDROID && !UNITY_EDITOR
    class Dinleyici : AndroidJavaProxy
    {
        readonly Action<AndroidJavaObject> _is;
        public Dinleyici(Action<AndroidJavaObject> is_) : base("com.google.android.gms.tasks.OnCompleteListener") { _is = is_; }
        // Adını Google belirler
        void onComplete(AndroidJavaObject gorev)
        {
            try { _is(gorev); }
            catch (Exception e) { Debug.LogWarning("Değerlendirme: " + e.Message); }
        }
    }
#endif
}
