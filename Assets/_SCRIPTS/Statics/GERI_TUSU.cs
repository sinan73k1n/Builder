using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Android geri tuşu (Unity bunu Escape olarak verir). Açık pencereler sıraya girer,
// tuş yalnız en son açılanı ilgilendirir: ayarlar açıkken alttaki pencere kapanmaz.
public class GERI_TUSU : MonoBehaviour
{
    static readonly List<KeyValuePair<UnityEngine.Object, Action>> _sira = new List<KeyValuePair<UnityEngine.Object, Action>>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Kur()
    {
        _sira.Clear();
        DontDestroyOnLoad(new GameObject("GERI_TUSU", typeof(GERI_TUSU)));
    }

    public static void Ekle(UnityEngine.Object sahip, Action is_) { Cikar(sahip); _sira.Add(new KeyValuePair<UnityEngine.Object, Action>(sahip, is_)); }
    public static void Cikar(UnityEngine.Object sahip) { _sira.RemoveAll(x => !x.Key || x.Key == sahip); }

    public static void Bas()
    {
        _sira.RemoveAll(x => !x.Key);
        if (_sira.Count > 0) _sira[_sira.Count - 1].Value();
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) Bas();
    }
}
