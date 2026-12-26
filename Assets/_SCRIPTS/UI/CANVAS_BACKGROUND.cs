using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CANVAS_BACKGROUND : MonoBehaviour
{
    [System.Serializable]
    public struct Palet
    {
        public Color alt, ust;
        public Palet(Color32 alt, Color32 ust) { this.alt = alt; this.ust = ust; }
    }

    public UnityEngine.UI.RawImage img;
    [SerializeField] GOKYUZU _gokyuzu;

    [Header("Kule yükseldikçe sırayla geçilen gökyüzü renkleri (ilki menüde de görünür)")]
    [SerializeField] Palet[] _paletler =
    {
        // Komşu renkler birbirine yakın seçildi: maviden doğrudan turuncuya geçiş griye dönüyor
        new Palet(new Color32(28, 63, 122, 255), new Color32(92, 200, 224, 255)),  // gündüz
        new Palet(new Color32(52, 50, 130, 255), new Color32(150, 152, 236, 255)), // ikindi
        new Palet(new Color32(78, 42, 122, 255), new Color32(244, 134, 150, 255)), // gün batımı
        new Palet(new Color32(28, 22, 78, 255), new Color32(138, 84, 190, 255)),   // akşam
        new Palet(new Color32(6, 9, 28, 255), new Color32(36, 66, 126, 255)),      // gece
        new Palet(new Color32(8, 40, 52, 255), new Color32(52, 190, 150, 255)),    // kutup ışığı
        new Palet(new Color32(30, 8, 52, 255), new Color32(150, 52, 128, 255)),    // bulutsu
    };
    [SerializeField] [Range(2, 50)] int _paletBasinaYukseklik = 7;
    [Tooltip("Liste bitince bu sıradan tekrar döner: uzaya çıkan kule gündüze geri düşmesin")]
    [SerializeField] int _donguBasi = 4;

    private Texture2D backgroundTexture;
    readonly Color[] _pikseller = new Color[2];
    float _hedef = 0, _simdiki = 0;

    void Awake()
    {
        img.color = Color.white;
        backgroundTexture = new Texture2D(1, 2);
        backgroundTexture.wrapMode = TextureWrapMode.Clamp;
        backgroundTexture.filterMode = FilterMode.Bilinear;
        img.texture = backgroundTexture;
        Boya(0);
    }

    void Update()
    {
        if (Mathf.Approximately(_simdiki, _hedef)) return;
        _simdiki = Mathf.MoveTowards(_simdiki, _hedef, Time.deltaTime * 0.25f);
        Boya(_simdiki);
    }

    void OnDestroy() { Destroy(backgroundTexture); }

    public void SetYukseklik(int yukseklik)
    {
        _hedef = Mathf.Max(0, yukseklik) / (float)_paletBasinaYukseklik;
        if (_gokyuzu) _gokyuzu.SetYukseklik(yukseklik);
    }

    // Yüksekten başlayan oyunda gökyüzü aşağıdan gelmesin, doğrudan o katı göstersin
    public void Atla(int yukseklik)
    {
        SetYukseklik(yukseklik);
        _simdiki = _hedef;
        Boya(_simdiki);
        if (_gokyuzu) _gokyuzu.Atla();
    }

    Palet GetPalet(int i)
    {
        if (i < _paletler.Length) return _paletler[i];
        int donguBasi = Mathf.Clamp(_donguBasi, 0, _paletler.Length - 1);
        return _paletler[donguBasi + (i - donguBasi) % (_paletler.Length - donguBasi)];
    }

    void Boya(float konum)
    {
        int i = Mathf.FloorToInt(konum);
        Palet a = GetPalet(i), b = GetPalet(i + 1);
        SetColor(Color.Lerp(a.alt, b.alt, konum - i), Color.Lerp(a.ust, b.ust, konum - i));
    }

    public void SetColor(Color color1, Color color2)
    {
        _pikseller[0] = color1;
        _pikseller[1] = color2;
        backgroundTexture.SetPixels(_pikseller);
        backgroundTexture.Apply();
    }
}
