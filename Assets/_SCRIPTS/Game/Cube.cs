using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    [SerializeField] GameObject _objTop, _objBottom, _objLeft, _objRight, _objFront, _objBack;
    [SerializeField] GameObject[] _sensors;

    Vector3 _ownLoc;
    List<FaceOfCube> _nullFaces = new List<FaceOfCube> {
        FaceOfCube.Top, FaceOfCube.Bottom, FaceOfCube.Left, FaceOfCube.Right, FaceOfCube.Front, FaceOfCube.Back };
    FaceOfCube _selectedFace;
    bool _faceWorked = false, _yenidenKuruldu = false;
    MeshRenderer _meshRenderer;
    private void Awake()
    {
        _ownLoc = transform.position;
        _meshRenderer = GetComponent<MeshRenderer>();
        HideAllFaceObj();
            


    }
    private void Start()
    {
        if (!_yenidenKuruldu) StartCoroutine(FirstStart());

    }
    IEnumerator FirstStart()
    {
        ActiveSensors();
        yield return new WaitForSeconds(0.2f);
        if (Sikisti) GameManager.instantiate.YerKalmadi(this);
        else _selectedFace = GetRandomNullFace();
    }

    // Altı yüzü de dolu: buradan devam edilemez
    public bool Sikisti => _nullFaces.Count == 0;

    // Hazır kuleye konan küp: sensörle beklemez, yüzlerine gerekince YuzleriYenidenBak ile bakılır
    public void YenidenKur(Vector3 localPos, NameOfCubeMaterial ad)
    {
        _yenidenKuruldu = true;
        SetParameters(localPos, ad);
    }

    public void DetectedFace(FaceOfCube face) { _nullFaces.Remove(face); }
    public void HideAllFaceObj() {
        _objTop.SetActive(false);
        _objBottom.SetActive(false);
        _objLeft.SetActive(false);
        _objRight.SetActive(false);
        _objFront.SetActive(false);
        _objBack.SetActive(false);
    }
     FaceOfCube GetRandomNullFace() {
        return _nullFaces[Random.Range(0, _nullFaces.Count)];
    }
    FaceOfCube GetRandomNullFaceWithoutThisFace(FaceOfCube faceOfCube)
    {
        if (_nullFaces.Count == 1) return _nullFaces[0];
        _nullFaces.Remove(faceOfCube);
        FaceOfCube temp = GetRandomNullFace();
        _nullFaces.Add(faceOfCube);
        return temp;
    }
    public void RandomShowFace()
    {
        HideAllFaceObj();
        if (Sikisti) return;
        FaceOfCube face = GetRandomNullFaceWithoutThisFace(_selectedFace);
        _selectedFace = face;
        _faceWorked = true;
        switch (face)
        {
            case FaceOfCube.Top:
                _objTop.SetActive(true);
                break;
            case FaceOfCube.Bottom:
                _objBottom.SetActive(true);
                break;
            case FaceOfCube.Left:
                _objLeft.SetActive(true);
                break;
            case FaceOfCube.Right:
                _objRight.SetActive(true);
                break;
            case FaceOfCube.Front:
                _objFront.SetActive(true);
                break;
            case FaceOfCube.Back:
                _objBack.SetActive(true);
                break;
            default:
                break;
        }
    }

    public void SetParameters(Vector3 localPos, NameOfCubeMaterial ad)
    {
        SetMaterial(ad);
        transform.localPosition = localPos;
        transform.localRotation = Quaternion.Euler(0, 0, 0);
    }

    public Vector3 GetSpawnFromSelectedFace()
    {
       
        return STCube.GetSpawnLocalPosFromFace(_selectedFace);
    }


    // Küpün bloğu: çarpmaya ne kadar dayanacağını da belirler
    public NameOfCubeMaterial Ad { get; private set; } = NameOfCubeMaterial.Tugla;
    public void SetMaterial(NameOfCubeMaterial ad)
    {
        Ad = ad;
        _meshRenderer.sharedMaterial = STResources.GetPlayerMaterial(ad);
    }
   void ActiveSensors()
    {
        foreach (var item in _sensors)
        {
            item.SetActive(true); 
        }
    }
    public void DestroyWithBomb(float countDown)
    {

        Destroy(gameObject, countDown);
    }

    public bool IsFaceWorked() => _faceWorked;
    public FaceOfCube GetSelectedFace() => _selectedFace;

    // Uçtaki küp koptu, bu küp yeniden son küp oldu: çevresi değişmiş olabilir, yüzlere baştan bakılır
    public void YuzleriYenidenBak()
    {
        _nullFaces.Clear();
        foreach (FaceOfCube yuz in System.Enum.GetValues(typeof(FaceOfCube)))
        {
            Vector3 yer = transform.TransformPoint(STCube.GetSpawnLocalPosFromFace(yuz));
            bool dolu = false;
            foreach (var c in Physics.OverlapBox(yer, Vector3.one * 0.3f, transform.rotation))
                dolu |= c.CompareTag(TagsOfGO.PlayerCube.ToString());
            if (!dolu) _nullFaces.Add(yuz);
        }
        _faceWorked = !Sikisti;
        if (!Sikisti) _selectedFace = GetRandomNullFace();
    }

    // Kuleden ayrılıp düşer; çarpışması kapanır ki düşerken kuleyi devirmesin
    public void Kop(Vector3 hiz)
    {
        StopAllCoroutines();
        HideAllFaceObj();
        foreach (var c in GetComponentsInChildren<Collider>(true)) c.enabled = false;
        transform.SetParent(null, true);
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.velocity = hiz;
        rb.angularVelocity = Random.insideUnitSphere * 6f;
        Destroy(gameObject, 4f);
    }

    // Boş yüzlerden rastgele birini verir; yalnızYan istenir ama yan yüz yoksa hepsine bakar
    public bool BosYuzSec(bool yalnizYan, out FaceOfCube yuz)
    {
        List<FaceOfCube> aday = _nullFaces;
        if (yalnizYan)
        {
            aday = _nullFaces.FindAll(f => f != FaceOfCube.Top && f != FaceOfCube.Bottom);
            if (aday.Count == 0) aday = _nullFaces;
        }
        yuz = aday.Count > 0 ? aday[Random.Range(0, aday.Count)] : FaceOfCube.Top;
        return aday.Count > 0;
    }





}
