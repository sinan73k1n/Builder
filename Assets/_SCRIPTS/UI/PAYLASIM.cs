using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Skor paylaşma. Kule devrilmeye başladığı an fotoğrafı çekilir (GameManager.Finish), oyuncu isterse
// fotoğraf logolu bir karta konup telefonun paylaş penceresine verilir. Fotoğraf cihazda kalır, hiçbir yere gönderilmez.
// Bu bileşen kartın kendisidir (Resources/PAYLASIM_KARTI): yalnız resim çizilirken var olur.
public class PAYLASIM : MonoBehaviour
{
    const int EN = 1080, BOY = 1350, FOTO_EN = 720;
    const string ADRES = "https://play.google.com/store/apps/details?id=com.S7SOFTWARE.Builder";

    [SerializeField] Camera _kamera;
    [SerializeField] RawImage _foto;
    [SerializeField] TMP_Text _txtYukseklik, _txtBlok;

    const float TEPE_YERI = 0.78f; // kulenin tepesi kartın fotoğraf alanında (0 alt, 1 üst)

    static RenderTexture _cekilen;
    static float _tepe; // fotoğrafta kulenin tepesi (0-1)
    public static bool Hazir => _cekilen;

    // Yalnız ekran kartında durur; paylaşılmazsa dosyaya hiç yazılmaz
    public static void FotoCek(Camera kamera, Vector3 tepe)
    {
        _tepe = kamera.WorldToViewportPoint(tepe + Vector3.up).y;
        int boy = Mathf.RoundToInt(FOTO_EN / kamera.aspect);
        if (_cekilen && _cekilen.height != boy) { _cekilen.Release(); Destroy(_cekilen); _cekilen = null; }
        if (!_cekilen) _cekilen = new RenderTexture(FOTO_EN, boy, 24);
        Ciz(kamera, _cekilen);
    }

    static void Ciz(Camera kamera, RenderTexture hedef)
    {
        RenderTexture eski = kamera.targetTexture;
        kamera.targetTexture = hedef;
        kamera.Render();
        kamera.targetTexture = eski;
    }

    public static void Paylas(int yukseklik, int blok)
    {
        if (!Hazir) return;
        string yol = KartYap(yukseklik, blok);
        string yazi = "I built a tower " + yukseklik + " high in BUILDER! Can you beat me?\n" + ADRES;
#if UNITY_ANDROID && !UNITY_EDITOR
        try { Gonder(yol, yazi); }
        catch (System.Exception e) { Debug.LogWarning("Paylaşılamadı: " + e.Message); }
#else
        Debug.Log("PAYLASIM " + yol + "\n" + yazi);
#endif
    }

    static string KartYap(int yukseklik, int blok)
    {
        PAYLASIM kart = Instantiate(Resources.Load<PAYLASIM>("PAYLASIM_KARTI"), new Vector3(0, -5000, 0), Quaternion.identity);
        kart._txtYukseklik.text = "" + yukseklik;
        kart._txtBlok.text = "" + blok;
        kart._foto.texture = _cekilen;
        // Fotoğraf kartın alanını doldurur, fazlası kırpılır; kulenin tepesi logonun hemen altına gelir.
        Rect alan = kart._foto.rectTransform.rect;
        float oran = alan.width / alan.height * _cekilen.height / _cekilen.width;
        float bas = Mathf.Clamp(_tepe - TEPE_YERI / oran, 0, Mathf.Max(0, 1 - 1 / oran));
        kart._foto.uvRect = oran >= 1 ? new Rect(0, bas, 1, 1 / oran) : new Rect((1 - oran) / 2, 0, oran, 1);

        RenderTexture rt = RenderTexture.GetTemporary(EN, BOY, 24);
        kart._kamera.targetTexture = rt;
        Canvas.ForceUpdateCanvases();
        kart._kamera.Render();
        RenderTexture eski = RenderTexture.active;
        RenderTexture.active = rt;
        var resim = new Texture2D(EN, BOY, TextureFormat.RGB24, false);
        resim.ReadPixels(new Rect(0, 0, EN, BOY), 0, 0);
        RenderTexture.active = eski;
        kart._kamera.targetTexture = null;
        RenderTexture.ReleaseTemporary(rt);
        DestroyImmediate(kart.gameObject);

        string klasor = Path.Combine(Application.temporaryCachePath, "paylasim");
        Directory.CreateDirectory(klasor);
        string yol = Path.Combine(klasor, "builder_tower.png");
        File.WriteAllBytes(yol, resim.EncodeToPNG());
        Destroy(resim);
        return yol;
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    static void Gonder(string yol, string yazi)
    {
        using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
        using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
        using (var saglayici = new AndroidJavaClass("androidx.core.content.FileProvider"))
        using (var dosya = new AndroidJavaObject("java.io.File", yol))
        using (var adres = saglayici.CallStatic<AndroidJavaObject>("getUriForFile", activity, Application.identifier + ".paylasim", dosya))
        using (var niyetSinifi = new AndroidJavaClass("android.content.Intent"))
        using (var niyet = new AndroidJavaObject("android.content.Intent", "android.intent.action.SEND"))
        using (var pano = new AndroidJavaClass("android.content.ClipData"))
        {
            niyet.Call<AndroidJavaObject>("setType", "image/png");
            niyet.Call<AndroidJavaObject>("putExtra", "android.intent.extra.STREAM", adres);
            niyet.Call<AndroidJavaObject>("putExtra", "android.intent.extra.TEXT", yazi);
            niyet.Call<AndroidJavaObject>("addFlags", 1); // FLAG_GRANT_READ_URI_PERMISSION
            // Paylaş penceresindeki küçük önizleme resmi buradan okur
            using (var parca = pano.CallStatic<AndroidJavaObject>("newRawUri", "", adres)) niyet.Call("setClipData", parca);
            using (var secici = niyetSinifi.CallStatic<AndroidJavaObject>("createChooser", niyet, "SHARE")) activity.Call("startActivity", secici);
        }
    }
#endif
}
