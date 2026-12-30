using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Yükseldikçe kulenin ucuna doğru uçan tehditler: kimi çarpar, kimi sıyırıp geçer.
// Oyuncu sonunu ancak yaklaşınca anlar; ikisi de aynı yoldan gelir.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız gökyüzü tehlikesiz olur.
public class ENGELLER : MonoBehaviour
{
    // Kus: kendisi düşer · Balon: patlar, söner · Ucak: infilak eder, dumanla düşer · Uydu: takla atar
    // Goktasi: alevli infilak, kendisi yok olur · Ufo: tepede durur, küpleri ışınla çeker · Gemi: yanda durur, lazer atar
    // Asteroit: arka arkaya birkaç kaya, her birinin sonu ayrı · Firtina: çarpmaz, birkaç saniye görüşü örter
    // Filo: üç UFO yan yana durur, ışık aralarında dolaşır; yalnız ortadakinin ışını kuleye gelir
    // KaraDelik: hiç durmadan bir yandan öbürüne ağır ağır geçer; ters yana konan küpler onu yükseltir,
    // yeterince yükselmediyse kulenin üstünden geçerken uçtaki küpleri yutar
    public enum Etki { Kus, Balon, Ucak, Uydu, Goktasi, Ufo, Gemi, Asteroit, Firtina, Filo, KaraDelik }

    [System.Serializable]
    public class Tur
    {
        public string ad;
        [Tooltip("Resimler sağa bakar; birden fazlaysa sırayla gösterilir")] public Sprite[] kareler;
        public Etki etki;
        [Tooltip("Hangi yükseklikler arasında gelir")] public int enAz = 0, enCok = 9999;
        [Tooltip("Ekran genişliğine göre boyu")] [Range(0.02f, 0.5f)] public float boy = 0.1f;
        [Tooltip("Ekran dışından kuleye varış (sn)")] [Range(0.5f, 6f)] public float sure = 2.2f;
        [Tooltip("Geliş yüksekliği, kendi boyunun katı; eksi = aşağıdan")] public float gelisAz = 0.3f, gelisCok = 1f;
        [Tooltip("Düz çizgide, burnu gittiği yöne dönük (roket, göktaşı)")] public bool dalis = false;
        [Range(0f, 1f)] public float carpmaSansi = 0.4f;
        [Tooltip("Gücü: hepsi tuğlaysa götürdüğü küp. Sağlam bloktan daha azını götürür")] public int kup = 0;
        [Tooltip("Sıyırıp geçince verdiği coin; 0 = zararsız, uyarı da çıkmaz")] public int odul = 0;
        [Tooltip("Tek uyarıyla arka arkaya kaç tane gelir")] public int adet = 1;
    }

    // Uzay bölgesi engeli o oyunda ilk fırsatta gelir; sonra diğerleriyle karışır
    const int BOLGELER = 50;
    const float FIRTINA_SURESI = 6f, SALVO_ARASI = 0.25f;
    const float FILO_SECIM = 1.7f, FILO_ARALIK = 0.27f; // sn · ekran genişliğine göre
    const int FILO_ADIM = 12; // 3'ün katı: ışık son adımda seçilen UFO'da durur
    // Ekrana girişten kulenin ucuna varışı (sn) · ters yana ve kendine doğru konan küpün etkisi: 1 olunca üstten geçer
    const float DELIK_VARIS = 7f, DELIK_ITME = 0.5f, DELIK_CEKME = 0.25f;

    enum Asama { Bekle, Uyari, Ara, Firtina, Gelis, Delik, Isin, Gecis, Dusus }

    const float KARE_SURESI = 0.14f, PATLAMA_KARESI = 0.07f;
    const float ONE_AL = 1.2f;      // kulenin önünden geçsin
    public const int EN_GUCLU = 10; // uzay gemisi; KYTBlok.DAYANIK buna göre
    const float SIYIRMA = 0.9f;     // kulenin ucuyla arada kalan boşluk (küp)
    const float ASTEROIT_DONUS = 220f;
    const float UFO_YUKSEKLIK = 2.6f, ISIN_BASI = 0.4f;
    const int KALAN_EN_AZ = 3;      // bundan küçük kuleye dokunulmaz

    [SerializeField] Tur[] _turler;
    [Tooltip("İki tehdit arası bekleme (sn)")]
    [SerializeField] [Range(1f, 60f)] float _aralikEnAz = 9f, _aralikEnCok = 16f;
    [SerializeField] [Range(0f, 3f)] float _uyariSuresi = 1.1f;
    [SerializeField] SpriteRenderer _govde, _patlama, _isin;
    [SerializeField] Sprite _resimIsin, _resimLazer;
    [SerializeField] Sprite[] _patlamaKareleri;
    [SerializeField] TMP_Text _txtUyari;

