using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class CANVAS_PAUSE : MonoBehaviour
{
    [SerializeField] float _delay = 0.1f;
    [SerializeField] Button _btnContiune, _btnMainMenu, _btnAyarlar;
    [SerializeField] GameObject _canvasAyarlar;

    private void Awake()
    {
        _btnMainMenu.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            StartCoroutine(MainMenu());
        });
        _btnContiune.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            StartCoroutine(Devam());
        });
        _btnAyarlar.onClick.AddListener(() =>
        {
            SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
            Instantiate(_canvasAyarlar);
        });
    }

    private void OnEnable() { GERI_TUSU.Ekle(this, () => _btnContiune.onClick.Invoke()); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    // Pencere açıkken oyun saati durur (timeScale 0) → bekleme gerçek zamanla yapılır
    IEnumerator Devam()
    {
        yield return new WaitForSecondsRealtime(_delay);
        GameManager.instantiate.SetActiveBtnPause(true);
        GameManager.instantiate.SetDuraklat(false);
        Destroy(gameObject);
    }

    IEnumerator MainMenu()
    {
        yield return new WaitForSecondsRealtime(_delay);
        DOTween.KillAll();
        STSceneManager.GoTo(Scenes.MainMenu);
    }
}
