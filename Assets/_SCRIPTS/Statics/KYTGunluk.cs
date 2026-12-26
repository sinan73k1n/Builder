using System;
using UnityEngine;

// Günde bir bedava coin; reklam gelince günde birkaç kez daha. Elmas bozdurma da burada.
// Anahtar metinleri yayına çıktıktan sonra DEĞİŞMEZ.
public static class KYTGunluk
{
    const string HEDIYE_GUNU = "daily coin day", REKLAM_GUNU = "daily ad day", REKLAM_SAYISI = "daily ad count";
    public const int HEDIYE = 50, REKLAM_ODULU = 50, REKLAM_SINIRI = 5;
    // Tek yönlü: coinden elmas yapılabilse parayla satılacak elmasın anlamı kalmazdı
    public const int BOZDUR_ELMAS = 5, BOZDUR_COIN = 125;
    // Reklam eklenince true olur; o zamana kadar oyuncu reklamla ilgili hiçbir şey görmez
    public static readonly bool ReklamVar = false;

    // Telefonun yerel takvimine göre gün numarası
    public static int Bugun => (int)(DateTime.Now.Date - new DateTime(2020, 1, 1)).TotalDays;
    // Pazartesi başlayan hafta numarası (2019-12-30 pazartesiydi)
    public static int BuHafta => (Bugun + 2) / 7;

    // Saati geri almak yeni hak vermez. Kayıt çok ileride kaldıysa telefonun saati bir ara yanlışmış: kilitli kalmasın.
    public static bool Yenilendi(int kayit, int simdi) => simdi > kayit || kayit - simdi > 2;

    public static bool HediyeHazir => Yenilendi(PlayerPrefs.GetInt(HEDIYE_GUNU, 0), Bugun);
    public static bool HediyeAl()
    {
        if (!HediyeHazir) return false;
        PlayerPrefs.SetInt(HEDIYE_GUNU, Bugun);
        KYTCoin.Ekle(HEDIYE);
        return true;
    }

    public static int ReklamKalan => REKLAM_SINIRI - (Yenilendi(PlayerPrefs.GetInt(REKLAM_GUNU, 0), Bugun) ? 0 : PlayerPrefs.GetInt(REKLAM_SAYISI, 0));
    // Reklam eklenince: ödül onaylanınca çağrılır
    public static bool ReklamOdulu()
    {
        int kalan = ReklamKalan;
        if (kalan <= 0) return false;
        PlayerPrefs.SetInt(REKLAM_GUNU, Bugun);
        PlayerPrefs.SetInt(REKLAM_SAYISI, REKLAM_SINIRI - kalan + 1);
        KYTCoin.Ekle(REKLAM_ODULU);
        return true;
    }

    public static bool Bozdur()
    {
        if (!KYTElmas.Harca(BOZDUR_ELMAS)) return false;
        KYTCoin.Ekle(BOZDUR_COIN);
        return true;
    }
}
