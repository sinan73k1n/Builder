using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Küp düğme: basınca resim çöker (Button'ın kendi SpriteSwap'ı), içindeki yazı/simge de onunla iner.
public class PIKSEL_DUGME : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] RectTransform _icerik;
    [SerializeField] float _inis = 16;

    Button _btn;
    Vector2 _yer;

    private void Awake()
    {
        _btn = GetComponent<Button>();
        _yer = _icerik.anchoredPosition;
    }

    private void OnDisable() { Kaldir(); }
    public void OnPointerDown(PointerEventData e) { if (_btn.interactable) _icerik.anchoredPosition = _yer + Vector2.down * _inis; }
    public void OnPointerUp(PointerEventData e) { Kaldir(); }
    public void OnPointerExit(PointerEventData e) { Kaldir(); }
    void Kaldir() { _icerik.anchoredPosition = _yer; }
}
