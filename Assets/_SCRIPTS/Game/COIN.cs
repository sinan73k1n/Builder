using System.Collections;
using UnityEngine;
using DG.Tweening;

// Arada bir son küpün boş yüzlerinden birinde coin belirir. Parlayan küp oradayken konursa alınır,
// başka yüze konursa kaybolur. Çoğunlukla yan yüzde çıkar: almak dengeyi zorlar, asıl karar budur.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız coin çıkmaz.
public class COIN : MonoBehaviour
{
    [SerializeField] Transform _para;
    [Header("Az bulunanlar: yeşil, mavi, mor, kırmızı coin ve elmas (dükkândan açılır)")]
    [SerializeField] Material[] _renkli;
    [SerializeField] Material _elmasMalzeme;
    [SerializeField] Mesh _elmasModel;
    [SerializeField] [Range(0f, 1f)] float _yanYuzSansi = 0.8f;
    [SerializeField] float _donus = 150;

    // Küpün hangi yüzlerinin dolu olduğu, sensörler ilk fizik adımında baktıktan sonra belli olur
    const float SENSOR_SURESI = 0.22f;

    static readonly Color SARI = new Color(1f, 0.78f, 0.2f), ELMAS = new Color(0.45f, 0.9f, 1f);
    static readonly Color[] RENKLER = { new Color(0.35f, 0.9f, 0.35f), new Color(0.3f, 0.6f, 1f), new Color(0.75f, 0.4f, 1f), new Color(1f, 0.3f, 0.25f) };

    MeshRenderer _cizici;
    MeshFilter _model;
    Material _sari;
    Mesh _coinModel;
    CANVAS_UI _canvasUI;
    EFEKTLER _efektler;
    Cube _kup;
    FaceOfCube _yuz;
    int _kalan, _deger, _renk, _verilen, _hazirKat;
    bool _bitti, _elmasMi;

    public int Toplanan { get; private set; }
    public int ToplananElmas { get; private set; }

    private void Awake()
    {
        _canvasUI = FindObjectOfType<CANVAS_UI>();
        _efektler = FindObjectOfType<EFEKTLER>();
        _cizici = _para.GetComponent<MeshRenderer>();
        _model = _para.GetComponent<MeshFilter>();
        _sari = _cizici.sharedMaterial;
        _coinModel = _model.sharedMesh;
        _kalan = KYTYukseltme.CoinAraligi();
        _para.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (_para.gameObject.activeSelf && !GameManager.instantiate.Buzlu) _para.Rotate(0, _donus * Time.deltaTime, 0, Space.Self);
    }

    // Blok konmadan hemen önce: coin bu yüzdeyse alınır, değilse kaçar
    public void BlokKonuyor(Cube kup, FaceOfCube yuz)
    {
        if (!_kup) return;
        bool alindi = _kup == kup && _yuz == yuz;
        string onYazi = "";
        if (!alindi && KYTYukseltme.MiknatisCekti())
        {
            alindi = true;
            onYazi = "MAGNET\n";
        }
        _kup = null;
        if (alindi)
        {
            Vector3 yer = _para.position;
            Kaldir(0);
            KYTGorev.CoinAlindi();
            if (_elmasMi) ElmasKazan(yer, onYazi);
            else Kazan(_deger, yer, onYazi + (_renk < 0 ? "" : "x" + KYTYukseltme.RenkCarpani(_renk) + "\n"), _renk);
        }
        else Kaldir(0.2f);
    }

    public void BlokKondu(Cube kup, int yukseklik)
    {
        if (_bitti || --_kalan > 0) return;
        _kalan = KYTYukseltme.CoinAraligi();
        StopAllCoroutines();
        _elmasMi = KYTYukseltme.ElmasCikti();
        _renk = _elmasMi ? -1 : KYTYukseltme.CoinRengi();
        StartCoroutine(Belir(kup, KYTCoin.YuzDegeri(yukseklik) * KYTYukseltme.RenkCarpani(_renk)));
    }

    // Coin kazandıran her şey buradan geçer
    public void Kazan(int adet, Vector3 yer, string onYazi = "", int renk = -1)
    {
        Toplanan += adet;
        KYTCoin.Ekle(adet);
        SoundBox.instance.PlayOneShot(NamesOfSound.coin);
        if (_canvasUI) _canvasUI.CoinKazanildi(Toplanan, onYazi + "+" + adet, yer);
        if (_efektler) _efektler.CoinAlindi(yer, renk < 0 ? SARI : RENKLER[renk]);
    }

    void ElmasKazan(Vector3 yer, string onYazi)
    {
        ToplananElmas++;
        KYTElmas.Ekle(1);
        SoundBox.instance.PlayOneShot(NamesOfSound.KazandiSucsses);
        if (_canvasUI) _canvasUI.Yazi(onYazi + "+1 DIAMOND", yer);
        if (_efektler) _efektler.CoinAlindi(yer, ELMAS);
    }

    // Coinin durduğu küp gitti
    public void Iptal()
    {
        _kup = null;
        StopAllCoroutines();
        Kaldir(0);
    }

    // Oyun bitince yükseklik ödülünü ekler ve döndürür
    public int Bitir(int yukseklik, bool haritasiz)
    {
        _bitti = true;
        Iptal();
        // Devam edilen oyunda ödül ikinci kez verilmez, yalnız artan kısmı eklenir
        int odul = KYTCoin.YukseklikOdulu(yukseklik, haritasiz);
        int hazir = KYTCoin.YukseklikOdulu(_hazirKat, haritasiz);
        KYTCoin.Ekle(odul - hazir - _verilen);
        _verilen = Mathf.Max(_verilen, odul - hazir);
        return _verilen;
    }

    public void Devam() { _bitti = false; }

    // Hazır gelen katların yükseklik ödülü yoktur
    public void HazirKat(int kat) { _hazirKat = kat; }

    IEnumerator Belir(Cube kup, int deger)
    {
        yield return new WaitForSeconds(SENSOR_SURESI);
        if (!kup || !GameManager.instantiate.SonKupMu(kup) || !kup.BosYuzSec(Random.value < _yanYuzSansi, out _yuz)) yield break;
        _kup = kup;
        _deger = deger;
        _model.sharedMesh = _elmasMi ? _elmasModel : _coinModel;
        _cizici.sharedMaterial = _elmasMi ? _elmasMalzeme : _renk < 0 ? _sari : _renkli[_renk];
        _para.DOKill();
        _para.SetParent(kup.transform, false);
        _para.localPosition = STCube.GetSpawnLocalPosFromFace(_yuz);
        _para.localRotation = Quaternion.identity;
        _para.localScale = Vector3.zero;
        _para.gameObject.SetActive(true);
        _para.DOScale(1, 0.25f).SetEase(Ease.OutBack).SetLink(_para.gameObject);
    }

    void Kaldir(float sure)
    {
        _para.DOKill();
        if (sure > 0)
        {
            _para.DOScale(0, sure).SetLink(_para.gameObject).OnComplete(() => Kaldir(0));
            return;
        }
        _para.gameObject.SetActive(false);
        _para.SetParent(transform, false);
    }
}
