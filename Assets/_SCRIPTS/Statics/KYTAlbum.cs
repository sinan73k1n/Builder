using System.Collections.Generic;
using UnityEngine;

// Keşif albümü: gökyüzünde görülen her şey bir kez keşfedilir, coin verir ve albümde resmi açılır.
// ID ve anahtar metinleri kayda yazılır, yayına çıktıktan sonra DEĞİŞMEZ. Yeni keşif sona eklenir.
public static class KYTAlbum
{
    const string BULUNAN = "album found", GORULEN = "album seen count", ODUL_ALINDI = "album complete";
    public const int COIN_ODULU = 10, BITIRME_ELMASI = 25;

    public static readonly string[] ID = {
        "cloud", "bird", "balloon", "plane", "moon", "rocket", "satellite", "meteor", "star", "ufo", "ship", "planet",
        "asteroid", "red", "storm", "mother", "fleet", "hole" };
    static readonly string[] AD = {
        "CLOUD", "BIRD", "BALLOON", "PLANE", "MOON", "ROCKET", "SATELLITE", "METEOR", "SHOOTING STAR", "UFO", "SPACESHIP", "RINGED PLANET",
        "ASTEROID", "RED PLANET", "SANDSTORM", "MOTHER SHIP", "UFO FLEET", "BLACK HOLE" };
    // Görülmeye başladığı kat: GOKYUZU ve ENGELLER'deki "enAz" ile aynı
    static readonly int[] KAT = { 0, 3, 6, 10, 14, 16, 21, 25, 26, 30, 38, 38, 50, 65, 65, 80, 80, 100 };

    static HashSet<string> _bulunan;

    static HashSet<string> Kume()
    {
        if (_bulunan == null) _bulunan = new HashSet<string>(PlayerPrefs.GetString(BULUNAN, "").Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries));
        return _bulunan;
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Sifirla() { _bulunan = null; }

    public static int Adet => ID.Length;
    public static string Ad(int no) => AD[no];
    public static int Kat(int no) => KAT[no];
    public static bool Acik(int no) => Bulundu(ID[no]);
    public static bool Bulundu(string id) => Kume().Contains(id);
    public static int Sayi { get { int n = 0; for (int i = 0; i < Adet; i++) if (Acik(i)) n++; return n; } }

    // Menüdeki işaret: albüme son bakıştan beri yeni keşif var
    public static bool YeniVar => Sayi > PlayerPrefs.GetInt(GORULEN, 0);
    public static void Goruldu() { PlayerPrefs.SetInt(GORULEN, Sayi); PlayerPrefs.Save(); }

    // İlk kez görüldüyse adını döndürür, yoksa null
    public static string Bul(string id)
    {
        int no = System.Array.IndexOf(ID, id);
        if (no < 0 || !Kume().Add(id)) return null;
        PlayerPrefs.SetString(BULUNAN, string.Join(",", _bulunan));
        PlayerPrefs.Save();
        return AD[no];
    }

    // Hepsi bulununca bir kez true döner ve elması verir
    public static bool Bitti()
    {
        if (Sayi < Adet || PlayerPrefs.GetInt(ODUL_ALINDI, 0) == 1) return false;
        PlayerPrefs.SetInt(ODUL_ALINDI, 1);
        KYTElmas.Ekle(BITIRME_ELMASI);
        return true;
    }
}
