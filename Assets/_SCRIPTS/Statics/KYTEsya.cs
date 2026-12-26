using UnityEngine;

// Sırası değişmez, yeni eşya sona eklenir (sahnedeki ve dükkândaki düğmeler bu sırayı kullanır)
public enum Esya { Bomba, Zaman, Radar }

// Eşya stokları. Anahtar metinleri yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun eşyaları sıfırlanır).
public static class KYTEsya
{
    static readonly string[] ANAHTAR = { "item bomb", "item freeze", "item radar" };
    static readonly int[] FIYAT = { 15, 20, 60 };
    // Stok sınırsız, oyunda kullanım sınırlı: sıralama satın almayla kazanılmasın
    static readonly int[] OYUN_SINIRI = { 10, 5, 1 };
    const int HEDIYE = 1; // herkes birer taneyle başlar, ne işe yaradığını görür

    public static int Adet(Esya e) => PlayerPrefs.GetInt(ANAHTAR[(int)e], HEDIYE);
    public static int Fiyat(Esya e) => FIYAT[(int)e];
    public static int OyunSiniri(Esya e) => OYUN_SINIRI[(int)e];

    public static bool SatinAl(Esya e)
    {
        if (!KYTCoin.Harca(Fiyat(e))) return false;
        Yaz(e, Adet(e) + 1);
        return true;
    }

    public static void Kullan(Esya e) { Yaz(e, Mathf.Max(0, Adet(e) - 1)); }

    static void Yaz(Esya e, int adet)
    {
        PlayerPrefs.SetInt(ANAHTAR[(int)e], adet);
        PlayerPrefs.Save();
    }
}
