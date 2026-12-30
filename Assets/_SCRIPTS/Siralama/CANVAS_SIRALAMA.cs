using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Sıralama penceresi: yükseklik ya da küp · hafta, ay, yıl · dünya ya da ülke. Ana menüden açılır.
public class CANVAS_SIRALAMA : MonoBehaviour
{
    const int SATIR = 20, GONDERIM_BEKLE_MS = 5000;
    const float TAZELIK = 120; // sn; aynı sekmeye dönünce yeniden sorulmaz (sunucunun günlük ücretsiz payı)

    [SerializeField] Button _btnGeri, _btnAd;
    [Header("Yükseklik, küp · hafta, ay, yıl · dünya, ülke")]
    [SerializeField] Button[] _btnTur;
    [SerializeField] Button[] _btnDonem, _btnYer;
    [SerializeField] Color _renkSekme = new Color(0.36f, 0.4f, 0.62f), _renkSekmeAcik = new Color(1f, 0.68f, 0.2f);
    [SerializeField] SIRALAMA_SATIR _ornek, _benim;
    [SerializeField] ScrollRect _kaydirma;
    [SerializeField] float _adim = 84;
    [SerializeField] TMP_Text _txtDurum, _txtKalan;
    [SerializeField] CANVAS_AD _canvasAd;
    [SerializeField] CANVAS_OYUNCU _canvasOyuncu;

    static readonly Dictionary<string, KeyValuePair<float, SIRALAMA_SONUCU>> _onbellek = new Dictionary<string, KeyValuePair<float, SIRALAMA_SONUCU>>();

    SIRALAMA_TURU _tur;
    DONEM_TURU _donem;
    bool _ulkem;
    int _istek; // yalnız en son istenen sekmenin cevabı ekrana yazılır
    readonly List<GameObject> _satirlar = new List<GameObject>();

    private void Awake()
    {
        _btnGeri.onClick.AddListener(Kapat);
        _btnAd.onClick.AddListener(() => { Tikla(); AdAc(); });
        for (int i = 0; i < _btnTur.Length; i++) { int no = i; Sekme(_btnTur[i], () => _tur = (SIRALAMA_TURU)no); }
        for (int i = 0; i < _btnDonem.Length; i++) { int no = i; Sekme(_btnDonem[i], () => _donem = (DONEM_TURU)no); }
        for (int i = 0; i < _btnYer.Length; i++) { int no = i; Sekme(_btnYer[i], () => _ulkem = no == 1); }
        bool ulke = SIRALAMA.Ulke != "XX";
        foreach (var b in _btnYer) b.gameObject.SetActive(ulke);
        if (ulke) _btnYer[1].GetComponentInChildren<TMP_Text>().text = UlkeAdi(SIRALAMA.Ulke);
        _ornek.gameObject.SetActive(false);
    }

