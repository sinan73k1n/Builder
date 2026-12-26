using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Dükkân penceresi: ana menüden açılır, coin ve elmasla eşya, yükseltme ve blok satar.
public class CANVAS_DUKKAN : MonoBehaviour
{
    [SerializeField] Button _btnGeri;
    [SerializeField] TMP_Text _txtCoin, _txtElmas;
    [Header("Sekmeler: eşya, yükseltme, blok")]
    [SerializeField] Button[] _btnSekme;
    [SerializeField] GameObject[] _sayfa;
    [SerializeField] Color _renkSekme = new Color(0.36f, 0.4f, 0.62f), _renkSekmeAcik = new Color(1f, 0.68f, 0.2f);
    [SerializeField] DUKKAN_BLOK[] _bloklar;
    [Header("Süre: seviye seviye, coin")]
    [SerializeField] Button _btnSure;
    [SerializeField] Image _imgSurePara;
    [SerializeField] TMP_Text _txtSureFiyat, _txtSureSeviye;
    [Header("Toprak: tek tek kare, önce coin sonra elmas")]
    [SerializeField] Button _btnToprak;
    [SerializeField] Image _imgToprakPara;
    [SerializeField] TMP_Text _txtToprakFiyat, _txtToprakAdet;
    [SerializeField] Transform _toprakPlani;
    [SerializeField] Sprite _resimCoin, _resimElmas;
    [Header("Esya sırasıyla: bomba, zaman, radar")]
    [SerializeField] Button[] _btnAl;
    [SerializeField] TMP_Text[] _txtFiyat, _txtAdet;
    [Header("Kilit örtüleri: bomba, zaman, radar, toprak, süre, bloklar")]
    [SerializeField] GameObject[] _kilitler;
    [SerializeField] TMP_Text[] _txtKilit;
    [SerializeField] GameObject _elmasKutu, _elmasIpucu;
    [SerializeField] Color _renkAlinir = Color.white, _renkYetmez = new Color(0.55f, 0.58f, 0.68f);

