using UnityEngine;
using TMPro;
using DG.Tweening;

// Yeni bölgeye girince adını yazar; sandıklar bitince sıradaki bilinmeyen bölgenin katını gösterir.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız bölge duyurusu ve elması olmaz.
public class BOLGE : MonoBehaviour
{
    [SerializeField] CanvasGroup _duyuru;
    [SerializeField] TMP_Text _txtUst, _txtAd, _txtOdul, _txtSiradaki;
    [Tooltip("Bu kadar kat kala geri sayım başlar")]
    [SerializeField] [Range(1, 10)] int _geriSayim = 3;
    [SerializeField] [Range(1f, 6f)] float _sure = 2.6f;

    int _yukseklik = 0;

    public bool Duyuruyor => _duyuru.gameObject.activeSelf;

    private void Awake()
    {
        _duyuru.gameObject.SetActive(false);
        Yaz();
    }

    public void SetYukseklik(int yukseklik)
    {
        if (yukseklik == _yukseklik) return;
        int onceki = _yukseklik;
        _yukseklik = yukseklik;
        for (int i = KYTBolge.Adet - 1; i >= 0; i--)
            if (onceki < KYTBolge.Kat(i) && yukseklik >= KYTBolge.Kat(i))
            {
                Duyur(i, KYTBolge.Gir(i));
                break;
            }
        Yaz();
        int kalan = KYTBolge.SiradakiKat - yukseklik;
        if (KYTSandik.Bitti && kalan > 0 && kalan <= _geriSayim) GameManager.instantiate.Yazi("??? IN " + kalan);
    }

    void Yaz()
    {
        bool goster = KYTSandik.Bitti && !KYTBolge.HepsiBulundu;
        _txtSiradaki.gameObject.SetActive(goster);
        if (goster) _txtSiradaki.text = "??? AT " + KYTBolge.SiradakiKat;
    }

    void Duyur(int no, bool yeni)
    {
        _txtUst.text = yeni ? "NEW ZONE!" : "ENTERING";
        _txtAd.text = KYTBolge.Ad(no);
        _txtOdul.text = yeni ? "+" + KYTBolge.ELMAS + " DIAMONDS" : "";
        SoundBox.instance.PlayOneShot(yeni ? NamesOfSound.KazandiTada : NamesOfSound.KazandiSucsses);
        _duyuru.DOKill();
        _duyuru.gameObject.SetActive(true);
        _duyuru.alpha = 0;
        _duyuru.DOFade(1, 0.25f).SetLink(gameObject);
        _duyuru.DOFade(0, 0.5f).SetDelay(_sure).SetLink(gameObject).OnComplete(() => _duyuru.gameObject.SetActive(false));
        Transform t = _txtAd.transform;
        t.DOKill();
        t.localScale = Vector3.one * 1.8f;
        t.DOScale(1, 0.45f).SetEase(Ease.OutBack).SetLink(gameObject);
    }
}
