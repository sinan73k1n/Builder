using System;
using System.Threading.Tasks;
using UnityEngine;

// Sıralamanın oyuna bakan yüzü. Skor önce telefona yazılır, sonra sunucuya gider: internet yoksa birikir, kaybolmaz.
// Sunucu ayarı yoksa (FIREBASE.Var) oyun aynen çalışır, yalnız sıralama düğmesi görünmez.
public static class SIRALAMA
{
    static Task _gonderim;
    static bool _tekrar;
    static string _ulke;

    public static bool Var => FIREBASE.Var;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Basla() { GonderBaslat(); }

    public static void OyunBitti(int yukseklik, int blok)
    {
        if (!Var || blok < 1) return;
        KYTSiralama.OyunBitti(yukseklik, blok, DateTime.UtcNow);
        GonderBaslat();
    }

    static async void GonderBaslat()
    {
        try { await Gonder(); }
        catch (Exception e) { Debug.LogException(e); }
    }

    // Sıralama penceresi de açılırken çağırır: oyuncu son oyununu tabloda görsün.
    // Sürerken çağrılırsa bitince bir tur daha döner.
    public static Task Gonder()
    {
        if (!Var || Application.internetReachability == NetworkReachability.NotReachable) return Task.CompletedTask;
        if (_gonderim != null && !_gonderim.IsCompleted) { _tekrar = true; return _gonderim; }
        return _gonderim = GonderIc();
    }

    static async Task GonderIc()
    {
        do
        {
            _tekrar = false;
            foreach (var tur in DONEM.Hepsi)
                foreach (bool onceki in new[] { true, false })
                {
                    var s = KYTSiralama.Bekleyen(tur, onceki, DateTime.UtcNow);
                    if (s == null) continue;
                    string ad = KYTSiralama.Ad;
                    GONDERIM sonuc = await FIREBASE.SkorGonder(s.Value, ad, Ulke);
                    if (sonuc == GONDERIM.Ulasilamadi) return;
                    if (sonuc == GONDERIM.Tamam) KYTSiralama.Gonderildi(tur, s.Value, ad);
                    else if (onceki) KYTSiralama.OncekiniBirak(tur);
                }
        }
        while (_tekrar);
    }

    // Telefonun bölge ayarındaki ülke (konum kullanılmaz); bilinmiyorsa XX
    public static string Ulke
    {
        get
        {
            if (_ulke != null) return _ulke;
            string u = "";
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var sinif = new AndroidJavaClass("java.util.Locale"))
                using (var yerel = sinif.CallStatic<AndroidJavaObject>("getDefault"))
                    u = yerel.Call<string>("getCountry");
            }
            catch (Exception e) { Debug.LogWarning("Ülke okunamadı: " + e.Message); }
#elif UNITY_EDITOR
            u = "UA";
#endif
            u = (u ?? "").ToUpperInvariant();
            bool gecerli = u.Length == 2 && u[0] >= 'A' && u[0] <= 'Z' && u[1] >= 'A' && u[1] <= 'Z';
            return _ulke = gecerli ? u : "XX";
        }
    }
}
