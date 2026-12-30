using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;

// Google reklamı: gizlilik izni → reklamı önceden yükle → göster. Oyun buraya doğrudan sormaz, REKLAM'a sorar.
// Reklam hiç gelmezse oyun aynen çalışır, yalnız reklam düğmeleri görünmez.
public static class ADMOB
{
    const string BIRIM = "ca-app-pub-5517606670847816/2035585367";
    // Google'ın herkese açık deneme reklamı. Deneme sürümünde gerçek reklam gösterilmez: kendi reklamını izlemek hesabı kapattırır.
    const string DENEME_BIRIMI = "ca-app-pub-3940256099942544/5224354917";
    const float OMUR = 55 * 60;       // sn; yüklenen reklam bir saatte bayatlar
    const float TEKRAR = 30;          // sn; gelmeyen reklam bundan sık istenmez

    static RewardedAd _reklam;
    static bool _izinSoruluyor, _basladi, _yukleniyor;
    static float _alindi, _sonDeneme = -TEKRAR;

    static float Simdi => Time.realtimeSinceStartup;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Kur()
    {
        // Reklamları kaldıran oyuncuya ne reklam yüklenir ne izin sorulur
        if (Application.isEditor || SATIS.Reklamsiz) return;
        MobileAdsEventExecutor.Initialize();
        SceneManager.sceneLoaded += (s, m) => Hazirla();
        Hazirla();
    }

    public static bool Hazir
    {
        get
        {
            if (Application.isEditor) return false;
            if (_reklam != null && Simdi - _alindi < OMUR && _reklam.CanShowAd()) return true;
            Hazirla();
            return false;
        }
    }

    // Eksik olan adımı yapar; internetsiz açılan oyunda sonraki sahnede ya da soruşta yeniden dener
    static void Hazirla()
    {
        if (SATIS.Reklamsiz) return;
        if (_basladi) { Yukle(); return; }
        if (_izinSoruluyor || Simdi - _sonDeneme < TEKRAR) return;
        _izinSoruluyor = true;
        _sonDeneme = Simdi;
        ConsentInformation.Update(new ConsentRequestParameters(), hata => Ana(() =>
        {
            if (hata != null) { Yaz("izin bilgisi alınamadı: " + hata.Message); IzinBitti(); return; }
            // Avrupa'da ilk açılışta izin penceresi açar, gerekmeyen yerde hemen döner
            ConsentForm.LoadAndShowConsentFormIfRequired(formHatasi => Ana(() =>
            {
                if (formHatasi != null) Yaz("izin penceresi açılamadı: " + formHatasi.Message);
                IzinBitti();
            }));
        }));
    }

    static void IzinBitti()
    {
        _izinSoruluyor = false;
        if (_basladi || !ConsentInformation.CanRequestAds()) return;
        _basladi = true;
        // Oyun 13 yaş ve üstüne yönelik (Play Console → Hedef kitle): yetişkin içerikli reklam gelmez
        MobileAds.SetRequestConfiguration(new RequestConfiguration { MaxAdContentRating = MaxAdContentRating.T });
        MobileAds.Initialize(durum => Ana(() =>
        {
            _sonDeneme = -TEKRAR;
            Yukle();
        }));
    }

    static void Yukle()
    {
        if (_yukleniyor || Simdi - _sonDeneme < TEKRAR) return;
        if (_reklam != null && Simdi - _alindi < OMUR && _reklam.CanShowAd()) return;
        _reklam?.Destroy();
        _reklam = null;
        _yukleniyor = true;
        _sonDeneme = Simdi;
        RewardedAd.Load(Debug.isDebugBuild ? DENEME_BIRIMI : BIRIM, new AdRequest(), (reklam, hata) => Ana(() =>
        {
            _yukleniyor = false;
            if (hata != null || reklam == null) { Yaz("reklam gelmedi: " + hata); return; }
            _reklam = reklam;
            _alindi = Simdi;
            Yaz("reklam hazır");
        }));
    }

    // odul: reklam sonuna kadar izlendiyse, oyuncu oyuna dönünce bir kez çağrılır
    public static void Goster(Action odul)
    {
        if (!Hazir) return;
        RewardedAd r = _reklam;
        _reklam = null;
        bool kazandi = false, kapandi = false;
        r.OnAdFullScreenContentClosed += () => Ana(() =>
        {
            kapandi = true;
            if (kazandi) odul();
            Bitti();
        });
        r.OnAdFullScreenContentFailed += hata => Ana(() =>
        {
            Yaz("reklam açılamadı: " + hata);
            Bitti();
        });
        r.Show(o => Ana(() =>
        {
            if (kazandi) return;
            kazandi = true;
            if (kapandi) odul(); // ödül haberi kapanıştan sonra geldi
        }));
    }

    static void Bitti()
    {
        _sonDeneme = -TEKRAR;
        Yukle();
    }

    // Avrupa'daki oyuncu verdiği izni sonradan değiştirebilmeli: ayarlardaki PRIVACY düğmesi
    public static bool GizlilikGerekli => !Application.isEditor &&
        ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;
    public static void GizlilikAc() { ConsentForm.ShowPrivacyOptionsForm(hata => { if (hata != null) Yaz("gizlilik penceresi: " + hata.Message); }); }

    // Paketin cevapları başka iş parçacığından gelir; oyuna yalnız ana parçacıktan dokunulur
    static void Ana(Action is_) { MobileAdsEventExecutor.ExecuteInUpdate(is_); }
    static void Yaz(string s) { if (Debug.isDebugBuild) Debug.Log("ADMOB " + s); }
}
