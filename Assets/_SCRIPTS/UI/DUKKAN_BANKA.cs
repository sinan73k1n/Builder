using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Dükkânın BANK sekmesi: reklamla coin, elmas bozdurma, gerçek parayla coin / elmas ve reklamları kaldırma.
// Reklam ya da mağaza yokken ilgili satırlar hiç görünmez.
public class DUKKAN_BANKA : MonoBehaviour
{
    [SerializeField] BANKA_SATIR _ornek;
    [SerializeField] RectTransform _liste;
    [SerializeField] Sprite _resimCoin, _resimElmas, _resimReklam, _resimReklamsiz, _resimKumbara;
    [Tooltip("Ucuzdan pahalıya: tek, üçlü, deste, dolu sandık")]
    [SerializeField] Sprite[] _coinPaketleri, _elmasPaketleri;
    [SerializeField] Color _renkAlinir = new Color(0.4f, 0.8f, 0.35f), _renkYetmez = new Color(0.55f, 0.58f, 0.68f), _renkParali = new Color(1f, 0.68f, 0.2f);

    const float ARALIK = 150;
    static readonly float[] PAKET_BOYU = { 54, 100, 114, 118 };

    BANKA_SATIR _reklam, _bozdur, _kumbara;
    readonly Dictionary<Urun, BANKA_SATIR> _urunler = new Dictionary<Urun, BANKA_SATIR>();
    int _sira;

    // Gösterilecek hiçbir şey yoksa sekme de görünmez
    public static bool Var => REKLAM.Var || SATIS.Var || KYTSandik.Acik(SandikOdul.Elmas);

    private void Awake()
    {
        bool elmas = KYTSandik.Acik(SandikOdul.Elmas);
        if (REKLAM.Var) _reklam = Ekle(_resimReklam, 88, () => REKLAM.Izlet(() => Sonuc(KYTGunluk.ReklamOdulu(), _reklam)), () => KYTGunluk.ReklamKalan > 0);
        if (elmas) _bozdur = Ekle(_resimCoin, 80, () => Sonuc(KYTGunluk.Bozdur(), _bozdur), null);
        if (KYTKumbara.Var)
            _kumbara = Ekle(_resimKumbara, 104, () => SATIS.Al(Urun.Kumbara, () => Sonuc(true, _kumbara)), () => KYTKumbara.Acilir);
        if (SATIS.Var)
            for (Urun u = Urun.Reklamsiz; u <= Urun.Elmas4; u++)
            {
                // Elmasla tanışmamış oyuncuya elmas satılmaz
                if (SATIS.ElmasMi(u) && !elmas || !SATIS.Satilir(u)) continue;
                Urun urun = u;
                bool reklamsiz = u == Urun.Reklamsiz;
                int paket = reklamsiz ? 0 : ((int)u - 1) % 4;
                _urunler[u] = Ekle(reklamsiz ? _resimReklamsiz : (SATIS.ElmasMi(u) ? _elmasPaketleri : _coinPaketleri)[paket], reklamsiz ? 94 : PAKET_BOYU[paket],
                    () => SATIS.Al(urun, () => Sonuc(true, _urunler[urun])), () => urun != Urun.Reklamsiz || !SATIS.Reklamsiz);
            }
        foreach (var k in _urunler) k.Value.Etiket(SATIS.Avantaj(k.Key), SATIS.Tavsiye(k.Key));
        _ornek.gameObject.SetActive(false);
        _liste.sizeDelta = new Vector2(_liste.sizeDelta.x, _sira * ARALIK - 10);
    }

    private void OnEnable()
    {
        KYTCoin.Degisti += Yaz;
        KYTElmas.Degisti += Yaz;
        Yaz();
    }
    private void OnDisable()
    {
        KYTCoin.Degisti -= Yaz;
        KYTElmas.Degisti -= Yaz;
    }

    BANKA_SATIR Ekle(Sprite simge, float boy, System.Action al, System.Func<bool> olur)
    {
        BANKA_SATIR s = Instantiate(_ornek, _liste);
        s.gameObject.SetActive(true);
        ((RectTransform)s.transform).anchoredPosition = new Vector2(0, -(_sira++ + 0.5f) * ARALIK + 5);
        s.Kur(simge, boy, () =>
        {
            if (olur == null || olur()) al();
            else SoundBox.instance.PlayOneShot(NamesOfSound.fail);
        });
        return s;
    }

    // Reklam ya da ödeme sürerken pencere kapanmış olabilir: ödül yine verilir, yalnız gösterilmez
    void Sonuc(bool oldu, BANKA_SATIR satir)
    {
        SoundBox.instance.PlayOneShot(oldu ? NamesOfSound.coin : NamesOfSound.fail);
        if (!this) return;
        Yaz();
        if (!oldu) return;
        satir.Simge.DOKill(true);
        satir.Simge.DOPunchScale(Vector3.one * 0.3f, 0.3f, 6, 0.6f).SetUpdate(true).SetLink(gameObject);
    }

    void Yaz()
    {
        if (_reklam)
        {
            int kalan = KYTGunluk.ReklamKalan;
            _reklam.Yaz("+" + KYTGunluk.REKLAM_ODULU + " COINS", kalan > 0 ? kalan + " LEFT TODAY" : "COME BACK TOMORROW",
                SATIS.Reklamsiz ? "FREE" : "WATCH", null, kalan > 0 ? _renkAlinir : _renkYetmez);
        }
        if (_bozdur)
            _bozdur.Yaz("+" + KYTGunluk.BOZDUR_COIN + " COINS", "TRADE YOUR DIAMONDS", "" + KYTGunluk.BOZDUR_ELMAS, _resimElmas,
                KYTElmas.Toplam >= KYTGunluk.BOZDUR_ELMAS ? _renkAlinir : _renkYetmez);
        if (_kumbara)
            _kumbara.Yaz(KYTKumbara.Dolu + "/" + KYTKumbara.EN_COK, KYTKumbara.Acilir ? "DIAMOND BANK\nREADY TO OPEN!" : "PLAY TO FILL IT\nOPENS AT " + KYTKumbara.EN_AZ,
                SATIS.Fiyat(Urun.Kumbara), null, KYTKumbara.Acilir ? _renkParali : _renkYetmez);
        foreach (var k in _urunler)
        {
            bool sahip = k.Key == Urun.Reklamsiz && SATIS.Reklamsiz;
            if (k.Key == Urun.Reklamsiz) k.Value.Yaz("NO ADS", "GET AD REWARDS\nWITHOUT WATCHING", sahip ? "OWNED" : SATIS.Fiyat(k.Key), null, sahip ? _renkYetmez : _renkParali);
            else k.Value.Yaz(SATIS.Adet(k.Key).ToString("N0", System.Globalization.CultureInfo.InvariantCulture), SATIS.ElmasMi(k.Key) ? "DIAMONDS" : "COINS", SATIS.Fiyat(k.Key), null, _renkParali);
        }
    }
}
