using UnityEngine;

// Coin kaydı. Anahtar metni yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun parası sıfırlanır).
public static class KYTCoin
{
    const string TOPLAM = "coin total";

    public static int Toplam => PlayerPrefs.GetInt(TOPLAM, 0);

    public static void Ekle(int adet)
    {
        if (adet <= 0) return;
        PlayerPrefs.SetInt(TOPLAM, Toplam + adet);
        PlayerPrefs.Save();
    }

    // Oyun sonu ödülü: her kat 1 coin, yükseldikçe kat başına biraz daha fazlası (10 → 12, 27 → 45, 50 → 112)
    public static int YukseklikOdulu(int yukseklik) => yukseklik + yukseklik * yukseklik / 40;

    // Yüzde beliren coinin değeri: yükseldikçe artar
    public static int YuzDegeri(int yukseklik) => 1 + yukseklik / 8;
}
