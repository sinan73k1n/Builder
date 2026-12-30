using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CANVAS_MAIN_MENU : MonoBehaviour
{
    [SerializeField] float _delay = 0.3f;
    [SerializeField] Button _btnFreeBuild, _btnSettigns, _btnExit, _btnDukkan, _btnGorev, _btnAlbum, _btnSiralama;
    [SerializeField] GameObject _canvasAyarlar, _canvasDukkan, _canvasGorev, _canvasAlbum, _canvasSiralama;
    [Tooltip("Görev düğmesindeki işaret: alınacak ödül varken görünür")]
    [SerializeField] GameObject _gorevIsareti;
    [Tooltip("Albümde henüz bakılmamış keşif var")]
    [SerializeField] GameObject _albumIsareti;
    [SerializeField] TMP_Text _txtEnIyi, _txtCoin, _txtElmas;
    [SerializeField] GameObject _coinKutu, _elmasKutu;
    [SerializeField] float _altSiraEn = 660, _altSiraAra = 20;

    private void Awake()
    {
        ButtonHandles();
        AltSira();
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
        _gorevIsareti.SetActive(KYTGorev.AlinacakVar);
        _albumIsareti.SetActive(KYTAlbum.YeniVar);
        _coinKutu.SetActive(KYTCoin.Toplam > 0);
        _txtCoin.text = "" + KYTCoin.Toplam;
        _elmasKutu.SetActive(KYTElmas.Toplam > 0);
        _txtElmas.text = "" + KYTElmas.Toplam;
    }

    // Alt sıra: sıralama varsa dört dar düğme, yoksa üç geniş
    void AltSira()
    {
        Button[] sira = SIRALAMA.Var ? new[] { _btnSettigns, _btnAlbum, _btnSiralama, _btnExit } : new[] { _btnSettigns, _btnAlbum, _btnExit };
        _btnSiralama.gameObject.SetActive(SIRALAMA.Var);
        float en = (_altSiraEn - (sira.Length - 1) * _altSiraAra) / sira.Length;
        for (int i = 0; i < sira.Length; i++)
        {
            RectTransform t = (RectTransform)sira[i].transform;
            t.sizeDelta = new Vector2(en, t.sizeDelta.y);
            t.anchoredPosition = new Vector2((i - (sira.Length - 1) / 2f) * (en + _altSiraAra), t.anchoredPosition.y);
        }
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
        _btnGorev.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            Instantiate(_canvasGorev);
        });
        _btnAlbum.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            Instantiate(_canvasAlbum);
            _albumIsareti.SetActive(false);
        });
        _btnSiralama.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            Instantiate(_canvasSiralama);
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
