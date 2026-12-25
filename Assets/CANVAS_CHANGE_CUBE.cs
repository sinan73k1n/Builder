using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
public class CANVAS_CHANGE_CUBE : MonoBehaviour
{
    [SerializeField]
    [Range(0f, 2f)] float _durationMenu=0.2f;
    [SerializeField] Transform _trfMenu,_trfIcon;
    [SerializeField] Image _imgChosen;
    [SerializeField] TMP_Text _txtChosen;
    [SerializeField] Button _btnGeri;

    NameOfCubeMaterial _current,_chosen;

   bool _isOpened = false;
  public static  CANVAS_CHANGE_CUBE instantiate;
    bool _isChanged = false;

    float _localXIcon;
    Tween _tween1, _tween2;
    BtnMenuChanger[] _allBtnMenuChanger;
    private void Awake()
    {
        instantiate = this;
        _btnGeri.gameObject.SetActive(false);

        _allBtnMenuChanger = FindObjectsOfType<BtnMenuChanger>();
    }
    private void Start()
    {_localXIcon = _trfIcon.localPosition.x;
        _current = GameManager.instantiate.GetChozenNameOfCubeMaterial();
    }


    public void EventIconGiris()
    {
        _btnGeri.gameObject.SetActive(true);
        _isChanged = false;
        GameManager.instantiate.SetBlokMenusuAcik(true);
        GERI_TUSU.Ekle(this, () => { SetChanged(false); EventMenuOut(); });

        // Menü açıkken oyun saati durur → hareketler SetUpdate(true) ile gerçek zamanda oynar
        _tween1.Kill();
        _tween2.Kill();
        _tween1 = _trfIcon.DOLocalMoveX(2000, _durationMenu).SetEase(Ease.InOutSine).SetUpdate(true);
        _tween2 = _trfMenu.DOLocalMove(Vector3.zero, _durationMenu).SetEase(Ease.InOutSine).SetUpdate(true).OnComplete(() =>
        {
            _isOpened = true;
        });
        
    }

    public void EventMenuOut()
    {
        if (_isChanged) return;
        _tween1.Kill();
        _tween2.Kill();
       _tween1= _trfIcon.DOLocalMoveX(_localXIcon, _durationMenu).SetEase(Ease.InOutSine).SetUpdate(true);
       _tween2= _trfMenu.DOLocalMoveX(2000f, _durationMenu).SetEase(Ease.InOutSine).SetUpdate(true).OnComplete(() =>
        {
            GameManager.instantiate.SetChosenMaterial();
            _btnGeri.gameObject.SetActive(false);
            GameManager.instantiate.SetBlokMenusuAcik(false);
            GERI_TUSU.Cikar(this);

        });
    }

    private void OnDisable() { GERI_TUSU.Cikar(this); }

    public void SetChanged(bool v) { _isChanged = v;
        _tween1.Kill();
        _tween2.Kill();

    }
    public void SetAllBtnMenuChangerAsChosen(bool v)
    {
        foreach (var item in _allBtnMenuChanger)
        {
            item.SetBackgroundColor(v);
        }
    }
    public void SetChosenView(Sprite sprite, string txtHeader)
    {
        _imgChosen.sprite = sprite;
        _txtChosen.text = txtHeader;
    }
}
