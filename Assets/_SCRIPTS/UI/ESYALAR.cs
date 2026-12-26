using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Oyun ekranındaki eşya düğmeleri. Sandığı açılmamış eşya kilit olarak durur,
// elinde olmayan ya da oyun başına sınırı dolan söner.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız eşya kullanılamaz.
public class ESYALAR : MonoBehaviour
{
    [Header("Esya sırasıyla: bomba, zaman, radar")]
    [SerializeField] Button[] _dugmeler;
    [SerializeField] TMP_Text[] _adetler;
    [SerializeField] GameObject[] _simgeler, _rozetler, _kilitler;

    int[] _kullanilan;
    RADAR _radar;

    private void Awake()
    {
        _radar = FindObjectOfType<RADAR>();
        _kullanilan = new int[_dugmeler.Length];
        for (int i = 0; i < _dugmeler.Length; i++)
        {
            Esya e = (Esya)i;
            _dugmeler[i].onClick.AddListener(() => Kullan(e));
        }
        Yaz();
    }

    private void OnEnable() { KYTSandik.Degisti += SandikAcildi; }
    private void OnDisable() { KYTSandik.Degisti -= SandikAcildi; }

    static bool Acik(Esya e) => KYTSandik.Acik((SandikOdul)(int)e);

    // Sandıktan çıkan eşya aynı oyunda hemen kullanılabilir
    void SandikAcildi() { Yaz(); }

    void Kullan(Esya e)
    {
        if (Time.timeScale == 0 || !Acik(e) || Kalan(e) <= 0) return;
        GameManager gm = GameManager.instantiate;
        bool oldu = e == Esya.Bomba ? gm.SonKupuPatlat() : e == Esya.Zaman ? gm.ZamaniDurdur() : _radar && _radar.Ac();
        if (!oldu)
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.fail);
            return;
        }
        KYTEsya.Kullan(e);
        _kullanilan[(int)e]++;
        Yaz();
    }

    int Kalan(Esya e) => Mathf.Min(KYTEsya.Adet(e), KYTEsya.OyunSiniri(e) - _kullanilan[(int)e]);

    // Düğmede bu oyunda kullanılabilecek sayı yazar
    void Yaz()
    {
        for (int i = 0; i < _dugmeler.Length; i++)
        {
            bool acik = Acik((Esya)i);
            _simgeler[i].SetActive(acik);
            _rozetler[i].SetActive(acik);
            _kilitler[i].SetActive(!acik);
            int kalan = acik ? Kalan((Esya)i) : 0;
            _adetler[i].text = "" + kalan;
            _dugmeler[i].interactable = kalan > 0;
            _dugmeler[i].GetComponent<CanvasGroup>().alpha = kalan > 0 ? 1 : acik ? 0.35f : 0.7f;
        }
    }
}
