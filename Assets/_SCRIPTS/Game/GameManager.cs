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
    NameOfCubeMaterial _chosenNameOfCubeMat,_chosenTempNameOfCubeMat;
    Cube _cubeLast;
    List<Cube> _allCubesInScene = new List<Cube>();
    bool _showAnimOfCube = false;
    bool _oyunBitti = false, _duraklatildi = false, _blokMenusuAcik = false;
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
        _eskiEnYuksek = KYTGameFree.GetBestHeight();
        _eskiEnCokBlok = KYTGameFree.GetBestBlocks();
        _allCubesInScene.Add(_cubeLast);
        _rigiStructure = _structure.GetComponent<Rigidbody>();

        _chosenNameOfCubeMat = KYTGameFree.GetChosenMaterial();
        // Menü seçim yapılmadan kapatılırsa kayıtlı blok aynen kalsın
        _chosenTempNameOfCubeMat = _chosenNameOfCubeMat;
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
        CANVAS_CHANGE_CUBE.instantiate.SetChosenView(STResources.GetPlayerMaterialSprite(_chosenNameOfCubeMat), KYTGameFree.GetGorunenAd(_chosenNameOfCubeMat));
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
        if (pause && !_oyunBitti && !_duraklatildi && !_blokMenusuAcik)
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
        if (!_cubeLast.IsFaceWorked()) return;
        _gecenSure += Time.deltaTime;
        float sure = GetBlokSuresi();
        _canvasUI.SetSure(1f - _gecenSure / sure);
        if (_gecenSure >= sure) BlokKoy();
    }
    float GetBlokSuresi() => Mathf.Lerp(_sureBaslangic, _sureEnKisa, (float)_allCubesInScene.Count / _sureEnKisaBlok);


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
        _canvasUI.SetSure(1);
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
    void ZamaniAyarla() { Time.timeScale = _duraklatildi || _blokMenusuAcik ? 0 : 1; }

    public void ButtonContiune()
    {

        SetActiveBtnPause(true);
       ///// yapılacaklar
    }

    // PARAMETERS
    public void SetActiveBtnPause(bool v)
    {
        _canvasUI.SetActivePauseButton(v);
    }

    private void UpdateScore()
    {
        int height = Convert.ToInt32(Math.Round(_cubeLast.gameObject.transform.position.y));
        _heightMax = height > _heightMax ? height : _heightMax;
        _canvasUI.SetScore(_allCubesInScene.Count, _heightMax);
        UpdateCameraDistance();
        if (_arkaPlan) _arkaPlan.SetYukseklik(_heightMax);
        if (_denge) _denge.KuleDegisti(_structure.transform, _allCubesInScene);
        if (_ogretici) _ogretici.SetBlok(_allCubesInScene.Count);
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
        return temp < 0.4f ? 0.4f : temp;
    }
    public NameOfCubeMaterial GetChozenNameOfCubeMaterial() => _chosenNameOfCubeMat;
    public void SetTempChosenMaterial(NameOfCubeMaterial nameOfCubeMaterial)
    {
        CANVAS_CHANGE_CUBE.instantiate.SetChanged(true);
        _chosenTempNameOfCubeMat = nameOfCubeMaterial;
        CANVAS_CHANGE_CUBE.instantiate.SetChosenView(STResources.GetPlayerMaterialSprite(nameOfCubeMaterial), KYTGameFree.GetGorunenAd(nameOfCubeMaterial));

    }
    public void SetChosenMaterial()
    {
        // eğer para varsa / yoksa
        KYTGameFree.SetChosenMaterial(_chosenTempNameOfCubeMat);
        _chosenNameOfCubeMat = _chosenTempNameOfCubeMat;
        _chosenMat = STResources.GetPlayerMaterial(_chosenNameOfCubeMat);
    }
    
    // STATES OF GAME

    public void Finish()
    {
        // Yıkılırken alandan çıkan her küp buraya gelir; oyun bir kez biter
        if (_oyunBitti) return;
        _oyunBitti = true;
        PlayerPrefs.Save();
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
        pencere.GetComponent<CANVAS_GAME_OVER_FREE>().SetSkor(
            _heightMax, _allCubesInScene.Count, KYTGameFree.GetBestHeight(), KYTGameFree.GetBestBlocks(), _heightMax > _eskiEnYuksek, _allCubesInScene.Count > _eskiEnCokBlok);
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
