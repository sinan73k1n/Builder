using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using System;

public class CANVAS_UI :MonoBehaviour
{
    [SerializeField] Button _btnPause,_btnTap;
    [SerializeField] TMP_Text _txtBestBlocks, _txtBlocks,_txtBestHeight,_txtHeight;
    [SerializeField] Image _imgSure;
    [SerializeField] Color _renkSureDolu = new Color(0.45f, 0.85f, 0.35f), _renkSureBitti = new Color(0.85f, 0.1f, 0.15f);

    int _tempBestHeight, _tempBestBlocks;

    private void Awake()
    {

        SetButtons();
        SetTexts();


    }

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

    // oran: 1 = süre yeni başladı, 0 = doldu (çubuk görünmez)
    public void SetSure(float oran)
    {
        if (!_imgSure) return;
        oran = Mathf.Clamp01(oran);
        _imgSure.rectTransform.anchorMax = new Vector2(oran, 1);
        _imgSure.color = Color.Lerp(_renkSureBitti, _renkSureDolu, oran);
        _imgSure.transform.parent.gameObject.SetActive(oran > 0);
    }

    public void SetScore(int currentBlock, int currentHeight)
    {
        _txtBlocks.text = "" + currentBlock;
        _txtHeight.text = "" + currentHeight;

        if (currentHeight > _tempBestHeight)
        {
            _tempBestHeight = currentHeight;
            KYTGameFree.SetBestHeight(_tempBestHeight);
        }
        if (currentBlock > _tempBestBlocks)
        {
            _tempBestBlocks = currentBlock;
            KYTGameFree.SetBestBlocks(_tempBestBlocks);
        }

        SetBestScore(_tempBestBlocks, _tempBestHeight);
    }

    void SetBestScore(int bestBlock,int bestHeight)
    {
        _txtBestBlocks.text = "BEST: " + bestBlock;
        _txtBestHeight.text = "BEST: " + bestHeight;
    }
}
