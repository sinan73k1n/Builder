using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Takma ad penceresi. İlk ad ücretsiz, sonrakiler coinle. Kurallar kabul edilmeden ad kaydedilmez (Google Play şartı).
public class CANVAS_AD : MonoBehaviour
{
    [SerializeField] TMP_InputField _giris;
    [SerializeField] Button _btnKabul, _btnKaydet, _btnGeri;
    [SerializeField] GameObject _kabulIsareti;
    [SerializeField] TMP_Text _txtUcret, _txtDurum, _txtKaydet;

    [SerializeField] Color _renkAcik = new Color(0.42f, 0.83f, 0.4f), _renkKapali = new Color(0.45f, 0.48f, 0.58f);

    public Action Degisti;
    bool _kabul, _odemeOnayi;

    private void Awake()
    {
        _kabul = KYTSiralama.SartKabul;
        _giris.characterLimit = TAKMA_AD.EN_COK;
        _giris.text = KYTSiralama.AdUcretsiz ? "" : KYTSiralama.Ad;
        _giris.onValueChanged.AddListener(_ =>
        {
            _odemeOnayi = false;
            _txtDurum.text = "";
            Yenile();
        });
        _btnKabul.onClick.AddListener(() =>
        {
            Ses(NamesOfSound.clickUI);
            _kabul = !_kabul;
            _odemeOnayi = false;
            Yenile();
        });
        _btnKaydet.onClick.AddListener(Kaydet);
        _btnGeri.onClick.AddListener(Kapat);
        _txtDurum.text = "";
        Yenile();
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Yenile()
    {
        _txtUcret.text = KYTSiralama.AdUcretsiz ? "YOUR FIRST NAME IS FREE" : "NEW NAME: " + KYTSiralama.AD_UCRETI + " COINS   YOU HAVE: " + KYTCoin.Toplam;
        _kabulIsareti.SetActive(_kabul);
        _txtKaydet.text = _odemeOnayi ? "PAY " + KYTSiralama.AD_UCRETI : "SAVE";
        _btnKaydet.interactable = _kabul;
        _btnKaydet.image.color = _kabul ? _renkAcik : _renkKapali;
    }

    void Kaydet()
    {
        string ad = TAKMA_AD.Duzelt(_giris.text);
        _giris.SetTextWithoutNotify(ad);
        AD_SONUCU sonuc = TAKMA_AD.Denetle(ad, KYTSiralama.Ad);
        if (sonuc == AD_SONUCU.Uygun && FIREBASE.AdYasakli(ad)) sonuc = AD_SONUCU.Uygunsuz;
        bool ucretli = !KYTSiralama.AdUcretsiz;
        string hata = sonuc == AD_SONUCU.Kisa ? "USE " + TAKMA_AD.EN_AZ + "-" + TAKMA_AD.EN_COK + " LETTERS OR NUMBERS"
            : sonuc == AD_SONUCU.Ayni ? "THIS IS ALREADY YOUR NAME"
            : sonuc == AD_SONUCU.Uygunsuz ? "THIS NAME IS NOT ALLOWED"
            : ucretli && KYTCoin.Toplam < KYTSiralama.AD_UCRETI ? "NOT ENOUGH COINS" : null;
        if (hata != null)
        {
            Ses(NamesOfSound.fail);
            _odemeOnayi = false;
            Yenile();
            _txtDurum.text = hata;
            return;
        }
        if (ucretli && !_odemeOnayi) // ikinci dokunuş öder: coin yanlışlıkla gitmesin
        {
            Ses(NamesOfSound.clickUI);
            _odemeOnayi = true;
            Yenile();
            _txtDurum.text = "TAP AGAIN TO CONFIRM";
            return;
        }
        if (ucretli) KYTCoin.Harca(KYTSiralama.AD_UCRETI);
        KYTSiralama.SartKabul = true;
        KYTSiralama.AdDegistir(ad);
        Ses(NamesOfSound.coin);
        Degisti?.Invoke();
        Destroy(gameObject);
    }

    static void Ses(NamesOfSound s) { SoundBox.instance.PlayOneShot(s); }

    void Kapat()
    {
        Ses(NamesOfSound.clickUI);
        Destroy(gameObject);
    }
}
