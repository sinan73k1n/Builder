using UnityEngine;

// Arka plan müziği: yerde sakin parça, uzay bölgelerinde (50. kat ve üstü) uzay parçası. Geçiş yumuşaktır.
// Kendi kendini kurar, sahnede nesnesi yoktur. Dosyalar: Resources/Music/yer · uzay
public class MUZIK : MonoBehaviour
{
    const float SES = 0.32f;          // efektlerin altında kalsın
    const float KISIK = 0.4f;         // pencere açıkken ve kule yıkılınca
    const float GECIS = 2.5f;         // sn; parçadan parçaya
    const float KISMA = 0.6f;         // sn; açılıp kısılma

    AudioSource _yer, _uzay;
    float _uzayPayi, _guc;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Kur()
    {
        var go = new GameObject("MUZIK");
        DontDestroyOnLoad(go);
        go.AddComponent<MUZIK>();
    }

    private void Awake()
    {
        _yer = Kaynak("yer");
        _uzay = Kaynak("uzay");
    }

    AudioSource Kaynak(string ad)
    {
        AudioSource k = gameObject.AddComponent<AudioSource>();
        k.clip = Resources.Load<AudioClip>("Music/" + ad);
        k.loop = true;
        k.playOnAwake = false;
        k.volume = 0;
        k.ignoreListenerPause = false;
        return k;
    }

    // Oyun dururken de (timeScale 0) kısılabilsin diye gerçek zaman
    private void Update()
    {
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        GameManager gm = GameManager.instantiate; // ana menüde yoktur
        bool uzayda = gm && gm.Yukseklik >= KYTBolge.Kat(0);
        bool kisik = gm && (!gm.OyunSuruyor || Time.timeScale == 0);
        float hedef = !KYTAyar.Muzik ? 0 : kisik ? KISIK : 1;
        _guc = Mathf.MoveTowards(_guc, hedef, dt / KISMA);
        _uzayPayi = Mathf.MoveTowards(_uzayPayi, uzayda ? 1 : 0, dt / GECIS);
        // Karekök: geçişin ortasında ses çukura düşmesin
        Uygula(_yer, Mathf.Sqrt(1 - _uzayPayi));
        Uygula(_uzay, Mathf.Sqrt(_uzayPayi));
    }

    // Duyulmayan parça çalmaz: pil ve işlemci boşa gitmesin
    void Uygula(AudioSource k, float pay)
    {
        float ses = SES * _guc * pay;
        k.volume = ses;
        if (ses > 0.001f) { if (!k.isPlaying) k.Play(); }
        else if (k.isPlaying) k.Pause();
    }
}
