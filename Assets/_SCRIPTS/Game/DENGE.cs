using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Alttaki denge haritası: zemine yukarıdan bakış, kamerayla birlikte döner.
// Beyaz çerçeve kulenin bastığı alan, nokta ağırlık merkezi. Bilerek sade: süre kısıtlı, göz tek yere baksın.
// Nokta çerçevenin dışına çıkarsa kule devrilir. Yeşil güvenli, kırmızı tehlike.
// Görünümünü oyuncu ayarlardan seçer: kapalı / yalnız çizgiler / zeminle birlikte.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız harita görünmez.
[RequireComponent(typeof(CanvasRenderer))]
public class DENGE : MaskableGraphic
{
    [Tooltip("Oyun bitince gizlenecek nesne")]
    [SerializeField] GameObject _kutu;
    [SerializeField] Color _guvenli = new Color(0.3f, 0.9f, 0.35f), _dikkat = new Color(1f, 0.8f, 0.15f), _tehlike = new Color(0.95f, 0.15f, 0.15f);
    [SerializeField] Color _zemin = new Color(0.25f, 0.6f, 0.34f), _kenarlik = new Color(0.24f, 0.14f, 0.09f);
    [Tooltip("Kenara bu kadar (küp) uzaktayken tam yeşil")]
    [SerializeField] [Range(0.1f, 1f)] float _guvenliPay = 0.4f;
    [Tooltip("Bakış eğikliği: 1 = tam tepeden")]
    [SerializeField] [Range(0.3f, 1f)] float _egim = 0.62f;

    // PAY: zeminin en uzak köşesiyle haritanın kenarı arasındaki boşluk (oran)
    const float KENARLIK = 0.13f, PAY = 1.11f;
    static readonly Color KOYU = new Color(0.09f, 0.1f, 0.18f);

    Transform _kule, _kamera;
    Vector3 _merkez, _gorunen;
    readonly List<Vector2> _alan = new List<Vector2>();
    bool _ilk = true;
    float _birim, _genislik;
    Vector2 _sag, _ileri, _orta;

    protected override void Awake()
    {
        base.Awake();
        if (Application.isPlaying) _kamera = Camera.main.transform;
        _genislik = KYTZemin.Yaricap() * PAY;
    }

    public void KuleDegisti(Transform kule, List<Cube> cubes)
    {
        _kule = kule;
        Hesapla(cubes.ConvertAll(cube => kule.InverseTransformPoint(cube.transform.position)), cubes.Count);
        if (_ilk) _gorunen = _merkez;
        _ilk = false;
    }

    // Dizinin ilk "adet" küpüyle kurulan kulenin devrilmeye uzaklığı (küp birimi, eksi = devrilir)
    public float Pay(List<Vector3> yerler, int adet)
    {
        Hesapla(yerler, adet);
        return KenaraUzaklik(new Vector2(_merkez.x, _merkez.z));
    }

    // Bütün küpler aynı ağırlıkta → ağırlık merkezi konumlarının ortalaması
    void Hesapla(List<Vector3> yerler, int adet)
    {
        Vector3 toplam = Vector3.zero;
        var koseler = new List<Vector2>();
        for (int n = 0; n < adet; n++)
        {
            Vector3 p = yerler[n];
            toplam += p;
            if (Mathf.Abs(p.y) > 0.3f || !KYTZemin.Var(Mathf.RoundToInt(p.x), Mathf.RoundToInt(p.z))) continue;
            for (int i = -1; i <= 1; i += 2)
                for (int j = -1; j <= 1; j += 2)
                    koseler.Add(new Vector2(p.x + i * 0.5f, p.z + j * 0.5f));
        }
        _merkez = toplam / adet;
        DisSinir(koseler);
    }

    public void Goster() { _kutu.SetActive(true); }

    public void Gizle()
    {
        _kule = null;
        _kutu.SetActive(false);
    }

