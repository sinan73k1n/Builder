using UnityEngine;

// Coin kaydı. Anahtar metni yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun parası sıfırlanır).
public static class KYTCoin
{
    const string TOPLAM = "coin total";

    // Coin sayısı değişince ekrandaki toplamlar kendini yeniler
    public static event System.Action Degisti;

    public static int Toplam => PlayerPrefs.GetInt(TOPLAM, 0);

    public static void Ekle(int adet)
    {
        if (adet <= 0) return;
        Yaz(Toplam + adet);
    }

    public static bool Harca(int adet)
    {
        if (Toplam < adet) return false;
        Yaz(Toplam - adet);
        return true;
    }

    static void Yaz(int v)
    {
        PlayerPrefs.SetInt(TOPLAM, v);
        PlayerPrefs.Save();
        Degisti?.Invoke();
    }

    // Oyun sonu ödülü: her kat 1 coin, yükseldikçe kat başına biraz daha fazlası (10 → 12, 27 → 45, 50 → 112)
    public static int YukseklikOdulu(int yukseklik) => yukseklik + yukseklik * yukseklik / 40;

    // Denge haritası bütün oyun kapalıysa yükseklik ödülü bu kadar artar
    public const int HARITASIZ_YUZDE = 50;
    public static int YukseklikOdulu(int yukseklik, bool haritasiz) => YukseklikOdulu(yukseklik) * (haritasiz ? 100 + HARITASIZ_YUZDE : 100) / 100;

    // Yüzde beliren coinin değeri: yükseldikçe artar
    public static int YuzDegeri(int yukseklik) => 1 + yukseklik / 8;
}
