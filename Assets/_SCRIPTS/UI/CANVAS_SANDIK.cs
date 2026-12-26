using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Sandık penceresi: sandık sarsılır, açılır, içinden çıkan özellik tanıtılır. Oyun durmuşken oynar (gerçek zaman).
public class CANVAS_SANDIK : MonoBehaviour
{
    [SerializeField] TMP_Text _txtBaslik, _txtAd, _txtAciklama;
    [SerializeField] Image _sandik, _isik, _odul;
    [SerializeField] Sprite _resimAcik;
    [SerializeField] Button _btnDevam;
    [Header("SandikOdul sırasıyla")]
    [SerializeField] Sprite[] _oduller;

    static readonly string[] AD = { "BOMB", "FREEZE", "RADAR", "DIAMONDS", "LAND", "NEW BLOCKS", "MORE TIME" };
    static readonly string[] ACIKLAMA =
    {
        "PUT A BLOCK IN THE WRONG PLACE?\nBLOW IT UP!",
        "STOPS THE TIMER FOR ONE BLOCK\nNEW UPGRADE: SLOW CUBE",
        "ALL THREATS MISS YOU\nFOR 5 FLOORS",
        "+5 DIAMONDS FOR YOU!\nNEW UPGRADE: FIND DIAMONDS",
        "WIDEN YOUR BASE TILE BY TILE\nNOW IN THE SHOP",
        "WOOD AND LOG ARE YOURS!\nNEW UPGRADE: COLOR COINS",
        "GET EXTRA TIME FOR EVERY BLOCK\nNOW IN THE SHOP"
    };
    const float SARSINTI = 0.9f;

    bool _acildi;

    private void Awake() { _btnDevam.onClick.AddListener(Kapat); }
    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    public void Goster(SandikOdul odul)
    {
        _txtAd.text = AD[(int)odul];
        _txtAciklama.text = ACIKLAMA[(int)odul];
        _odul.sprite = _oduller[(int)odul];
        _txtAd.alpha = _txtAciklama.alpha = 0;
        _odul.gameObject.SetActive(false);
        _isik.gameObject.SetActive(false);
        _btnDevam.gameObject.SetActive(false);
        SoundBox.instance.PlayOneShot(NamesOfSound.sandik);
        _sandik.transform.DOShakeRotation(SARSINTI, new Vector3(0, 0, 14), 18, 90, false).SetDelay(0.3f).SetUpdate(true).SetLink(gameObject).OnComplete(Ac);
    }

    void Ac()
    {
        _acildi = true;
        _txtBaslik.text = "UNLOCKED!";
        _sandik.sprite = _resimAcik;
        _sandik.transform.localRotation = Quaternion.identity;
        _sandik.transform.DOPunchScale(new Vector3(0.15f, 0.25f, 0), 0.4f, 5, 0.5f).SetUpdate(true).SetLink(gameObject);
        SoundBox.instance.PlayOneShot(NamesOfSound.KazandiTada);
        STTitresim.Yerlesme();

        _isik.gameObject.SetActive(true);
        _isik.transform.localScale = Vector3.zero;
        _isik.transform.DOScale(1, 0.4f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        _isik.transform.DORotate(new Vector3(0, 0, -360), 12f, RotateMode.FastBeyond360).SetEase(Ease.Linear).SetLoops(-1).SetUpdate(true).SetLink(gameObject);

        Vector3 yer = _odul.transform.position;
        _odul.gameObject.SetActive(true);
        _odul.transform.position = _sandik.transform.position;
        _odul.transform.localScale = Vector3.one * 0.2f;
        _odul.transform.DOMove(yer, 0.5f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        _odul.transform.DOScale(1, 0.5f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        _txtAd.DOFade(1, 0.3f).SetDelay(0.35f).SetUpdate(true).SetLink(gameObject);
        _txtAciklama.DOFade(1, 0.3f).SetDelay(0.45f).SetUpdate(true).SetLink(gameObject);
        // Düğme biraz sonra gelir: hızlı dokunan oyuncu ödülü görmeden kapatmasın
        DOVirtual.DelayedCall(0.7f, () => _btnDevam.gameObject.SetActive(true)).SetUpdate(true).SetLink(gameObject);
    }

    void Kapat()
    {
        if (!_acildi) return;
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Destroy(gameObject);
    }
}
