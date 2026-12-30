using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager instantiate;
    [SerializeField] GameObject _cloneCube, _structure,_canvasPause,_canvasGameOverFree;
    [SerializeField] CANVAS_DEVAM _canvasDevam;
    [SerializeField] [Range(0.1f, 3f)] float _speedAnimChange = 0.5f;
    [SerializeField] [Range(3, 10)] int _countBombDestroy = 8;
    [SerializeField] [Range(1f, 10f)] float _timeBombEfect = 3f;

    [Header("Blok süresi (sn): başta uzun, blok arttıkça kısalır")]
    [SerializeField] [Range(1f, 15f)] float _sureBaslangic = 6f;
    [SerializeField] [Range(1f, 15f)] float _sureEnKisa = 2.5f;
    [SerializeField] [Range(1, 200)] int _sureEnKisaBlok = 60;

    [Header("Yıkılış (gerçek saniye): önce ağır çekim, sonra dağılma, sonra pencere")]
    [SerializeField] [Range(0.1f, 1f)] float _agirCekim = 0.45f;
    [SerializeField] [Range(0f, 3f)] float _sureAgirCekim = 0.8f, _sureDagilma = 0.9f;

    // Yükseldikçe sırayla çalan notalar (pentatonik dizi, ses perdesi çarpanı)
    static readonly float[] NOTALAR = { 1f, 1.122f, 1.26f, 1.498f, 1.682f, 2f };

    [Header("-------------")]
    [SerializeField] NameOfCubeMaterial[] _namesOfCubeMat;
    NameOfCubeMaterial _chosenNameOfCubeMat;
    readonly Dictionary<NameOfCubeMaterial, int> _kullanilan = new Dictionary<NameOfCubeMaterial, int>(); // bu oyunda konan
    Cube _cubeLast;
    List<Cube> _allCubesInScene = new List<Cube>();
    bool _showAnimOfCube = false;
    bool _oyunBitti = false, _duraklatildi = false, _blokMenusuAcik = false, _sandikAcik = false, _zamanDurdu = false, _buzlu = false;
    float _gecenSure = 0;

    

    Rigidbody _rigiStructure;
    float _counterAnimChange = 0;
    int _heightMax = 0;
    float _enGenis = 0;
    int _eskiEnYuksek, _eskiEnCokBlok;
    CANVAS_UI _canvasUI;
    EFEKTLER _efektler;
    CANVAS_BACKGROUND _arkaPlan;
    CameraLooks _kamera;
    DENGE _denge;
    OGRETICI _ogretici;
    COIN _coin;
    ENGELLER _engeller;
    SANDIK _sandik;
    BOLGE _bolge;
    int _yukseklikOdulu = 0, _elmasOdulu = 0, _blokMax = 1, _tirmanilan = 0, _kumbaraPayi = 0;
    bool _haritasiz = true; // denge haritası oyun boyunca hiç açılmadı

    // Devam etme: dağılan kulenin küp yerleri (kuleye göre), malzemeleri ve etrafa saçılan küpler
    const float DEVAM_PAYI = 0.12f; // yeniden kurulan kule devrilme sınırına en çok bu kadar yakın olabilir
    readonly List<Vector3> _yikilanYerler = new List<Vector3>();
    readonly List<NameOfCubeMaterial> _yikilanMalzeme = new List<NameOfCubeMaterial>();
    readonly List<GameObject> _dagilan = new List<GameObject>();
    bool _devamEdildi = false;

    private void Awake()
    {
        instantiate = this;
        _cubeLast = FindObjectOfType<Cube>();
        _canvasUI = FindObjectOfType<CANVAS_UI>();
        _efektler = FindObjectOfType<EFEKTLER>();
        _arkaPlan = FindObjectOfType<CANVAS_BACKGROUND>();
        _kamera = FindObjectOfType<CameraLooks>();
        _denge = FindObjectOfType<DENGE>();
        _ogretici = FindObjectOfType<OGRETICI>();
        _coin = FindObjectOfType<COIN>();
        _engeller = FindObjectOfType<ENGELLER>();
        _sandik = FindObjectOfType<SANDIK>();
        _bolge = FindObjectOfType<BOLGE>();
        _enGenis = Mathf.Max(0, (KYTZemin.Yaricap() - 2.2f) * 2.5f); // büyütülmüş zemin haritanın üstüne taşmasın
        _eskiEnYuksek = KYTGameFree.GetBestHeight();
        _eskiEnCokBlok = KYTGameFree.GetBestBlocks();
        _allCubesInScene.Add(_cubeLast);
        _rigiStructure = _structure.GetComponent<Rigidbody>();
        _rigiStructure.interpolation = RigidbodyInterpolation.Interpolate; // fizik saniyede 50, ekran 60: aradaki kareler yumuşar

        _chosenNameOfCubeMat = KYTGameFree.GetChosenMaterial();
        // Geçen oyunda biten blokla başlanmaz; seçim kayıtta durur, paket alınınca geri gelir
        if (BlokHakki(_chosenNameOfCubeMat) == 0) _chosenNameOfCubeMat = NameOfCubeMaterial.Tugla;

    }

   

    private void Start()
    {
       
        StartCoroutine(StartCor());
        UpdateScore();

    }

    IEnumerator StartCor()
    {
        _cubeLast.SetMaterial(_chosenNameOfCubeMat); // ilk küp seçili bloktan, ama stoktan gitmez; hazır kule hep tuğla
        if (KYTYukseltme.BaslangicKati > 0) HazirBasla(KYTYukseltme.BaslangicKati);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        TestKulesi(TEST_PANELI.Kat);
#endif
        _rigiStructure.useGravity = true;
        _rigiStructure.isKinematic = false;
        _showAnimOfCube = true;
        _cubeLast.RandomShowFace();

        _kamera.StartRotate();
        CANVAS_CHANGE_CUBE.instantiate.SetSecili(_chosenNameOfCubeMat);
        yield return new WaitForSeconds(0);

    }

   

    private void Update()
    {
        AnimOfCubesFace();
        BlokSuresi();
    }

    private void OnApplicationPause(bool pause)
    {
        if (pause) KYTGorev.Kaydet();
        // Telefon çalınca / uygulama arkaya alınınca süre oyuncunun aleyhine işlemesin
        if (pause && !_oyunBitti && !_duraklatildi && !_blokMenusuAcik && !_sandikAcik)
        {
            SetActiveBtnPause(false);
            ButtonPause();
        }
    }




    //CUBE
    public void ChangeActiveCube(Cube cube)
    {
        _showAnimOfCube = false;
        _cubeLast.HideAllFaceObj();
        _cubeLast = cube;
        _showAnimOfCube = true;
    }
    void AnimOfCubesFace()
    {
        if (!_showAnimOfCube) return;
        _counterAnimChange += Time.deltaTime;
        if (_counterAnimChange < GetSpeedAnimChange()) return;
        _showAnimOfCube = false;
        _counterAnimChange = 0;
        _cubeLast.RandomShowFace();
        _showAnimOfCube = true;




    }


    // Her bloğun süresi vardır; dolunca blok o an görünen yüze kendiliğinden yapışır.
    // Süre oyuncunun ilk dokunuşundan sonra başlar: ilk blok serbest.
    void BlokSuresi()
    {
        if (_oyunBitti || _allCubesInScene.Count < 2)
        {
            _canvasUI.SetSure(0);
            return;
        }
        if (_zamanDurdu)
        {
            _canvasUI.SetSureDondu();
            return;
        }
        if (!_cubeLast.IsFaceWorked()) return;
        _gecenSure += Time.deltaTime;
        float sure = GetBlokSuresi();
        _canvasUI.SetSure(1f - _gecenSure / sure);
        if (_gecenSure >= sure) BlokKoy();
    }
    float GetBlokSuresi() => Mathf.Lerp(_sureBaslangic, _sureEnKisa, (float)_allCubesInScene.Count / _sureEnKisaBlok) + KYTYukseltme.EkSaniye;


    //BUTTON HANDLES
    public void ButtonTap()
    {
        if (Time.timeScale == 0) return;
        BlokKoy();
    }

    void BlokKoy()
    {
        if (_oyunBitti || !_cubeLast.IsFaceWorked()) return;
        _gecenSure = 0;
        _zamanDurdu = _buzlu = false;
        _canvasUI.SetSure(1);
        if (_coin) _coin.BlokKonuyor(_cubeLast, _cubeLast.GetSelectedFace());
        _rigiStructure.useGravity = false;
        _showAnimOfCube = false;
        _cubeLast.HideAllFaceObj();

        Vector3 locPos =  _cubeLast.GetSpawnFromSelectedFace();
        GameObject go = Instantiate(_cloneCube, _cubeLast.transform);
        _cubeLast = go.GetComponent<Cube>();

        _cubeLast.SetParameters(locPos, _chosenNameOfCubeMat);

        _allCubesInScene.Add(_cubeLast);
        _rigiStructure.useGravity = true;
        _counterAnimChange = GetSpeedAnimChange() - 0.4f;
        _showAnimOfCube = true;

        if (KYTAyar.Harita != HaritaGorunumu.Kapali) _haritasiz = false;
        int oncekiYukseklik = _heightMax;
        int eskiRekor = KYTGameFree.GetBestHeight();
        UpdateScore();

        // Kule yükseldiyse nota bir basamak çıkar, yana konan blok kalın sesle oturur
        float nota = _heightMax > oncekiYukseklik ? NOTALAR[_heightMax % NOTALAR.Length] : 0.8f;
        SoundBox.instance.PlayPerdeli(NamesOfSound.craft, nota);
        STTitresim.Yerlesme();
        if (_efektler) _efektler.BlokKondu(_cubeLast);
        if (_coin) _coin.BlokKondu(_cubeLast, _heightMax);
        KYTGorev.BlokKondu(_cubeLast.Ad, _heightMax);
        int yildiz = KYTBlok.KonduSay(_cubeLast.Ad);
        bool gorevBitti = KYTGorev.YeniBiten();
        if (yildiz >= 0)
        {
            Yazi(KYTBlok.YILDIZ_ADI[yildiz] + " STAR!\n" + KYTGameFree.GetGorunenAd(_cubeLast.Ad));
            SoundBox.instance.PlayOneShot(NamesOfSound.KazandiTada);
        }
        else if (KYTYukseltme.SeviyeAcildi(eskiRekor, KYTGameFree.GetBestHeight())) Yazi("NEW BOOSTS\nIN SHOP!");
        else if (gorevBitti) Yazi("TASK DONE!");
        StoktanDus(_cubeLast.Ad);
    }

    // Bu oyunda bu bloktan daha kaç tane konabilir: elindeki stok ve oyun sınırından küçüğü
    public int BlokHakki(NameOfCubeMaterial ad) =>
        KYTBlok.Sinirsiz(ad) ? int.MaxValue : Mathf.Min(KYTBlok.Stok(ad), KYTBlok.OyunSiniri(ad) - Kullanilan(ad));
    public int Kullanilan(NameOfCubeMaterial ad) => _kullanilan.TryGetValue(ad, out int n) ? n : 0;

    // Blok bitince oyun durmaz: tuğlaya geçilir ve sebebi yazar
    void StoktanDus(NameOfCubeMaterial ad)
    {
        _kullanilan[ad] = Kullanilan(ad) + 1;
        KYTBlok.Kullan(ad);
        if (BlokHakki(ad) <= 0)
        {
            string isim = KYTGameFree.GetGorunenAd(ad);
            Yazi(KYTBlok.Stok(ad) == 0 ? "OUT OF " + isim : isim + " LIMIT\n" + KYTBlok.OyunSiniri(ad) + " PER GAME");
            SoundBox.instance.PlayOneShot(NamesOfSound.uyari);
            _chosenNameOfCubeMat = NameOfCubeMaterial.Tugla;
        }
        CANVAS_CHANGE_CUBE.instantiate.SetSecili(_chosenNameOfCubeMat);
    }

    // Çarpan tehdidin gücü uçtan başlayarak harcanır; her küp kendi sağlamlığı kadarını karşılar
    public int KopacakKup(int guc)
    {
        float kalan = guc / (float)ENGELLER.EN_GUCLU;
        int adet = 0;
        for (int i = _allCubesInScene.Count - 1; i > 0 && kalan > 0.001f; i--, adet++)
            kalan -= 1f / KYTBlok.Dayanik(_allCubesInScene[i].Ad);
        return adet;
    }

    

    public void ButtonBomb()
    {
        int tempL = _countBombDestroy;
        _showAnimOfCube = false;
        _cubeLast.HideAllFaceObj();
        for (int i = _allCubesInScene.Count - 1; i >= 1; i--)
        {
            Cube tempCube = _allCubesInScene[i];
            tempCube.DestroyWithBomb(_timeBombEfect);
            _allCubesInScene.Remove(tempCube);
            if (tempL == 0) break;
            tempL--;
        }
        _cubeLast = _allCubesInScene[_allCubesInScene.Count - 1];

    }

    public void ButtonPause()
    {
        SetDuraklat(true);
        Instantiate(_canvasPause);
    }

    // Duraklat penceresi ve blok menüsü ayrı ayrı sayılır: biri kapanınca diğeri açıksa oyun durmaya devam eder
    public void SetDuraklat(bool v) { _duraklatildi = v; ZamaniAyarla(); }
    public void SetBlokMenusuAcik(bool v) { _blokMenusuAcik = v; ZamaniAyarla(); }
    public void SetSandikAcik(bool v) { _sandikAcik = v; ZamaniAyarla(); }
    void ZamaniAyarla() { Time.timeScale = _duraklatildi || _blokMenusuAcik || _sandikAcik ? 0 : 1; }

    // Gökyüzü engeli çarptı: son konan küpler kopar, bir önceki küp yeniden son küp olur.
    // Küpler iç içe olduğu için yalnız uçtan alınır; ortadan alınsa üstündekilerin hepsi giderdi.
    public List<Cube> KupKopar(int adet, Vector3 itme)
    {
        var kopan = new List<Cube>();
        if (_oyunBitti) return kopan;
        adet = Mathf.Min(adet, _allCubesInScene.Count - 1);
        if (adet <= 0) return kopan;
        // Coin ve parlama son küpün çocuğudur; onunla birlikte yok olmasın
        if (_coin) _coin.Iptal();
        if (_efektler) _efektler.KupKoptu(_cubeLast.transform.position, _cubeLast.Ad);
        for (int i = 0; i < adet; i++)
        {
            Cube kup = _allCubesInScene[_allCubesInScene.Count - 1];
            _allCubesInScene.RemoveAt(_allCubesInScene.Count - 1);
            kopan.Add(kup);
            kup.Kop(itme * UnityEngine.Random.Range(3f, 5f) + Vector3.up * UnityEngine.Random.Range(1f, 3f));
        }
        _cubeLast.HideAllFaceObj(); // sıkışınca geri dönülen küp kulede kalmış olabilir
        _cubeLast = _allCubesInScene[_allCubesInScene.Count - 1];
        _cubeLast.YuzleriYenidenBak();
        if (_cubeLast.Sikisti) YerKalmadi(_cubeLast);
        _rigiStructure.WakeUp();
        _gecenSure = 0;
        _counterAnimChange = GetSpeedAnimChange() - 0.4f;
        _showAnimOfCube = true;
        if (!_oyunBitti) UpdateScore();
        return kopan;
    }

    // Son küpün altı yanı da dolu: kule sağlamken oyun bitmez, boş yüzü olan en yeni küpten devam edilir
    public void YerKalmadi(Cube kup)
    {
        if (_oyunBitti || kup != _cubeLast) return;
        for (int i = _allCubesInScene.Count - 1; i >= 0; i--)
        {
            Cube aday = _allCubesInScene[i];
            if (aday == kup) continue;
            aday.YuzleriYenidenBak();
            if (aday.Sikisti) continue;
            _cubeLast.HideAllFaceObj();
            _cubeLast = aday;
            _gecenSure = 0;
            _counterAnimChange = GetSpeedAnimChange();
            Yazi("NO ROOM!\nMOVED OUT");
            return;
        }
        Finish();
    }

    // EŞYALAR — kullanılamadıysa false döner, eşya harcanmaz
    public bool SonKupuPatlat()
    {
        if (_oyunBitti || _allCubesInScene.Count < 2) return false;
        Vector3 yer = SonKupYeri;
        SoundBox.instance.PlayOneShot(NamesOfSound.patlama);
        STTitresim.Yikilis();
        if (_engeller) _engeller.Patlat(yer, 2.6f);
        if (_efektler) _efektler.Sac(yer, 24, new Color(1f, 0.6f, 0.15f), 0.6f, 1f);
        foreach (var kup in KupKopar(1, Vector3.zero)) Destroy(kup.gameObject);
        return true;
    }

    // Sıradaki küp konana kadar süre işlemez, gökyüzü ve tehditler de donar
    public bool ZamaniDurdur()
    {
        if (_oyunBitti || _zamanDurdu || _allCubesInScene.Count < 2) return false;
        _zamanDurdu = _buzlu = true;
        SoundBox.instance.PlayOneShot(NamesOfSound.don);
        if (_efektler) _efektler.Buz(SonKupYeri);
        return true;
    }

    // Ucun altında çıkar ki sıradaki küpü kapatmasın; alçak kulede zeminin altına kaçmaz
    public void Yazi(string yazi) { _canvasUI.Yazi(yazi, SonKupYeri + Vector3.down * Mathf.Min(6, _heightMax + 1)); }

    // Kulenin ucunda yazıyla birlikte coin
    public void CoinVer(int adet, string yazi) { if (_coin) _coin.Kazan(adet, SonKupYeri + Vector3.down * Mathf.Min(6, _heightMax + 1), yazi); }

    // PARAMETERS
    public Transform Kule => _structure.transform;
    public bool OyunSuruyor => !_oyunBitti;
    // Süre işlemiyorken tehdit de gelmez: bekleyen oyuncu bedava küp sildiremez, sıyırma coini toplayamaz.
    // Devam etme ve hazır başlangıçta da süre ilk küpe kadar durur, aynı kural geçerli.
    public bool TehditDurdu => !_oyunBitti && _zamanDurdu;
    // Donma görüntüsü: köşelerde buz, duran gökyüzü
    public bool Buzlu => !_oyunBitti && _buzlu;
    public int Yukseklik => _heightMax;
    public int BlokSayisi => _allCubesInScene.Count;
    public Vector3 SonKupYeri => _cubeLast.transform.position;
    public bool SonKupMu(Cube cube) => !_oyunBitti && cube == _cubeLast;
    public void SetActiveBtnPause(bool v)
    {
        _canvasUI.SetActivePauseButton(v);
    }

    private void UpdateScore()
    {
        int height = Convert.ToInt32(Math.Round(_cubeLast.gameObject.transform.position.y));
        _heightMax = height > _heightMax ? height : _heightMax;
        _blokMax = Mathf.Max(_blokMax, _allCubesInScene.Count);
        _canvasUI.SetScore(_allCubesInScene.Count, _heightMax);
        UpdateCameraDistance();
        if (_arkaPlan) _arkaPlan.SetYukseklik(_heightMax);
        if (_denge) _denge.KuleDegisti(_structure.transform, _allCubesInScene);
        if (_ogretici) _ogretici.SetBlok(_allCubesInScene.Count);
        if (_sandik) _sandik.SetYukseklik(_heightMax);
        if (_bolge) _bolge.SetYukseklik(_heightMax);
    }

    private void UpdateCameraDistance()
    {
        Vector3 p = _cubeLast.transform.position;
        _enGenis = Mathf.Max(_enGenis, new Vector2(p.x, p.z).magnitude);
        // +1,5: tepedeki küpün üstüne gelecek sıradaki küp de görünsün · +2: yandaki küp ve kendi yarısı
        if (_kamera.KadrajaAl(_heightMax + 1.5f, _enGenis + 2f, _canvasUI.GetAltSinir()))
            SoundBox.instance.PlayOneShot(NamesOfSound.cameradistance);
    }
    float GetSpeedAnimChange() {
        float temp= _speedAnimChange * ((50 - ((_heightMax > 0) ? (float)_heightMax : 1)) / 50);
        temp = temp < 0.4f ? 0.4f : temp;
        // Yükseltme yalnız yükseldikçe gelen hızlanmayı geri alır
        return Mathf.Lerp(temp, _speedAnimChange, KYTYukseltme.Yavaslatma);
    }
    public NameOfCubeMaterial GetChozenNameOfCubeMaterial() => _chosenNameOfCubeMat;
    public void SetChosenMaterial(NameOfCubeMaterial ad)
    {
        if (BlokHakki(ad) <= 0) return;
        KYTGameFree.SetChosenMaterial(ad);
        PlayerPrefs.Save();
        _chosenNameOfCubeMat = ad;
        CANVAS_CHANGE_CUBE.instantiate.SetSecili(ad);
    }

    // STATES OF GAME

    public void Finish()
    {
        // Yıkılırken alandan çıkan her küp buraya gelir; oyun bir kez biter
        if (_oyunBitti) return;
        if (Debug.isDebugBuild) Debug.Log("YIKILDI blok " + _allCubesInScene.Count + " kat " + _heightMax + " egim " +
            Vector3.Angle(_structure.transform.up, Vector3.up).ToString("0.0") + " donuk " + _zamanDurdu);
        _oyunBitti = true;
        _cubeLast.HideAllFaceObj();
        PAYLASIM.FotoCek(_kamera.GetComponentInChildren<Camera>(), SonKupYeri);
        if (!_devamEdildi) { KYTGorev.OyunBitti(_blokMax); DEGERLENDIRME.OyunBitti(); }
        SkorGonder();
        KYTGorev.Tirmandi(_heightMax - _tirmanilan);
        _tirmanilan = _heightMax;
        KYTGorev.Kaydet();
        if (_coin) _yukseklikOdulu = _coin.Bitir(_heightMax, _haritasiz);
        // Devam edilen oyunda yalnız artan kısım eklenir
        int elmas = KYTElmas.OyunOdulu(_heightMax, _heightMax > _eskiEnYuksek);
        KYTElmas.Ekle(elmas - _elmasOdulu);
        _elmasOdulu = elmas;
        if (KYTKumbara.Var)
        {
            int pay = KYTKumbara.OyunPayi(_heightMax);
            KYTKumbara.Ekle(pay - _kumbaraPayi);
            _kumbaraPayi = pay;
        }
        if (_denge) _denge.Gizle();
        if (_ogretici) _ogretici.Gizle();
        SoundBox.instance.PlayOneShot(NamesOfSound.fail3);
        SetActiveBtnPause(false);
        _showAnimOfCube = false;
        StartCoroutine(Yikilis());
    }

    // Kat atlama paneliyle başlayan oyun sıralamaya girmez
    void SkorGonder()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if (TEST_PANELI.Kat > 0) return;
