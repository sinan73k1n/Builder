using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Dükkânın BANK sekmesindeki tek satır: simge, ne verdiği, fiyat düğmesi.
public class BANKA_SATIR : MonoBehaviour
{
    [SerializeField] Image _simge, _imgPara;
    [SerializeField] TMP_Text _txtAd, _txtAciklama, _txtFiyat;
    [SerializeField] Button _btn;

    public void Kur(Sprite simge, float boy, Action dokunuldu)
    {
        _simge.sprite = simge;
        _simge.rectTransform.sizeDelta = Vector2.one * boy;
        _btn.onClick.AddListener(() => dokunuldu());
    }

    // para boşsa düğmede yalnız yazı durur
    public void Yaz(string ad, string aciklama, string fiyat, Sprite para, Color renk)
    {
        _txtAd.text = ad;
        _txtAciklama.text = aciklama;
        _txtFiyat.text = fiyat;
        _imgPara.gameObject.SetActive(para);
        _imgPara.sprite = para;
        _txtFiyat.rectTransform.anchoredPosition = new Vector2(para ? 26 : 0, 0);
        _btn.image.color = renk;
    }

    public Transform Simge => _simge.transform;
}
