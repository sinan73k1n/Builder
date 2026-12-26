using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CameraLooks : MonoBehaviour
{
    [SerializeField] [Range(1f, 100f)] float _speed;
    Tween _tween;
    bool _isTurning = false;

    [Tooltip("Uzaklaşınca bırakılan fazladan pay: kamera her blokta değil, arada bir hareket etsin")]
    [SerializeField] [Range(0f, 10f)] float _pay = 4f;
    Camera _kamera;
    Vector3 _ilkYer;
    float _sin, _cos, _uzaklik = 0;

    private void Awake()
    {
        _kamera = GetComponentInChildren<Camera>();
        _ilkYer = _kamera.transform.localPosition;
        float aci = _kamera.transform.localEulerAngles.x * Mathf.Deg2Rad;
        _sin = Mathf.Sin(aci);
        _cos = Mathf.Cos(aci);
    }

    // Kulenin tepesi ekranda "ustSinir"in (0-1) altında, yanları ekranın içinde kalacak kadar uzaklaşır.
    // Ekran oranından bağımsız: tablette de uzun telefonda da aynı kural. Uzaklaştıysa true döner.
    public bool KadrajaAl(float tepe, float yaricap, float ustSinir)
    {
        if (Sigiyor(_uzaklik, tepe, yaricap, ustSinir)) return false;
        float yeni = _uzaklik;
        while (yeni < 900 && !Sigiyor(yeni, tepe, yaricap, ustSinir)) yeni += 0.5f;
        _uzaklik = yeni + _pay;
        _kamera.transform.DOLocalMove(_ilkYer + new Vector3(0, _uzaklik, -_uzaklik), 1.5f).SetEase(Ease.OutQuad);
        return true;
    }

    bool Sigiyor(float uzaklik, float tepe, float yaricap, float ustSinir)
    {
        float yanTan = Mathf.Tan(_kamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float dy = tepe - (_ilkYer.y + uzaklik);
        float dz = -_ilkYer.z + uzaklik;
        // Kamera döndüğü için kulenin en taşan yanı hem öne hem arkaya gelebilir
        for (int i = -1; i <= 1; i += 2)
        {
            float z = dz + i * yaricap;
            float derinlik = z * _cos - dy * _sin;
            float yukari = dy * _cos + z * _sin;
            if (derinlik <= 1) return false;
            if (yukari / (derinlik * yanTan) > ustSinir * 2 - 1) return false;
            if (yaricap / (derinlik * yanTan * _kamera.aspect) > 0.95f) return false;
        }
        return true;
    }

    public void StartRotate()
    {
      _tween=  transform.DORotate(new Vector3(0,180, 0), _speed).SetLoops(-1, LoopType.Incremental).SetEase(Ease.Linear).SetLink(gameObject);
        _isTurning = true;
    }
    public void StopRotate()
    {
       
        _tween.Kill();
        
        _isTurning = false;

    }


    
    //PARAMETERS
    public bool IsTurning() => _isTurning;

}
