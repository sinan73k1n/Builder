using UnityEngine;
using TMPro;
using DG.Tweening;

// İlk oyunda oynarken öğretir; oyunu durdurmaz, dokunmayı engellemez. Bir kez bitince bir daha çıkmaz.
// Mikro sistem: silinirse oyun aynen çalışır.
public class OGRETICI : MonoBehaviour
{
    [SerializeField] TMP_Text _txt;
    [SerializeField] [Range(2, 20)] int _dengeBlok = 4, _bitisBlok = 9;

    int _adim = -1;

    public void SetBlok(int blok)
    {
        if (_adim == -1 && KYTAyar.OgreticiBitti) { Gizle(); return; }
        if (blok >= _bitisBlok)
        {
            KYTAyar.OgreticiBitti = true;
            Gizle();
            return;
        }
        int adim = blok < 2 ? 0 : blok < _dengeBlok ? 1 : 2;
        if (adim == _adim) return;
        _adim = adim;
        _txt.text = adim == 0 ? "TAP TO PLACE\nTHE GLOWING BLOCK"
            : adim == 1 ? "BE QUICK! WHEN TIME RUNS OUT\nIT PLACES ITSELF"
            : KYTAyar.Harita == HaritaGorunumu.Kapali ? "KEEP THE TOWER BALANCED\nOR IT FALLS"
            : "KEEP THE DOT IN THE BOX\nOR THE TOWER FALLS";
        _txt.transform.DOKill(true);
        _txt.transform.DOPunchScale(Vector3.one * 0.15f, 0.4f, 4, 0.5f).SetLink(gameObject);
    }

    public void Gizle() { gameObject.SetActive(false); }
}
