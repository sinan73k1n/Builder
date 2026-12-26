using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Kule yıkılınca, oyun sonu penceresinden önce: elmasla birkaç blok öncesinden devam etme teklifi.
public class CANVAS_DEVAM : MonoBehaviour
{
    public const int KISA = 5, UZUN = 10;
    const int KISA_FIYAT = 5, UZUN_FIYAT = 25;
    const int EN_AZ_KAT = 10;       // alçak kulede teklif edilmez: baştan başlamak daha kolay
    const float DOKUNMA_GECIKMESI = 0.7f;

    [SerializeField] Button _btnKisa, _btnUzun, _btnBitir;
    [Tooltip("Reklamla kısa devam: reklam gelene kadar prefab'da gizli")]
    [SerializeField] Button _btnReklam;
    [SerializeField] TMP_Text _txtAciklama, _txtElmas, _txtKisa, _txtUzun, _txtKisaFiyat, _txtUzunFiyat;
    [SerializeField] Color _renkYetmez = new Color(0.55f, 0.58f, 0.68f);

    [Tooltip("Elması yetmeyene açılan pencere; gerçek para mağazası da buraya gelecek")]
    [SerializeField] CANVAS_ELMAS _elmasPenceresi;

    int _blok;
    float _acilis;

    // -1 = karar bekleniyor, 0 = oyun bitti, diğerleri = kaç blok geri
    public int Secim { get; private set; } = -1;

    // Elması yetmeyene de çıkar: fiyata dokununca elmas penceresi açılır
    public static bool Teklif(int blok, int yukseklik) =>
        KYTSandik.Acik(SandikOdul.Elmas) && blok > KISA && yukseklik >= EN_AZ_KAT;

    public void Kur(int blok, int yukseklik)
    {
        _blok = blok;
        _acilis = Time.unscaledTime;
        _txtAciklama.text = "YOUR TOWER FELL AT HEIGHT " + yukseklik;
        _txtElmas.text = "" + KYTElmas.Toplam;
        Hazirla(_btnKisa, _txtKisa, _txtKisaFiyat, KISA, KISA_FIYAT);
        Hazirla(_btnUzun, _txtUzun, _txtUzunFiyat, UZUN, UZUN_FIYAT);
        _btnReklam.onClick.AddListener(ReklamlaDevam);
        _btnBitir.onClick.AddListener(Bitir);
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, Bitir); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Hazirla(Button btn, TMP_Text yazi, TMP_Text yaziFiyat, int geri, int fiyat)
    {
        yazi.text = geri + " BLOCKS BACK";
        yaziFiyat.text = "" + fiyat;
        if (KYTElmas.Toplam < fiyat || _blok <= geri) btn.image.color = _renkYetmez;
        btn.onClick.AddListener(() =>
        {
            if (Erken) return;
            if (_blok <= geri || !KYTElmas.Harca(fiyat))
            {
                if (_blok > geri && _elmasPenceresi) Instantiate(_elmasPenceresi).Kur(fiyat);
                SoundBox.instance.PlayOneShot(NamesOfSound.fail);
                _txtElmas.transform.DOKill(true);
                _txtElmas.transform.DOPunchScale(Vector3.one * 0.3f, 0.3f, 6, 0.6f).SetUpdate(true).SetLink(gameObject);
                return;
            }
            Sec(geri);
        });
    }

    // Hızlı dokunan oyuncu pencereyi görmeden elmas harcamasın
    bool Erken => Secim >= 0 || Time.unscaledTime - _acilis < DOKUNMA_GECIKMESI;

    // Reklam eklenince: önce reklam izletilir, ödül onaylanınca burası çağrılır
    void ReklamlaDevam() { if (!Erken) Sec(KISA); }

    void Bitir()
    {
        if (Erken) return;
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Secim = 0;
    }

    void Sec(int geri)
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.KazandiTada);
        Secim = geri;
    }
}