#endif
        SIRALAMA.OyunBitti(_heightMax, _blokMax);
    }

    // Bekleme gerçek zamanla: ağır çekim ya da blok menüsü süreyi uzatmasın
    IEnumerator Yikilis()
    {
        Time.timeScale = _agirCekim;
        yield return new WaitForSecondsRealtime(_sureAgirCekim);
        KuleyiDagit();
        ZamaniAyarla();
        yield return new WaitForSecondsRealtime(_sureDagilma);

        if (!_devamEdildi && _canvasDevam && CANVAS_DEVAM.Teklif(_yikilanYerler.Count, _heightMax))
        {
            CANVAS_DEVAM teklif = Instantiate(_canvasDevam);
            teklif.Kur(_yikilanYerler.Count, _heightMax);
            while (teklif.Secim < 0) yield return null;
            int geri = teklif.Secim;
            Destroy(teklif.gameObject);
            if (geri > 0)
            {
                DevamEt(geri);
                yield break;
            }
        }

        // Skorlar pencerede yazıyor; üsttekiler kısa ekranda (tablet) başlığın altına giriyordu
        _canvasUI.Gizle();
        SetBlokMenusuAcik(false);
        CANVAS_CHANGE_CUBE.instantiate.gameObject.SetActive(false);
        GameObject pencere = Instantiate(_canvasGameOverFree);
        CANVAS_GAME_OVER_FREE oyunSonu = pencere.GetComponent<CANVAS_GAME_OVER_FREE>();
        if (_coin) oyunSonu.SetCoin(_coin.Toplanan, _yukseklikOdulu, _haritasiz);
        oyunSonu.SetElmas(_elmasOdulu + (_coin ? _coin.ToplananElmas : 0)); // bulunanlar kayda bulununca işlendi
        oyunSonu.SetSkor(
            _heightMax, _blokMax, KYTGameFree.GetBestHeight(), KYTGameFree.GetBestBlocks(), _heightMax > _eskiEnYuksek, _blokMax > _eskiEnCokBlok);
    }

    // Tek katı cisim olan kuleyi ayrı ayrı küplere böler; her küp kulenin o noktadaki hızını korur
    void KuleyiDagit()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.patlama);
        STTitresim.Yikilis();
        if (_efektler) _efektler.KuleDagildi(_allCubesInScene);

        _yikilanYerler.Clear();
        _yikilanMalzeme.Clear();
        _dagilan.Clear();
        foreach (var kup in _allCubesInScene)
        {
            Vector3 yer = _structure.transform.InverseTransformPoint(kup.transform.position);
            _yikilanYerler.Add(new Vector3(Mathf.Round(yer.x), Mathf.Round(yer.y), Mathf.Round(yer.z)));
            _yikilanMalzeme.Add(kup.Ad);
            _dagilan.Add(kup.gameObject);
        }

        Vector3[] hizlar = new Vector3[_allCubesInScene.Count];
        for (int i = 0; i < hizlar.Length; i++)
            hizlar[i] = _rigiStructure.GetPointVelocity(_allCubesInScene[i].transform.position);

        // Küpler iç içe: sondan başa ayrılır ki her küp yalnız kendini taşısın
        for (int i = hizlar.Length - 1; i >= 0; i--)
        {
            GameObject go = _allCubesInScene[i].gameObject;
            go.transform.SetParent(null, true);
            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.velocity = hizlar[i] + UnityEngine.Random.insideUnitSphere * 1.5f;
            rb.angularVelocity = UnityEngine.Random.insideUnitSphere * 3f;
            Destroy(go, 8f);
        }
        _rigiStructure.isKinematic = true;
    }

    // Dağılan kule, son "geri" küpü olmadan yeniden kurulur. O hâli de devrilecekse biraz daha geri gidilir.
    void DevamEt(int geri)
    {
        _devamEdildi = true;
        foreach (var go in _dagilan)
        {
            if (!go) continue;
            go.SetActive(false); // yeni küpler bu karede yüzlerine bakarken eskiler sayılmasın
            Destroy(go);
        }
        int adet = Mathf.Max(1, _yikilanYerler.Count - geri);
        while (_denge && adet > 1 && _denge.Pay(_yikilanYerler, adet) < DEVAM_PAYI) adet--;
        KuleKur(_yikilanYerler.GetRange(0, adet), _yikilanMalzeme);

        _oyunBitti = false;
        _buzlu = true;
        if (_coin) _coin.Devam();
        if (_denge) _denge.Goster();
        if (_sandik) _sandik.Devam();
        if (_efektler) _efektler.Buz(SonKupYeri);
        SetActiveBtnPause(true);
        UpdateScore();
    }

    // Hazır başlangıç yükseltmesi: 3x3 taban ve ortasında yükselen sütun
    void HazirBasla(int kat)
    {
        // Köşeden başlayıp içe kıvrılır, ortada biter (küpler hep bir öncekine değmeli)
        var yerler = new List<Vector3>
        {
            new Vector3(-1, 0, -1), new Vector3(0, 0, -1), new Vector3(1, 0, -1), new Vector3(1, 0, 0), new Vector3(1, 0, 1),
            new Vector3(0, 0, 1), new Vector3(-1, 0, 1), new Vector3(-1, 0, 0), Vector3.zero
        };
        for (int i = 1; i <= kat; i++) yerler.Add(Vector3.up * i);
        _cubeLast.gameObject.SetActive(false);
        Destroy(_cubeLast.gameObject);
        KuleKur(yerler, yerler.ConvertAll(_ => NameOfCubeMaterial.Tugla));
        if (_coin) _coin.HazirKat(kat);
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // Editör menüsünden (Builder/Test) ya da deneme sürümünde TEST_PANELI'nden: alt 11 katı 3x3, üstü ince kule
    void TestKulesi(int kat)
    {
        if (kat <= 10) return;
        while (!KYTSandik.Bitti) KYTSandik.Ac(); // sandık pencereleri denemeyi bölmesin
        int[,] spiral = { { -1, -1 }, { 0, -1 }, { 1, -1 }, { 1, 0 }, { 1, 1 }, { 0, 1 }, { -1, 1 }, { -1, 0 }, { 0, 0 } };
        var yerler = new List<Vector3>();
        for (int y = 0; y <= 10; y++)
            for (int i = 0; i < 9; i++)
            {
                int k = y % 2 == 0 ? i : 8 - i;
                yerler.Add(new Vector3(spiral[k, 0], y, spiral[k, 1]));
            }
        for (int y = 11; y <= kat; y++) yerler.Add(Vector3.up * y);
        foreach (var kup in _allCubesInScene)
        {
            kup.gameObject.SetActive(false);
            Destroy(kup.gameObject);
        }
        KuleKur(yerler, yerler.ConvertAll(_ => NameOfCubeMaterial.Tugla));
        if (_coin) _coin.HazirKat(kat);
        if (_arkaPlan) _arkaPlan.Atla(kat);
    }
#endif

    // Verilen yerlere sırayla küp koyar. Süre, oyuncu ilk küpünü koyana kadar işlemez.
    void KuleKur(List<Vector3> yerler, List<NameOfCubeMaterial> malzeme)
    {
        _rigiStructure.isKinematic = true;
        _structure.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        _allCubesInScene.Clear();
        Transform ust = _structure.transform;
        for (int i = 0; i < yerler.Count; i++)
        {
            Cube kup = Instantiate(_cloneCube, ust).GetComponent<Cube>();
            kup.YenidenKur(yerler[i] - (i > 0 ? yerler[i - 1] : Vector3.zero), malzeme[i]);
            _allCubesInScene.Add(kup);
            ust = kup.transform;
        }
        _cubeLast = _allCubesInScene[_allCubesInScene.Count - 1];
        Physics.SyncTransforms();
        _cubeLast.YuzleriYenidenBak();
        if (_cubeLast.Sikisti) YerKalmadi(_cubeLast);
        _rigiStructure.isKinematic = false;
        _rigiStructure.useGravity = true;
        _rigiStructure.WakeUp();
        _gecenSure = 0;
        _zamanDurdu = true;
        _counterAnimChange = 0;
        _showAnimOfCube = true;
    }

}