    Transform _kamera;
    Camera _cam;
    EFEKTLER _efektler;
    COIN _coin;
    RADAR _radar;
    Asama _asama = Asama.Bekle;
    Tur _tur;
    Vector3 _merkez;            // kulenin ucu, yumuşak takip
    Vector2 _yer, _hiz;         // merkeze göre, ekran düzleminde
    float _saat, _sayac, _gecen, _basX, _basY, _sonY, _varis, _boy, _aci, _donus, _duman, _patlamaSayaci = -1;
    int _yon, _kare;
    bool _carpacak, _isinBasladi, _isinIsledi;
    Vector2 _isinBas, _isinSon;
    float _isinKalin;
    readonly List<Cube> _cekilen = new List<Cube>();
    FIRTINA _firtina;
    readonly SpriteRenderer[] _es = new SpriteRenderer[2]; // filonun yandaki iki UFO'su
    float _aralik; // filoda UFO'ların arası
    int _atan;     // ışını atan: -1 sol, 0 orta, 1 sağ
    float _yol;    // kara deliğin yükselmesi: 0 kulenin ucundan geçer, 1 üstünden
    float _delikEgim, _delikYuk; // çizginin eğimi (0 yatay) · kulenin ucundan ne kadar yukarıdan geçeceği
    bool _delikGecti;
    Vector3 _delikMerkez;
    int _delikBlok;
    Vector3 _delikUc;
    int _kalan; // salvoda sırası gelmemiş kaya
    readonly HashSet<Tur> _gorulen = new HashSet<Tur>();

    // Sıyırıp giden asteroit: sıradaki gelirken bu kendi yolunda uzaklaşır
    class Gecen { public SpriteRenderer resim; public Vector2 yer, hiz; public float aci, donus; }
    readonly List<Gecen> _gecenler = new List<Gecen>();

    private void Awake()
    {
        _cam = Camera.main;
        _kamera = _cam.transform;
        _efektler = FindObjectOfType<EFEKTLER>();
        _coin = FindObjectOfType<COIN>();
        _radar = FindObjectOfType<RADAR>();
        _firtina = FindObjectOfType<FIRTINA>();
        _sayac = _aralikEnAz * 0.5f;
        _govde.gameObject.SetActive(false);
        _patlama.gameObject.SetActive(false);
        _isin.gameObject.SetActive(false);
        _txtUyari.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt == 0) return;
        PatlamaOynat(dt);
        GameManager gm = GameManager.instantiate;
        // Oyun bittiyse yeni gelen olmaz; düşen düşmeye devam eder
        if (!gm.OyunSuruyor && _asama != Asama.Dusus)
        {
            if (_asama != Asama.Bekle) Bitir();
            return;
        }
        if (gm.OyunSuruyor) _merkez = Vector3.Lerp(_merkez, gm.SonKupYeri, 1 - Mathf.Exp(-8 * dt));
        GecenleriOynat(gm.TehditDurdu ? 0 : dt);
        if (gm.TehditDurdu)
        {
            // Havada asılı kalır: hareket yok, yalnız dönen kameraya göre yeri tazelenir
            Cek(dt);
            if (_asama >= Asama.Gelis) Ciz();
            if (_isin.gameObject.activeSelf) IsinYerles();
            return;
        }
        _saat += dt;
        _gecen += dt;
        if (_carpacak && _radar && _radar.Acik) Saptir();

