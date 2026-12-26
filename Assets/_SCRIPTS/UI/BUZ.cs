using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

// Zaman donunca ekranın köşelerinden içeri buz yürür, süre çubuğunda kar tanesi belirir; çözülünce buz kırılıp dökülür.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız buz görünmez.
public class BUZ : MonoBehaviour
{
    [SerializeField] RectTransform[] _koseler;
    [SerializeField] CanvasGroup _grup;
    [SerializeField] RectTransform _kar;
    [Tooltip("Kırılınca dökülen parça örneği, gizli durur")]
    [SerializeField] Image _parca;

    const int KOSE_PARCASI = 6;

    bool _acik;

    private void Awake()
    {
        _grup.alpha = 0;
        _parca.gameObject.SetActive(false);
        _kar.gameObject.SetActive(false);
    }

    private void Update()
    {
        GameManager gm = GameManager.instantiate;
        if (gm.Buzlu == _acik) return;
        _acik = !_acik;
        if (_acik) Don(); else Coz(gm.OyunSuruyor);
    }

    void Don()
    {
        _grup.DOKill();
        _grup.DOFade(1, 0.25f).SetLink(gameObject);
        foreach (var k in _koseler)
        {
            k.DOKill();
            k.localScale = Vector3.one * 0.25f;
            k.DOScale(1, Random.Range(0.45f, 0.7f)).SetEase(Ease.OutBack).SetLink(gameObject);
        }
        _kar.DOKill();
        _kar.gameObject.SetActive(true);
        _kar.localScale = Vector3.one * 1.8f;
        _kar.DOScale(1, 0.35f).SetEase(Ease.OutBack).SetLink(gameObject)
            .OnComplete(() => _kar.DOScale(1.15f, 0.7f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject));
    }

    void Coz(bool kirilsin)
    {
        _kar.DOKill();
        _kar.gameObject.SetActive(false);
        _grup.DOKill();
        _grup.DOFade(0, 0.2f).SetLink(gameObject);
        if (!kirilsin) return;
        foreach (var k in _koseler)
            for (int i = 0; i < KOSE_PARCASI; i++) Dok(k);
    }

    void Dok(RectTransform kose)
    {
        Image p = Instantiate(_parca, transform);
        RectTransform t = p.rectTransform;
        // Köşeden ekranın içine doğru rastgele bir yer (köşe resminin boyu kadar alan)
        Vector2 ic = new Vector2(kose.anchorMin.x < 0.5f ? 1 : -1, kose.anchorMin.y < 0.5f ? 1 : -1);
        t.anchorMin = t.anchorMax = kose.anchorMin;
        t.anchoredPosition = Vector2.Scale(ic, new Vector2(Random.Range(0f, 0.7f) * kose.sizeDelta.x, Random.Range(0f, 0.7f) * kose.sizeDelta.y));
        t.localScale = Vector3.one * Random.Range(0.5f, 1.3f);
        t.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
        p.gameObject.SetActive(true);
        float sure = Random.Range(0.5f, 0.8f);
        t.DOAnchorPos(t.anchoredPosition + new Vector2(ic.x * Random.Range(0f, 80f), -Random.Range(250f, 450f)), sure).SetEase(Ease.InQuad).SetLink(p.gameObject);
        t.DOLocalRotate(new Vector3(0, 0, Random.Range(-200f, 200f)), sure, RotateMode.LocalAxisAdd).SetLink(p.gameObject);
        p.DOFade(0, sure).SetEase(Ease.InQuad).SetLink(p.gameObject).OnComplete(() => Destroy(p.gameObject));
    }
}
