using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Dükkândaki tek yükseltme satırı: durum, seviye çubuğu, fiyat. Kilitliyken üstünü örtü kapatır.
public class DUKKAN_YUKSELTME : MonoBehaviour
{
    [SerializeField] Yukseltme _tur;
    [SerializeField] Button _btn;
    [SerializeField] Image _imgPara;
    [SerializeField] TMP_Text _txtFiyat, _txtAciklama, _txtKilit;
    [SerializeField] GameObject _kilit;
    [Header("Seviye çubuğu: örnek parça seviye sayısı kadar çoğaltılır")]
    [SerializeField] RectTransform _cubuk;
    [SerializeField] Image _parca;
    [SerializeField] Color _renkCoin = new Color(1f, 0.8f, 0.25f), _renkElmas = new Color(0.4f, 0.85f, 1f);

    const float BOSLUK = 6, SONUK = 0.28f;
    Image[] _parcalar;
    string _aciklama;

    public Yukseltme Tur => _tur;
    public Transform Cubuk => _cubuk;

    public void Kur(Action<DUKKAN_YUKSELTME> dokunuldu)
    {
        _aciklama = _txtAciklama.text;
        _btn.onClick.AddListener(() => dokunuldu(this));
        bool acik = KYTYukseltme.Acik(_tur);
        _kilit.SetActive(!acik);
        if (!acik) _txtKilit.text = CANVAS_DUKKAN.KilitYazisi(KYTYukseltme.AcilisKati(_tur));

        int adet = KYTYukseltme.EnCok(_tur);
        float en = (_cubuk.sizeDelta.x - BOSLUK * (adet - 1)) / adet;
        _parcalar = new Image[adet];
        for (int i = 0; i < adet; i++)
        {
            _parcalar[i] = i == 0 ? _parca : Instantiate(_parca, _cubuk);
            _parcalar[i].rectTransform.sizeDelta = new Vector2(en, _cubuk.sizeDelta.y);
            _parcalar[i].rectTransform.anchoredPosition = new Vector2(i * (en + BOSLUK), 0);
        }
    }

    public void Yaz(Sprite coin, Sprite elmas, Color alinir, Color yetmez)
    {
        int seviye = KYTYukseltme.Seviye(_tur);
        _txtAciklama.text = _aciklama + "\n" + KYTYukseltme.Durum(_tur);
        // Elmasla alınan seviyeler mavi: oyuncu önündekini baştan görür
        for (int i = 0; i < _parcalar.Length; i++)
        {
            Color c = KYTYukseltme.ElmasIster(_tur, i) ? _renkElmas : _renkCoin;
            c.a = i < seviye ? 1 : SONUK;
            _parcalar[i].color = c;
        }
        CANVAS_DUKKAN.FiyatYaz(_txtFiyat, _imgPara, KYTYukseltme.Bitti(_tur), KYTYukseltme.Fiyat(_tur));
        _imgPara.sprite = KYTYukseltme.ElmasIster(_tur) ? elmas : coin;
        _btn.image.color = KYTYukseltme.Yeter(_tur) ? alinir : yetmez;
    }
}
