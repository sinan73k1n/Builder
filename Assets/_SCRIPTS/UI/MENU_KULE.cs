using System.Collections;
using UnityEngine;
using DG.Tweening;

// Ana menünün vitrini: dönen zeminde küp küp yükselen, bitince yeniden başlayan küçük kule.
// Mikro sistem: sahneden silinirse menü aynen çalışır.
public class MENU_KULE : MonoBehaviour
{
    [SerializeField] GameObject _kup;
    [SerializeField] Material[] _malzemeler;
    [SerializeField] [Range(5f, 60f)] float _donus = 18f;
    [SerializeField] [Range(0.2f, 2f)] float _aralik = 0.55f;

    static readonly Vector3Int[] PLAN =
    {
        new Vector3Int(0, 0, 0), new Vector3Int(1, 0, 0), new Vector3Int(0, 1, 0), new Vector3Int(0, 2, 0),
        new Vector3Int(-1, 2, 0), new Vector3Int(0, 3, 0), new Vector3Int(0, 3, 1), new Vector3Int(0, 4, 0), new Vector3Int(0, 5, 0)
    };

    // Kısa ekranda (tablet) logo ile PLAY arasındaki yer dar: kule küçülüp yukarı alınır
    void Yerles()
    {
        float t = Mathf.InverseLerp(0.5f, 0.75f, (float)Screen.width / Screen.height);
        transform.position = new Vector3(0, Mathf.Lerp(3.2f, 5f, t), 0);
        // Büyütülmüş zemin PLAY düğmesine taşmasın
        transform.localScale = Vector3.one * Mathf.Lerp(1, 0.47f, t) * Mathf.Min(1, 2.7f / KYTZemin.Yaricap());
    }

    private void OnEnable() { StartCoroutine(Kur()); }
    private void Update()
    {
        Yerles(); // katlanan telefonda ekran oranı oyun açıkken değişebilir
        transform.Rotate(0, _donus * Time.deltaTime, 0);
    }

    IEnumerator Kur()
    {
        var kupler = new GameObject[PLAN.Length];
        int tur = 0;
        while (true)
        {
            Material m = _malzemeler[tur++ % _malzemeler.Length];
            for (int i = 0; i < PLAN.Length; i++)
            {
                GameObject k = kupler[i] = Instantiate(_kup, transform);
                k.SetActive(true);
                k.GetComponent<MeshRenderer>().sharedMaterial = m;
                k.transform.localPosition = PLAN[i] + Vector3.up * 1.5f;
                k.transform.localScale = Vector3.zero;
                k.transform.DOLocalMove(PLAN[i], 0.35f).SetEase(Ease.OutBounce).SetLink(k);
                k.transform.DOScale(1, 0.2f).SetLink(k);
                yield return new WaitForSeconds(_aralik);
            }
            yield return new WaitForSeconds(2.5f);
            foreach (var k in kupler)
            {
                k.transform.DOScale(0, 0.2f).SetEase(Ease.InBack).SetLink(k);
                Destroy(k, 0.3f);
                yield return new WaitForSeconds(0.04f);
            }
            yield return new WaitForSeconds(0.5f);
        }
    }
}
