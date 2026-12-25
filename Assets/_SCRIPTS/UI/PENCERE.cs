using UnityEngine;
using DG.Tweening;

// Pencere açılışı: perde kararır, kutu zıplayarak büyür. Oyun durmuşken de oynar (gerçek zaman).
public class PENCERE : MonoBehaviour
{
    [SerializeField] CanvasGroup _grup;
    [SerializeField] RectTransform _kutu;

    private void OnEnable()
    {
        _grup.alpha = 0;
        _grup.DOFade(1, 0.15f).SetUpdate(true).SetLink(gameObject);
        _kutu.localScale = Vector3.one * 0.8f;
        _kutu.DOKill();
        _kutu.DOScale(1, 0.28f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
    }
}
