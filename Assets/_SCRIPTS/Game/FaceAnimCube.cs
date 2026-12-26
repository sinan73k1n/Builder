using UnityEngine;

// Sıradaki küpün yerini gösteren parlak küp. Görünüşü seçili efektin malzemesinden gelir (KYTIsik).
public class FaceAnimCube : MonoBehaviour
{
    static readonly int BASLA = Shader.PropertyToID("_Basla");
    static MaterialPropertyBlock _blok;

    [SerializeField] MeshRenderer _meshRenderer;

    // Her belirişte nefes baştan başlar: açılırken en parlak anında olur
    private void OnEnable()
    {
        _meshRenderer.sharedMaterial = KYTIsik.Malzeme(KYTIsik.Secili);
        if (_blok == null) _blok = new MaterialPropertyBlock();
        _blok.SetFloat(BASLA, Time.timeSinceLevelLoad); // gölgelendiricideki _Time.y ile aynı saat
        _meshRenderer.SetPropertyBlock(_blok);
    }
}
