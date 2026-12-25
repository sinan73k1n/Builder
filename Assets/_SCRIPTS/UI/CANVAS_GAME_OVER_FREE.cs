using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
public class CANVAS_GAME_OVER_FREE : MonoBehaviour
{
    [SerializeField] float _delay = 0.2f;
    [SerializeField] Button _btnContiune, _btnRestart, _btnMainMenu;
    [SerializeField] TMP_Text _txtBaslik, _txtYukseklik, _txtBlok, _txtEnYuksek, _txtEnCokBlok;
    [SerializeField] CanvasGroup _grup;

    private void Awake()
    {
        _btnContiune.onClick.AddListener(() =>
        {
            StartCoroutine(CorContiuine());
        });
        _btnRestart.onClick.AddListener(() =>
        {
            StartCoroutine(GoToScene(Scenes.Restart));

        });
        _btnMainMenu.onClick.AddListener(() =>
        {
            StartCoroutine(GoToScene(Scenes.MainMenu));

        });

    }

    private void OnEnable() { GERI_TUSU.Ekle(this, () => _btnMainMenu.onClick.Invoke()); }
    private void OnDisable() { GERI_TUSU.Cikar(this); }

    public void SetSkor(int yukseklik, int blok, int enYuksek, int enCokBlok, bool rekorYukseklik, bool rekorBlok)
    {
        bool rekor = rekorYukseklik || rekorBlok;
        if (rekor) SoundBox.instance.PlayOneShot(NamesOfSound.KazandiTada);
        if (_txtBaslik)
        {
            _txtBaslik.text = rekor ? "NEW BEST!" : "GAME OVER";
            _txtBaslik.transform.DOPunchScale(Vector3.one * 0.25f, 0.6f, 5, 0.5f).SetUpdate(true).SetLink(gameObject);
        }
        if (_txtEnYuksek) _txtEnYuksek.text = "BEST: " + enYuksek;
        if (_txtEnCokBlok) _txtEnCokBlok.text = "BEST: " + enCokBlok;
        SayarakYaz(_txtYukseklik, yukseklik, rekorYukseklik);
        SayarakYaz(_txtBlok, blok, rekorBlok);
        if (_grup)
        {
            _grup.alpha = 0;
            _grup.DOFade(1, 0.25f).SetUpdate(true).SetLink(gameObject);
        }
    }

    void SayarakYaz(TMP_Text txt, int hedef, bool rekor)
    {
        if (!txt) return;
        if (rekor) txt.color = Color.white;
        txt.text = "0";
        DOVirtual.Float(0, hedef, 0.7f, v => txt.text = "" + Mathf.RoundToInt(v)).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
    }

    IEnumerator GoToScene(Scenes scene)
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        DOTween.KillAll();
        yield return new WaitForSecondsRealtime(_delay);
        STSceneManager.GoTo(scene);
    }

    IEnumerator CorContiuine ()
    {
        SoundBox.instance.PlayOneShot(NamesOfSound.clickUI);
        GameManager.instantiate.ButtonContiune();
        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);
       
    }
}
