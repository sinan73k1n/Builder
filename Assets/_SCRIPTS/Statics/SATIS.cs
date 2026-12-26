using System;
using UnityEngine;

// Sıra ID ve sayı dizileriyle aynı; yeni ürün sona eklenir.
public enum Urun { Reklamsiz, Coin1, Coin2, Coin3, Coin4, Elmas1, Elmas2, Elmas3, Elmas4 }

// Gerçek parayla satışın TEK kapısı. Ödeme paketi eklenince yalnız işaretli yerler değişir.
// Kayıt anahtarı ve Google Play'e girilen ürün kimlikleri yayına çıktıktan sonra DEĞİŞMEZ.
public static class SATIS
{
    const string REKLAMSIZ = "no ads";
    public static readonly string[] KIMLIK = { "no_ads", "coins_1", "coins_2", "coins_3", "coins_4", "diamonds_1", "diamonds_2", "diamonds_3", "diamonds_4" };
    static readonly int[] ADET = { 0, 500, 1500, 4000, 10000, 20, 60, 150, 400 };
    // Yalnız deneme ekranında görünür; gerçek fiyat oyuncunun para birimiyle Google Play'den gelir
    static readonly string[] TEST_FIYAT = { "$2.99", "$0.99", "$1.99", "$3.99", "$7.99", "$0.99", "$1.99", "$3.99", "$7.99" };

    public static bool Var => REKLAM.TestModu; // BAĞLANACAK: || mağaza bağlantısı hazır

    public static bool Reklamsiz => PlayerPrefs.GetInt(REKLAMSIZ, 0) == 1;
    public static bool ElmasMi(Urun u) => u >= Urun.Elmas1;
    public static int Adet(Urun u) => ADET[(int)u];
    public static string Fiyat(Urun u) => TEST_FIYAT[(int)u]; // BAĞLANACAK: mağazadan gelen yerel fiyat

    // bitti: ürün verildikten sonra çağrılır (pencere kendini yeniler)
    public static void Al(Urun u, Action bitti)
    {
        if (!Var || u == Urun.Reklamsiz && Reklamsiz) return;
        if (TestModuMu) TEST_EKRANI.Ac("TEST PURCHASE\n" + Fiyat(u), 1, () => { Ver(u); bitti?.Invoke(); });
        // BAĞLANACAK: else ödemeyi başlat; onaylanınca Ver(u)
    }
    static bool TestModuMu => REKLAM.TestModu;

    // Onaylanan ödemenin karşılığı. Yarım kalıp sonradan onaylanan ve geri yüklenen satın almalar da buradan geçer.
    public static void Ver(Urun u)
    {
        if (u == Urun.Reklamsiz)
        {
            PlayerPrefs.SetInt(REKLAMSIZ, 1);
            PlayerPrefs.Save();
        }
        else if (ElmasMi(u)) KYTElmas.Ekle(Adet(u));
        else KYTCoin.Ekle(Adet(u));
    }
}
