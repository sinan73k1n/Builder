using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Dükkânın GLOWS sekmesindeki tek satır: canlı örnek küp, ad, satın al / kullan düğmesi.
public class ISIK_SATIR : MonoBehaviour
{
    [SerializeField] KUP_SIMGE _kup;
    [SerializeField] TMP_Text _txtAd, _txtAciklama, _txtFiyat;
    [SerializeField] Button _btn;
    [SerializeField] Image _imgPara;
    [SerializeField] Color _renkKullan = new Color(0.32f, 0.6f, 0.9f), _renkSecili = new Color(0.36f, 0.7f, 0.36f);

    Isik _isik;
    Material _malzeme;

    public Transform Kup => _kup.transform;

    public void Kur(Isik isik, Shader golge, Action<ISIK_SATIR, Isik> dokunuldu)
    {
        _isik = isik;
        _malzeme = new Material(golge);
        _malzeme.CopyPropertiesFromMaterial(KYTIsik.Malzeme(isik));
        _malzeme.renderQueue = -1;
        _kup.material = _malzeme;
        _txtAd.text = KYTIsik.Ad(isik);
        _txtAciklama.text = KYTIsik.Aciklama(isik);
        _btn.onClick.AddListener(() => dokunuldu(this, _isik));
    }

    private void OnDestroy() { Destroy(_malzeme); }

    public void Yaz(Sprite coin, Sprite elmas, Color alinir, Color yetmez)
    {
        bool var = KYTIsik.Var(_isik), secili = KYTIsik.Secili == _isik;
        _imgPara.gameObject.SetActive(!var);
        _imgPara.sprite = KYTIsik.ElmasIster(_isik) ? elmas : coin;
        _txtFiyat.text = secili ? "IN USE" : var ? "USE" : "" + KYTIsik.Fiyat(_isik);
        _txtFiyat.rectTransform.anchoredPosition = new Vector2(var ? 0 : 30, 0);
        _btn.image.color = secili ? _renkSecili : var ? _renkKullan : KYTIsik.Yeter(_isik) ? alinir : yetmez;
    }
}
