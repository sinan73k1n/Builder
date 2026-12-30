#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Deneme sürümünde kat atlama. Görünmez: ekranın en üstündeki FPS yazısına art arda 3 kez dokununca açılır.
// Dosyanın tamamı #if içinde: yayın sürümüne hiç derlenmez, kapatılması gereken bir ayar yok.
public class TEST_PANELI : MonoBehaviour
{
    const string TEST_KAT = "test kat";
    const int ONCE = 3, DOKUNUS = 3;
    const float ARA = 0.6f;

    // Oyun bu kattan başlar, 0: normal. Yalnız uygulama kapanana kadar geçerli, kayda yazılmaz.
#if UNITY_EDITOR
    public static int Kat { get => UnityEditor.SessionState.GetInt(TEST_KAT, 0); set => UnityEditor.SessionState.SetInt(TEST_KAT, value); }
#else
    public static int Kat { get; set; }
#endif

    GameObject _panel;
    float _sonDokunus, _eskiZaman;
    int _dokunus;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Kur()
    {
        var go = new GameObject("TEST_PANELI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        DontDestroyOnLoad(go);
        Canvas tuval = go.GetComponent<Canvas>();
        tuval.renderMode = RenderMode.ScreenSpaceOverlay;
        tuval.sortingOrder = 5900;
        CanvasScaler olcek = go.GetComponent<CanvasScaler>();
        olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        olcek.referenceResolution = new Vector2(1080, 1920);
        go.AddComponent<TEST_PANELI>().Ciz();
    }

    void Ciz()
    {
        RectTransform gizli = Kutu("ac", transform, Color.clear, Dokun);
        gizli.anchorMin = gizli.anchorMax = gizli.pivot = new Vector2(0.5f, 1);
        gizli.sizeDelta = new Vector2(420, 70);

        RectTransform zemin = Kutu("panel", transform, new Color(0, 0, 0, 0.85f), Kapat); // boşluğa dokununca kapanır
        zemin.anchorMin = Vector2.zero;
        zemin.anchorMax = Vector2.one;
        zemin.sizeDelta = Vector2.zero;
        _panel = zemin.gameObject;

        for (int i = 0; i < KYTBolge.Adet; i++)
        {
            int kat = KYTBolge.Kat(i) - ONCE;
            Dugme(i, kat + "  " + KYTBolge.Ad(i), () => Basla(kat));
        }
        Dugme(KYTBolge.Adet, "NORMAL", () => Basla(0));
        _panel.SetActive(false);
    }

    void Dugme(int sira, string metin, UnityEngine.Events.UnityAction is_)
    {
        RectTransform r = Kutu(metin, _panel.transform, new Color(0.25f, 0.28f, 0.5f), is_);
        r.sizeDelta = new Vector2(860, 150);
        r.anchoredPosition = new Vector2(0, 380 - sira * 190);
        var yazi = new GameObject("yazi", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        yazi.transform.SetParent(r, false);
        yazi.rectTransform.sizeDelta = r.sizeDelta;
        yazi.alignment = TextAlignmentOptions.Center;
        yazi.fontSize = 56;
        yazi.raycastTarget = false;
        yazi.text = metin;
    }

    static RectTransform Kutu(string ad, Transform ust, Color renk, UnityEngine.Events.UnityAction is_)
    {
        var go = new GameObject(ad, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(ust, false);
        go.GetComponent<Image>().color = renk;
        Button b = go.GetComponent<Button>();
        b.transition = Selectable.Transition.None;
        b.onClick.AddListener(is_);
        return (RectTransform)go.transform;
    }

    void Dokun()
    {
        _dokunus = Time.unscaledTime - _sonDokunus < ARA ? _dokunus + 1 : 1;
        _sonDokunus = Time.unscaledTime;
        if (_dokunus < DOKUNUS || _panel.activeSelf) return;
        _dokunus = 0;
        _eskiZaman = Time.timeScale;
        Time.timeScale = 0;
        _panel.SetActive(true);
    }

    void Kapat()
    {
        _panel.SetActive(false);
        Time.timeScale = _eskiZaman;
    }

    void Basla(int kat)
    {
        Kat = kat;
        _panel.SetActive(false);
        STSceneManager.GoTo(Scenes.GameFree);
    }
}
#endif
