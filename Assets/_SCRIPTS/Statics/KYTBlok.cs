using UnityEngine;

// Satılan blok görünümleri. Baştan beri var olan bloklar listede yoktur: herkeste hep açıktır.
// Anahtar metni yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun aldığı bloklar kaybolur).
public static class KYTBlok
{
    const string ALINDI = "block owned ";
    // Yeni bloklar sandığından hediye çıkar
    public const NameOfCubeMaterial HEDIYE = NameOfCubeMaterial.Tas;

    public static readonly NameOfCubeMaterial[] SATILAN =
    {
        NameOfCubeMaterial.Tas, NameOfCubeMaterial.Buz, NameOfCubeMaterial.Altin, NameOfCubeMaterial.Lav, NameOfCubeMaterial.Galaksi
    };
    static readonly int[] FIYAT = { 0, 300, 800, 15, 40 };

    static int No(NameOfCubeMaterial ad) => System.Array.IndexOf(SATILAN, ad);
    public static bool ElmasIster(NameOfCubeMaterial ad) => ad == NameOfCubeMaterial.Lav || ad == NameOfCubeMaterial.Galaksi;
    public static int Fiyat(NameOfCubeMaterial ad) => No(ad) < 0 ? 0 : FIYAT[No(ad)];
    public static bool Var(NameOfCubeMaterial ad) => No(ad) < 0 || PlayerPrefs.GetInt(ALINDI + ad, 0) == 1;

    public static void Ver(NameOfCubeMaterial ad)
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