        switch (_asama)
        {
            case Asama.Bekle: Bekle(gm, dt); break;
            case Asama.Uyari: Uyar(); break;
            case Asama.Ara: if (_gecen > SALVO_ARASI) Siradaki(gm); break;
            case Asama.Firtina: Es(gm); break;
            case Asama.Gelis: Gelis(gm); break;
            case Asama.Delik: Delik(gm, dt); break;
            case Asama.Isin: Isin(gm); break;
            case Asama.Gecis: _yer += _hiz * dt; if (_tur.etki == Etki.Asteroit) _aci -= _yon * ASTEROIT_DONUS * dt; if (Mathf.Abs(_yer.x) > Mathf.Abs(_basX)) Bitir(); break;
            case Asama.Dusus: Dusus(dt); break;
        }
        Cek(dt);
        if (_asama >= Asama.Gelis && _tur.etki == Etki.KaraDelik) _aci -= 40 * dt;
        if (_asama >= Asama.Gelis) Ciz();
    }

    void Bekle(GameManager gm, float dt)
    {
        _sayac -= dt;
        if (_sayac > 0) return;
        _sayac = 1;
        Tur secilen = null;
        int aday = 0;
        foreach (var t in _turler)
        {
            if (gm.Yukseklik < t.enAz || gm.Yukseklik >= t.enCok || gm.BlokSayisi < gm.KopacakKup(t.kup) + KALAN_EN_AZ) continue;
            if (t.etki == Etki.Firtina && !_firtina) continue;
            if ((t.etki == Etki.Firtina || t.etki == Etki.KaraDelik) && _radar && _radar.Acik) continue;
            if (t.enAz >= BOLGELER && !_gorulen.Contains(t)) { secilen = t; break; }
            if (Random.Range(0, ++aday) == 0) secilen = t;
        }
        if (secilen != null) Baslat(secilen, Random.value < secilen.carpmaSansi);
    }

    public void Baslat(Tur tur, bool carpacak)
    {
        _tur = tur;
        _carpacak = carpacak;
        _kalan = tur.adet - 1;
        _gorulen.Add(tur);
        _txtUyari.text = tur.adet > 1 ? "!!!" : "!";
        _yon = Random.value < 0.5f ? 1 : -1;
        _merkez = GameManager.instantiate.SonKupYeri;
        _gecen = 0;
        if (tur.odul > 0)
        {
            _asama = Asama.Uyari;
            SoundBox.instance.PlayOneShot(NamesOfSound.uyari);
            _txtUyari.gameObject.SetActive(true);
            Uyar();
        }
        else Kalkis();
    }

    // Tehdidin geleceği kenarda yanıp sönen ünlem
    void Uyar()
    {
        if (_gecen >= _uyariSuresi) { Kalkis(); return; }
        Vector3 uc = _cam.WorldToScreenPoint(_merkez);
        float kenar = _tur.adet > 1 ? 0.17f : 0.07f; // üç ünlem de ekrana sığsın
        _txtUyari.transform.position = new Vector3(Screen.width * (_yon > 0 ? kenar : 1 - kenar), uc.y, 0);
        _txtUyari.alpha = Mathf.Repeat(_gecen, 0.28f) < 0.18f ? 1 : 0.15f;
    }

    void Kalkis()
    {
        _txtUyari.gameObject.SetActive(false);
        if (_tur.etki == Etki.Firtina)
        {
            _asama = Asama.Firtina;
            _gecen = 0;
            _firtina.Esiyor = true;
            SoundBox.instance.PlayOneShot(NamesOfSound.uhultu);
            GameManager.instantiate.Yazi("SANDSTORM!");
            return;
        }
        float derinlik = Vector3.Dot(_merkez - _kamera.position, _kamera.forward) - ONE_AL;
        float genislik = 2 * derinlik * Mathf.Tan(_cam.fieldOfView * 0.5f * Mathf.Deg2Rad) * _cam.aspect;
        bool asteroit = _tur.etki == Etki.Asteroit;
        _boy = genislik * _tur.boy * (asteroit ? Random.Range(0.8f, 1.3f) : 1);
        _govde.sprite = _tur.kareler[asteroit ? Random.Range(0, _tur.kareler.Length) : 0];
        _basX = -_yon * (genislik * 0.62f + _boy);
        _basY = Random.Range(_tur.gelisAz, _tur.gelisCok) * (_boy + 1);
        _sonY = _carpacak ? 0 : _boy * 0.5f + 0.5f + SIYIRMA;
        _varis = _carpacak ? -_yon * (YariEn * 0.8f + 0.5f) : 0;
        if (UfoMu) { _varis = 0; _sonY = _boy * 0.5f + UFO_YUKSEKLIK; }
        _aralik = _tur.etki == Etki.Filo ? genislik * FILO_ARALIK : 0;
        _basX -= _yon * _aralik; // öndeki UFO da ekranın dışından gelsin
        if (_tur.etki == Etki.Gemi) { _varis = -_yon * (genislik * 0.2f + YariEn); _sonY = _boy * 0.25f; }
        _yer = new Vector2(_basX, _basY);
        _isinBasladi = _isinIsledi = false;
        _aci = _donus = 0;
        _kare = 0;
        _gecen = 0;
        _govde.color = Color.white;
        _govde.flipX = _yon < 0;
        _govde.gameObject.SetActive(true);
        for (int i = 0; i < _es.Length; i++)
        {
            if (_tur.etki == Etki.Filo && !_es[i]) _es[i] = Instantiate(_govde, transform);
            if (!_es[i]) continue;
            _es[i].gameObject.SetActive(_tur.etki == Etki.Filo);
            _es[i].sprite = _govde.sprite;
            _es[i].color = Color.white;
        }
        _asama = Asama.Gelis;
        if (_tur.etki != Etki.KaraDelik) return;
        GameManager gm = GameManager.instantiate;
        _asama = Asama.Delik;
        // Her seferinde başka bir yönden: yatay, çapraz yukarıdan ya da aşağıdan
        _delikEgim = Random.Range(-1.3f, 1.3f);
        _delikYuk = 0;
        _yer = new Vector2(_basX, _delikEgim * _basX);
        _yol = 0;
        _delikGecti = false;
        _delikBlok = gm.BlokSayisi;
        _delikUc = gm.SonKupYeri;
        _delikMerkez = _merkez;
        SoundBox.instance.PlayOneShot(NamesOfSound.karadelik);
        gm.Yazi("BLACK HOLE!\nBUILD AWAY");
    }

    void Gelis(GameManager gm)
    {
        float t = _gecen / _tur.sure;
        bool durur = UfoMu || _tur.etki == Etki.Gemi;
        Vector2 onceki = _yer;
        // _varis: burnunun küpe değdiği (duran türlerde bekleyeceği) yer
        _yer = new Vector2(Mathf.Lerp(_basX, _varis, durur ? 1 - (1 - t) * (1 - t) : t), Mathf.Lerp(_basY, _sonY, _tur.dalis ? t : Mathf.SmoothStep(0, 1, t)));
        if (_tur.dalis)
        {
            Vector2 yon = (_yer - onceki) * _yon;
            if (yon.sqrMagnitude > 0) _aci = Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg;
            Iz(_tur.etki == Etki.Goktasi ? new Color(1f, 0.6f, 0.15f) : new Color(0.75f, 0.75f, 0.8f));
        }
        if (_tur.etki == Etki.Uydu) _aci += _yon * 40 * Time.deltaTime;
        if (_tur.etki == Etki.Asteroit) _aci -= _yon * ASTEROIT_DONUS * Time.deltaTime;
        if (t < 1) return;
        if (durur)
        {
            _asama = Asama.Isin;
            _gecen = 0;
            _atan = _tur.etki != Etki.Filo || _carpacak ? 0 : YandakiUfo();
        }
        else if (_carpacak) Carp(gm);
        else
        {
            _hiz = new Vector2(-_basX, _tur.dalis ? _sonY - _basY : 0) / _tur.sure;
            Siyirdi(gm);
        }
    }

    // Radar açık: yoldaki tehdit kulenin üstünden geçecek şekilde yön değiştirir
    void Saptir()
    {
        if (_asama == Asama.Dusus || _asama == Asama.Gecis || _isinIsledi) return;
        _carpacak = false;
        if (_asama != Asama.Gelis || UfoMu || _tur.etki == Etki.Gemi) return;
        // Bitiş noktası değişince olduğu yerden sıçramasın: başlangıç, şu anki yere uyacak kadar kaydırılır
        float t = Mathf.Min(_gecen / _tur.sure, 0.97f);
        float ty = _tur.dalis ? t : Mathf.SmoothStep(0, 1, t);
        _varis = 0;
        _sonY = _boy * 0.5f + 0.5f + SIYIRMA;
        _basX = _yer.x / (1 - t);
        _basY = (_yer.y - _sonY * ty) / (1 - ty);
    }

    void Siyirdi(GameManager gm)
    {
        _asama = Asama.Gecis;
        if (_tur.odul > 0 && _kalan == 0) KYTGorev.Siyrildi(); // salvo tek tehdit sayılır
        // Yazı geçen şeyin ve kulenin ucunun altında çıkar, sıradaki küpü kapatmaz
        if (_tur.odul > 0 && _coin) _coin.Kazan(_tur.odul, gm.SonKupYeri - _kamera.up * Mathf.Max(3f, _boy * 1.8f), "NEAR MISS!\n");
        if (_kalan == 0) return;
        _gecenler.Add(new Gecen { resim = Instantiate(_govde, transform), yer = _yer, hiz = _hiz, aci = _aci, donus = -_yon * ASTEROIT_DONUS });
        _govde.gameObject.SetActive(false);
        _asama = Asama.Ara;
        _gecen = 0;
    }

    void Siradaki(GameManager gm)
    {
        _kalan--;
        _carpacak = Random.value < _tur.carpmaSansi && gm.BlokSayisi >= gm.KopacakKup(_tur.kup) + KALAN_EN_AZ;
        Kalkis();
    }

    void GecenleriOynat(float dt)
    {
        for (int i = _gecenler.Count - 1; i >= 0; i--)
        {
            Gecen g = _gecenler[i];
            g.yer += g.hiz * dt;
            g.aci += g.donus * dt;
            g.resim.transform.SetPositionAndRotation(Dunya(g.yer), _kamera.rotation * Quaternion.Euler(0, 0, g.aci));
            if (Mathf.Abs(g.yer.x) < Mathf.Abs(_basX) * 1.2f && GameManager.instantiate.OyunSuruyor) continue;
            Destroy(g.resim.gameObject);
            _gecenler.RemoveAt(i);
        }
    }

    // Fırtınada kule kopmaz, yalnız görmek zorlaşır; radar açılırsa hemen diner
    void Es(GameManager gm)
    {
        bool radar = _radar && _radar.Acik;
        if (_gecen < FIRTINA_SURESI && !radar) return;
        if (!radar && _coin) _coin.Kazan(_tur.odul, gm.SonKupYeri - _kamera.up * 3, "STORM PASSED!\n");
        Bitir();
    }

    // Ufo tepede, gemi yanda durur; ne olacağı ancak ışın açılınca belli olur
    void Isin(GameManager gm)
    {
        bool ufo = UfoMu, filo = _tur.etki == Etki.Filo;
        float basi = filo ? FILO_SECIM : ISIN_BASI;
        float sure = ufo ? (_carpacak ? 1.1f : 0.5f) : 0.28f;
        if (_gecen < basi)
        {
            // Işık UFO'lar arasında dolaşır, sona doğru yavaşlar; nerede duracağı belli olmaz
            if (filo) FiloBoya(((int)(FILO_ADIM * Mathf.Sqrt(_gecen / basi)) + _atan + 1) % 3 - 1);
            return;
        }
        float g = _gecen - basi;
        if (!_isinBasladi)
        {
            _isinBasladi = true;
            if (filo && !_carpacak && _atan == 0) _atan = YandakiUfo(); // ışık dolaşırken radar açıldı
            if (filo) FiloBoya(_atan);
            _isin.sprite = ufo ? _resimIsin : _resimLazer;
            _isin.gameObject.SetActive(true);
            SoundBox.instance.PlayOneShot(ufo ? NamesOfSound.isin : NamesOfSound.lazer);
        }
        Vector2 yan = FiloYeri(_atan); // yandaki UFO'nun ışını kulenin yanından aşağı iner
        if (ufo) IsinCiz(_yer + yan + Vector2.down * _boy * 0.3f, _atan == 0 ? Vector2.down * 0.5f : _yer + yan + Vector2.down * (_boy + 6), 2.2f);
        else
        {
            // Iskalayan lazer ucun üstünden ekranın dışına gider
            Vector2 burun = _yer + new Vector2(_yon * YariEn, 0);
            Vector2 hedef = _carpacak ? Vector2.zero : new Vector2(0, 0.5f + SIYIRMA);
            if (!_carpacak) hedef += (hedef - burun) * 4;
            IsinCiz(burun, hedef, Mathf.Max(0.35f, _boy * 0.12f));
        }
        // Bozulan ışın titrer: bu sefer çekemeyecek
        _isin.color = new Color(1, 1, 1, ufo && !filo && !_carpacak && Mathf.Repeat(g, 0.12f) < 0.06f ? 0.15f : 1);

        if (_carpacak && !_isinIsledi && g >= (ufo ? 0.25f : 0.05f))
        {
            _isinIsledi = true;
            Vector3 uc = gm.SonKupYeri;
            if (ufo)
            {
                foreach (var kup in Kopar(gm, Vector3.zero))
                {
                    kup.GetComponent<Rigidbody>().isKinematic = true;
                    _cekilen.Add(kup);
                }
            }
            else
            {
                SoundBox.instance.PlayOneShot(NamesOfSound.patlama);
                STTitresim.Yikilis();
                if (_efektler) _efektler.Sac(uc, 40, new Color(1f, 0.35f, 0.25f), 0.8f, 2f);
                Patlat(uc, _boy * 2f);
                Kopar(gm, _kamera.right * _yon);
            }
        }
        if (g < sure) return;
        _isin.gameObject.SetActive(false);
        _hiz = new Vector2(_yon * Mathf.Abs(_basX) * 0.8f, Mathf.Abs(_basX) * 0.45f);
        if (_carpacak) _asama = Asama.Gecis;
        else Siyirdi(gm);
    }

    // Yandakiler kulenin ucu hizasında: yukarıda dursalar üstteki sayıların arkasında kalırlardı
    Vector2 FiloYeri(int no) => no == 0 ? Vector2.zero : new Vector2(no * _aralik, -UFO_YUKSEKLIK - _boy * 0.6f);
    static int YandakiUfo() => Random.value < 0.5f ? -1 : 1;
    bool UfoMu => _tur.etki == Etki.Ufo || _tur.etki == Etki.Filo;

    void FiloBoya(int secili)
    {
        Color sonuk = new Color(0.42f, 0.45f, 0.55f);
        _govde.color = secili == 0 ? Color.white : sonuk;
        for (int i = 0; i < _es.Length; i++) _es[i].color = secili == i * 2 - 1 ? Color.white : sonuk;
    }

    void Delik(GameManager gm, float dt)
    {
        _yer.x -= _basX / DELIK_VARIS * dt; // hep aynı hız: durmaz, dönmez
        if (_delikGecti)
        {
            // Kulenin boyu değişse de kendi yolunda kalır
            _yer.y -= _delikEgim * _basX / DELIK_VARIS * dt + Vector3.Dot(_merkez - _delikMerkez, _kamera.up);
            _delikMerkez = _merkez;
            if (Mathf.Abs(_yer.x) > Mathf.Abs(_basX)) Bitir();
            return;
        }
        _delikMerkez = _merkez;
        Vector3 cekis = -_kamera.right * _yon; // kuleden deliğe
        if (gm.BlokSayisi > _delikBlok && _yol < 1)
        {
            float yana = Vector3.Dot(gm.SonKupYeri - _delikUc, cekis);
            if (yana < -0.3f)
            {
                _yol += DELIK_ITME;
                gm.Yazi(_yol >= 1 ? "SAFE!" : "PUSHED AWAY!");
            }
            else if (yana > 0.3f) _yol = Mathf.Max(0, _yol - DELIK_CEKME);
        }
        _delikBlok = gm.BlokSayisi;
        _delikUc = gm.SonKupYeri;
        if (_radar && _radar.Acik) _yol = 1;
        // Yükselirken sıçramaz, süzülür
        float ust = Mathf.Min(1, _yol) * (_boy * 0.45f + 1) * Mathf.Sqrt(1 + _delikEgim * _delikEgim);
        _delikYuk = Mathf.Lerp(_delikYuk, ust, 1 - Mathf.Exp(-2.5f * dt));
        _yer.y = _delikYuk + _delikEgim * _yer.x;
        if (_efektler && _yol < 1 && (_duman -= dt) <= 0)
        {
            _duman = 0.08f;
            _efektler.Sac(Vector3.Lerp(gm.SonKupYeri, Dunya(_yer), Random.value), 1, new Color(0.85f, 0.5f, 1f), 0.25f * Mathf.Max(1, _boy * 0.3f), 0);
        }
        if (_yer.x * _basX > 0) return;

        // Tam kulenin ucunda: ne olacaksa şimdi olur, delik yoluna devam eder
        _delikGecti = true;
        if (_yol >= 1)
        {
            KYTGorev.Siyrildi();
            if (_coin) _coin.Kazan(_tur.odul, gm.SonKupYeri - _kamera.up * 3, "ESCAPED!\n");
            return;
        }
        SoundBox.instance.PlayOneShot(NamesOfSound.yut);
        STTitresim.Yikilis();
        foreach (var kup in Kopar(gm, Vector3.zero))
        {
            kup.GetComponent<Rigidbody>().isKinematic = true;
            _cekilen.Add(kup);
        }
    }

    void IsinCiz(Vector2 bas, Vector2 son, float kalinlik)
    {
        _isinBas = bas;
        _isinSon = son;
        _isinKalin = kalinlik;
        IsinYerles();
    }

    void IsinYerles()
    {
        Transform t = _isin.transform;
        Vector2 bas = _isinBas, son = _isinSon, fark = son - bas;
        float kalinlik = _isinKalin;
        Vector2 boyut = _isin.sprite.bounds.size;
        t.position = Dunya((bas + son) / 2) + _kamera.forward * 0.1f;
        bool lazer = _isin.sprite == _resimLazer; // lazer resmi yatay, ışın resmi aşağı bakar
        t.rotation = _kamera.rotation * Quaternion.Euler(0, 0, Mathf.Atan2(fark.y, fark.x) * Mathf.Rad2Deg + (lazer ? 0 : 90));
        t.localScale = lazer
            ? new Vector3(fark.magnitude / boyut.x, kalinlik / boyut.y, 1)
            : new Vector3(kalinlik / boyut.x, fark.magnitude / boyut.y, 1);
    }

    // Işına yakalanan küpler dönerek küçülür, UFO'nun içine girer
    void Cek(float dt)
    {
        for (int i = _cekilen.Count - 1; i >= 0; i--)
        {
            Cube kup = _cekilen[i];
            if (!kup) { _cekilen.RemoveAt(i); continue; }
            Transform t = kup.transform;
            Vector3 hedef = Dunya(_yer);
            t.position = Vector3.MoveTowards(t.position, hedef, (3 + UFO_YUKSEKLIK + _boy) * dt * 1.1f);
            t.Rotate(200 * dt, 260 * dt, 0);
            t.localScale = Vector3.one * Mathf.Clamp(Vector3.Distance(t.position, hedef) / 2.5f, 0.15f, 1);
            if (Vector3.Distance(t.position, hedef) > 0.2f) continue;
            Destroy(kup.gameObject);
            _cekilen.RemoveAt(i);
        }
    }

    void Carp(GameManager gm)
    {
        Vector3 temas = gm.SonKupYeri - _kamera.right * _yon * 0.5f;
        Vector3 itme = _kamera.right * _yon;
        _hiz = new Vector2(-_yon * 1.2f, 1.5f);
        switch (_tur.etki)
        {
            case Etki.Kus:
                SoundBox.instance.PlayOneShot(NamesOfSound.kus);
                if (_efektler) _efektler.Sac(temas, 10, new Color(0.35f, 0.32f, 0.45f), 0.3f, 0.1f);
                _donus = _yon * 420;
                break;
            case Etki.Balon:
                SoundBox.instance.PlayOneShot(NamesOfSound.pat);
                if (_efektler) _efektler.Sac(temas, 26, new Color(0.9f, 0.25f, 0.22f), 0.6f, 0.8f);
                _donus = _yon * 160;
                break;
            case Etki.Uydu:
                SoundBox.instance.PlayOneShot(NamesOfSound.pat);
                STTitresim.Yerlesme();
                if (_efektler) _efektler.Sac(temas, 24, new Color(0.35f, 0.62f, 0.95f), 0.6f, 1f);
                _donus = -_yon * 320;
                break;
            case Etki.Asteroit:
                SoundBox.instance.PlayOneShot(NamesOfSound.patlama);
                STTitresim.Yerlesme();
                if (_efektler) _efektler.Sac(temas, 26, new Color(0.6f, 0.52f, 0.48f), 0.7f, 1.6f);
                Patlat(temas, _boy * 2f);
                break;
            case Etki.Goktasi:
            case Etki.Ucak:
                SoundBox.instance.PlayOneShot(NamesOfSound.patlama);
                STTitresim.Yikilis();
                if (_efektler) _efektler.Sac(temas, 40, new Color(1f, 0.55f, 0.12f), 0.8f, 2f);
                Patlat(temas, _boy * 2f);
                _donus = -_yon * 220;
                break;
        }
        _asama = Asama.Dusus;
        _gecen = 0;
        if (_tur.kup > 0) Kopar(gm, itme);
    }

    // Güçlendirilmiş küpler tutunabilir
    List<Cube> Kopar(GameManager gm, Vector3 itme)
    {
        int adet = gm.KopacakKup(_tur.kup), kopan = KYTYukseltme.KopanKup(adet);
        gm.Yazi((kopan < adet ? "STRONG! " + (adet - kopan) + " SAVED\n" : "") + (kopan == 0 ? "" : "-" + kopan + (kopan == 1 ? " BLOCK" : " BLOCKS")));
        return gm.KupKopar(kopan, itme);
    }

    void Dusus(float dt)
    {
        // Hız ve yerçekimi cismin boyuna göre: kamera uzaklaşınca da aynı hızda düşüyor görünür
        float olcek = Mathf.Max(1, _boy);
        if (_tur.etki == Etki.Goktasi || _tur.etki == Etki.Asteroit)
        {
            // Göktaşı parçalanıp yok olur, düşen bir şey kalmaz
            _govde.color = Color.clear;
            if (_kalan > 0 && _gecen > SALVO_ARASI * 2) Siradaki(GameManager.instantiate);
            else if (_gecen > 1) Bitir();
            return;
        }
        _hiz.y -= 5f * dt;
        _yer += _hiz * olcek * dt;
        _aci += _donus * dt;
        if (_tur.etki == Etki.Ucak) Iz(new Color(0.3f, 0.3f, 0.34f));
        _govde.color = new Color(1, 1, 1, Mathf.Clamp01((2.4f - _gecen) * 2));
        if (_gecen > 2.4f) Bitir();
    }

    void Iz(Color renk)
    {
        if (!_efektler || (_duman -= Time.deltaTime) > 0) return;
        _duman = 0.05f;
        _efektler.Sac(_govde.transform.position, 2, renk, 0.2f * Mathf.Max(1, _boy), 0);
    }

    // Gövdenin ortasından burnuna
    float YariEn => _boy * 0.5f * _govde.sprite.bounds.size.x / _govde.sprite.bounds.size.y;
    // Merkeze göre ekran düzlemindeki yerin dünyadaki karşılığı
    Vector3 Dunya(Vector2 yer) => _merkez + _kamera.right * yer.x + _kamera.up * yer.y - _kamera.forward * ONE_AL;

    void Ciz()
    {
        if (_tur.kareler.Length > 1 && _asama != Asama.Dusus && _tur.etki != Etki.Asteroit) _govde.sprite = _tur.kareler[(int)(_saat / KARE_SURESI) % _tur.kareler.Length];
        Transform t = _govde.transform;
        t.position = Dunya(_yer);
        t.rotation = _kamera.rotation * Quaternion.Euler(0, 0, _aci);
        float olcek = _boy / _govde.sprite.bounds.size.y;
        // Patlayan balon büzülür
        float en = _asama == Asama.Dusus && _tur.etki == Etki.Balon ? Mathf.Lerp(1, 0.45f, _gecen * 3) : 1;
        t.localScale = new Vector3(olcek * en, olcek, 1);
        if (_tur.etki != Etki.Filo) return;
        for (int i = 0; i < _es.Length; i++)
        {
            // Yandakiler hafifçe inip kalkar
            Vector2 yer = _yer + FiloYeri(i * 2 - 1) + Vector2.up * _boy * 0.12f * Mathf.Sin(_saat * 3 + i * 2);
            _es[i].transform.SetPositionAndRotation(Dunya(yer), t.rotation);
            _es[i].transform.localScale = t.localScale;
        }
    }

    public void Patlat(Vector3 yer, float boy)
    {
        _patlamaSayaci = 0;
        _patlama.gameObject.SetActive(true);
        _patlama.transform.position = yer - _kamera.forward * (ONE_AL + 0.3f);
        _patlama.transform.localScale = Vector3.one * Mathf.Max(2.5f, boy) / _patlamaKareleri[0].bounds.size.y;
        PatlamaOynat(0);
    }

    void PatlamaOynat(float dt)
    {
        if (_patlamaSayaci < 0) return;
        _patlamaSayaci += dt;
        int k = (int)(_patlamaSayaci / PATLAMA_KARESI);
        if (k >= _patlamaKareleri.Length)
        {
            _patlamaSayaci = -1;
            _patlama.gameObject.SetActive(false);
            return;
        }
        _patlama.sprite = _patlamaKareleri[k];
        _patlama.transform.rotation = _kamera.rotation;
    }

    void Bitir()
    {
        // Albüme tehlike geçince işlenir: yazı en kritik anda dikkati bölmesin
        if (_tur.etki == Etki.Firtina) KESIF.Isle("storm");
        else if (_tur.etki == Etki.Filo) KESIF.Isle("fleet");
        else KESIF.Goruldu(_tur.kareler[0]);
        _asama = Asama.Bekle;
        _kalan = 0;
        if (_firtina) _firtina.Esiyor = false;
        _sayac = Random.Range(_aralikEnAz, _aralikEnCok);
        _govde.gameObject.SetActive(false);
        foreach (var es in _es) if (es) es.gameObject.SetActive(false);
        _txtUyari.gameObject.SetActive(false);
        _isin.gameObject.SetActive(false);
        foreach (var kup in _cekilen) if (kup) Destroy(kup.gameObject);
        _cekilen.Clear();
        foreach (var g in _gecenler) if (g.resim) Destroy(g.resim.gameObject);
        _gecenler.Clear();
    }
}
