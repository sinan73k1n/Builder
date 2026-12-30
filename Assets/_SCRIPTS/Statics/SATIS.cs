using System;
using UnityEngine;

// Sıra ID ve sayı dizileriyle aynı; yeni ürün sona eklenir.
public enum Urun { Reklamsiz, Coin1, Coin2, Coin3, Coin4, Elmas1, Elmas2, Elmas3, Elmas4, Kumbara }

// Gerçek parayla satışın TEK kapısı. Deneme sürümünde sahte ekran, yayında Google Play (MAGAZA).
// Kayıt anahtarı ve Google Play'e girilen ürün kimlikleri yayına çıktıktan sonra DEĞİŞMEZ.
public static class SATIS
{
    const string REKLAMSIZ = "no ads";
    public static readonly string[] KIMLIK = { "no_ads", "coins_1", "coins_2", "coins_3", "coins_4", "diamonds_1", "diamonds_2", "diamonds_3", "diamonds_4", "diamond_bank" };
    static readonly int[] ADET = { 0, 750, 1750, 4000, 9000, 20, 60, 150, 400, 0 };
    // Yalnız deneme ekranında görünür; gerçek fiyat oyuncunun para birimiyle Google Play'den gelir
    static readonly decimal[] TEST_FIYAT = { 2.99m, 0.99m, 1.99m, 3.99m, 7.99m, 0.99m, 1.99m, 3.99m, 7.99m, 1.99m };

    public static bool Var => TestModuMu || MAGAZA.Hazir;
    // Google Play'de etkin olmayan ürün hiç görünmez; alınmış reklamsız "OWNED" diye kalır
    public static bool Satilir(Urun u) => TestModuMu || MAGAZA.Satilir(u) || u == Urun.Reklamsiz && Reklamsiz;

    public static bool Reklamsiz => PlayerPrefs.GetInt(REKLAMSIZ, 0) == 1;
    public static bool ElmasMi(Urun u) => u >= Urun.Elmas1 && u <= Urun.Elmas4;
    public static int Adet(Urun u) => ADET[(int)u];
    static decimal FiyatSayi(Urun u) => TestModuMu ? TEST_FIYAT[(int)u] : MAGAZA.FiyatSayi(u);
    public static string Fiyat(Urun u) => TestModuMu ? "$" + FiyatSayi(u).ToString(System.Globalization.CultureInfo.InvariantCulture) : MAGAZA.FiyatYazi(u);

    // Aynı paraya en küçük paketten yüzde kaç fazla verdiği. Fiyattan hesaplanır, elle yazılmaz: ekrandaki hep doğru kalır.
    public static int Avantaj(Urun u)
    {
        if (u == Urun.Reklamsiz || u == Urun.Kumbara) return 0;
        Urun kucuk = ElmasMi(u) ? Urun.Elmas1 : Urun.Coin1;
        if (FiyatSayi(u) <= 0 || FiyatSayi(kucuk) <= 0) return 0;
        return (int)((Adet(u) / FiyatSayi(u) / (Adet(kucuk) / FiyatSayi(kucuk)) - 1) * 100);
    }
    // Bizim önerimiz. Satış verisi olmadan "popüler" yazılmaz.
    public static bool Tavsiye(Urun u) => u == Urun.Coin3 || u == Urun.Elmas3;

    // bitti: ürün verildikten sonra çağrılır (pencere kendini yeniler)
    public static void Al(Urun u, Action bitti)
    {
        if (!Var || u == Urun.Reklamsiz && Reklamsiz) return;
        if (TestModuMu) TEST_EKRANI.Ac("TEST PURCHASE\n" + Fiyat(u), 1, () => { Ver(u); bitti?.Invoke(); });
        else MAGAZA.Al(u, bitti);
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
        else if (u == Urun.Kumbara) KYTKumbara.Bosalt();
        else if (ElmasMi(u)) KYTElmas.Ekle(Adet(u));
        else KYTCoin.Ekle(Adet(u));
    }
}