    private void Awake()
    {
        for (int i = 0; i < _btnAl.Length; i++)
        {
            Esya e = (Esya)i;
            _btnAl[i].onClick.AddListener(() => Al(e));
        }
        _btnToprak.onClick.AddListener(ToprakAl);
        _btnSure.onClick.AddListener(SureAl);
        for (int i = 0; i < _btnSekme.Length; i++)
        {
            int no = i;
            _btnSekme[i].onClick.AddListener(() =>
            {
                SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
                SekmeAc(no);
            });
        }
        for (int i = 0; i < _bloklar.Length; i++) _bloklar[i].Kur(KYTBlok.SATILAN[i], BlokDokunuldu);
        _btnGeri.onClick.AddListener(Kapat);
        SandikOdul[] satir = { SandikOdul.Bomba, SandikOdul.Zaman, SandikOdul.Radar, SandikOdul.Toprak, SandikOdul.Sure, SandikOdul.Blok };
        for (int i = 0; i < satir.Length; i++)
        {
            _kilitler[i].SetActive(!KYTSandik.Acik(satir[i]));
            _txtKilit[i].text = "???\n<size=60%>CHEST AT HEIGHT " + KYTSandik.Kat(satir[i]) + "</size>";
        }
        bool elmas = KYTSandik.Acik(SandikOdul.Elmas);
        _elmasKutu.SetActive(elmas);
        _elmasIpucu.SetActive(elmas);
        if (!elmas) ((RectTransform)_txtCoin.transform.parent).anchoredPosition *= Vector2.up; // tek para: ortada dursun
        SekmeAc(0);
        Yaz();
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Al(Esya e)
    {
        bool alindi = KYTEsya.SatinAl(e);
        SoundBox.instance.PlayOneShot(alindi ? NamesOfSound.coin : NamesOfSound.fail);
        Yaz();
        Zipla(alindi ? _txtAdet[(int)e].transform : _txtCoin.transform);
    }

    void SekmeAc(int no)
    {
        for (int i = 0; i < _sayfa.Length; i++)
        {
            _sayfa[i].SetActive(i == no);
            _btnSekme[i].image.color = i == no ? _renkSekmeAcik : _renkSekme;
        }
    }

    void SureAl()
    {
        if (KYTSure.Bitti) return;
        bool alindi = KYTSure.SatinAl();
        SoundBox.instance.PlayOneShot(alindi ? NamesOfSound.KazandiTada : NamesOfSound.fail);
        Yaz();
        Zipla(alindi ? _txtSureSeviye.transform : _txtCoin.transform);
    }

    // Alınmamış blok satın alınır, alınmış blok seçilir
    void BlokDokunuldu(DUKKAN_BLOK kart, NameOfCubeMaterial ad)
    {
        if (KYTBlok.Var(ad))
        {
            KYTGameFree.SetChosenMaterial(ad);
            PlayerPrefs.Save();
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            Yaz();
            return;
        }
        bool alindi = KYTBlok.SatinAl(ad);
        SoundBox.instance.PlayOneShot(alindi ? NamesOfSound.KazandiTada : NamesOfSound.fail);
        Yaz();
        Zipla(alindi ? kart.Kup : KYTBlok.ElmasIster(ad) ? _txtElmas.transform : _txtCoin.transform);
    }

    // Yükseltme bitince para simgesi gider, düğmede MAX yazar
    void FiyatYaz(TMP_Text txt, Image para, bool bitti, int fiyat)
    {
        para.gameObject.SetActive(!bitti);
        txt.text = bitti ? "MAX" : "" + fiyat;
        txt.rectTransform.anchoredPosition = new Vector2(bitti ? -52 : -28, 0);
    }

    void ToprakAl()
    {
        if (KYTZemin.Bitti) return;
        Transform para = KYTZemin.ElmasIster ? _txtElmas.transform : _txtCoin.transform;
        bool alindi = KYTZemin.SatinAl();
        SoundBox.instance.PlayOneShot(alindi ? NamesOfSound.KazandiTada : NamesOfSound.fail);
        Yaz();
        Zipla(alindi ? _toprakPlani : para);
    }

    void Zipla(Transform t)
    {
        t.DOKill(true);
        t.DOPunchScale(Vector3.one * 0.3f, 0.3f, 6, 0.6f).SetUpdate(true).SetLink(gameObject);
    }

    void Yaz()
    {
        _txtCoin.text = "" + KYTCoin.Toplam;
        _txtElmas.text = "" + KYTElmas.Toplam;
        _txtToprakAdet.text = KYTZemin.Kare + "/" + KYTZemin.EnCok;
        _imgToprakPara.sprite = KYTZemin.ElmasIster ? _resimElmas : _resimCoin;
        FiyatYaz(_txtToprakFiyat, _imgToprakPara, KYTZemin.Bitti, KYTZemin.Fiyat);
        _btnToprak.image.color = KYTZemin.Yeter ? _renkAlinir : _renkYetmez;
        _txtSureSeviye.text = KYTSure.Seviye + "/" + KYTSure.EnCok;
        FiyatYaz(_txtSureFiyat, _imgSurePara, KYTSure.Bitti, KYTSure.Fiyat);
        _btnSure.image.color = !KYTSure.Bitti && KYTCoin.Toplam >= KYTSure.Fiyat ? _renkAlinir : _renkYetmez;
        for (int i = 0; i < _bloklar.Length; i++)
            _bloklar[i].Yaz(KYTBlok.ElmasIster(KYTBlok.SATILAN[i]) ? _resimElmas : _resimCoin, _renkAlinir, _renkYetmez);
        for (int i = 0; i < _btnAl.Length; i++)
        {
            Esya e = (Esya)i;
            _txtFiyat[i].text = "" + KYTEsya.Fiyat(e);
            _txtAdet[i].text = "x" + KYTEsya.Adet(e);
            _btnAl[i].image.color = KYTCoin.Toplam >= KYTEsya.Fiyat(e) ? _renkAlinir : _renkYetmez;
        }
    }

    void Kapat()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Destroy(gameObject);
    }
}