    private void LateUpdate()
    {
        if (!_kule) return;
        _gorunen = Vector3.Lerp(_gorunen, _merkez, 1 - Mathf.Exp(-12 * Time.deltaTime));
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        HaritaGorunumu gorunum = KYTAyar.Harita;
        if (!_kule || !_kamera || gorunum == HaritaGorunumu.Kapali) return;
        Rect r = GetPixelAdjustedRect();
        _birim = Mathf.Min(r.width / 2, r.height / 2 / _egim) / _genislik;
        _orta = r.center;
        _sag = new Vector2(_kamera.right.x, _kamera.right.z).normalized;
        _ileri = new Vector2(-_sag.y, _sag.x);

        if (gorunum == HaritaGorunumu.Zemin)
        {
            ZeminCiz(vh, 0.5f + KENARLIK, _kenarlik);
            ZeminCiz(vh, 0.5f, _zemin);
        }

        float kalin = Mathf.Max(3f, _birim * 0.09f);
        for (int tur = 0; tur < 2; tur++)
            for (int i = 0; i < _alan.Count; i++)
                Cizgi(vh, Harita(Dunya(_alan[i])), Harita(Dunya(_alan[(i + 1) % _alan.Count])), tur == 0 ? kalin * 2f : kalin, tur == 0 ? KOYU : Color.white);

        float t2 = Mathf.Clamp01(KenaraUzaklik(new Vector2(_merkez.x, _merkez.z)) / _guvenliPay);
        Color renk = t2 > 0.5f ? Color.Lerp(_dikkat, _guvenli, t2 * 2 - 1) : Color.Lerp(_tehlike, _dikkat, t2 * 2);
        float boy = Mathf.Max(9f, _birim * 0.2f);
        if (t2 < 0.4f) boy *= 1 + 0.2f * Mathf.Sin(Time.time * 12); // tehlikede nabız gibi atar
        Vector2 n = Harita(Dunya(new Vector2(_gorunen.x, _gorunen.z)));
        Daire(vh, n, boy * 1.6f, KOYU);
        Daire(vh, n, boy * 1.32f, Color.white);
        Daire(vh, n, boy, renk);
    }

    Vector2 Dunya(Vector2 p)
    {
        Vector3 d = _kule.TransformPoint(new Vector3(p.x, 0, p.y));
        return new Vector2(d.x, d.z);
    }

    Vector2 Harita(Vector2 p) => _orta + new Vector2(Vector2.Dot(p, _sag), Vector2.Dot(p, _ileri) * _egim) * _birim;

    void ZeminCiz(VertexHelper vh, float yarim, Color renk)
    {
        for (int x = -KYTZemin.YARIM; x <= KYTZemin.YARIM; x++)
            for (int z = -KYTZemin.YARIM; z <= KYTZemin.YARIM; z++)
                if (KYTZemin.Var(x, z))
                    Dortgen(vh, Harita(new Vector2(x - yarim, z - yarim)), Harita(new Vector2(x - yarim, z + yarim)),
                        Harita(new Vector2(x + yarim, z + yarim)), Harita(new Vector2(x + yarim, z - yarim)), renk);
    }

    static void Dortgen(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color renk)
    {
        int n = vh.currentVertCount;
        vh.AddVert(a, renk, Vector2.zero);
        vh.AddVert(b, renk, Vector2.zero);
        vh.AddVert(c, renk, Vector2.zero);
        vh.AddVert(d, renk, Vector2.zero);
        vh.AddTriangle(n, n + 1, n + 2);
        vh.AddTriangle(n + 2, n + 3, n);
    }

    static void Cizgi(VertexHelper vh, Vector2 a, Vector2 b, float kalinlik, Color renk)
    {
        Vector2 yon = (b - a).normalized * kalinlik * 0.5f, yan = new Vector2(-yon.y, yon.x);
        Dortgen(vh, a - yon - yan, a - yon + yan, b + yon + yan, b + yon - yan, renk);
    }

    static void Daire(VertexHelper vh, Vector2 o, float r, Color renk)
    {
        const int N = 20;
        int n = vh.currentVertCount;
        vh.AddVert(o, renk, Vector2.zero);
        for (int i = 0; i < N; i++)
        {
            float a = i * Mathf.PI * 2 / N;
            vh.AddVert(o + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, renk, Vector2.zero);
        }
        for (int i = 0; i < N; i++) vh.AddTriangle(n, n + 1 + i, n + 1 + (i + 1) % N);
    }

    // İçerideyse artı, dışarıdaysa eksi (küp birimi)
    float KenaraUzaklik(Vector2 p)
    {
        if (_alan.Count < 3) return -1;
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
        if (n.Count < 3) return;
        n.Sort((a, b) => Mathf.Abs(a.x - b.x) > 0.001f ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
        for (int i = 0; i < n.Count; i++) Ekle(n[i], 0);
        int alt = _alan.Count - 1;
        for (int i = n.Count - 2; i >= 0; i--) Ekle(n[i], alt);
        _alan.RemoveAt(_alan.Count - 1);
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
