using UnityEngine;
using UnityEngine.UI;

// Ayarlar penceresi: ana menüden ve duraklat penceresinden açılır, kendini kapatır.
public class CANVAS_AYARLAR : MonoBehaviour
{
    [SerializeField] Button _btnSes, _btnTitresim, _btnGeri;

    private void Awake()
    {
        _btnSes.onClick.AddListener(() =>
        {
            KYTAyar.Ses = !KYTAyar.Ses;
            Tikla();
        });
        _btnTitresim.onClick.AddListener(() =>
        {
            KYTAyar.Titresim = !KYTAyar.Titresim;
            Tikla();
            STTitresim.Yerlesme();
        });
        _btnGeri.onClick.AddListener(Kapat);
        Yaz();
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Kapat()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Destroy(gameObject);
    }

    void Tikla()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Yaz();
    }

    void Yaz()
    {
        Etiket(_btnSes, "SOUND: " + (KYTAyar.Ses ? "ON" : "OFF"));
        Etiket(_btnTitresim, "VIBRATION: " + (KYTAyar.Titresim ? "ON" : "OFF"));
    }

    static void Etiket(Button btn, string yazi)
    {
        foreach (var t in btn.GetComponentsInChildren<Text>(true)) t.text = yazi;
    }
}
