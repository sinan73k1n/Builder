using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Oyun ekranındaki eşya düğmeleri. Elinde olmayan eşya görünmez; oyun başına sınırı dolan söner.
// Mikro sistem: sahneden silinirse oyun aynen çalışır, yalnız eşya kullanılamaz.
public class ESYALAR : MonoBehaviour
{
    [Header("Esya sırasıyla: bomba, zaman, radar")]
    [SerializeField] Button[] _dugmeler;
    [SerializeField] TMP_Text[] _adetler;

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
            _dugmeler[i].gameObject.SetActive(KYTEsya.Adet(e) > 0);
        }
        Yaz();
    }

    void Kullan(Esya e)
    {
        if (Time.timeScale == 0 || Kalan(e) <= 0) return;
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
            int kalan = Kalan((Esya)i);
            _adetler[i].text = "" + kalan;
            _dugmeler[i].interactable = kalan > 0;
            _dugmeler[i].GetComponent<CanvasGroup>().alpha = kalan > 0 ? 1 : 0.35f;
        }
    }
}
