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
    };
    [SerializeField] [Range(2, 50)] int _paletBasinaYukseklik = 10;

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

    public void SetYukseklik(int yukseklik) { _hedef = Mathf.Max(0, yukseklik) / (float)_paletBasinaYukseklik; }

    void Boya(float konum)
    {
        int i = Mathf.FloorToInt(konum);
        Palet a = _paletler[i % _paletler.Length], b = _paletler[(i + 1) % _paletler.Length];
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
