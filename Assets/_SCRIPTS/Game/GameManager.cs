using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager instantiate;
    [SerializeField] GameObject _cloneCube, _structure,_canvasPause,_canvasGameOverFree;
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
    Cube _cubeLast;
    List<Cube> _allCubesInScene = new List<Cube>();
    bool _showAnimOfCube = false;
    bool _oyunBitti = false, _duraklatildi = false, _blokMenusuAcik = false, _sandikAcik = false, _zamanDurdu = false;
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
    int _yukseklikOdulu = 0, _elmasOdulu = 0, _blokMax = 1;

    Material _chosenMat;
    private void Awake()
    {
        instantiate = this;
        Application.targetFrameRate = 60;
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
        _enGenis = Mathf.Max(0, (KYTZemin.Yaricap() - 2.2f) * 2.5f); // büyütülmüş zemin haritanın üstüne taşmasın
        _eskiEnYuksek = KYTGameFree.GetBestHeight();
        _eskiEnCokBlok = KYTGameFree.GetBestBlocks();
        _allCubesInScene.Add(_cubeLast);
        _rigiStructure = _structure.GetComponent<Rigidbody>();

        _chosenNameOfCubeMat = KYTGameFree.GetChosenMaterial();
        _chosenMat = STResources.GetPlayerMaterial(_chosenNameOfCubeMat);
       

    }

   

    private void Start()
    {
       
        StartCoroutine(StartCor());
        UpdateScore();

    }

    IEnumerator StartCor()
    {
        _cubeLast.SetMaterial(_chosenMat);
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
        _zamanDurdu = false;
        _canvasUI.SetSure(1);
        if (_coin) _coin.BlokKonuyor(_cubeLast, _cubeLast.GetSelectedFace());
        _rigiStructure.useGravity = false;
        _showAnimOfCube = false;
        _cubeLast.HideAllFaceObj();

        Vector3 locPos =  _cubeLast.GetSpawnFromSelectedFace();
        GameObject go = Instantiate(_cloneCube, _cubeLast.transform);
        _cubeLast = go.GetComponent<Cube>();

       // _chosenMat = STResources.GetPlayerMaterial(_chosenNameOfCubeMat);
        _cubeLast.SetParameters(locPos,_chosenMat);

        _allCubesInScene.Add(_cubeLast);
        _rigiStructure.useGravity = true;
        _counterAnimChange = GetSpeedAnimChange() - 0.4f;
        _showAnimOfCube = true;

        int oncekiYukseklik = _heightMax;
        UpdateScore();

        // Kule yükseldiyse nota bir basamak çıkar, yana konan blok kalın sesle oturur
        float nota = _heightMax > oncekiYukseklik ? NOTALAR[_heightMax % NOTALAR.Length] : 0.8f;
        SoundBox.instance.PlayPerdeli(NamesOfSound.craft, nota);
        STTitresim.Yerlesme();
        if (_efektler) _efektler.BlokKondu(_cubeLast, _chosenNameOfCubeMat);
        if (_coin) _coin.BlokKondu(_cubeLast, _heightMax);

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
        if (_efektler) _efektler.KupKoptu(_cubeLast.transform.position);
        for (int i = 0; i < adet; i++)
        {
            Cube kup = _allCubesInScene[_allCubesInScene.Count - 1];
            _allCubesInScene.RemoveAt(_allCubesInScene.Count - 1);
            kopan.Add(kup);
            kup.Kop(itme * UnityEngine.Random.Range(3f, 5f) + Vector3.up * UnityEngine.Random.Range(1f, 3f));
        }
        _cubeLast = _allCubesInScene[_allCubesInScene.Count - 1];
        _cubeLast.YuzleriYenidenBak();
        _rigiStructure.WakeUp();
        _gecenSure = 0;
        _counterAnimChange = GetSpeedAnimChange() - 0.4f;
        _showAnimOfCube = true;
        if (!_oyunBitti) UpdateScore();
        return kopan;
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

    // Sıradaki küp konana kadar süre işlemez
    public bool ZamaniDurdur()
    {
        if (_oyunBitti || _zamanDurdu || _allCubesInScene.Count < 2) return false;
        _zamanDurdu = true;
        SoundBox.instance.PlayOneShot(NamesOfSound.don);
        if (_efektler) _efektler.Buz(SonKupYeri);
        return true;
    }

    // Ucun altında çıkar ki sıradaki küpü kapatmasın; alçak kulede zeminin altına kaçmaz
    public void Yazi(string yazi) { _canvasUI.Yazi(yazi, SonKupYeri + Vector3.down * Mathf.Min(6, _heightMax + 1)); }

    // PARAMETERS
    public Transform Kule => _structure.transform;
    public bool OyunSuruyor => !_oyunBitti;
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
        KYTGameFree.SetChosenMaterial(ad);
        PlayerPrefs.Save();
        _chosenNameOfCubeMat = ad;
        _chosenMat = STResources.GetPlayerMaterial(ad);
        CANVAS_CHANGE_CUBE.instantiate.SetSecili(ad);
    }

    // STATES OF GAME

    public void Finish()
    {
        // Yıkılırken alandan çıkan her küp buraya gelir; oyun bir kez biter
        if (_oyunBitti) return;
        _oyunBitti = true;
        PlayerPrefs.Save();
        if (_coin) _yukseklikOdulu = _coin.Bitir(_heightMax);
        _elmasOdulu = KYTElmas.OyunOdulu(_heightMax, _heightMax > _eskiEnYuksek);
        KYTElmas.Ekle(_elmasOdulu);
        if (_coin) _elmasOdulu += _coin.ToplananElmas; // bulunanlar kayda bulununca işlendi
        if (_denge) _denge.Gizle();
        if (_ogretici) _ogretici.Gizle();
        SoundBox.instance.PlayOneShot(NamesOfSound.fail3);
        SetActiveBtnPause(false);
        _showAnimOfCube = false;
        _cubeLast.HideAllFaceObj();
        StartCoroutine(Yikilis());
    }

    // Bekleme gerçek zamanla: ağır çekim ya da blok menüsü süreyi uzatmasın
    IEnumerator Yikilis()
    {
        Time.timeScale = _agirCekim;
        yield return new WaitForSecondsRealtime(_sureAgirCekim);
        KuleyiDagit();
        ZamaniAyarla();
        yield return new WaitForSecondsRealtime(_sureDagilma);

        // Skorlar pencerede yazıyor; üsttekiler kısa ekranda (tablet) başlığın altına giriyordu
        _canvasUI.Gizle();
        SetBlokMenusuAcik(false);
        CANVAS_CHANGE_CUBE.instantiate.gameObject.SetActive(false);
        GameObject pencere = Instantiate(_canvasGameOverFree);
        CANVAS_GAME_OVER_FREE oyunSonu = pencere.GetComponent<CANVAS_GAME_OVER_FREE>();
        if (_coin) oyunSonu.SetCoin(_coin.Toplanan, _yukseklikOdulu);
        oyunSonu.SetElmas(_elmasOdulu);
        oyunSonu.SetSkor(
            _heightMax, _blokMax, KYTGameFree.GetBestHeight(), KYTGameFree.GetBestBlocks(), _heightMax > _eskiEnYuksek, _blokMax > _eskiEnCokBlok);
    }

    // Tek katı cisim olan kuleyi ayrı ayrı küplere böler; her küp kulenin o noktadaki hızını korur
    void KuleyiDagit()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.patlama);
        STTitresim.Yikilis();
        if (_efektler) _efektler.KuleDagildi(_allCubesInScene, _chosenNameOfCubeMat);

        Vector3[] hizlar = new Vector3[_allCubesInScene.Count];
        for (int i = 0; i < hizlar.Length; i++)
            hizlar[i] = _rigiStructure.GetPointVelocity(_allCubesInScene[i].transform.position);

        // Küpler iç içe: sondan başa ayrılır ki her küp yalnız kendini taşısın
        for (int i = hizlar.Length - 1; i >= 0; i--)
        {
            GameObject go = _allCubesInScene[i].gameObject;
            go.transform.SetParent(null, true);
            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.velocity = hizlar[i] + UnityEngine.Random.insideUnitSphere * 1.5f;
            rb.angularVelocity = UnityEngine.Random.insideUnitSphere * 3f;
            Destroy(go, 8f);
        }
        _rigiStructure.isKinematic = true;
    }


}