    private void Start()
    {
        Goster(true);
        if (!KYTSiralama.AdSorulsun) return;
        KYTSiralama.AdSoruldu();
        AdAc();
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Sekme(Button b, Action sec) { b.onClick.AddListener(() => { Tikla(); sec(); Goster(false); }); }

    async void Goster(bool onceGonder)
    {
        try { await GosterIc(onceGonder); }
        catch (Exception e)
        {
            Debug.LogException(e);
            if (this) _txtDurum.text = "NOT AVAILABLE";
        }
    }

    async Task GosterIc(bool onceGonder)
    {
        int istek = ++_istek;
        DateTime simdi = DateTime.UtcNow;
        DONEM_SKORU skor = KYTSiralama.Simdiki(_donem, simdi);
        int puan = _tur == SIRALAMA_TURU.Yukseklik ? skor.yukseklik : skor.blok;
        string ulke = _ulkem ? SIRALAMA.Ulke : null, anahtar = skor.donem + _tur + ulke;

        Boya(_btnTur, (int)_tur);
        Boya(_btnDonem, (int)_donem);
        Boya(_btnYer, _ulkem ? 1 : 0);
        _txtKalan.text = Kalan(DONEM.Bitis(_donem, simdi) - simdi);
        BenimSatir(0, puan);
        foreach (var s in _satirlar) Destroy(s);
        _satirlar.Clear();

        SIRALAMA_SONUCU sonuc = null;
        if (!onceGonder && _onbellek.TryGetValue(anahtar, out var eski) && Time.realtimeSinceStartup - eski.Key < TAZELIK) sonuc = eski.Value;
        if (sonuc == null)
        {
            _txtDurum.text = "LOADING...";
            // Son oyun tabloda görünsün; bağlantı kötüyse pencereyi bekletme
            if (onceGonder)
            {
                _onbellek.Clear();
                await Task.WhenAny(SIRALAMA.Gonder(), Task.Delay(GONDERIM_BEKLE_MS));
            }
            sonuc = await FIREBASE.Getir(skor.donem, _tur, ulke, SATIR, puan);
            if (sonuc != null) _onbellek[anahtar] = new KeyValuePair<float, SIRALAMA_SONUCU>(Time.realtimeSinceStartup, sonuc);
        }
        if (!this || istek != _istek) return; // pencere kapandı ya da başka sekme seçildi
        _txtDurum.text = sonuc == null ? "NO CONNECTION" : sonuc.satirlar.Count == 0 ? "NO SCORES YET\nBE THE FIRST!" : "";
        if (sonuc == null) return;

        RectTransform ornek = (RectTransform)_ornek.transform;
        for (int i = 0; i < sonuc.satirlar.Count; i++)
        {
            SIRALAMA_SATIRI s = sonuc.satirlar[i];
            int sira = i + 1;
            SIRALAMA_SATIR satir = Instantiate(_ornek, ornek.parent);
            ((RectTransform)satir.transform).anchoredPosition = ornek.anchoredPosition + Vector2.down * (i * _adim);
            satir.gameObject.SetActive(true);
            satir.Yaz(sira, s);
            if (!s.ben) satir.Dokununca(() =>
            {
                Tikla();
                Instantiate(_canvasOyuncu).Kur(s, skor.donem, () => { if (satir) satir.Yaz(sira, s); });
            });
            _satirlar.Add(satir.gameObject);
        }
        _kaydirma.content.sizeDelta = new Vector2(_kaydirma.content.sizeDelta.x, sonuc.satirlar.Count * _adim);
        _kaydirma.verticalNormalizedPosition = 1;
        BenimSatir(sonuc.benimSiram, puan);
    }

    void BenimSatir(long sira, int puan)
    {
        _benim.Yaz(sira, new SIRALAMA_SATIRI { id = "", ad = KYTSiralama.Ad, ulke = SIRALAMA.Ulke, puan = puan, ben = true });
    }

    void Boya(Button[] sekmeler, int secili)
    {
        for (int i = 0; i < sekmeler.Length; i++) sekmeler[i].image.color = i == secili ? _renkSekmeAcik : _renkSekme;
    }

    static string Kalan(TimeSpan t) =>
        "ENDS IN " + (t.TotalDays >= 1 ? (int)t.TotalDays + "D " + t.Hours + "H" : t.Hours + "H " + t.Minutes + "M");

    // "UA" → "UKRAINE". Piksel yazı tipinde yalnız A-Z var; çevrilemeyen adda iki harfli kod kalır.
    static string UlkeAdi(string kod)
    {
        try
        {
            var sb = new StringBuilder();
            foreach (char c in new RegionInfo(kod).EnglishName.Normalize(NormalizationForm.FormD))
            {
                char b = char.ToUpperInvariant(c);
                if (b >= 'A' && b <= 'Z' || b == ' ') sb.Append(b);
            }
            return sb.Length >= 3 ? sb.ToString() : kod;
        }
        catch (ArgumentException) { return kod; }
    }

    void AdAc() { Instantiate(_canvasAd).Degisti = () => { if (this) Goster(true); }; }

    static void Tikla() { SoundBox.instance.PlayOneShot(NamesOfSound.clickUI); }

    void Kapat()
    {
        Tikla();
        Destroy(gameObject);
    }
}
