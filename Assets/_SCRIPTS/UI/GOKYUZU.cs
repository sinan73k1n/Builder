using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Kule yükseldikçe gökyüzünde beliren şeyler: bulut, kuş, balon, uçak, ay, yıldız...
// Arka plan tuvalinde yaşar → hep kulenin arkasında kalır, dokunuşu engellemez.
// Mikro sistem: silinirse yalnız gökyüzü boş kalır.
public class GOKYUZU : MonoBehaviour
{
    [System.Serializable]
    public class Tur
    {
        public string ad;
        [Tooltip("Birden fazlaysa sırayla gösterilir (kanat çırpma)")] public Sprite[] kareler;
        [Tooltip("Hangi yükseklikler arasında görünür")] public int enAz = 0, enCok = 9999;
        [Tooltip("Tuval birimi; ekran genişliği yaklaşık 540")] public float boy = 50;
        [Range(0f, 1f)] public float saydamlik = 1;
        [Tooltip("0 = yerinde durur (ay, yıldız)")] public float hiz = 20;
        [Tooltip("İki geliş arası saniye; duranlarda kullanılmaz")] public float aralik = 8;
        [Tooltip("Birlikte gelen (duranlarda: toplam) sayı")] public int adet = 1;
        public float egim = 0, salinim = 0;
        public bool parildar = false;
        [Tooltip("Kendi çevresinde dönüş (derece/sn): kara delik")] public float donus = 0;
        [HideInInspector] public float sayac;
        [HideInInspector] public bool acik;
    }

    class Nesne
    {
        public Tur tur;
        public RectTransform rt;
        public Image img;
        public Vector2 hiz;
        public float omur, faz, olcek, taban;
        public int kare;
    }

    const float KARE_SURESI = 0.22f;
    const float YUKSELME_KAYMASI = 14f; // kule 1 yükselince gökyüzü bu kadar aşağı iner

    [SerializeField] Tur[] _turler;

    readonly List<Nesne> _nesneler = new List<Nesne>();
    float _yukseklik = 0, _hedef = 0, _yariGenislik, _yariBoy;

