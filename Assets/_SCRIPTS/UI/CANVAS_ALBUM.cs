using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Keşif albümü: bulunanlar renkli ve adıyla, bulunmayanlar gölge olarak ve katıyla görünür. Ana menüden açılır.
public class CANVAS_ALBUM : MonoBehaviour
{
    [SerializeField] Button _btnGeri;
    [SerializeField] TMP_Text _txtSayi, _txtOdul;
    [Tooltip("KYTAlbum.ID ile aynı sırada")]
    [SerializeField] Sprite[] _resimler;
    [SerializeField] RectTransform _ornek;
    [SerializeField] Vector2 _adim = new Vector2(262, 172);
    [SerializeField] int _sutun = 3;
    [SerializeField] float _resimBoyu = 84;
    [SerializeField] Color _renkGolge = new Color(0.1f, 0.11f, 0.2f), _renkSoluk = new Color(0.7f, 0.73f, 0.84f);
    [SerializeField] Color _zeminAcik = new Color(0.3f, 0.5f, 0.76f), _zeminKapali = new Color(0.21f, 0.23f, 0.38f);

    private void Awake()
    {
        _btnGeri.onClick.AddListener(Kapat);
        for (int i = 0; i < KYTAlbum.Adet; i++) Kutu(i);
        _ornek.gameObject.SetActive(false);
        bool hepsi = KYTAlbum.Sayi == KYTAlbum.Adet;
        _txtSayi.text = KYTAlbum.Sayi + "/" + KYTAlbum.Adet + " FOUND";
        _txtOdul.text = hepsi ? "ALBUM COMPLETE!" : "FIND ALL: +" + KYTAlbum.BITIRME_ELMASI + " DIAMONDS";
        KYTAlbum.Goruldu();
    }

    void Kutu(int no)
    {
        RectTransform k = Instantiate(_ornek, _ornek.parent);
        k.anchoredPosition = _ornek.anchoredPosition + new Vector2(no % _sutun * _adim.x, -(no / _sutun) * _adim.y);
        bool acik = KYTAlbum.Acik(no);
        k.Find("zemin").GetComponent<Image>().color = acik ? _zeminAcik : _zeminKapali;
        Image img = k.Find("resim").GetComponent<Image>();
        img.sprite = _resimler[no];
        Rect r = _resimler[no].rect;
        // Uzun resimler (uçak, gemi) kutudan taşmasın
        float olcek = Mathf.Min(_resimBoyu / r.height, _resimBoyu * 2 / r.width);
        img.rectTransform.sizeDelta = r.size * olcek;
        img.color = acik ? Color.white : _renkGolge;
        TMP_Text txt = k.Find("ad").GetComponent<TMP_Text>();
        txt.text = acik ? KYTAlbum.Ad(no) : KYTAlbum.Kat(no) > 0 ? "HEIGHT " + KYTAlbum.Kat(no) : "???";
        txt.color = acik ? Color.white : _renkSoluk;
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Kapat()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Destroy(gameObject);
    }
}
