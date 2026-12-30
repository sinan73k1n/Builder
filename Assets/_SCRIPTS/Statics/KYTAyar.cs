using UnityEngine;

// Sayı olarak kaydedilir → sırası değişmez, yeni seçenek sona eklenir
public enum HaritaGorunumu { Kapali, Cizgi, Zemin }

// Ayar kayıtları. Anahtar metinleri yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun ayarı sıfırlanır).
public static class KYTAyar
{
    const string SES = "setting sound";
    const string MUZIK = "setting music";
    const string TITRESIM = "setting vibration";
    const string HIZLI = "setting fast graphics";
    const string OGRETICI = "tutorial done";
    const string HARITA = "setting balance map";

    public static bool Ses { get => Oku(SES, true); set => Yaz(SES, value); }
    public static bool Muzik { get => Oku(MUZIK, true); set => Yaz(MUZIK, value); }
    public static bool Titresim { get => Oku(TITRESIM, true); set => Yaz(TITRESIM, value); }
    public static bool HizliGrafik { get => Oku(HIZLI, false); set => Yaz(HIZLI, value); }
    public static bool OgreticiBitti { get => Oku(OGRETICI, false); set => Yaz(OGRETICI, value); }
    public static HaritaGorunumu Harita
    {
        get => (HaritaGorunumu)Mathf.Clamp(PlayerPrefs.GetInt(HARITA, (int)HaritaGorunumu.Cizgi), 0, 2);
        set { PlayerPrefs.SetInt(HARITA, (int)value); PlayerPrefs.Save(); }
    }

    static bool Oku(string anahtar, bool varsayilan) => PlayerPrefs.GetInt(anahtar, varsayilan ? 1 : 0) == 1;
    static void Yaz(string anahtar, bool v)
    {
        PlayerPrefs.SetInt(anahtar, v ? 1 : 0);
        PlayerPrefs.Save();
    }
}
