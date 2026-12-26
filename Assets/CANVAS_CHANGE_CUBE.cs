using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Blok seçme penceresi. Karta dokununca blok hemen seçilir ve kaydedilir; pencere açıkken oyun durur.
public class CANVAS_CHANGE_CUBE : MonoBehaviour
{
    public static CANVAS_CHANGE_CUBE instantiate;

    [SerializeField] GameObject _pencere;
    [SerializeField] Button _btnAc, _btnKapat, _btnDisari;
    [SerializeField] KUP_SIMGE _ikon;
    [SerializeField] BtnMenuChanger[] _kartlar;

    // Baştaki dört kart büyük durur; dükkândan blok gelince hepsi 3 sütuna küçülür
    const float KUCUK = 0.68f, KART_EN = 288, KART_BOY = 350, UST = 345;
    readonly List<BtnMenuChanger> _hepsi = new List<BtnMenuChanger>();

    private void Awake()
    {
        instantiate = this;
        _pencere.SetActive(false);
        _btnAc.onClick.AddListener(Ac);
        _btnKapat.onClick.AddListener(Kapat);
        _btnDisari.onClick.AddListener(Kapat);
        foreach (var kart in _kartlar) kart.Kur(Sec);
        _hepsi.AddRange(_kartlar);
        KartlariDiz();
    }

    // Yalnız oyuncuda olan bloklar görünür; oyun sırasında sandıktan çıkan da pencere açılınca eklenir
    void KartlariDiz()
    {
        foreach (var ad in KYTBlok.SATILAN)
        {
            if (!KYTBlok.Var(ad) || _hepsi.Exists(k => k._currentMaterialName == ad)) continue;
            BtnMenuChanger kart = Instantiate(_kartlar[0], _kartlar[0].transform.parent);
            kart._currentMaterialName = ad;
            kart.Kur(Sec);
            kart.SetSecili(false);
            _hepsi.Add(kart);
        }
        if (_hepsi.Count <= _kartlar.Length) return;
        for (int i = 0; i < _hepsi.Count; i++)
        {
            var r = (RectTransform)_hepsi[i].transform;
            r.localScale = Vector3.one * KUCUK;
            r.anchoredPosition = new Vector2((i % 3 - 1) * KART_EN, -UST - i / 3 * KART_BOY);
        }
    }

    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Ac()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        GameManager.instantiate.SetBlokMenusuAcik(true);
        GERI_TUSU.Ekle(this, Kapat);
        KartlariDiz();
        _pencere.SetActive(true);
    }

    void Kapat()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        GERI_TUSU.Cikar(this);
        _pencere.SetActive(false);
        GameManager.instantiate.SetBlokMenusuAcik(false);
    }

    void Sec(NameOfCubeMaterial ad)
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        GameManager.instantiate.SetChosenMaterial(ad);
    }

    public void SetSecili(NameOfCubeMaterial ad)
    {
        _ikon.SetDesen(STResources.GetPlayerMaterialSprite(ad).texture);
        foreach (var kart in _hepsi) kart.SetSecili(kart._currentMaterialName == ad);
    }
}
