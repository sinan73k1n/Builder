using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Elması yetmeyen oyuncuya açılır: kaç elmas eksik, elmas nasıl kazanılır.
// Satış açıksa dükkânın BANK sekmesine götürür.
public class CANVAS_ELMAS : MonoBehaviour
{
    [SerializeField] Button _btnKapat;
    [Tooltip("Satış yokken gizli")]
    [SerializeField] Button _btnBanka;
    [SerializeField] CANVAS_DUKKAN _dukkan;
    [SerializeField] TMP_Text _txtEksik;

    int _fiyat;

    private void Awake()
    {
        _btnKapat.onClick.AddListener(Kapat);
        _btnBanka.gameObject.SetActive(SATIS.Var);
        _btnBanka.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            Instantiate(_dukkan).YalnizBanka();
        });
    }
    private void OnEnable()
    {
        GERI_TUSU.Ekle(this, Kapat);
        KYTElmas.Degisti += Yaz;
    }
    private void OnDisable()
    {
        GERI_TUSU.Cikar(this);
        KYTElmas.Degisti -= Yaz;
    }

    public void Kur(int fiyat)
    {
        _fiyat = fiyat;
        Yaz();
    }

    void Yaz() { _txtEksik.text = "YOU HAVE " + KYTElmas.Toplam + " OF " + _fiyat + " DIAMONDS"; }

    void Kapat()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Destroy(gameObject);
    }
}
