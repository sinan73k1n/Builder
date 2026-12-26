using UnityEngine;

// Uzay bölgeleri: 50. kattan sonra her birinin kendi gökyüzü ve engeli var. İlk girişte bir kez elmas verilir.
// Kayıtta yalnız kaç bölge bulunduğu durur → sıra yayına çıktıktan sonra DEĞİŞMEZ, yeni bölge sona eklenir.
public static class KYTBolge
{
    const string BULUNAN = "zones found";
    static readonly int[] KAT = { 50, 65, 80, 100 };
    static readonly string[] AD = { "ASTEROID BELT", "RED PLANET", "ALIEN SPACE", "BLACK HOLE" };
    public const int ELMAS = 3;

    public static int Adet => KAT.Length;
    public static int Kat(int no) => KAT[no];
    public static string Ad(int no) => AD[no];
    public static int Bulunan => Mathf.Clamp(PlayerPrefs.GetInt(BULUNAN, 0), 0, Adet);
    public static bool HepsiBulundu => Bulunan >= Adet;
    // Henüz görülmemiş ilk bölgenin katı: oyuncu yalnız yerini bilir, ne olduğunu bilmez
    public static int SiradakiKat => HepsiBulundu ? int.MaxValue : KAT[Bulunan];

    // İlk kez girildiyse elması verir
    public static bool Gir(int no)
    {
        if (no < Bulunan) return false;
        PlayerPrefs.SetInt(BULUNAN, no + 1);
        KYTElmas.Ekle(ELMAS);
        return true;
    }
}
