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

    private void Awake()
    {
        instantiate = this;
        _pencere.SetActive(false);
        _btnAc.onClick.AddListener(Ac);
        _btnKapat.onClick.AddListener(Kapat);
        _btnDisari.onClick.AddListener(Kapat);
        foreach (var kart in _kartlar) kart.Kur(Sec);
    }

    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Ac()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        GameManager.instantiate.SetBlokMenusuAcik(true);
        GERI_TUSU.Ekle(this, Kapat);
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
        foreach (var kart in _kartlar) kart.SetSecili(kart._currentMaterialName == ad);
    }
}
