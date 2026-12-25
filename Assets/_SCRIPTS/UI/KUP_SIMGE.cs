using UnityEngine;
using UnityEngine.UI;

// Üç yüzü görünen küp simgesi: desen her yüze işlenir, kenarlar koyu çizgiyle ayrılır.
[RequireComponent(typeof(CanvasRenderer))]
public class KUP_SIMGE : MaskableGraphic
{
    [SerializeField] Texture _desen;
    [Tooltip("Desenin ne kadarı bir yüze sığsın: küçülünce desen irileşir, küçük düğmede okunur")]
    [SerializeField] [Range(0.2f, 1f)] float _desenPayi = 0.5f;
    [SerializeField] [Range(0f, 0.2f)] float _kenar = 0.07f;
    [SerializeField] Color _renkKenar = new Color(0.09f, 0.1f, 0.18f);

    public override Texture mainTexture => _desen ? _desen : s_WhiteTexture;

    public void SetDesen(Texture desen)
    {
        _desen = desen;
        SetMaterialDirty();
    }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = GetPixelAdjustedRect();
        float s = Mathf.Min(r.width / 1.732f, r.height / 2) / (1 + _kenar);
        Vector2 o = r.center;
        Vector2 ust = Nokta(o, 0, s), alt = Nokta(o, 0, -s);
        Vector2 sagUst = Nokta(o, 0.866f * s, s / 2), sagAlt = Nokta(o, 0.866f * s, -s / 2);
        Vector2 solUst = Nokta(o, -0.866f * s, s / 2), solAlt = Nokta(o, -0.866f * s, -s / 2);

        Yuz(vh, solUst, ust, sagUst, o, 1f);
        Yuz(vh, solAlt, solUst, o, alt, 0.82f);
        Yuz(vh, alt, o, sagUst, sagAlt, 0.6f);

        float k = s * _kenar;
        Vector2[] dis = { ust, sagUst, sagAlt, alt, solAlt, solUst };
        for (int i = 0; i < dis.Length; i++) Cizgi(vh, dis[i], dis[(i + 1) % dis.Length], k);
        Cizgi(vh, o, solUst, k * 0.7f);
        Cizgi(vh, o, sagUst, k * 0.7f);
        Cizgi(vh, o, alt, k * 0.7f);
    }

    static Vector2 Nokta(Vector2 o, float x, float y) => new Vector2(o.x + x, o.y + y);

    void Yuz(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, float isik)
    {
        Color renk = new Color(color.r * isik, color.g * isik, color.b * isik, color.a);
        Dortgen(vh, a, b, c, d, renk, _desenPayi);
    }

    void Cizgi(VertexHelper vh, Vector2 a, Vector2 b, float kalinlik)
    {
        Vector2 yon = (b - a).normalized * kalinlik * 0.5f, yan = new Vector2(-yon.y, yon.x);
        a -= yon;
        b += yon;
        Color renk = _renkKenar;
        renk.a *= color.a;
        Dortgen(vh, a - yan, a + yan, b + yan, b - yan, renk, 0);
    }

    void Dortgen(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color renk, float uv)
    {
        int n = vh.currentVertCount;
        vh.AddVert(a, renk, new Vector2(0, 0));
        vh.AddVert(b, renk, new Vector2(0, uv));
        vh.AddVert(c, renk, new Vector2(uv, uv));
        vh.AddVert(d, renk, new Vector2(uv, 0));
        vh.AddTriangle(n, n + 1, n + 2);
        vh.AddTriangle(n + 2, n + 3, n);
    }
}
