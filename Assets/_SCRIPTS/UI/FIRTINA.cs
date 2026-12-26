using UnityEngine;
using UnityEngine.UI;

// Kum fırtınası: ekranı birkaç saniye tozla örter, kuleyi görmek zorlaşır. Düğmelerin altında kalır, dokunuşu engellemez.
// Ne zaman başlayıp biteceğine ENGELLER karar verir. Sahneden silinirse fırtına hiç gelmez.
public class FIRTINA : MonoBehaviour
{
    [SerializeField] CanvasGroup _grup;
    [SerializeField] RawImage[] _katmanlar;
    [SerializeField] float[] _hizlar = { 0.9f, 1.5f };
    [Tooltip("En yoğun anda örtünün koyuluğu")]
    [SerializeField] [Range(0f, 1f)] float _enKoyu = 0.8f;

    const float ACILMA = 1.2f;
    float _siddet, _saat;

    public bool Esiyor { get; set; }

    private void Awake() { _grup.alpha = 0; }

    private void Update()
    {
        if (!Esiyor && _siddet <= 0 || GameManager.instantiate.Buzlu) return;
        float dt = Time.deltaTime;
        _saat += dt;
        _siddet = Mathf.MoveTowards(_siddet, Esiyor ? 1 : 0, dt / ACILMA);
        // Dalga dalga eser: arada kule seçilir
        _grup.alpha = _siddet * _enKoyu * (0.82f + 0.18f * Mathf.Sin(_saat * 2.6f));
        for (int i = 0; i < _katmanlar.Length; i++)
        {
            Rect r = _katmanlar[i].uvRect;
            r.x = Mathf.Repeat(r.x - _hizlar[i] * dt, 1);
            _katmanlar[i].uvRect = r;
        }
    }
}
