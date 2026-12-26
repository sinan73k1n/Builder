using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Blok penceresindeki tek satır: küp, ad, güç çubuğu, kalan adet, seçiliyse yeşil çerçeve.
public class BtnMenuChanger : MonoBehaviour
{
    public NameOfCubeMaterial _currentMaterialName;
    [SerializeField] Button _btn;
    [SerializeField] KUP_SIMGE _kup;
    [SerializeField] Image _imgCerceve;
    [SerializeField] TMP_Text _txtAd, _txtDurum, _txtStok;
    [SerializeField] RectTransform _guc;
    [SerializeField] CanvasGroup _grup;
    [SerializeField] Color _renkSecili = new Color(0.44f, 0.85f, 0.4f), _renkNormal = new Color(0.6f, 0.66f, 0.85f);

    public void Kur(Action<NameOfCubeMaterial> secildi)
    {
        _kup.SetDesen(STResources.GetPlayerMaterialSprite(_currentMaterialName).texture);
        _txtAd.text = KYTGameFree.GetGorunenAd(_currentMaterialName);
        _guc.anchorMax = new Vector2((float)KYTBlok.Guc(_currentMaterialName) / KYTBlok.EnCokGuc, 1);
        _btn.onClick.AddListener(() => secildi(_currentMaterialName));
    }

    public void SetSecili(bool v)
    {
        _imgCerceve.enabled = v;
        _imgCerceve.color = _renkSecili;
        _txtDurum.text = v ? "IN USE" : "USE";
        _txtDurum.color = v ? _renkSecili : _renkNormal;
        StokYaz();
    }

    // Elindeki ve bu oyunda kullandığı; ikisinden biri bitince satır söner
    void StokYaz()
    {
        NameOfCubeMaterial ad = _currentMaterialName;
        GameManager gm = GameManager.instantiate;
        bool biter = !KYTBlok.Sinirsiz(ad), var = gm.BlokHakki(ad) > 0;
        _txtStok.text = biter ? "STOCK " + KYTBlok.Stok(ad) + "\nTHIS GAME " + gm.Kullanilan(ad) + "/" + KYTBlok.OyunSiniri(ad) : "FREE\nNO LIMIT";
        if (!var) _txtDurum.text = KYTBlok.Stok(ad) == 0 ? "EMPTY" : "LIMIT";
        _grup.alpha = var ? 1 : 0.45f;
    }
}
