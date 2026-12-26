using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Reklam ve ödeme paketleri bağlanana kadar onların yerine geçen siyah ekran. Yayın sürümünde hiç açılmaz (REKLAM.TestModu).
public class TEST_EKRANI : MonoBehaviour
{
    TMP_Text _yazi;
    string _metin;
    float _bitis;
    Action _sonra;

    public static void Ac(string metin, float sure, Action sonra)
    {
        var go = new GameObject("TEST_EKRANI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(Image));
        Canvas tuval = go.GetComponent<Canvas>();
        tuval.renderMode = RenderMode.ScreenSpaceOverlay;
        tuval.sortingOrder = 5000;
        CanvasScaler olcek = go.GetComponent<CanvasScaler>();
        olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        olcek.referenceResolution = new Vector2(1080, 1920);
        go.GetComponent<Image>().color = new Color(0, 0, 0, 0.94f); // alttaki düğmelere dokunulmasın

        var yazi = new GameObject("yazi", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        yazi.transform.SetParent(go.transform, false);
        yazi.rectTransform.sizeDelta = new Vector2(1000, 600);
        yazi.alignment = TextAlignmentOptions.Center;
        yazi.fontSize = 90;

        var ekran = go.AddComponent<TEST_EKRANI>();
        ekran._yazi = yazi;
        ekran._metin = metin;
        ekran._bitis = Time.unscaledTime + sure;
        ekran._sonra = sonra;
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, () => { }); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    private void Update()
    {
        float kalan = _bitis - Time.unscaledTime;
        _yazi.text = _metin + "\n" + Mathf.CeilToInt(Mathf.Max(0, kalan));
        if (kalan > 0) return;
        Action sonra = _sonra;
        Destroy(gameObject);
        sonra?.Invoke();
    }
}
