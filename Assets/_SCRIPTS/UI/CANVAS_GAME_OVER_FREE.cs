using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
public class CANVAS_GAME_OVER_FREE : MonoBehaviour
{
    [SerializeField] float _delay = 0.2f;
    [SerializeField] Button _btnRestart, _btnMainMenu, _btnPaylas;
    [SerializeField] TMP_Text _txtBaslik, _txtYukseklik, _txtBlok, _txtEnYuksek, _txtEnCokBlok;
    [SerializeField] CanvasGroup _grup;
    [SerializeField] TMP_Text _txtCoinKazanc, _txtCoinToplam;
    [SerializeField] GameObject _elmasKutu;
    [SerializeField] TMP_Text _txtElmasKazanc, _txtSandik, _txtGorev, _txtHaritasiz;
    [Tooltip("Reklamla ikiye katla: reklam varsa ve coin kazanıldıysa açılır")]
    [SerializeField] Button _btnX2;
    int _coinKazanc, _yukseklik, _blok;
    bool _katlandi;

    private void Awake()
    {
        _btnRestart.onClick.AddListener(() =>
        {
            StartCoroutine(GoToScene(Scenes.Restart));

        });
        _btnMainMenu.onClick.AddListener(() =>
        {
            StartCoroutine(GoToScene(Scenes.MainMenu));

        });
        _btnPaylas.gameObject.SetActive(PAYLASIM.Hazir);
        _btnPaylas.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            PAYLASIM.Paylas(_yukseklik, _blok);
        });
        _btnX2.onClick.AddListener(() => REKLAM.Izlet(CoinIkiyeKatla));

    }

    private void OnEnable() { GERI_TUSU.Ekle(this, () => _btnMainMenu.onClick.Invoke()); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    public void SetSkor(int yukseklik, int blok, int enYuksek, int enCokBlok, bool rekorYukseklik, bool rekorBlok)
    {
        bool rekor = rekorYukseklik || rekorBlok;
        _yukseklik = yukseklik;
        _blok = blok;
        // Rekor kutlaması bitsin, sonra: pencere bu sürede kapandıysa istenmez
        if (DEGERLENDIRME.Zamani(yukseklik, rekorYukseklik)) DOVirtual.DelayedCall(2.5f, DEGERLENDIRME.Iste).SetUpdate(true).SetLink(gameObject);
        // Sandıklar bitince aynı satırda kumbara yazar
        _txtSandik.gameObject.SetActive(!KYTSandik.Bitti || KYTKumbara.Var);
        _txtSandik.text = !KYTSandik.Bitti ? "NEXT CHEST AT HEIGHT " + KYTSandik.SiradakiKat
            : KYTKumbara.Acilir ? "DIAMOND BANK IS READY IN THE SHOP!" : "DIAMOND BANK: " + KYTKumbara.Dolu + "/" + KYTKumbara.EN_COK;
        var gunluk = KYTGorev.Getir(false);
        bool odul = KYTGorev.OdulVar(false) || KYTGorev.OdulVar(true);
        _txtGorev.text = odul ? "TASK REWARD WAITING IN THE MENU!" : "TODAY'S TASKS: " + gunluk.gorevler.FindAll(g => g.Bitti).Count + "/" + gunluk.gorevler.Count;
        _txtGorev.color = odul ? Color.white : _txtSandik.color;
        if (rekor) SoundBox.instance.PlayOneShot(NamesOfSound.KazandiTada);
        if (_txtBaslik)
        {
            _txtBaslik.text = rekor ? "NEW BEST!" : "GAME OVER";
            _txtBaslik.transform.DOPunchScale(Vector3.one * 0.25f, 0.6f, 5, 0.5f).SetUpdate(true).SetLink(gameObject);
        }
        if (_txtEnYuksek) _txtEnYuksek.text = "BEST: " + enYuksek;
        if (_txtEnCokBlok) _txtEnCokBlok.text = "BEST: " + enCokBlok;
        SayarakYaz(_txtYukseklik, yukseklik, rekorYukseklik);
        SayarakYaz(_txtBlok, blok, rekorBlok);
        if (_grup)
        {
            _grup.alpha = 0;
            _grup.DOFade(1, 0.25f).SetUpdate(true).SetLink(gameObject);
        }
    }

    // Coinler kayda çoktan işlendi, burada yalnız gösterilir
    public void SetCoin(int toplanan, int yukseklikOdulu, bool haritasiz)
    {
        _txtHaritasiz.gameObject.SetActive(haritasiz && yukseklikOdulu > 0);
        _txtHaritasiz.text = "NO MAP +" + KYTCoin.HARITASIZ_YUZDE + "%";
        _coinKazanc = toplanan + yukseklikOdulu;
        _btnX2.gameObject.SetActive(REKLAM.Var && _coinKazanc > 0);
        CoinYaz(0);
    }

    // Elmas her oyunda gelmez; kazanılmadıysa yeri boş kalır
    public void SetElmas(int kazanilan)
    {
        _elmasKutu.SetActive(kazanilan > 0);
        _txtElmasKazanc.text = "+" + kazanilan;
        if (kazanilan > 0) _elmasKutu.transform.DOPunchScale(Vector3.one * 0.35f, 0.6f, 5, 0.5f).SetDelay(0.7f).SetUpdate(true).SetLink(gameObject);
    }

    // Pencere reklam sırasında kapansa da coin verilir; ikinci kez verilmez
    void CoinIkiyeKatla()
    {
        if (_katlandi) return;
        _katlandi = true;
        if (!this)
        {
            KYTCoin.Ekle(_coinKazanc);
            return;
        }
        _btnX2.gameObject.SetActive(false);
        KYTCoin.Ekle(_coinKazanc);
        int onceki = _coinKazanc;
        _coinKazanc *= 2;
        CoinYaz(onceki);
    }

    void CoinYaz(int bastan)
    {
        _txtCoinToplam.text = "TOTAL\n" + KYTCoin.Toplam;
        _txtCoinToplam.gameObject.SetActive(!_btnX2.gameObject.activeSelf); // ikisi aynı yeri kullanır
        _txtCoinKazanc.text = "+" + bastan;
        DOVirtual.Float(bastan, _coinKazanc, 0.7f, v => _txtCoinKazanc.text = "+" + Mathf.RoundToInt(v)).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
    }

    void SayarakYaz(TMP_Text txt, int hedef, bool rekor)
    {
        if (!txt) return;
        if (rekor) txt.color = Color.white;
        txt.text = "0";
        DOVirtual.Float(0, hedef, 0.7f, v => txt.text = "" + Mathf.RoundToInt(v)).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
    }

    IEnumerator GoToScene(Scenes scene)
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        DOTween.KillAll();
        yield return new WaitForSecondsRealtime(_delay);
        STSceneManager.GoTo(scene);
    }
}
