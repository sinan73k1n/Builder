using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Elması yetmeyen oyuncuya açılır: kaç elmas eksik, elmas nasıl kazanılır.
// Gerçek para mağazası eklenince satın alma satırları bu pencereye gelir.
public class CANVAS_ELMAS : MonoBehaviour
{
    [SerializeField] Button _btnKapat;
    [SerializeField] TMP_Text _txtEksik;

    private void Awake() { _btnKapat.onClick.AddListener(Kapat); }
    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    public void Kur(int fiyat) { _txtEksik.text = "YOU HAVE " + KYTElmas.Toplam + " OF " + fiyat + " DIAMONDS"; }

    void Kapat()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Destroy(gameObject);
    }
}
