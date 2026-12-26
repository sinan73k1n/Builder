using UnityEngine;

// Süre yükseltmesi: her seviye bütün blokların süresini biraz uzatır.
// Tavanı var: sıralamada satın alan değil iyi oynayan öne geçsin.
// Anahtar metni yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun aldığı seviye sıfırlanır).
public static class KYTSure
{
    const string SEVIYE = "time level";
    const float SEVIYE_BASI = 0.2f;
    static readonly int[] FIYAT = { 100, 200, 400, 800, 1600 };

    public static int Seviye => Mathf.Clamp(PlayerPrefs.GetInt(SEVIYE, 0), 0, FIYAT.Length);
    public static int EnCok => FIYAT.Length;
    public static bool Bitti => Seviye >= FIYAT.Length;
    public static int Fiyat => Bitti ? 0 : FIYAT[Seviye];
    public static float EkSaniye => Seviye * SEVIYE_BASI;

    public static bool SatinAl()
    {
        if (Bitti || !KYTCoin.Harca(Fiyat)) return false;
        PlayerPrefs.SetInt(SEVIYE, Seviye + 1);
        PlayerPrefs.Save();
        return true;
    }
}
