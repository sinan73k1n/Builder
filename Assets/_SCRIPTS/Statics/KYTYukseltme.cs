using UnityEngine;

public enum Yukseltme { Coin, RenkliCoin, Yavas, Elmas, Sure, Miknatis, Saglam, Baslangic }

// Dükkândaki kalıcı yükseltmeler. Hepsi aynı düzende: seviye kaydı, seviye başına fiyat, etki.
// Anahtar metinleri yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun aldığı seviyeler sıfırlanır).
public static class KYTYukseltme
{
    // Yukseltme sırasıyla
    static readonly string[] ANAHTAR = { "upgrade coin rate", "upgrade color coin", "upgrade slow cube", "upgrade diamond find", "time level",
        "upgrade magnet", "upgrade strong cube", "upgrade head start" };
    // Eksi fiyat = elmas
    static readonly int[][] FIYAT =
    {
        new[] { 50, 100, 175, 300, 500, 800, 1200, 1800 },
        new[] { 300, 800, -15, -40 },
        new[] { 100, 200, 350, -5, 500, 800, 1200, -15, -25, -40 },
        new[] { 400, 800, 1500, 2500, 4000 },
        new[] { 100, 200, 400, 800, 1600 },
        new[] { 300, 600, 1200, -10, -20 },
        new[] { 250, 500, 1000, -10, -25 },
        new[] { 400, 800, -10, -20, -35 }
    };

    static readonly int[] CARPAN = { 3, 5, 10, 25 };
    static readonly string[] RENK = { "GREEN", "BLUE", "PURPLE", "RED" };
    static readonly float[] RENK_SANSI = { 0.08f, 0.04f, 0.02f, 0.008f };
    static readonly float[] ELMAS_SANSI = { 0, 0.01f, 0.015f, 0.02f, 0.03f, 0.04f };

    public static int EnCok(Yukseltme y) => FIYAT[(int)y].Length;
    public static int Seviye(Yukseltme y) => Mathf.Clamp(PlayerPrefs.GetInt(ANAHTAR[(int)y], 0), 0, EnCok(y));
    public static bool Bitti(Yukseltme y) => Seviye(y) >= EnCok(y);
    public static bool ElmasIster(Yukseltme y, int seviye) => FIYAT[(int)y][seviye] < 0;
    public static bool ElmasIster(Yukseltme y) => !Bitti(y) && ElmasIster(y, Seviye(y));
    public static int Fiyat(Yukseltme y) => Bitti(y) ? 0 : Mathf.Abs(FIYAT[(int)y][Seviye(y)]);

    // Üst seviyeler parayla değil yükselerek açılır: büyük paket alan her şeyi bir anda bitirmesin.
    // Alınmış seviye geri alınmaz; yalnız sıradakini almak için rekor gerekir.
    static readonly int[] KAT_SEVIYE = { 3, 5, 7 }, KAT = { 30, 40, 50 };
    // Sıradaki seviye için gereken rekor; 0 = şart yok
    public static int GerekenKat(Yukseltme y)
    {
        int kat = 0;
        for (int i = 0; i < KAT.Length; i++) if (!Bitti(y) && Seviye(y) >= KAT_SEVIYE[i]) kat = KAT[i];
        return kat;
    }
    public static bool KatYeter(Yukseltme y) => KYTGameFree.GetBestHeight() >= GerekenKat(y);
    // Rekor böyle yükselince yeni seviyeler satışa açıldı mı
    public static bool SeviyeAcildi(int eskiRekor, int yeniRekor) => System.Array.Exists(KAT, k => eskiRekor < k && yeniRekor >= k);

    public static bool Yeter(Yukseltme y) => !Bitti(y) && KatYeter(y) && (ElmasIster(y) ? KYTElmas.Toplam : KYTCoin.Toplam) >= Fiyat(y);

