using System.Collections.Generic;
using UnityEngine;

// Zemindeki denge izi: nokta kulenin ağırlık merkezi, çerçeve kulenin bastığı alan.
// Nokta çerçevenin dışına çıkarsa kule devrilir. Yeşil güvenli, kırmızı tehlike.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız iz görünmez.
public class DENGE : MonoBehaviour
{
    [SerializeField] MeshRenderer _nokta;
    [SerializeField] LineRenderer _cerceve;
    [SerializeField] Color _guvenli = new Color(0.3f, 0.9f, 0.35f), _dikkat = new Color(1f, 0.8f, 0.15f), _tehlike = new Color(0.95f, 0.15f, 0.15f);
    [Tooltip("Kenara bu kadar (küp) uzaktayken tam yeşil")]
    [SerializeField] [Range(0.1f, 1f)] float _guvenliPay = 0.4f;
    [SerializeField] [Range(0.1f, 1f)] float _boy = 0.42f;
    [Tooltip("Kamera uzaklaşınca iz küçülüp kaybolmasın: uzaklığın bu oranından küçük çizilmez")]
    [SerializeField] [Range(0f, 0.1f)] float _enAzOran = 0.024f;

    const float ZEMIN = -0.5f, PLATFORM = 1.5f;
    static readonly int RENK = Shader.PropertyToID("_Color");

    Transform _kule, _kamera;
    Vector3 _merkez, _gorunen;
    readonly List<Vector2> _alan = new List<Vector2>();
    bool _ilk = true;

    private void Awake()
    {
        _kamera = Camera.main.transform;
        Goster(false);
    }

    public void KuleDegisti(Transform kule, List<Cube> cubes)
    {
        _kule = kule;
        // Bütün küpler aynı ağırlıkta → ağırlık merkezi konumlarının ortalaması
        Vector3 toplam = Vector3.zero;
        var koseler = new List<Vector2>();
        foreach (var cube in cubes)
        {
            Vector3 p = kule.InverseTransformPoint(cube.transform.position);
            toplam += p;
            if (Mathf.Abs(p.y) > 0.3f || Mathf.Abs(p.x) > PLATFORM || Mathf.Abs(p.z) > PLATFORM) continue;
            for (int i = -1; i <= 1; i += 2)
                for (int j = -1; j <= 1; j += 2)
                    koseler.Add(new Vector2(p.x + i * 0.5f, p.z + j * 0.5f));
        }
        _merkez = toplam / cubes.Count;
        DisSinir(koseler);
        if (_ilk) _gorunen = _merkez;
        _ilk = false;
        Goster(_alan.Count > 2);
    }

    public void Gizle() { _kule = null; Goster(false); }

    void Goster(bool v)
    {
        if (_nokta) _nokta.gameObject.SetActive(v);
        if (_cerceve) _cerceve.gameObject.SetActive(v);
    }

    private void LateUpdate()
    {
        if (!_kule || _alan.Count < 3) return;
        _gorunen = Vector3.Lerp(_gorunen, _merkez, 1 - Mathf.Exp(-12 * Time.deltaTime));

        float pay = KenaraUzaklik(new Vector2(_merkez.x, _merkez.z));
        float t = Mathf.Clamp01(pay / _guvenliPay);
        Color renk = t > 0.5f ? Color.Lerp(_dikkat, _guvenli, t * 2 - 1) : Color.Lerp(_tehlike, _dikkat, t * 2);

        float uzaklik = Vector3.Distance(_kamera.position, _kule.position);
        float boy = Mathf.Max(_boy, uzaklik * _enAzOran);
        if (t < 0.4f) boy *= 1 + 0.18f * Mathf.Sin(Time.time * 12); // tehlikede nabız gibi atar

        Vector3 yer = _kule.TransformPoint(_gorunen);
        yer.y = ZEMIN;
        _nokta.transform.position = yer;
        _nokta.transform.localScale = Vector3.one * boy;
        _nokta.material.SetColor(RENK, renk);

        _cerceve.widthMultiplier = Mathf.Max(0.05f, uzaklik * 0.003f);
        for (int i = 0; i < _alan.Count; i++)
            _cerceve.SetPosition(i, _kule.TransformPoint(new Vector3(_alan[i].x, ZEMIN, _alan[i].y)));
    }

    // İçerideyse artı, dışarıdaysa eksi (küp birimi)
    float KenaraUzaklik(Vector2 p)
    {
        float enAz = float.MaxValue;
        for (int i = 0; i < _alan.Count; i++)
        {
            Vector2 a = _alan[i], kenar = (_alan[(i + 1) % _alan.Count] - a).normalized, v = p - a;
            enAz = Mathf.Min(enAz, kenar.x * v.y - kenar.y * v.x);
        }
        return enAz;
    }

    // Zemine basan küplerin köşelerini saran en dar dışbükey sınır (saat yönünün tersine)
    void DisSinir(List<Vector2> n)
    {
        _alan.Clear();
        if (n.Count > 2)
        {
            n.Sort((a, b) => Mathf.Abs(a.x - b.x) > 0.001f ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
            for (int i = 0; i < n.Count; i++) Ekle(n[i], 0);
            int alt = _alan.Count - 1;
            for (int i = n.Count - 2; i >= 0; i--) Ekle(n[i], alt);
            _alan.RemoveAt(_alan.Count - 1);
        }
        _cerceve.positionCount = _alan.Count;
    }

    void Ekle(Vector2 p, int taban)
    {
        while (_alan.Count >= taban + 2)
        {
            Vector2 a = _alan[_alan.Count - 2], b = _alan[_alan.Count - 1];
            if ((b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x) > 0.001f) break;
            _alan.RemoveAt(_alan.Count - 1);
        }
        _alan.Add(p);
    }
}
