using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using System;
using DG.Tweening;

public class CANVAS_UI :MonoBehaviour
{
    [SerializeField] Button _btnPause,_btnTap;
    [SerializeField] TMP_Text _txtBestBlocks, _txtBlocks,_txtBestHeight,_txtHeight;
    [SerializeField] Image _imgSure;
    [Tooltip("Bu oyunda toplanan; ilk coine kadar gizli")]
    [SerializeField] GameObject _coinKutu;
    [SerializeField] TMP_Text _txtCoin, _txtCoinUcus;
    [SerializeField] Color _renkSureDolu = new Color(0.45f, 0.85f, 0.35f), _renkSureOrta = new Color(1f, 0.8f, 0.2f), _renkSureBitti = new Color(0.95f, 0.2f, 0.2f);

    int _tempBestHeight, _tempBestBlocks;
    int _oncekiBlok = 1, _oncekiYukseklik = 0;
    bool _rekorYukseklik = false, _rekorBlok = false;

    private void Awake()
    {

        SetButtons();
        SetTexts();
        _coinKutu.SetActive(false);
        _txtCoinUcus.gameObject.SetActive(false);


    }

    // Geri tuşu oyunda duraklatır; düğme gizliyken (oyun bitti, pencere açık) bir şey yapmaz
    private void OnEnable() { GERI_TUSU.Ekle(this, () => { if (_btnPause.gameObject.activeSelf) _btnPause.onClick.Invoke(); }); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    private void SetTexts()
    {
        _tempBestBlocks = KYTGameFree.GetBestBlocks();
        _tempBestHeight = KYTGameFree.GetBestHeight();
        _txtHeight.text = "0";
        _txtBlocks.text = "1";
        SetBestScore(_tempBestBlocks, _tempBestHeight);
    }


    private void SetButtons()
    {
        _btnPause.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            SetActivePauseButton(false);
            GameManager.instantiate.ButtonPause();
        });

        _btnTap.onClick.AddListener(() =>
        {
            GameManager.instantiate.ButtonTap();
        });
    }

    public void SetActivePauseButton(bool deger)
    {
        _btnPause.gameObject.SetActive(deger);
    }

    // Üst yazıların bittiği yer (0-1, ekranın altı 0): kule bunun altında tutulur
    public float GetAltSinir()
    {
        Vector3[] koseler = new Vector3[4];
        _txtHeight.rectTransform.GetWorldCorners(koseler);
        return koseler[0].y / Screen.height;
    }

    public void Gizle() { gameObject.SetActive(false); }

    // Zaman durdurma: çubuk dolu ve buz mavisi durur
    public void SetSureDondu()
    {
        if (!_imgSure) return;
        SetSure(1);
        _imgSure.color = new Color(0.55f, 0.9f, 1f);
    }

    // oran: 1 = süre yeni başladı, 0 = doldu (çubuk görünmez)
    public void SetSure(float oran)
    {
        if (!_imgSure) return;
        oran = Mathf.Clamp01(oran);
        _imgSure.rectTransform.anchorMax = new Vector2(oran, 1);
        _imgSure.color = oran > 0.5f
            ? Color.Lerp(_renkSureOrta, _renkSureDolu, oran * 2 - 1)
            : Color.Lerp(_renkSureBitti, _renkSureOrta, oran * 2);
        _imgSure.transform.parent.gameObject.SetActive(oran > 0);
    }

    public void SetScore(int currentBlock, int currentHeight)
    {
        _txtBlocks.text = "" + currentBlock;
        _txtHeight.text = "" + currentHeight;

        if (currentHeight > _tempBestHeight)
        {
            // İlk oyunda her blok "rekor" olurdu → kutlama yalnız geçilecek bir rekor varken
            if (_tempBestHeight > 0 && !_rekorYukseklik) RekorKutla(_txtBestHeight);
            _rekorYukseklik = true;
            _tempBestHeight = currentHeight;
            KYTGameFree.SetBestHeight(_tempBestHeight);
        }
        if (currentBlock > _tempBestBlocks)
        {
            if (_tempBestBlocks > 1 && !_rekorBlok) RekorKutla(_txtBestBlocks);
            _rekorBlok = true;
            _tempBestBlocks = currentBlock;
            KYTGameFree.SetBestBlocks(_tempBestBlocks);
        }

        SetBestScore(_tempBestBlocks, _tempBestHeight);

        if (currentBlock != _oncekiBlok) Zipla(_txtBlocks.transform, 0.35f);
        if (currentHeight != _oncekiYukseklik) Zipla(_txtHeight.transform, 0.35f);
        _oncekiBlok = currentBlock;
        _oncekiYukseklik = currentHeight;
    }

    // "+2" coinin alındığı yerden yükselir, sayaç zıplar
    public void CoinKazanildi(int toplanan, string yazi, Vector3 yer)
    {
        _coinKutu.SetActive(true);
        _txtCoin.text = "" + toplanan;
        Zipla(_txtCoin.transform, 0.35f);
        Yazi(yazi, yer);
    }

    // Verilen yerden yükselip kaybolan yazı
    public void Yazi(string yazi, Vector3 yer)
    {
        Transform t = _txtCoinUcus.transform;
        t.DOKill();
        _txtCoinUcus.DOKill();
        Vector2 ekran = Camera.main.WorldToScreenPoint(yer);
        // Uzun yazı kenardan taşmasın
        float pay = yazi.Length > 6 ? 0.32f : 0.06f;
        ekran.x = Mathf.Clamp(ekran.x, Screen.width * pay, Screen.width * (1 - pay));
        t.position = ekran;
        _txtCoinUcus.text = yazi;
        _txtCoinUcus.alpha = 1;
        _txtCoinUcus.gameObject.SetActive(true);
        float ek = 0.3f * (yazi.Split('\n').Length - 1); // çok satırlı yazı okunabilsin
        t.DOMoveY(t.position.y + Screen.height * 0.09f, 0.8f + ek).SetEase(Ease.OutQuad).SetLink(t.gameObject);
        _txtCoinUcus.DOFade(0, 0.3f).SetDelay(0.5f + ek).SetLink(t.gameObject).OnComplete(() => t.gameObject.SetActive(false));
    }

    void RekorKutla(TMP_Text txt)
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.KazandiSucsses);
        txt.color = Color.white;
        Zipla(txt.transform, 0.6f);
    }

    void Zipla(Transform t, float guc)
    {
        t.DOKill(true);
        t.DOPunchScale(Vector3.one * guc, 0.3f, 6, 0.6f).SetLink(t.gameObject);
    }

    void SetBestScore(int bestBlock,int bestHeight)
    {
        _txtBestBlocks.text = "BEST: " + bestBlock;
        _txtBestHeight.text = "BEST: " + bestHeight;
    }
}
