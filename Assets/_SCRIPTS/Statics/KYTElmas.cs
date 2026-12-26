using UnityEngine;

// Elmas kaydı: az bulunan ikinci para. Anahtar metni yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun elması sıfırlanır).
public static class KYTElmas
{
    const string TOPLAM = "diamond total";
    const int REKOR_ODULU = 3, REKOR_EN_AZ_KAT = 10;

    public static event System.Action Degisti;

    public static int Toplam => PlayerPrefs.GetInt(TOPLAM, 0);

    public static void Ekle(int adet)
    {
        if (adet > 0) Yaz(Toplam + adet);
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

    // Oyun sonu: 20. katta 1, sonraki her 10 katta 1 daha; yükseklik rekoru ayrıca ödüllü
    // (ilk oyunlarda rekor her elde kırılır, bu yüzden 10. kattan aşağısı sayılmaz)
    // Elmas sandığı açılana kadar kazanılmaz
    public static int OyunOdulu(int yukseklik, bool rekor) => !KYTSandik.Acik(SandikOdul.Elmas) ? 0 :
        Mathf.Max(0, yukseklik / 10 - 1) + (rekor && yukseklik >= REKOR_EN_AZ_KAT ? REKOR_ODULU : 0);
}
