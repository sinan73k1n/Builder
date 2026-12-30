using System;
using UnityEngine;

public struct DONEM_SKORU
{
    public string donem;
    public int yukseklik, blok;
}

// Sıralama kaydı. Anahtar metinleri yayına çıktıktan sonra DEĞİŞMEZ.
// Her dönem türü (hafta, ay, yıl) için iki yuva: şimdiki dönem ve dönem değişirken gönderilememiş önceki dönem.
// Yuvada o dönemin en iyi yüksekliği ve en çok küpü durur (ayrı oyunlardan olabilir).
public static class KYTSiralama
{
    const string ON = "ranking ";
    const string AD = "ranking name", AD_DEGISIM = "ranking name changes", AD_SORULDU = "ranking name asked", SART = "ranking terms";
    const string ENGELLI = "ranking blocked";    // "|kimlik|kimlik|"
    const string SIKAYET = "ranking reported";   // "|kimlik:AD|"
    const string OTURUM = "ranking session";     // sunucudaki isimsiz oyuncu kimliğinin yenileme anahtarı
    const string ONCEKI = "previous ";
    public const int AD_UCRETI = 300;

    static readonly string[] ADLAR = { "BRICK", "STONE", "TOWER", "CUBE", "BLOCK", "LAVA", "GOLD", "GALAXY", "ROCKET", "COMET", "SKY", "BUILDER" };

    public static string Ad
    {
        get
        {
            string ad = PlayerPrefs.GetString(AD, "");
            if (ad != "") return ad;
            ad = ADLAR[UnityEngine.Random.Range(0, ADLAR.Length)] + "#" + UnityEngine.Random.Range(1000, 10000);
            PlayerPrefs.SetString(AD, ad);
            return ad;
        }
    }
    // İlk seçim ücretsizdir
    public static bool AdUcretsiz => PlayerPrefs.GetInt(AD_DEGISIM, 0) == 0;
    public static void AdDegistir(string ad)
    {
        PlayerPrefs.SetString(AD, ad);
        PlayerPrefs.SetInt(AD_DEGISIM, PlayerPrefs.GetInt(AD_DEGISIM, 0) + 1);
        PlayerPrefs.Save();
    }
    // Ad penceresi sıralama ilk açıldığında bir kez kendiliğinden açılır
    public static bool AdSorulsun => AdUcretsiz && PlayerPrefs.GetInt(AD_SORULDU, 0) == 0;
    public static void AdSoruldu() { PlayerPrefs.SetInt(AD_SORULDU, 1); }
    public static bool SartKabul { get => PlayerPrefs.GetInt(SART, 0) == 1; set => PlayerPrefs.SetInt(SART, value ? 1 : 0); }
    public static string Oturum { get => PlayerPrefs.GetString(OTURUM, ""); set { PlayerPrefs.SetString(OTURUM, value); PlayerPrefs.Save(); } }

    public static bool Engelli(string id) => PlayerPrefs.GetString(ENGELLI, "|").Contains("|" + id + "|");
    public static void EngelDegistir(string id)
    {
        string liste = PlayerPrefs.GetString(ENGELLI, "|");
        PlayerPrefs.SetString(ENGELLI, Engelli(id) ? liste.Replace("|" + id + "|", "|") : liste + id + "|");
    }
    // Sunucu aynı şikâyeti ikinci kez almaz; oyuncuya "gitmedi" denmesin
    public static bool SikayetEdildi(string id, string ad) => PlayerPrefs.GetString(SIKAYET, "|").Contains("|" + id + ":" + ad + "|");
    public static void SikayetYaz(string id, string ad) { PlayerPrefs.SetString(SIKAYET, PlayerPrefs.GetString(SIKAYET, "|") + id + ":" + ad + "|"); }

    public static void OyunBitti(int yukseklik, int blok, DateTime utc)
    {
        foreach (var tur in DONEM.Hepsi)
        {
            DonemiGuncelle(tur, utc);
            string y = Yuva(tur);
            PlayerPrefs.SetInt(y + "height", Mathf.Max(PlayerPrefs.GetInt(y + "height", 0), yukseklik));
            PlayerPrefs.SetInt(y + "blocks", Mathf.Max(PlayerPrefs.GetInt(y + "blocks", 0), blok));
        }
        PlayerPrefs.Save();
    }

