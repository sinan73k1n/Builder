using System.Globalization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

// Sıralama penceresindeki tek satır; en alttaki "ben" satırı da aynısıdır.
public class SIRALAMA_SATIR : MonoBehaviour
{
    [SerializeField] Image _imgZemin;
    [SerializeField] TMP_Text _txtSira, _txtUlke, _txtAd, _txtPuan;
    [SerializeField] Button _btn;
    [SerializeField] Color _renkZemin = new Color(0.21f, 0.23f, 0.38f), _renkBen = new Color(0.25f, 0.55f, 0.3f), _renkSoluk = new Color(0.7f, 0.73f, 0.84f);
    [SerializeField] Color[] _renkIlkUc = { new Color(1, 0.82f, 0.28f), new Color(0.84f, 0.88f, 0.95f), new Color(0.9f, 0.58f, 0.32f) };

    public void Dokununca(UnityAction is_)
    {
        _btn.enabled = true;
        _imgZemin.raycastTarget = true;
        _btn.onClick.AddListener(is_);
    }

    public void Yaz(long sira, SIRALAMA_SATIRI s)
    {
        bool engelli = !s.ben && KYTSiralama.Engelli(s.id);
        _txtSira.text = sira > 0 ? "#" + Sayi(sira) : "-";
        _txtSira.color = sira >= 1 && sira <= 3 ? _renkIlkUc[sira - 1] : Color.white;
        _txtUlke.text = s.ulke == "XX" ? "" : s.ulke;
        _txtAd.text = engelli ? "BLOCKED" : s.ad;
        _txtAd.color = engelli || s.gizli ? _renkSoluk : Color.white;
        _txtPuan.text = Sayi(s.puan);
        _imgZemin.color = s.ben ? _renkBen : _renkZemin;
    }

    static string Sayi(long v) => v.ToString("N0", CultureInfo.InvariantCulture);
}
