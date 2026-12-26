using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Görev penceresindeki tek satır: ne yapılacak, ilerleme çubuğu, ödül düğmesi.
public class GOREV_SATIR : MonoBehaviour
{
    [SerializeField] TMP_Text _txtAd, _txtIlerleme, _txtOdul;
    [SerializeField] RectTransform _cubuk;
    [SerializeField] Button _btn;
    [SerializeField] Image _imgPara;
    [SerializeField] GameObject _tamam, _cerceve;

    public void Kur(Action al) { _btn.onClick.AddListener(() => al()); }

    public void Yaz(string ad, string ilerleme, float oran, Sprite para, int odul, bool hazir, bool alindi, Color renkHazir, Color renkBekler)
    {
        _txtAd.text = ad;
        _txtIlerleme.text = ilerleme;
        _cubuk.anchorMax = new Vector2(Mathf.Clamp01(oran), 1);
        _imgPara.sprite = para;
        _txtOdul.text = "" + odul;
        _btn.gameObject.SetActive(!alindi);
        _btn.interactable = hazir;
        _btn.image.color = hazir ? renkHazir : renkBekler;
        _tamam.SetActive(alindi);
        _cerceve.SetActive(hazir && !alindi);
    }
}
