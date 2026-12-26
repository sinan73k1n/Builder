using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Blok penceresindeki tek satır: küp, ad, seçiliyse yeşil çerçeve.
public class BtnMenuChanger : MonoBehaviour
{
    public NameOfCubeMaterial _currentMaterialName;
    [SerializeField] Button _btn;
    [SerializeField] KUP_SIMGE _kup;
    [SerializeField] Image _imgCerceve;
    [SerializeField] TMP_Text _txtAd, _txtDurum;
    [SerializeField] Color _renkSecili = new Color(0.44f, 0.85f, 0.4f), _renkNormal = new Color(0.6f, 0.66f, 0.85f);

    public void Kur(Action<NameOfCubeMaterial> secildi)
    {
        _kup.SetDesen(STResources.GetPlayerMaterialSprite(_currentMaterialName).texture);
        _txtAd.text = KYTGameFree.GetGorunenAd(_currentMaterialName);
        _btn.onClick.AddListener(() => secildi(_currentMaterialName));
    }

    public void SetSecili(bool v)
    {
        _imgCerceve.enabled = v;
        _imgCerceve.color = _renkSecili;
        _txtDurum.text = v ? "IN USE" : "USE";
        _txtDurum.color = v ? _renkSecili : _renkNormal;
    }
}
