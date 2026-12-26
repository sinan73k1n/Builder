using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

// Dükkân penceresi: ana menüden açılır, coin ile eşya satar.
public class CANVAS_DUKKAN : MonoBehaviour
{
    [SerializeField] Button _btnGeri;
    [SerializeField] TMP_Text _txtCoin;
    [Header("Esya sırasıyla: bomba, zaman, radar")]
    [SerializeField] Button[] _btnAl;
    [SerializeField] TMP_Text[] _txtFiyat, _txtAdet;
    [SerializeField] Color _renkAlinir = Color.white, _renkYetmez = new Color(0.55f, 0.58f, 0.68f);

    private void Awake()
    {
        for (int i = 0; i < _btnAl.Length; i++)
        {
            Esya e = (Esya)i;
            _btnAl[i].onClick.AddListener(() => Al(e));
        }
        _btnGeri.onClick.AddListener(Kapat);
        Yaz();
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Al(Esya e)
    {
        bool alindi = KYTEsya.SatinAl(e);
        SoundBox.instance.PlayOneShot(alindi ? NamesOfSound.coin : NamesOfSound.fail);
        Yaz();
        Transform t = alindi ? _txtAdet[(int)e].transform : _txtCoin.transform;
        t.DOKill(true);
        t.DOPunchScale(Vector3.one * 0.3f, 0.3f, 6, 0.6f).SetUpdate(true).SetLink(gameObject);
    }

    void Yaz()
    {
        _txtCoin.text = "" + KYTCoin.Toplam;
        for (int i = 0; i < _btnAl.Length; i++)
        {
            Esya e = (Esya)i;
            _txtFiyat[i].text = "" + KYTEsya.Fiyat(e);
            _txtAdet[i].text = "x" + KYTEsya.Adet(e);
            _btnAl[i].image.color = KYTCoin.Toplam >= KYTEsya.Fiyat(e) ? _renkAlinir : _renkYetmez;
        }
    }

    void Kapat()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Destroy(gameObject);
    }
}
