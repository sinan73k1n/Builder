using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Dükkândaki tek blok kartı: alınmadıysa fiyatı, alındıysa USE / IN USE yazar.
public class DUKKAN_BLOK : MonoBehaviour
{
    [SerializeField] KUP_SIMGE _kup;
    [SerializeField] TMP_Text _txtAd, _txtDugme;
    [SerializeField] Button _btn;
    [SerializeField] Image _imgPara;
    [SerializeField] Color _renkKullan = new Color(0.32f, 0.6f, 0.9f), _renkSecili = new Color(0.36f, 0.4f, 0.62f);

    NameOfCubeMaterial _ad;

    public void Kur(NameOfCubeMaterial ad, Action<DUKKAN_BLOK, NameOfCubeMaterial> dokunuldu)
    {
        _ad = ad;
        _kup.SetDesen(STResources.GetPlayerMaterialSprite(ad).texture);
        _txtAd.text = KYTGameFree.GetGorunenAd(ad);
        _btn.onClick.AddListener(() => dokunuldu(this, _ad));
    }

    public Transform Kup => _kup.transform;

    public void Yaz(Sprite para, Color alinir, Color yetmez)
    {
        bool var = KYTBlok.Var(_ad), secili = KYTGameFree.GetChosenMaterial() == _ad;
        int fiyat = KYTBlok.Fiyat(_ad);
        _imgPara.gameObject.SetActive(!var);
        _imgPara.sprite = para;
        _txtDugme.text = !var ? "" + fiyat : secili ? "IN USE" : "USE";
        // Fiyat simgenin sağında, yazı düğmenin ortasında
        _txtDugme.rectTransform.anchoredPosition = new Vector2(var ? 0 : 26, 0);
        int cuzdan = KYTBlok.ElmasIster(_ad) ? KYTElmas.Toplam : KYTCoin.Toplam;
        _btn.image.color = !var ? (cuzdan >= fiyat ? alinir : yetmez) : secili ? _renkSecili : _renkKullan;
    }
}
