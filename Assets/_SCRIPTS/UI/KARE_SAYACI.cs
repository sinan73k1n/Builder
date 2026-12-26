using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Yalnız deneme (Development) sürümünde, ekranın en üstünde: son saniyenin kare hızı ve en uzun karesi.
public class KARE_SAYACI : MonoBehaviour
{
    TMP_Text _yazi;
    float _sure, _enUzun;
    int _kare;

    public static void Ac()
    {
        var go = new GameObject("KARE_SAYACI", typeof(Canvas), typeof(CanvasScaler));
        DontDestroyOnLoad(go);
        Canvas tuval = go.GetComponent<Canvas>();
        tuval.renderMode = RenderMode.ScreenSpaceOverlay;
        tuval.sortingOrder = 6000;
        CanvasScaler olcek = go.GetComponent<CanvasScaler>();
        olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        olcek.referenceResolution = new Vector2(1080, 1920);

        var yazi = new GameObject("yazi", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        yazi.transform.SetParent(go.transform, false);
        RectTransform r = yazi.rectTransform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 1);
        r.sizeDelta = new Vector2(500, 44);
        yazi.alignment = TextAlignmentOptions.Center;
        yazi.fontSize = 32;
        yazi.raycastTarget = false;
        go.AddComponent<KARE_SAYACI>()._yazi = yazi;
    }

    private void Update()
    {
        _kare++;
        _sure += Time.unscaledDeltaTime;
        _enUzun = Mathf.Max(_enUzun, Time.unscaledDeltaTime);
        if (_sure < 1) return;
        _yazi.text = "FPS " + Mathf.RoundToInt(_kare / _sure) + "   MAX " + Mathf.RoundToInt(_enUzun * 1000) + " MS";
        _kare = 0;
        _sure = _enUzun = 0;
    }
}
