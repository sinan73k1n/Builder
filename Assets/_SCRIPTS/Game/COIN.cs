using System.Collections;
using UnityEngine;
using DG.Tweening;

// Arada bir son küpün boş yüzlerinden birinde coin belirir. Parlayan küp oradayken konursa alınır,
// başka yüze konursa kaybolur. Çoğunlukla yan yüzde çıkar: almak dengeyi zorlar, asıl karar budur.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız coin çıkmaz.
public class COIN : MonoBehaviour
{
    [SerializeField] Transform _para;
    [Tooltip("İlk coin en erken bu blokta")]
    [SerializeField] [Range(2, 20)] int _ilkBlok = 4;
    [Tooltip("İki coin arasında geçen blok sayısı")]
    [SerializeField] [Range(1, 20)] int _enAz = 3, _enCok = 6;
    [SerializeField] [Range(0f, 1f)] float _yanYuzSansi = 0.8f;
    [SerializeField] float _donus = 150;

    // Küpün hangi yüzlerinin dolu olduğu, sensörler ilk fizik adımında baktıktan sonra belli olur
    const float SENSOR_SURESI = 0.22f;

    CANVAS_UI _canvasUI;
    EFEKTLER _efektler;
    Cube _kup;
    FaceOfCube _yuz;
    int _kalan, _deger;
    bool _bitti;

    public int Toplanan { get; private set; }

    private void Awake()
    {
        _canvasUI = FindObjectOfType<CANVAS_UI>();
        _efektler = FindObjectOfType<EFEKTLER>();
        _kalan = _ilkBlok - 1;
        _para.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (_para.gameObject.activeSelf) _para.Rotate(0, _donus * Time.deltaTime, 0, Space.Self);
    }

    // Blok konmadan hemen önce: coin bu yüzdeyse alınır, değilse kaçar
    public void BlokKonuyor(Cube kup, FaceOfCube yuz)
    {
        if (!_kup) return;
        bool alindi = _kup == kup && _yuz == yuz;
        _kup = null;
        if (alindi)
        {
            Vector3 yer = _para.position;
            Kaldir(0);
            Kazan(_deger, yer);
        }
        else Kaldir(0.2f);
    }

    public void BlokKondu(Cube kup, int yukseklik)
    {
        if (_bitti || --_kalan > 0) return;
        _kalan = Random.Range(_enAz, _enCok + 1);
        StopAllCoroutines();
        StartCoroutine(Belir(kup, KYTCoin.YuzDegeri(yukseklik)));
    }

    // Coin kazandıran her şey buradan geçer
    public void Kazan(int adet, Vector3 yer, string onYazi = "")
    {
        Toplanan += adet;
        KYTCoin.Ekle(adet);
        SoundBox.instance.PlayOneShot(NamesOfSound.coin);
        if (_canvasUI) _canvasUI.CoinKazanildi(Toplanan, onYazi + "+" + adet, yer);
        if (_efektler) _efektler.CoinAlindi(yer);
    }

    // Coinin durduğu küp gitti
    public void Iptal()
    {
        _kup = null;
        StopAllCoroutines();
        Kaldir(0);
    }

    // Oyun bitince yükseklik ödülünü ekler ve döndürür
    public int Bitir(int yukseklik)
    {
        _bitti = true;
        Iptal();
        int odul = KYTCoin.YukseklikOdulu(yukseklik);
        KYTCoin.Ekle(odul);
        return odul;
    }

    IEnumerator Belir(Cube kup, int deger)
    {
        yield return new WaitForSeconds(SENSOR_SURESI);
        if (!kup || !GameManager.instantiate.SonKupMu(kup) || !kup.BosYuzSec(Random.value < _yanYuzSansi, out _yuz)) yield break;
        _kup = kup;
        _deger = deger;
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