    public static DONEM_SKORU Simdiki(DONEM_TURU tur, DateTime utc)
    {
        DonemiGuncelle(tur, utc);
        return Oku(Yuva(tur));
    }

    // Gönderilmeyi bekleyen skor; yoksa null
    public static DONEM_SKORU? Bekleyen(DONEM_TURU tur, bool onceki, DateTime utc)
    {
        DonemiGuncelle(tur, utc);
        string y = Yuva(tur) + (onceki ? ONCEKI : "");
        return Bekliyor(y) || !onceki && AdBekliyor(y) ? Oku(y) : (DONEM_SKORU?)null;
    }

    // Gönderilen DEĞER yazılır: o sırada biten oyun varsa fark kalır, sonraki turda gider
    public static void Gonderildi(DONEM_TURU tur, DONEM_SKORU s, string ad)
    {
        foreach (string y in new[] { Yuva(tur), Yuva(tur) + ONCEKI })
        {
            if (PlayerPrefs.GetString(y + "period", "") != s.donem) continue;
            PlayerPrefs.SetInt(y + "sent height", s.yukseklik);
            PlayerPrefs.SetInt(y + "sent blocks", s.blok);
            PlayerPrefs.SetString(y + "sent name", ad);
        }
    }

    // Eski dönem artık kabul edilmiyorsa (çok geç kaldı) bırakılır
    public static void OncekiniBirak(DONEM_TURU tur) { PlayerPrefs.DeleteKey(Yuva(tur) + ONCEKI + "period"); }

    // Sunucudaki kimlik kayboldu, yenisi alındı: her şey yeni kimlikle yeniden gitsin
    public static void HepsiYenidenGitsin()
    {
        foreach (var tur in DONEM.Hepsi)
            foreach (string y in new[] { Yuva(tur), Yuva(tur) + ONCEKI })
            {
                PlayerPrefs.DeleteKey(y + "sent height");
                PlayerPrefs.DeleteKey(y + "sent blocks");
            }
    }

    static void DonemiGuncelle(DONEM_TURU tur, DateTime utc)
    {
        string y = Yuva(tur), yeni = DONEM.Anahtar(tur, utc), eski = PlayerPrefs.GetString(y + "period", "");
        if (eski == yeni) return;
        if (eski != "" && Bekliyor(y)) Yaz(y + ONCEKI, Oku(y), PlayerPrefs.GetInt(y + "sent height", 0), PlayerPrefs.GetInt(y + "sent blocks", 0));
        Yaz(y, new DONEM_SKORU { donem = yeni }, 0, 0);
    }

    static string Yuva(DONEM_TURU tur) => ON + (tur == DONEM_TURU.Hafta ? "week " : tur == DONEM_TURU.Ay ? "month " : "year ");

    static bool Bekliyor(string y) => PlayerPrefs.GetString(y + "period", "") != "" && PlayerPrefs.GetInt(y + "blocks", 0) > 0 &&
        (PlayerPrefs.GetInt(y + "height", 0) != PlayerPrefs.GetInt(y + "sent height", 0) || PlayerPrefs.GetInt(y + "blocks", 0) != PlayerPrefs.GetInt(y + "sent blocks", 0));

    // Ad değişti: skor aynı olsa da şimdiki dönemlerin satırı yeni adla yeniden gider
    static bool AdBekliyor(string y) => PlayerPrefs.GetInt(y + "blocks", 0) > 0 && PlayerPrefs.GetString(y + "sent name", "") != Ad;

    static DONEM_SKORU Oku(string y) => new DONEM_SKORU
    {
        donem = PlayerPrefs.GetString(y + "period", ""), yukseklik = PlayerPrefs.GetInt(y + "height", 0), blok = PlayerPrefs.GetInt(y + "blocks", 0)
    };

    static void Yaz(string y, DONEM_SKORU s, int gYukseklik, int gBlok)
    {
        PlayerPrefs.SetString(y + "period", s.donem);
        PlayerPrefs.SetInt(y + "height", s.yukseklik);
        PlayerPrefs.SetInt(y + "blocks", s.blok);
        PlayerPrefs.SetInt(y + "sent height", gYukseklik);
        PlayerPrefs.SetInt(y + "sent blocks", gBlok);
    }
}
