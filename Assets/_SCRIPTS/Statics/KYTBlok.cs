using UnityEngine;

// Blok görünümleri: tuğla herkeste var, ikisi sandıktan hediye çıkar, kalanı dükkândan alınır.
// Anahtar metinleri yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun blokları kaybolur).
public static class KYTBlok
{
    const string ALINDI = "block owned ";
    const string ESKI_OYUNCU = "blocks from first version";

    // Listelerde bu sırayla görünür
    public static readonly NameOfCubeMaterial[] HEPSI =
    {
        NameOfCubeMaterial.Tugla, NameOfCubeMaterial.Agac2, NameOfCubeMaterial.Kutuk,
        NameOfCubeMaterial.Tas, NameOfCubeMaterial.Ytong, NameOfCubeMaterial.Buz,
        NameOfCubeMaterial.Altin, NameOfCubeMaterial.Lav, NameOfCubeMaterial.Galaksi
    };
    static readonly int[] FIYAT = { 0, 0, 0, 100, 200, 300, 800, 15, 40 };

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
    public static int Fiyat(NameOfCubeMaterial ad) => FIYAT[System.Array.IndexOf(HEPSI, ad)];
    public static bool Var(NameOfCubeMaterial ad) =>
        ad == NameOfCubeMaterial.Tugla || PlayerPrefs.GetInt(ALINDI + ad, 0) == 1 ||
        IlkSurumde(ad) && PlayerPrefs.GetInt(ESKI_OYUNCU, 0) == 1;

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
