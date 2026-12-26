using UnityEngine;
using DG.Tweening;

// Dükkânın GLOWS sekmesi: yer gösteren küpün parlama efektleri. Alınan efekt hemen seçilir.
public class DUKKAN_ISIK : MonoBehaviour
{
    [SerializeField] ISIK_SATIR _ornek;
    [SerializeField] RectTransform _liste;
    [SerializeField] Shader _golge;
    [SerializeField] Sprite _resimCoin, _resimElmas;
    [SerializeField] Color _renkAlinir = new Color(0.4f, 0.8f, 0.35f), _renkYetmez = new Color(0.55f, 0.58f, 0.68f);

    const float ARALIK = 150;
    ISIK_SATIR[] _satirlar;

    private void Awake()
    {
        _satirlar = new ISIK_SATIR[KYTIsik.Adet];
        for (int i = 0; i < _satirlar.Length; i++)
        {
            ISIK_SATIR s = _satirlar[i] = Instantiate(_ornek, _liste);
            ((RectTransform)s.transform).anchoredPosition = new Vector2(0, -(i + 0.5f) * ARALIK + 5);
            s.Kur((Isik)i, _golge, Dokunuldu);
        }
        _ornek.gameObject.SetActive(false);
        _liste.sizeDelta = new Vector2(_liste.sizeDelta.x, _satirlar.Length * ARALIK - 10);
    }

    private void OnEnable()
    {
        KYTCoin.Degisti += Yaz;
        KYTElmas.Degisti += Yaz;
        Yaz();
    }
    private void OnDisable()
    {
        KYTCoin.Degisti -= Yaz;
        KYTElmas.Degisti -= Yaz;
    }

    void Dokunuldu(ISIK_SATIR satir, Isik isik)
    {
        bool vardi = KYTIsik.Var(isik);
        bool oldu = vardi || KYTIsik.SatinAl(isik);
        if (vardi) KYTIsik.Sec(isik);
        SoundBox.instance.PlayOneShot(!oldu ? NamesOfSound.fail : vardi ? NamesOfSound.clickUI : NamesOfSound.KazandiTada);
        Yaz();
        if (!oldu) return;
        satir.Kup.DOKill(true);
        satir.Kup.DOPunchScale(Vector3.one * 0.3f, 0.3f, 6, 0.6f).SetUpdate(true).SetLink(gameObject);
    }

    void Yaz() { foreach (var s in _satirlar) s.Yaz(_resimCoin, _resimElmas, _renkAlinir, _renkYetmez); }
}
