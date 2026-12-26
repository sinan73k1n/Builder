using UnityEngine;

// İlk üçü Esya ile aynı sırada (eşyanın kilidi aynı numaralı ödüldür). Hangi katta çıkacağını KYTSandik.SIRA belirler.
public enum SandikOdul { Bomba, Zaman, Radar, Elmas, Toprak, Blok, Sure }

// Özellikler baştan kilitli gelir, oyunda belli katlara çıkınca sandıktan çıkar.
// Eski rekor sayılmaz: güncellemeyi alan eski oyuncu da sandıkları kendi açar.
// Anahtar metni yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun açtıkları kilitlenir).
public static class KYTSandik
{
    const string ACILAN = "chests opened";
    // Başta aralık geniş: hepsi ilk oyunda açılmasın. Yukarıda her kat zor, 5 kat yeter.
    static readonly int[] KAT = { 7, 14, 20, 25, 30, 35, 40 };
    // Kayıtta yalnız kaç sandık açıldığı durur → bu sıra yayına çıktıktan sonra DEĞİŞMEZ, yeni özellik sona eklenir.
    static readonly SandikOdul[] SIRA =
    {
        SandikOdul.Bomba, SandikOdul.Blok, SandikOdul.Zaman, SandikOdul.Radar, SandikOdul.Elmas, SandikOdul.Toprak, SandikOdul.Sure
    };
    public const int ELMAS_HEDIYESI = 5;

    public static event System.Action Degisti;

    static int Acilan => Mathf.Clamp(PlayerPrefs.GetInt(ACILAN, 0), 0, KAT.Length);
    public static bool Bitti => Acilan >= KAT.Length;
    public static int SiradakiKat => Bitti ? int.MaxValue : KAT[Acilan];
    public static bool Acik(SandikOdul o) => No(o) < Acilan;
    public static int Kat(SandikOdul o) => KAT[No(o)];
    static int No(SandikOdul o) => System.Array.IndexOf(SIRA, o);

    public static SandikOdul Ac()
    {
        SandikOdul odul = SIRA[Acilan];
        PlayerPrefs.SetInt(ACILAN, Acilan + 1);
        PlayerPrefs.Save();
        if (odul == SandikOdul.Elmas) KYTElmas.Ekle(ELMAS_HEDIYESI);
        if (odul == SandikOdul.Blok) KYTBlok.HediyeVer();
        Degisti?.Invoke();
        return odul;
    }
}
