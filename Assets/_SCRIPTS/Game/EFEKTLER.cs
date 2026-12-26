using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

// Oyunun "hissi": yerleşme parlaması, toz, kamera sarsıntısı, yıkılış.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız efektler görünmez.
public class EFEKTLER : MonoBehaviour
{
    [SerializeField] MeshRenderer _parlama;
    [SerializeField] ParticleSystem _toz;
    [SerializeField] Transform _kamera;
    [SerializeField] [Range(0f, 3f)] float _sarsintiYerlesme = 0.25f, _sarsintiYikilis = 2.5f;

    static readonly int RENK = Shader.PropertyToID("_BaseColor");
    const int YIKILISTA_EN_COK_TOZ = 240;

    Tween _tweenParlama, _tweenSarsinti;
    Color _renkParlama;

    private void Awake()
    {
        if (_parlama)
        {
            _renkParlama = _parlama.sharedMaterial.GetColor(RENK);
            _parlama.gameObject.SetActive(false);
        }
    }

    public void BlokKondu(Cube cube, NameOfCubeMaterial malzeme)
    {
        // Yeni küp öncekinin çocuğudur → temas yüzü ikisinin tam ortası
        Vector3 temas = (cube.transform.position + cube.transform.parent.position) / 2f;
        TozCikar(temas, 14, TozRengi(malzeme), 0.45f);
        Parla(cube.transform);
        Sars(_sarsintiYerlesme, 0.15f);
    }

    public void KuleDagildi(List<Cube> cubes, NameOfCubeMaterial malzeme)
    {
        ParlamayiBirak();
        int adet = Mathf.Clamp(YIKILISTA_EN_COK_TOZ / Mathf.Max(1, cubes.Count), 1, 12);
        foreach (var cube in cubes) TozCikar(cube.transform.position, adet, TozRengi(malzeme), 0.6f);
        Sars(_sarsintiYikilis, 0.6f);
    }

    public void Sac(Vector3 yer, int adet, Color renk, float yayilma, float sarsinti)
    {
        TozCikar(yer, adet, renk, yayilma);
        if (sarsinti > 0) Sars(sarsinti, 0.35f);
    }

    public void Buz(Vector3 yer) { TozCikar(yer, 24, new Color(0.6f, 0.92f, 1f), 0.7f); }

    public void KupKoptu(Vector3 yer)
    {
        TozCikar(yer, 12, TozRengi(GameManager.instantiate.GetChozenNameOfCubeMaterial()), 0.5f);
        ParlamayiBirak();
    }

    void ParlamayiBirak()
    {
        _tweenParlama.Kill();
        if (!_parlama) return;
        _parlama.transform.SetParent(transform, false);
        _parlama.gameObject.SetActive(false);
    }

    public void CoinAlindi(Vector3 yer) { TozCikar(yer, 18, new Color(1f, 0.78f, 0.2f), 0.3f); }

    // Yerleşen küpün üstünde büyüyüp sönen kabuk. Küpün kendisi ölçeklenmez: çarpışma kutusu ve denge bozulurdu.
    void Parla(Transform hedef)
    {
        if (!_parlama) return;
        _tweenParlama.Kill();
        Transform t = _parlama.transform;
        t.SetParent(hedef, false);
        t.localPosition = Vector3.zero;
        t.localRotation = Quaternion.identity;
        _parlama.gameObject.SetActive(true);
        _tweenParlama = DOVirtual.Float(0, 1, 0.3f, v =>
        {
            t.localScale = Vector3.one * Mathf.Lerp(1.03f, 1.4f, v);
            Color c = _renkParlama;
            c.a *= 1 - v;
            _parlama.material.SetColor(RENK, c);
        }).SetEase(Ease.OutQuad).SetLink(_parlama.gameObject).OnComplete(() => _parlama.gameObject.SetActive(false));
    }

    void TozCikar(Vector3 yer, int adet, Color renk, float yayilma)
    {
        if (!_toz) return;
        var p = new ParticleSystem.EmitParams();
        for (int i = 0; i < adet; i++)
        {
            Vector3 yon = Random.onUnitSphere;
            p.position = yer + yon * yayilma;
            p.velocity = yon * Random.Range(0.8f, 2.6f) + Vector3.up * 0.8f;
            p.startColor = Color.Lerp(renk, Color.white, Random.Range(0f, 0.35f));
            _toz.Emit(p, 1);
        }
    }

    void Sars(float guc, float sure)
    {
        if (!_kamera) return;
        _tweenSarsinti.Kill(true);
        _tweenSarsinti = _kamera.DOShakeRotation(sure, guc, 18, 90, true).SetLink(_kamera.gameObject);
    }

    static Color TozRengi(NameOfCubeMaterial malzeme)
    {
        switch (malzeme)
        {
            case NameOfCubeMaterial.Ytong: return new Color(0.92f, 0.9f, 0.84f);
            case NameOfCubeMaterial.Kutuk: return new Color(0.72f, 0.5f, 0.3f);
            case NameOfCubeMaterial.Agac1:
            case NameOfCubeMaterial.Agac2: return new Color(0.62f, 0.36f, 0.2f);
            case NameOfCubeMaterial.Tas: return new Color(0.6f, 0.62f, 0.68f);
            case NameOfCubeMaterial.Buz: return new Color(0.7f, 0.92f, 1f);
            case NameOfCubeMaterial.Altin: return new Color(1f, 0.8f, 0.25f);
            case NameOfCubeMaterial.Lav: return new Color(1f, 0.5f, 0.12f);
            case NameOfCubeMaterial.Galaksi: return new Color(0.75f, 0.4f, 0.95f);
            default: return new Color(0.8f, 0.3f, 0.24f);
        }
    }
}
