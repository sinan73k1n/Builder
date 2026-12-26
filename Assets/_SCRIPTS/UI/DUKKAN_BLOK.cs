using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Dükkândaki tek blok satırı: güç, stok, oyun sınırı. Sağdaki düğme önce kilidi, sonra paketi satın alır;
// küpün altındaki küçük düğme bloğu seçer.
public class DUKKAN_BLOK : MonoBehaviour
{
    [SerializeField] KUP_SIMGE _kup;
    [SerializeField] TMP_Text _txtAd, _txtAciklama, _txtFiyat, _txtPaket, _txtSec;
    [SerializeField] Button _btnAl, _btnSec;
    [SerializeField] Image _imgPara;
    [SerializeField] RectTransform _guc;
    [Header("Ustalık yıldızları: bronz, gümüş, altın")]
    [SerializeField] Image[] _yildizlar;
    [SerializeField] Color _renkKullan = new Color(0.32f, 0.6f, 0.9f), _renkSecili = new Color(0.36f, 0.7f, 0.36f);

    NameOfCubeMaterial _ad;

    public void Kur(NameOfCubeMaterial ad, Action<DUKKAN_BLOK, NameOfCubeMaterial> al, Action<NameOfCubeMaterial> sec)
    {
        _ad = ad;
        _kup.SetDesen(STResources.GetPlayerMaterialSprite(ad).texture);
        _txtAd.text = KYTGameFree.GetGorunenAd(ad);
        _guc.anchorMax = new Vector2((float)KYTBlok.Guc(ad) / KYTBlok.EnCokGuc, 1);
        _btnAl.onClick.AddListener(() => al(this, _ad));
        _btnSec.onClick.AddListener(() => sec(_ad));
    }

    public Transform Kup => _kup.transform;

    public void Yaz(Sprite coin, Sprite elmas, Color alinir, Color yetmez)
    {
        bool var = KYTBlok.Var(_ad), sinirsiz = KYTBlok.Sinirsiz(_ad), secili = KYTGameFree.GetChosenMaterial() == _ad;
        bool elmasla = !var && KYTBlok.ElmasIster(_ad);
        int fiyat = var ? KYTBlok.PaketFiyati(_ad) : KYTBlok.Fiyat(_ad);

        int yildiz = KYTBlok.Yildiz(_ad);
        for (int i = 0; i < _yildizlar.Length; i++)
            _yildizlar[i].color = i < yildiz ? KYTBlok.YILDIZ_RENGI[i] : new Color(1, 1, 1, 0.16f);
        string konan = "\nPLACED " + KYTBlok.Konan(_ad) + (yildiz < KYTBlok.YILDIZ.Length ? "/" + KYTBlok.YILDIZ[yildiz] : "");

        _txtAciklama.text = (sinirsiz ? "FREE, NO LIMIT" :
            (var ? "STOCK " + KYTBlok.Stok(_ad) : "LOCKED") + "\nMAX " + KYTBlok.OyunSiniri(_ad) + " PER GAME") + (var ? konan : "");
        _btnAl.gameObject.SetActive(!sinirsiz);
        _imgPara.sprite = elmasla ? elmas : coin;
        _txtFiyat.text = "" + fiyat;
        _txtPaket.text = var ? "BUY " + KYTBlok.Paket(_ad) : "UNLOCK";
        _btnAl.image.color = (elmasla ? KYTElmas.Toplam : KYTCoin.Toplam) >= fiyat ? alinir : yetmez;
        _btnSec.gameObject.SetActive(var);
        _btnSec.image.color = secili ? _renkSecili : _renkKullan;
        _txtSec.text = secili ? "IN USE" : "USE";
    }
}
