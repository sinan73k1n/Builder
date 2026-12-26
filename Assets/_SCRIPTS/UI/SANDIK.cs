using System.Collections;
using UnityEngine;
using TMPro;
using DG.Tweening;

// Oyun ekranında sıradaki sandık ve ona kalan kat. Kata ulaşılınca oyunu durdurup sandık penceresini açar.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız yeni özellik açılmaz.
public class SANDIK : MonoBehaviour
{
    [SerializeField] GameObject _kutu;
    [SerializeField] TMP_Text _txtKalan;
    [SerializeField] CANVAS_SANDIK _pencere;
    [Tooltip("Bu kadar kat kala geri sayım başlar")]
    [SerializeField] [Range(1, 10)] int _geriSayim = 4;
    [SerializeField] Color _renk = Color.white, _renkYakin = new Color(1f, 0.82f, 0.28f);

    // Küpün yerine oturduğu görülsün, sonra pencere gelsin
    const float BEKLEME = 0.45f;

    int _yukseklik = -1;
    bool _aciliyor;

    private void Awake() { Yaz(0); }

    public void SetYukseklik(int yukseklik)
    {
        if (yukseklik == _yukseklik) return;
        bool ilk = _yukseklik < 0;
        _yukseklik = yukseklik;
        Yaz(yukseklik);
        if (KYTSandik.Bitti) return;
        int kalan = KYTSandik.SiradakiKat - yukseklik;
        if (kalan <= 0)
        {
            if (!_aciliyor) StartCoroutine(Ac());
            return;
        }
        if (ilk || kalan > _geriSayim) return;
        GameManager.instantiate.Yazi("CHEST IN " + kalan);
        _kutu.transform.DOKill(true);
        _kutu.transform.DOPunchScale(Vector3.one * 0.4f, 0.4f, 6, 0.6f).SetLink(_kutu);
    }

    // Kule sandık katında yıkılıp devam edildiyse sandık yine açılsın
    public void Devam() { _yukseklik = -1; }

    IEnumerator Ac()
    {
        _aciliyor = true;
        while (!KYTSandik.Bitti && _yukseklik >= KYTSandik.SiradakiKat)
        {
            yield return new WaitForSeconds(BEKLEME);
            // Kule o arada yıkıldıysa sandık açılmaz, sonraki oyunda yine bekler
            GameManager gm = GameManager.instantiate;
            if (!gm.OyunSuruyor) break;
            gm.SetSandikAcik(true);
            CANVAS_SANDIK pencere = Instantiate(_pencere);
            pencere.Goster(KYTSandik.Ac());
            while (pencere) yield return null;
            gm.SetSandikAcik(false);
            Yaz(_yukseklik);
        }
        _aciliyor = false;
    }

    void Yaz(int yukseklik)
    {
        _kutu.SetActive(!KYTSandik.Bitti);
        if (KYTSandik.Bitti) return;
        int kalan = Mathf.Max(0, KYTSandik.SiradakiKat - yukseklik);
        _txtKalan.text = "" + kalan;
        _txtKalan.color = kalan <= _geriSayim ? _renkYakin : _renk;
    }
}
