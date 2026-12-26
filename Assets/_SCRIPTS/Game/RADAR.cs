using UnityEngine;

// Kullanıldığı kata konur; üstündeki birkaç kat boyunca gökyüzü tehditleri hep teğet geçer.
public class RADAR : MonoBehaviour
{
    [SerializeField] SpriteRenderer _cihaz, _halka;
    [Tooltip("Kaç kat yukarıyı kapsar")]
    [SerializeField] [Range(1, 30)] int _kapsamKat = 5;
    [Tooltip("Hiç yükselmeden yana dizen sonsuza dek korunmasın: bu kadar blokta da biter")]
    [SerializeField] [Range(1, 60)] int _kapsamBlok = 15;

    const float ONE_AL = 1f, HALKA_SURESI = 1.6f, HALKA_BOYU = 7f;

    Transform _kamera, _kule;
    Vector3 _yer;
    float _saat; // donunca ilerlemez
    int _sonKat, _sonBlok, _blokNo;

    public bool Acik { get; private set; }

    private void Awake()
    {
        _kamera = Camera.main.transform;
        _cihaz.gameObject.SetActive(false);
        _halka.gameObject.SetActive(false);
    }

    public bool Ac()
    {
        GameManager gm = GameManager.instantiate;
        if (Acik || !gm.OyunSuruyor) return false;
        Acik = true;
        _sonKat = gm.Yukseklik + _kapsamKat;
        _sonBlok = gm.BlokSayisi + _kapsamBlok;
        _kule = gm.Kule;
        Yerles(gm);
        _cihaz.color = Color.white;
        _cihaz.gameObject.SetActive(true);
        _halka.gameObject.SetActive(true);
        SoundBox.instance.PlayOneShot(NamesOfSound.radar);
        Ciz();
        return true;
    }

    private void LateUpdate()
    {
        if (!_cihaz.gameObject.activeSelf) return;
        GameManager gm = GameManager.instantiate;
        if (!gm.OyunSuruyor)
        {
            Acik = false;
            _cihaz.gameObject.SetActive(false);
            _halka.gameObject.SetActive(false);
            return;
        }
        // Üstünde durduğu küp koparsa havada kalmasın, kulenin yeni ucuna iner
        if (gm.BlokSayisi < _blokNo) Yerles(gm);
        if (Acik && (gm.Yukseklik > _sonKat || gm.BlokSayisi > _sonBlok))
        {
            // Cihaz kulede sönük kalır: nereye konduğu görünsün
            Acik = false;
            _cihaz.color = new Color(0.45f, 0.47f, 0.55f);
            _halka.gameObject.SetActive(false);
            SoundBox.instance.PlayOneShot(NamesOfSound.uyari);
            gm.Yazi("RADAR\nOUT OF RANGE");
        }
        Ciz();
    }

    void Yerles(GameManager gm)
    {
        _yer = _kule.InverseTransformPoint(gm.SonKupYeri);
        _blokNo = gm.BlokSayisi;
    }

    void Ciz()
    {
        Vector3 yer = _kule.TransformPoint(_yer) - _kamera.forward * ONE_AL;
        _cihaz.transform.SetPositionAndRotation(yer, _kamera.rotation);
        if (!Acik) return;
        if (!GameManager.instantiate.Buzlu) _saat += Time.deltaTime;
        float t = Mathf.Repeat(_saat / HALKA_SURESI, 1);
        _halka.transform.SetPositionAndRotation(yer, _kamera.rotation);
        _halka.transform.localScale = Vector3.one * Mathf.Lerp(0.5f, HALKA_BOYU, t) / _halka.sprite.bounds.size.y;
        _halka.color = new Color(1, 1, 1, (1 - t) * 0.7f);
    }
}
