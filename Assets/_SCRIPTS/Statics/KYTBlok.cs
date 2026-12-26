using UnityEngine;

// Bloklar: tuğla herkeste var, bedava ve sınırsız; ikisi sandıktan hediye çıkar, kalanının kilidi dükkândan açılır.
// Tuğla dışındakiler paketle alınır, kullandıkça biter ve her oyunda sınırlı sayıda kullanılır.
// Anahtar metinleri yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun blokları kaybolur).
public static class KYTBlok
{
    const string ALINDI = "block owned ";
    const string ESKI_OYUNCU = "blocks from first version";
    const string STOK = "block stock ";

    // Listelerde bu sırayla görünür
    public static readonly NameOfCubeMaterial[] HEPSI =
    {
        NameOfCubeMaterial.Tugla, NameOfCubeMaterial.Agac2, NameOfCubeMaterial.Kutuk,
        NameOfCubeMaterial.Tas, NameOfCubeMaterial.Ytong, NameOfCubeMaterial.Buz,
        NameOfCubeMaterial.Altin, NameOfCubeMaterial.Lav, NameOfCubeMaterial.Galaksi
    };
    static readonly int[] FIYAT = { 0, 0, 0, 100, 200, 300, 800, 15, 40 };
    // HEPSI sırasıyla. DAYANIK: en güçlü tehdidin (ENGELLER.EN_GUCLU) bu bloktan götürdüğü küp
    static readonly int[] DAYANIK = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
    static readonly int[] PAKET = { 0, 100, 100, 100, 100, 100, 100, 25, 25 };
    static readonly int[] PAKET_FIYAT = { 0, 25, 40, 60, 90, 130, 200, 75, 110 };
    static readonly int[] OYUN_SINIRI = { 0, 60, 50, 50, 40, 30, 30, 25, 20 };
    const int HEDIYE = 50; // kilidi açılan blokla (eski oyuncuda baştan) gelen stok

    // İlk sürümde dört blok bedavaydı: o sürümden gelen oyuncunun elinden alınmaz.
    // İlk açılışta bir kez bakılır; yeni kuran oyuncuda henüz rekor ve seçim kaydı yoktur.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void EskiOyuncuyaBak()
    {
        if (PlayerPrefs.HasKey(ESKI_OYUNCU)) return;
        PlayerPrefs.SetInt(ESKI_OYUNCU, KYTGameFree.OynanmisMi() ? 1 : 0);
        PlayerPrefs.Save();
    }

    static bool IlkSurumde(NameOfCubeMaterial ad) =>
        ad == NameOfCubeMaterial.Agac2 || ad == NameOfCubeMaterial.Kutuk || ad == NameOfCubeMaterial.Ytong;

    public static bool ElmasIster(NameOfCubeMaterial ad) => ad == NameOfCubeMaterial.Lav || ad == NameOfCubeMaterial.Galaksi;
    public static int Fiyat(NameOfCubeMaterial ad) => FIYAT[No(ad)];
    public static bool Var(NameOfCubeMaterial ad) =>
        ad == NameOfCubeMaterial.Tugla || PlayerPrefs.GetInt(ALINDI + ad, 0) == 1 ||
        IlkSurumde(ad) && PlayerPrefs.GetInt(ESKI_OYUNCU, 0) == 1;

    static int No(NameOfCubeMaterial ad) => System.Array.IndexOf(HEPSI, ad);
    public static bool Sinirsiz(NameOfCubeMaterial ad) => ad == NameOfCubeMaterial.Tugla;
    public static int Dayanik(NameOfCubeMaterial ad) => DAYANIK[Mathf.Max(0, No(ad))];
    // Çubukta 1 (tuğla) - 9 (galaksi)
    public static int Guc(NameOfCubeMaterial ad) => 11 - Dayanik(ad);
    public static int EnCokGuc => HEPSI.Length;
    public static int Paket(NameOfCubeMaterial ad) => PAKET[No(ad)];
    public static int PaketFiyati(NameOfCubeMaterial ad) => PAKET_FIYAT[No(ad)];
    public static int OyunSiniri(NameOfCubeMaterial ad) => OYUN_SINIRI[No(ad)];
    public static int Stok(NameOfCubeMaterial ad) => Var(ad) ? PlayerPrefs.GetInt(STOK + ad, HEDIYE) : 0;

    public static bool PaketAl(NameOfCubeMaterial ad)
    {
        if (Sinirsiz(ad) || !Var(ad) || !KYTCoin.Harca(PaketFiyati(ad))) return false;
        PlayerPrefs.SetInt(STOK + ad, Stok(ad) + Paket(ad));
        PlayerPrefs.Save();
        return true;
    }

    // Her küpte çağrılır; diske yazma oyun sonunda ve arkaya alınınca yapılır
    public static void Kullan(NameOfCubeMaterial ad)
    {
        if (!Sinirsiz(ad)) PlayerPrefs.SetInt(STOK + ad, Mathf.Max(0, Stok(ad) - 1));
    }

    // Blok sandığından çıkanlar
    public static void HediyeVer()
    {
        Ver(NameOfCubeMaterial.Agac2);
        Ver(NameOfCubeMaterial.Kutuk);
    }

    static void Ver(NameOfCubeMaterial ad)
    {
        PlayerPrefs.SetInt(ALINDI + ad, 1);
        PlayerPrefs.Save();
    }

    public static bool SatinAl(NameOfCubeMaterial ad)
    {
        if (Var(ad) || !(ElmasIster(ad) ? KYTElmas.Harca(Fiyat(ad)) : KYTCoin.Harca(Fiyat(ad)))) return false;
        Ver(ad);
        return true;
    }
}