    void Start()
    {
        // Tuval kameradan "z" kadar uzakta → görünen alan oradan hesaplanır (her ekran oranında doğru)
        Camera kamera = GetComponentInParent<Camera>();
        _yariBoy = kamera.transform.InverseTransformPoint(transform.position).z * Mathf.Tan(kamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        _yariGenislik = _yariBoy * kamera.aspect;
        // İlk açılışta gökyüzü boş görünmesin
        foreach (var tur in _turler)
            if (tur.enAz == 0 && tur.hiz > 0) { Getir(tur, true); tur.acik = true; tur.sayac = tur.aralik * 0.5f; }
    }

    public void SetYukseklik(int yukseklik) { _hedef = yukseklik; }
    public void Atla() { _yukseklik = _hedef; }

    void Update()
    {
        float dt = Time.deltaTime;
        GameManager gm = GameManager.instantiate; // ana menüde yoktur
        if (dt == 0 || gm && gm.Buzlu) return;
        float onceki = _yukseklik;
        _yukseklik = Mathf.MoveTowards(_yukseklik, _hedef, dt * 1.5f);
        float kayma = (_yukseklik - onceki) * YUKSELME_KAYMASI;

        foreach (var tur in _turler) TuruIsle(tur, dt);
        for (int i = _nesneler.Count - 1; i >= 0; i--)
            if (!NesneyiIsle(_nesneler[i], dt, kayma))
            {
                Destroy(_nesneler[i].rt.gameObject);
                _nesneler.RemoveAt(i);
            }
    }

    bool Menzilde(Tur tur) => _yukseklik >= tur.enAz && _yukseklik < tur.enCok;

    void TuruIsle(Tur tur, float dt)
    {
        if (!Menzilde(tur)) { tur.acik = false; return; }
        if (!tur.acik)
        {
            // Yeni yüksekliğe ilk ulaşma: beklemeden göster, merak burada
            tur.acik = true;
            tur.sayac = tur.aralik;
            Getir(tur, false);
            return;
        }
        if (tur.hiz <= 0) return;
        tur.sayac -= dt;
        if (tur.sayac > 0) return;
        tur.sayac = tur.aralik * Random.Range(0.7f, 1.4f);
        Getir(tur, false);
    }

    void Getir(Tur tur, bool ekranda)
    {
        if (tur.kareler == null || tur.kareler.Length == 0) return;
        KESIF.Goruldu(tur.kareler[0]);
        float yon = Random.value < 0.5f ? -1 : 1;
        float y = Random.Range(-0.2f, 0.62f) * _yariBoy;
        float hiz = tur.hiz * Random.Range(0.8f, 1.25f);
        for (int i = 0; i < tur.adet; i++)
        {
            var go = new GameObject(tur.ad, typeof(RectTransform), typeof(Image));
            go.layer = gameObject.layer;
            var n = new Nesne { tur = tur, rt = (RectTransform)go.transform, img = go.GetComponent<Image>() };
            n.rt.SetParent(transform, false);
            if (tur.hiz <= 0) n.rt.SetAsFirstSibling(); // ay ve yıldız en uzakta: kuş, bulut önünden geçer
            n.img.sprite = tur.kareler[0];
            n.img.raycastTarget = false;
            n.olcek = tur.adet > 1 ? Random.Range(0.6f, 1.1f) : Random.Range(0.9f, 1.1f);
            Rect r = tur.kareler[0].rect;
            n.rt.sizeDelta = new Vector2(tur.boy * r.width / r.height, tur.boy) * n.olcek;
            n.faz = Random.Range(0f, 10f);

            Vector2 yer;
            if (tur.hiz <= 0)
            {
                // Tek duran (ay, gezegen) üst köşeye; çok duran (yıldız) her yere
                yer = tur.adet == 1
                    ? new Vector2(yon * _yariGenislik * 0.55f, _yariBoy * 0.5f)
                    : new Vector2(Random.Range(-1f, 1f) * _yariGenislik, Random.Range(-0.5f, 1f) * _yariBoy);
            }
            else
            {
                float disari = _yariGenislik + n.rt.sizeDelta.x * 0.6f;
                // Sürü: arkadakiler biraz geride ve dağınık
                yer = new Vector2(-yon * (disari + i * tur.boy * 1.7f), y + (i % 2 == 0 ? 1 : -1) * i * tur.boy * 0.55f);
                if (ekranda) yer.x = Random.Range(-0.7f, 0.7f) * _yariGenislik;
                n.hiz = new Vector2(yon * hiz, tur.egim * hiz);
                n.rt.localScale = new Vector3(yon, 1, 1); // resimler sağa bakar
                n.rt.localRotation = Quaternion.Euler(0, 0, yon * Mathf.Atan(tur.egim) * Mathf.Rad2Deg);
            }
            n.taban = yer.y;
            n.rt.anchoredPosition = yer;
            n.img.color = new Color(1, 1, 1, 0);
            _nesneler.Add(n);
        }
    }

    // false = işi bitti, silinsin
    bool NesneyiIsle(Nesne n, float dt, float kayma)
    {
        n.omur += dt;
        Vector2 p = n.rt.anchoredPosition;
        bool duran = n.tur.hiz <= 0;
        // Uzaktakiler (duranlar) daha az kayar → derinlik hissi
        n.taban += n.hiz.y * dt - kayma * (duran ? 0.35f : 1f);
        p.x += n.hiz.x * dt;
        p.y = n.taban + Mathf.Sin((n.omur + n.faz) * 1.3f) * n.tur.salinim;
        if (duran && n.tur.adet > 1 && n.taban < -_yariBoy) n.taban += 2 * _yariBoy; // yıldızlar alttan çıkınca üstten döner
        n.rt.anchoredPosition = p;
        if (n.tur.donus != 0) n.rt.Rotate(0, 0, n.tur.donus * dt);

        bool menzilde = Menzilde(n.tur);
        Color c = n.img.color;
        float hedef = menzilde ? n.tur.saydamlik : 0; // yüksekliği geçilen şey (uzayda bulut) silinerek kaybolur
        if (n.tur.parildar) hedef *= 0.55f + 0.45f * Mathf.Sin((n.omur + n.faz) * 2.2f);
        c.a = Mathf.MoveTowards(c.a, hedef, dt * 1.2f);
        n.img.color = c;

        if (n.tur.kareler.Length > 1)
        {
            int kare = (int)((n.omur + n.faz) / KARE_SURESI) % n.tur.kareler.Length;
            if (kare != n.kare) { n.kare = kare; n.img.sprite = n.tur.kareler[kare]; }
        }

        if (!menzilde && c.a <= 0.01f) return false;
        if (duran) return true;
        float sinir = _yariGenislik + n.rt.sizeDelta.x + n.tur.adet * n.tur.boy * 1.7f + 20;
        return Mathf.Abs(p.x) < sinir && p.y > -_yariBoy - n.tur.boy;
    }
}
