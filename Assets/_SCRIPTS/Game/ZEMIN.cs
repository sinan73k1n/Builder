using System.Collections.Generic;
using UnityEngine;

// Kulenin bastığı toprak: alınan karelerden tek parça model kurar. Sahnedeki 3x3 "wall" nesnesine takılıdır.
[RequireComponent(typeof(MeshFilter))]
public class ZEMIN : MonoBehaviour
{
    [Tooltip("Oyunda açık, menü vitrininde kapalı")]
    [SerializeField] bool _kati = true;

    // Zemin resminde düz çim ve düz toprak renginin yeri
    static readonly Vector2 CIM = new Vector2(0.64f, 0.95f), TOPRAK = new Vector2(0.32f, 0.04f);

    Mesh _mesh;

    private void Awake()
    {
        // Eski model yan yatık ve ölçekliydi; yenisi doğrudan küp biriminde
        transform.localRotation = Quaternion.identity;
        transform.localScale = Vector3.one;
        _mesh = new Mesh { name = "Zemin" };
        GetComponent<MeshFilter>().sharedMesh = _mesh;
        Kur();
        if (!_kati) return;
        // Ortadaki 3x3'ün çarpışması sahnede zaten var
        for (int x = -KYTZemin.YARIM; x <= KYTZemin.YARIM; x++)
            for (int z = -KYTZemin.YARIM; z <= KYTZemin.YARIM; z++)
                if (KYTZemin.Var(x, z) && (Mathf.Abs(x) > 1 || Mathf.Abs(z) > 1))
                    gameObject.AddComponent<BoxCollider>().center = new Vector3(x, 0, z);
        foreach (var c in GetComponents<BoxCollider>()) c.size = Vector3.one;
    }

    private void OnEnable() { KYTZemin.Degisti += Kur; }
    private void OnDisable() { KYTZemin.Degisti -= Kur; }
    private void OnDestroy() { Destroy(_mesh); }

    void Kur()
    {
        var kose = new List<Vector3>();
        var uv = new List<Vector2>();
        var ucgen = new List<int>();
        for (int x = -KYTZemin.YARIM; x <= KYTZemin.YARIM; x++)
            for (int z = -KYTZemin.YARIM; z <= KYTZemin.YARIM; z++)
            {
                if (!KYTZemin.Var(x, z)) continue;
                var orta = new Vector3(x, 0, z);
                Yuz(kose, uv, ucgen, orta, Vector3.up, Vector3.forward, CIM, CIM);
                Yuz(kose, uv, ucgen, orta, Vector3.down, Vector3.forward, TOPRAK, TOPRAK);
                Yan(kose, uv, ucgen, x, z, 1, 0);
                Yan(kose, uv, ucgen, x, z, -1, 0);
                Yan(kose, uv, ucgen, x, z, 0, 1);
                Yan(kose, uv, ucgen, x, z, 0, -1);
            }
        _mesh.Clear();
        _mesh.SetVertices(kose);
        _mesh.SetUVs(0, uv);
        _mesh.SetTriangles(ucgen, 0);
        _mesh.RecalculateNormals();
        _mesh.RecalculateBounds();
    }

    // Yalnız dışa bakan kenar çizilir; resim 3 kareye yayılır, yan yana kareler kesintisiz devam eder
    void Yan(List<Vector3> kose, List<Vector2> uv, List<int> ucgen, int x, int z, int dx, int dz)
    {
        if (KYTZemin.Var(x + dx, z + dz)) return;
        var yon = new Vector3(dx, 0, dz);
        Vector3 sag = Vector3.Cross(yon, Vector3.up);
        float bas = Mathf.Repeat(Mathf.RoundToInt(Vector3.Dot(new Vector3(x, 0, z), sag)) + 1, 3) / 3f;
        Yuz(kose, uv, ucgen, new Vector3(x, 0, z), yon, Vector3.up, new Vector2(bas, 0), new Vector2(bas + 1f / 3, 1));
    }

    static void Yuz(List<Vector3> kose, List<Vector2> uv, List<int> ucgen, Vector3 orta, Vector3 yon, Vector3 yukari, Vector2 uvAlt, Vector2 uvUst)
    {
        Vector3 sag = Vector3.Cross(yon, yukari) * 0.5f, m = orta + yon * 0.5f, y = yukari * 0.5f;
        int i = kose.Count;
        kose.Add(m - sag - y); uv.Add(uvAlt);
        kose.Add(m - sag + y); uv.Add(new Vector2(uvAlt.x, uvUst.y));
        kose.Add(m + sag + y); uv.Add(uvUst);
        kose.Add(m + sag - y); uv.Add(new Vector2(uvUst.x, uvAlt.y));
        ucgen.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
    }
}
