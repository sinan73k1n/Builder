using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Sıralamada bir oyuncuya dokununca açılır: kötü adı bildir (sunucuya gider) ya da engelle (yalnız bu telefonda gizler).
public class CANVAS_OYUNCU : MonoBehaviour
{
    [SerializeField] Button _btnBildir, _btnEngelle, _btnGeri;
    [SerializeField] TMP_Text _txtAd, _txtDurum, _txtEngelle;

    [SerializeField] Color _renkAcik = new Color(0.95f, 0.4f, 0.38f), _renkKapali = new Color(0.45f, 0.48f, 0.58f);

    SIRALAMA_SATIRI _satir;
    string _donem;
    Action _degisti;

    public void Kur(SIRALAMA_SATIRI satir, string donem, Action degisti)
    {
        _satir = satir;
        _donem = donem;
        _degisti = degisti;
        BildirAcik(!satir.gizli); // adı zaten gizlenmiş
        _btnBildir.onClick.AddListener(Bildir);
        _btnEngelle.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            KYTSiralama.EngelDegistir(_satir.id);
            Yenile();
            _degisti();
        });
        _btnGeri.onClick.AddListener(Kapat);
        _txtDurum.text = "REPORT A BAD NAME, OR BLOCK\nTO HIDE IT ON THIS DEVICE";
        Yenile();
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, Kapat); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    void Yenile()
    {
        bool engelli = KYTSiralama.Engelli(_satir.id);
        _txtAd.text = engelli ? "BLOCKED" : _satir.ad;
        _txtEngelle.text = engelli ? "UNBLOCK" : "BLOCK";
    }

    void BildirAcik(bool acik)
    {
        _btnBildir.interactable = acik;
        _btnBildir.image.color = acik ? _renkAcik : _renkKapali;
    }

    async void Bildir()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        BildirAcik(false);
        _txtDurum.text = "SENDING...";
        bool gitti = false;
        try { gitti = await FIREBASE.SikayetEt(_satir, _donem); }
        catch (Exception e) { Debug.LogException(e); }
        if (!this) return;
        _txtDurum.text = gitti ? "THANK YOU!\nWE WILL REVIEW THIS NAME" : "NOT SENT\nTRY AGAIN LATER";
        BildirAcik(!gitti);
    }

    void Kapat()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        Destroy(gameObject);
    }
}
