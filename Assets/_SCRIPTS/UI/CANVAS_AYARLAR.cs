using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Ayarlar penceresi: ana menüden ve duraklat penceresinden açılır, kendini kapatır.
public class CANVAS_AYARLAR : MonoBehaviour
{
    [SerializeField] Button _btnSes, _btnMuzik, _btnTitresim, _btnHarita, _btnGrafik, _btnPolitika, _btnReklamIzni, _btnGeri;
    [SerializeField] TMP_Text _txtSes, _txtMuzik, _txtTitresim, _txtHarita, _txtGrafik;
    [SerializeField] Color _renkAcik = new Color(0.42f, 0.83f, 0.4f), _renkKapali = new Color(0.55f, 0.58f, 0.68f), _renkHizli = new Color(1f, 0.68f, 0.2f);

    const string POLITIKA = "https://www.s7-software.top/Privacy/Builder";

    private void Awake()
    {
        _btnSes.onClick.AddListener(() =>
        {
            KYTAyar.Ses = !KYTAyar.Ses;
            Tikla();
        });
        _btnMuzik.onClick.AddListener(() =>
        {
            KYTAyar.Muzik = !KYTAyar.Muzik;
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
        _btnPolitika.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            Application.OpenURL(POLITIKA);
        });
        _btnReklamIzni.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            ADMOB.GizlilikAc();
        });
        ReklamIzniDugmesi(ADMOB.GizlilikGerekli);
        Yaz();
    }

    // Reklam izni yalnız sorulan ülkelerde (Avrupa) görünür; orada politika düğmesiyle yeri paylaşır
    void ReklamIzniDugmesi(bool goster)
    {
        _btnReklamIzni.gameObject.SetActive(goster);
        if (!goster) return;
        RectTransform rt = (RectTransform)_btnPolitika.transform;
        float ara = 20, yarim = (rt.sizeDelta.x - ara) / 2;
        rt.sizeDelta = new Vector2(yarim, rt.sizeDelta.y);
        rt.anchoredPosition += Vector2.left * (yarim + ara) / 2;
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
        Etiket(_btnMuzik, _txtMuzik, KYTAyar.Muzik);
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
