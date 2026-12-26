using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Görev penceresi: günlük bedava coin, günlük ve haftalık görevler. Ana menüden açılır.
public class CANVAS_GOREV : MonoBehaviour
{
    [SerializeField] Button _btnGeri;
    [SerializeField] TMP_Text _txtCoin, _txtElmas, _txtSure;
    [SerializeField] GameObject _elmasKutu;
    [Header("Sekmeler: günlük, haftalık")]
    [SerializeField] Button[] _btnSekme;
    [SerializeField] GameObject[] _sekmeIsareti;
    [Header("Satırlar: hediye (yalnız günlük), üç görev, hepsi")]
    [SerializeField] GOREV_SATIR _hediye;
    [SerializeField] GOREV_SATIR[] _gorevler;
    [SerializeField] GOREV_SATIR _hepsi;
    [SerializeField] Sprite _resimCoin, _resimElmas;
    [SerializeField] Color _renkSekme = new Color(0.36f, 0.4f, 0.62f), _renkSekmeAcik = new Color(1f, 0.68f, 0.2f);
    [SerializeField] Color _renkHazir = new Color(0.4f, 0.8f, 0.35f), _renkBekler = new Color(0.55f, 0.58f, 0.68f);

    bool _haftalik;

    private void Awake()
    {
        _btnGeri.onClick.AddListener(Kapat);
        for (int i = 0; i < _btnSekme.Length; i++)
        {
            bool h = i == 1;
            _btnSekme[i].onClick.AddListener(() =>
            {
                SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
                _haftalik = h;
                Yaz();
            });
        }
        _hediye.Kur(() => Alindi(KYTGunluk.HediyeAl(), false));
        for (int i = 0; i < _gorevler.Length; i++)
        {
            int no = i;
            _gorevler[i].Kur(() => Alindi(KYTGorev.Al(_haftalik, no), false), () => Degistir(no));
        }
        _hepsi.Kur(() => Alindi(KYTGorev.HepsiniAl(_haftalik), KYTGorev.HepsiElmas));
        _elmasKutu.SetActive(KYTSandik.Acik(SandikOdul.Elmas));
        Yaz();
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Alindi(bool oldu, bool elmas)
    {
        SoundBox.instance.PlayOneShot(!oldu ? NamesOfSound.fail : elmas ? NamesOfSound.KazandiTada : NamesOfSound.coin);
        Yaz();
        if (!oldu) return;
        Transform t = elmas ? _txtElmas.transform : _txtCoin.transform;
        t.DOKill(true);
        t.DOPunchScale(Vector3.one * 0.35f, 0.35f, 6, 0.6f).SetUpdate(true).SetLink(gameObject);
    }

    void Degistir(int no)
    {
        bool h = _haftalik;
        REKLAM.Izlet(() =>
        {
            bool oldu = KYTGorev.Degistir(h, no);
            SoundBox.instance.PlayOneShot(oldu ? NamesOfSound.KazandiSucsses : NamesOfSound.fail);
            if (!this) return;
            Yaz();
            if (oldu) _gorevler[no].transform.DOPunchScale(Vector3.one * 0.06f, 0.3f, 6, 0.6f).SetUpdate(true).SetLink(gameObject);
        });
    }

    void Yaz()
    {
        _txtCoin.text = "" + KYTCoin.Toplam;
        _txtElmas.text = "" + KYTElmas.Toplam;
        for (int i = 0; i < _btnSekme.Length; i++)
        {
            _btnSekme[i].image.color = i == 1 == _haftalik ? _renkSekmeAcik : _renkSekme;
            _sekmeIsareti[i].SetActive(i == 1 ? KYTGorev.OdulVar(true) : KYTGorev.OdulVar(false) || KYTGunluk.HediyeHazir);
        }

        bool hazir = KYTGunluk.HediyeHazir;
        _hediye.gameObject.SetActive(!_haftalik);
        _hediye.Yaz("DAILY GIFT", hazir ? "FREE COINS EVERY DAY" : "COME BACK TOMORROW",
            0, _resimCoin, KYTGunluk.HEDIYE, hazir, !hazir, _renkHazir, _renkBekler);

        KYTGorev.Liste l = KYTGorev.Getir(_haftalik);
        int biten = 0;
        for (int i = 0; i < _gorevler.Length; i++)
        {
            KYTGorev.Gorev g = l.gorevler[i];
            if (g.Bitti) biten++;
            _gorevler[i].Yaz(KYTGorev.Yazi(g), g.ilerleme + "/" + g.hedef, (float)g.ilerleme / g.hedef, _resimCoin, g.odul, g.Bitti, g.alindi, _renkHazir, _renkBekler);
            _gorevler[i].DegistirGoster(REKLAM.Var && KYTGorev.Degisebilir(_haftalik, i));
        }
        _hepsi.Yaz("FINISH ALL 3", biten + "/" + l.gorevler.Count, (float)biten / l.gorevler.Count, KYTGorev.HepsiElmas ? _resimElmas : _resimCoin,
            KYTGorev.HepsiOdulu(_haftalik), l.HepsiBitti, l.hepsiAlindi, _renkHazir, _renkBekler);
        _txtSure.text = (_haftalik ? "NEW TASKS EVERY MONDAY" : "NEW TASKS EVERY DAY") + (REKLAM.Var ? "  -  SWAPS LEFT: " + KYTGorev.DegistirmeKalan(_haftalik) : "");
    }

    void Kapat()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Destroy(gameObject);
    }
}
