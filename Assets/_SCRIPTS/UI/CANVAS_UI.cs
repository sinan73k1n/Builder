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
    [SerializeField] Color _renkSureDolu = new Color(0.45f, 0.85f, 0.35f), _renkSureOrta = new Color(1f, 0.8f, 0.2f), _renkSureBitti = new Color(0.95f, 0.2f, 0.2f);

    int _tempBestHeight, _tempBestBlocks;
    int _oncekiBlok = 1, _oncekiYukseklik = 0;
    bool _rekorYukseklik = false, _rekorBlok = false;

    private void Awake()
    {

        SetButtons();
        SetTexts();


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
