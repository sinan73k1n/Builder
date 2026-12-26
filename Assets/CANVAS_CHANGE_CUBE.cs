using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Oyun içinde blok seçme penceresi: oyuncunun blokları alt alta, liste uzayınca kayar.
// Burada yalnız seçilir, satın alma ana menüdeki dükkândadır. Pencere açıkken oyun durur.
public class CANVAS_CHANGE_CUBE : MonoBehaviour
{
    public static CANVAS_CHANGE_CUBE instantiate;

    [SerializeField] GameObject _pencere;
    [SerializeField] Button _btnAc, _btnKapat, _btnDisari;
    [SerializeField] KUP_SIMGE _ikon;
    [Tooltip("Düğmedeki kalan adet; tuğlada gizli")]
    [SerializeField] GameObject _rozet;
    [SerializeField] TMPro.TMP_Text _txtKalan;
    [Header("Liste: satır örneği gizli durur, her blok için çoğaltılır")]
    [SerializeField] BtnMenuChanger _satir;
    [SerializeField] RectTransform _kutu, _liste;
    [SerializeField] ScrollRect _kaydirma;

    // CERCEVE: başlık + alt yazı payı. Kutu blok sayısı kadar uzar, GORUNEN satırdan sonra liste kayar.
    const float SATIR = 178, CERCEVE = 300, GORUNEN = 5.4f;

    readonly List<BtnMenuChanger> _satirlar = new List<BtnMenuChanger>();
    NameOfCubeMaterial _secili;

    private void Awake()
    {
        instantiate = this;
        _pencere.SetActive(false);
        _satir.gameObject.SetActive(false);
        _btnAc.onClick.AddListener(Ac);
        _btnKapat.onClick.AddListener(Kapat);
        _btnDisari.onClick.AddListener(Kapat);
    }

    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Ac()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        GameManager.instantiate.SetBlokMenusuAcik(true);
        GERI_TUSU.Ekle(this, Kapat);
        ListeyiKur();
        _pencere.SetActive(true);
    }

    // Her açılışta bakılır: oyun sırasında sandıktan blok çıkmış olabilir
    void ListeyiKur()
    {
        int sira = 0, seciliSira = 0;
        foreach (var ad in KYTBlok.HEPSI)
        {
            if (!KYTBlok.Var(ad)) continue;
            BtnMenuChanger satir = _satirlar.Find(s => s._currentMaterialName == ad);
            if (!satir)
            {
                satir = Instantiate(_satir, _liste);
                satir._currentMaterialName = ad;
                satir.Kur(Sec);
                satir.gameObject.SetActive(true);
                _satirlar.Add(satir);
            }
            satir.SetSecili(ad == _secili);
            ((RectTransform)satir.transform).anchoredPosition = new Vector2(0, -(sira + 0.5f) * SATIR);
            if (ad == _secili) seciliSira = sira;
            sira++;
        }
        float gorunen = Mathf.Min(sira, GORUNEN) * SATIR, toplam = sira * SATIR;
        _kutu.sizeDelta = new Vector2(_kutu.sizeDelta.x, CERCEVE + gorunen);
        _liste.sizeDelta = new Vector2(_liste.sizeDelta.x, toplam);
        _kaydirma.vertical = toplam > gorunen + 1;
        _kaydirma.velocity = Vector2.zero;
        // Seçili blok görünür olsun
        float kay = Mathf.Clamp((seciliSira + 0.5f) * SATIR - gorunen / 2, 0, toplam - gorunen);
        _liste.anchoredPosition = new Vector2(_liste.anchoredPosition.x, kay);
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
        bool var = GameManager.instantiate.BlokHakki(ad) > 0;
        SoundBox.instance.PlayOneShot(var ? NamesOfSound.clickUI : NamesOfSound.fail);
        GameManager.instantiate.SetChosenMaterial(ad);
    }

    public void SetSecili(NameOfCubeMaterial ad)
    {
        _secili = ad;
        _ikon.SetDesen(STResources.GetPlayerMaterialSprite(ad).texture);
        _rozet.SetActive(!KYTBlok.Sinirsiz(ad));
        _txtKalan.text = "" + GameManager.instantiate.BlokHakki(ad);
        if (_pencere.activeSelf) foreach (var satir in _satirlar) satir.SetSecili(satir._currentMaterialName == ad);
    }
}
