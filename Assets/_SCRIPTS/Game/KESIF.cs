using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Gökyüzünde görünen şeyi keşif albümüne işler: ilk görüşte coin verir ve adını yazar.
// GOKYUZU (geçenler) ve ENGELLER (tehditler) resmin adıyla haber verir. Sahnede nesnesi yoktur.
public static class KESIF
{
    const int EN_AZ_BLOK = 10; // ilk blokların öğretici yazısıyla karışmasın
    const float YAZI_SURESI = 2f;

    // Resim adı → albümdeki ID
    static readonly Dictionary<string, string> RESIM = new Dictionary<string, string>
    {
        { "bulut1", "cloud" }, { "bulut2", "cloud" }, { "kus1", "bird" }, { "balon", "balloon" }, { "ucak", "plane" }, { "ay", "moon" },
        { "roket1", "rocket" }, { "uydu", "satellite" }, { "goktasi1", "meteor" }, { "kayan", "star" }, { "ufo", "ufo" }, { "gemi1", "ship" },
        { "gezegen", "planet" }, { "asteroit1", "asteroid" }, { "asteroit2", "asteroid" }, { "kizil", "red" }, { "anagemi", "mother" }, { "karadelik", "hole" },
    };

    public static void Goruldu(Sprite resim)
    {
        if (resim && RESIM.TryGetValue(resim.name, out string id)) Isle(id);
    }

    // Bölge girişinde birkaç şey birden belirir: sıraya girer, yazıları üst üste binmez.
    // Sırası gelmeden oyun biterse kaydedilmez, bir dahaki görüşte keşfedilir.
    static readonly List<string> _sira = new List<string>();
    static GameManager _oyun;

    public static void Isle(string id)
    {
        GameManager gm = GameManager.instantiate; // ana menüdeki bulut sayılmaz
        if (!gm || !gm.OyunSuruyor || gm.BlokSayisi < EN_AZ_BLOK || KYTAlbum.Bulundu(id)) return;
        if (_oyun != gm) // yeni oyun: eskinin sırası da bekleyeni de onunla gitti
        {
            _oyun = gm;
            _sira.Clear();
            gm.StartCoroutine(Goster(gm));
        }
        if (!_sira.Contains(id)) _sira.Add(id);
    }

    static IEnumerator Goster(GameManager gm)
    {
        BOLGE bolge = Object.FindObjectOfType<BOLGE>();
        while (true)
        {
            while (_sira.Count == 0 || !gm.OyunSuruyor || bolge && bolge.Duyuruyor) yield return null;
            string ad = KYTAlbum.Bul(_sira[0]);
            _sira.RemoveAt(0);
            if (ad == null) continue;
            gm.CoinVer(KYTAlbum.COIN_ODULU, "NEW DISCOVERY!\n" + ad + "\n");
            yield return new WaitForSeconds(YAZI_SURESI);
            if (!KYTAlbum.Bitti()) continue;
            gm.Yazi("ALBUM COMPLETE!\n+" + KYTAlbum.BITIRME_ELMASI + " DIAMONDS");
            SoundBox.instance.PlayOneShot(NamesOfSound.KazandiTada);
        }
    }
}
