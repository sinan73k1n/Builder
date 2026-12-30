using UnityEngine;

// Elmas kumbarası: oynadıkça kendiliğinden dolar, açmak gerçek parayladır (SATIS, Urun.Kumbara).
// Açılabildiği en az miktar aynı fiyatlı elmas paketinden (60) fazladır: kumbara hiçbir zaman kötü alışveriş olmaz.
// Anahtar metni yayına çıktıktan sonra DEĞİŞMEZ.
public static class KYTKumbara
{
    const string DOLU = "diamond bank";
    public const int EN_COK = 100, EN_AZ = 70;
    const int KAT_BASINA = 8; // her 8 katta 1 elmas

    // Elmasla tanışmamış oyuncuya görünmez
    public static bool Var => KYTSandik.Acik(SandikOdul.Elmas) && SATIS.Satilir(Urun.Kumbara);
    public static int Dolu => Mathf.Clamp(PlayerPrefs.GetInt(DOLU, 0), 0, EN_COK);
    public static bool Acilir => Dolu >= EN_AZ;

    public static int OyunPayi(int yukseklik) => yukseklik / KAT_BASINA;
    public static void Ekle(int adet) { if (adet > 0) PlayerPrefs.SetInt(DOLU, Mathf.Min(EN_COK, Dolu + adet)); }

    // Ödeme onaylandı. Oyun silinip kurulduysa kayıt sıfırdır: parası ödenmiş kumbara en az miktarı yine verir.
    public static void Bosalt()
    {
        int adet = Mathf.Max(EN_AZ, Dolu);
        PlayerPrefs.SetInt(DOLU, 0);
        KYTElmas.Ekle(adet);
    }
}
