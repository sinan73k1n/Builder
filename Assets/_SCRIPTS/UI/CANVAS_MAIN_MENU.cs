using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CANVAS_MAIN_MENU : MonoBehaviour
{
    [SerializeField] float _delay = 0.3f;
    [SerializeField] Button _btnFreeBuild, _btnSettigns, _btnExit, _btnDukkan;
    [SerializeField] GameObject _canvasAyarlar, _canvasDukkan;
    [SerializeField] TMP_Text _txtEnIyi, _txtCoin, _txtElmas;
    [SerializeField] GameObject _coinKutu, _elmasKutu;

    private void Awake()
    {
        ButtonHandles();
        CoinYaz();
        if (_txtEnIyi)
        {
            int yukseklik = KYTGameFree.GetBestHeight();
            _txtEnIyi.gameObject.SetActive(yukseklik > 0);
            _txtEnIyi.text = "BEST HEIGHT: " + yukseklik + "\nMOST BLOCKS: " + KYTGameFree.GetBestBlocks();
        }
    }

    private void OnEnable()
    {
        GERI_TUSU.Ekle(this, () => StartCoroutine(GoToScene(Scenes.Quit)));
        KYTCoin.Degisti += CoinYaz;
        KYTElmas.Degisti += CoinYaz;
    }
    private void OnDisable()
    {
        GERI_TUSU.Cikar(this);
        KYTCoin.Degisti -= CoinYaz;
        KYTElmas.Degisti -= CoinYaz;
    }

    void CoinYaz()
    {
        _coinKutu.SetActive(KYTCoin.Toplam > 0);
        _txtCoin.text = "" + KYTCoin.Toplam;
        _elmasKutu.SetActive(KYTElmas.Toplam > 0);
        _txtElmas.text = "" + KYTElmas.Toplam;
    }

    private void ButtonHandles()
    {
        _btnFreeBuild.onClick.AddListener(() => { StartCoroutine(GoToScene(Scenes.GameFree)); });
        _btnSettigns.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            Instantiate(_canvasAyarlar);
        });
        _btnDukkan.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            Instantiate(_canvasDukkan);
        });
        _btnExit.onClick.AddListener(() => { StartCoroutine(GoToScene(Scenes.Quit)); });
    }

    IEnumerator GoToScene(Scenes scene)
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        yield return new WaitForSeconds(_delay);
        STSceneManager.GoTo(scene);
    }
}
