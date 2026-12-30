using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Ayarlar penceresi: ana menüden ve duraklat penceresinden açılır, kendini kapatır.
public class CANVAS_AYARLAR : MonoBehaviour
{
    [SerializeField] Button _btnSes, _btnTitresim, _btnHarita, _btnGrafik, _btnGeri;
    [SerializeField] TMP_Text _txtSes, _txtTitresim, _txtHarita, _txtGrafik;
    [SerializeField] Color _renkAcik = new Color(0.42f, 0.83f, 0.4f), _renkKapali = new Color(0.55f, 0.58f, 0.68f), _renkHizli = new Color(1f, 0.68f, 0.2f);

    private void Awake()
    {
        _btnSes.onClick.AddListener(() =>
        {
            KYTAyar.Ses = !KYTAyar.Ses;
            Tikla();
        });
        _btnTitresim.onClick.AddListener(() =>
        {
            KYTAyar.Titresim = !KYTAyar.Titresim;
            Tikla();
            STTitresim.Yerlesme();
        });
        _btnHarita.onClick.AddListener(() =>
        {
            KYTAyar.Harita = (HaritaGorunumu)(((int)KYTAyar.Harita + 1) % 3);
            Tikla();
        });
        _btnGrafik.onClick.AddListener(() =>
        {
            KYTAyar.HizliGrafik = !KYTAyar.HizliGrafik;
            AKICILIK.Uygula();
            Tikla();
        });
        _btnGeri.onClick.AddListener(Kapat);
        if (ADMOB.GizlilikGerekli) GizlilikDugmesi();
        Yaz();
    }

    // Yalnız izin sorulan ülkelerde: BACK'in üstüne bir düğme daha, kutu onun kadar uzar
    void GizlilikDugmesi()
    {
        ((RectTransform)_btnGeri.transform.parent).sizeDelta += new Vector2(0, 180);
        Button btn = Instantiate(_btnGeri, _btnGeri.transform.parent);
        ((RectTransform)btn.transform).anchoredPosition += new Vector2(0, 170);
        btn.GetComponentInChildren<TMP_Text>().text = "PRIVACY";
        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            ADMOB.GizlilikAc();
        });
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Kapat()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Destroy(gameObject);
    }

    void Tikla()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Yaz();
    }

    void Yaz()
    {
        Etiket(_btnSes, _txtSes, KYTAyar.Ses);
        Etiket(_btnTitresim, _txtTitresim, KYTAyar.Titresim);
        HaritaGorunumu harita = KYTAyar.Harita;
        Etiket(_btnHarita, _txtHarita, harita != HaritaGorunumu.Kapali);
        if (harita != HaritaGorunumu.Kapali) _txtHarita.text = harita == HaritaGorunumu.Cizgi ? "LINES" : "FULL";
        _txtGrafik.text = KYTAyar.HizliGrafik ? "FAST" : "HIGH";
        _btnGrafik.image.color = KYTAyar.HizliGrafik ? _renkHizli : _renkAcik;
    }

    void Etiket(Button btn, TMP_Text txt, bool acik)
    {
        txt.text = acik ? "ON" : "OFF";
        btn.image.color = acik ? _renkAcik : _renkKapali;
    }
}
