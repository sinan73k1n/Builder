using UnityEngine;
using UnityEngine.UI;

// Dükkândaki küçük zemin planı: alınan kareler yeşil, sıradaki yanıp söner, kalanlar koyu.
[RequireComponent(typeof(CanvasRenderer))]
public class ZEMIN_SIMGE : MaskableGraphic
{
    [SerializeField] Color _var = new Color(0.3f, 0.75f, 0.4f), _siradaki = new Color(1f, 0.82f, 0.28f), _yok = new Color(0.24f, 0.27f, 0.44f);
    const float ARALIK = 0.12f;

    private void Update() { SetVerticesDirty(); }

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Rect r = GetPixelAdjustedRect();
        int en = KYTZemin.YARIM * 2 + 1;
        float b = Mathf.Min(r.width, r.height) / en, y = b * (0.5f - ARALIK / 2);
        for (int x = -KYTZemin.YARIM; x <= KYTZemin.YARIM; x++)
            for (int z = -KYTZemin.YARIM; z <= KYTZemin.YARIM; z++)
            {
                Color renk = KYTZemin.Var(x, z) ? _var : _yok;
                if (KYTZemin.Siradaki(x, z)) renk = Color.Lerp(_yok, _siradaki, 0.6f + 0.4f * Mathf.Sin(Time.unscaledTime * 6));
                Vector2 o = r.center + new Vector2(x, z) * b;
                int i = vh.currentVertCount;
                vh.AddVert(o + new Vector2(-y, -y), renk, Vector2.zero);
                vh.AddVert(o + new Vector2(-y, y), renk, Vector2.zero);
                vh.AddVert(o + new Vector2(y, y), renk, Vector2.zero);
                vh.AddVert(o + new Vector2(y, -y), renk, Vector2.zero);
                vh.AddTriangle(i, i + 1, i + 2);
                vh.AddTriangle(i, i + 2, i + 3);
            }
    }
}