    // Coin yükseltmesi baştan açık; diğerleri konusuna yakın sandıkla açılır
    public static bool Acik(Yukseltme y) => y == Yukseltme.Coin || KYTSandik.Acik(Sandik(y));
    public static int AcilisKati(Yukseltme y) => KYTSandik.Kat(Sandik(y));
    static SandikOdul Sandik(Yukseltme y)
    {
        switch (y)
        {
            case Yukseltme.RenkliCoin: return SandikOdul.Blok;
            case Yukseltme.Yavas: return SandikOdul.Zaman;
            case Yukseltme.Elmas: return SandikOdul.Elmas;
            case Yukseltme.Miknatis:
            case Yukseltme.Saglam: return SandikOdul.Radar;
            case Yukseltme.Baslangic: return SandikOdul.Toprak;
            default: return SandikOdul.Sure;
        }
    }

    public static bool SatinAl(Yukseltme y)
    {
        if (Bitti(y) || !Acik(y) || !KatYeter(y) || !(ElmasIster(y) ? KYTElmas.Harca(Fiyat(y)) : KYTCoin.Harca(Fiyat(y)))) return false;
        PlayerPrefs.SetInt(ANAHTAR[(int)y], Seviye(y) + 1);
        PlayerPrefs.Save();
        return true;
    }

    // ETKİLER

    // İki coin arasında ortalama blok: 10'dan 3'e iner
    static float CoinOrtalama => Mathf.Lerp(10, 3, (float)Seviye(Yukseltme.Coin) / EnCok(Yukseltme.Coin));
    public static int CoinAraligi() => Mathf.RoundToInt(CoinOrtalama * Random.Range(0.7f, 1.3f));

    // Çıkacak coinin rengi: -1 = sarı. En değerlisinden başlayarak yoklanır.
    public static int CoinRengi()
    {
        for (int i = Seviye(Yukseltme.RenkliCoin) - 1; i >= 0; i--)
            if (Random.value < RENK_SANSI[i]) return i;
        return -1;
    }
    public static int RenkCarpani(int renk) => renk < 0 ? 1 : CARPAN[renk];

    public static bool ElmasCikti() => Random.value < ELMAS_SANSI[Seviye(Yukseltme.Elmas)];

    // Yükseldikçe gelen hızlanmanın ne kadarı geri alınır: en çok yarısı. Başlangıç hızı değişmez.
    public static float Yavaslatma => Seviye(Yukseltme.Yavas) * 0.05f;

    public static float EkSaniye => Seviye(Yukseltme.Sure) * 0.2f;

    // Yanındaki yüze konan küpün coini yine de alma ihtimali
    public static bool MiknatisCekti() => Random.value < Seviye(Yukseltme.Miknatis) * 0.1f;

    // Çarpan tehdit "adet" küp götürecekti: her küp ayrı ayrı tutunabilir
    public static int KopanKup(int adet)
    {
        int kopan = 0;
        for (int i = 0; i < adet; i++)
            if (Random.value >= Seviye(Yukseltme.Saglam) * 0.1f) kopan++;
        return kopan;
    }

    // Oyunun hazır başladığı kat; 0 = tek küple
    public static int BaslangicKati => Seviye(Yukseltme.Baslangic);

    // Dükkân satırındaki ikinci satır: şu anki durum, sayıyla
    public static string Durum(Yukseltme y)
    {
        int s = Seviye(y);
        var c = System.Globalization.CultureInfo.InvariantCulture;
        switch (y)
        {
            case Yukseltme.Coin: return "NOW: 1 IN " + CoinOrtalama.ToString("0.#", c) + " BLOCKS";
            case Yukseltme.RenkliCoin: return Bitti(y) ? "ALL COLORS ACTIVE" : "NEXT: " + RENK[s] + " x" + CARPAN[s];
            case Yukseltme.Yavas: return "NOW: SPEED-UP -" + s * 5 + "%";
            case Yukseltme.Elmas: return s == 0 ? "NOW: NEVER" : "NOW: " + (ELMAS_SANSI[s] * 100).ToString("0.#", c) + "% PER COIN";
            case Yukseltme.Miknatis: return "NOW: " + s * 10 + "% CHANCE";
            case Yukseltme.Saglam: return "NOW: " + s * 10 + "% CHANCE";
            case Yukseltme.Baslangic: return s == 0 ? "NOW: ONE CUBE" : "NOW: HEIGHT " + s;
            default: return "NOW: +" + EkSaniye.ToString("0.0", c) + " SEC";
        }
    }
}
