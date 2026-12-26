using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Dükkân penceresi: ana menüden açılır, coin ve elmasla toprak ve eşya satar.
public class CANVAS_DUKKAN : MonoBehaviour
{
    [SerializeField] Button _btnGeri;
    [SerializeField] TMP_Text _txtCoin, _txtElmas;
    [Header("Toprak: tek tek kare, önce coin sonra elmas")]
    [SerializeField] Button _btnToprak;
    [SerializeField] Image _imgToprakPara;
    [SerializeField] TMP_Text _txtToprakFiyat, _txtToprakAdet;
    [SerializeField] Transform _toprakPlani;
    [SerializeField] Sprite _resimCoin, _resimElmas;
    [Header("Esya sırasıyla: bomba, zaman, radar")]
    [SerializeField] Button[] _btnAl;
    [SerializeField] TMP_Text[] _txtFiyat, _txtAdet;
    [Header("Kilit örtüleri: bomba, zaman, radar, toprak")]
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
        _btnGeri.onClick.AddListener(Kapat);
        SandikOdul[] satir = { SandikOdul.Bomba, SandikOdul.Zaman, SandikOdul.Radar, SandikOdul.Toprak };
        for (int i = 0; i < satir.Length; i++)
        {
            _kilitler[i].SetActive(!KYTSandik.Acik(satir[i]));
            _txtKilit[i].text = "???\n<size=60%>CHEST AT HEIGHT " + KYTSandik.Kat(satir[i]) + "</size>";
        }
        bool elmas = KYTSandik.Acik(SandikOdul.Elmas);
        _elmasKutu.SetActive(elmas);
        _elmasIpucu.SetActive(elmas);
        if (!elmas) ((RectTransform)_txtCoin.transform.parent).anchoredPosition *= Vector2.up; // tek para: ortada dursun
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
        _imgToprakPara.gameObject.SetActive(!KYTZemin.Bitti);
        _imgToprakPara.sprite = KYTZemin.ElmasIster ? _resimElmas : _resimCoin;
        _txtToprakFiyat.text = KYTZemin.Bitti ? "MAX" : "" + KYTZemin.Fiyat;
        _txtToprakFiyat.rectTransform.anchoredPosition = new Vector2(KYTZemin.Bitti ? -52 : -28, 0); // MAX yazısında para simgesi yok
        _btnToprak.image.color = KYTZemin.Yeter ? _renkAlinir : _renkYetmez;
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
