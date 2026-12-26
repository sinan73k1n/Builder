using System.Collections.Generic;
using UnityEngine;

// Sıra kayda sayı olarak yazılır: DEĞİŞMEZ, yeni görev sona eklenir.
public enum GorevTuru { Koy, OzelKoy, Siyir, Kat, Coin, Oyna, Tirman, GunuBitir }

// Günlük ve haftalık görevler. Seçilenler ve ilerleme tek metin olarak saklanır.
// Anahtar metinleri ve kayıttaki alan adları yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun ilerlemesi sıfırlanır).
public static class KYTGorev
{
    [System.Serializable]
    public class Gorev
    {
        public int tur, hedef, ilerleme, odul;
        public string blok = "";
        public bool alindi;
        public bool Bitti => ilerleme >= hedef;
    }

    [System.Serializable]
    public class Liste
    {
        public int donem;
        public List<Gorev> gorevler = new List<Gorev>();
        public bool hepsiAlindi;
        public int degisen; // bu dönem reklamla değiştirilen görev sayısı
        public bool HepsiBitti => gorevler.Count > 0 && gorevler.TrueForAll(g => g.Bitti);
    }

    static readonly string[] ANAHTAR = { "tasks daily", "tasks weekly" };
    const int ADET = 3, EN_AZ_BLOK = 10; // bundan kısa oyun "oynandı" sayılmaz
    const int HAFTALIK_ODUL = 150;
    const int DEGISTIRME_SINIRI = 2; // her günde ve her haftada
    static readonly int[] HEPSI_ELMAS = { 1, 5 }, HEPSI_COIN = { 25, 125 };
    // Günlük özel blok görevi yalnız ucuz bloklardan çıkar: ödül, harcanan bloktan değerli olsun
    static readonly NameOfCubeMaterial[] UCUZ = { NameOfCubeMaterial.Agac2, NameOfCubeMaterial.Kutuk, NameOfCubeMaterial.Tas, NameOfCubeMaterial.Ytong };

    static readonly Liste[] _listeler = new Liste[2];
    static bool _yeniBiten;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Sifirla() { _listeler[0] = _listeler[1] = null; _yeniBiten = false; }

    static int Donem(bool haftalik) => haftalik ? KYTGunluk.BuHafta : KYTGunluk.Bugun;

    // Dönem değiştiyse yeni görevler seçilir; bitip alınmamış ödül kaybolmaz, kendiliğinden verilir
    public static Liste Getir(bool haftalik)
    {
        int i = haftalik ? 1 : 0;
        if (_listeler[i] == null)
        {
            string kayit = PlayerPrefs.GetString(ANAHTAR[i], "");
            _listeler[i] = (kayit == "" ? null : JsonUtility.FromJson<Liste>(kayit)) ?? new Liste();
        }
        Liste l = _listeler[i];
        if (l.gorevler.Count > 0 && !KYTGunluk.Yenilendi(l.donem, Donem(haftalik))) return l;
        for (int g = 0; g < l.gorevler.Count; g++) Al(haftalik, l, g);
        HepsiniAl(haftalik, l);
        _listeler[i] = l = new Liste { donem = Donem(haftalik), gorevler = Sec(haftalik) };
        Kaydet();
        return l;
    }

    static List<Gorev> Sec(bool haftalik)
    {
        var aday = Adaylar(haftalik);
        while (aday.Count > ADET) aday.RemoveAt(Random.Range(0, aday.Count));
        return aday;
    }

    // Reklamla görev değiştirme: yerine listede olmayan bir tür gelir. Bitmiş görev değişmez.
    public static int DegistirmeKalan(bool haftalik) => DEGISTIRME_SINIRI - Getir(haftalik).degisen;
    public static bool Degisebilir(bool haftalik, int no) => DegistirmeKalan(haftalik) > 0 && !Getir(haftalik).gorevler[no].Bitti;
    public static bool Degistir(bool haftalik, int no)
    {
        if (!Degisebilir(haftalik, no)) return false;
        Liste l = Getir(haftalik);
        var aday = Adaylar(haftalik).FindAll(a => !l.gorevler.Exists(g => g.tur == a.tur));
        if (aday.Count == 0) return false;
        l.gorevler[no] = aday[Random.Range(0, aday.Count)];
        l.degisen++;
        Kaydet();
        return true;
    }

    static List<Gorev> Adaylar(bool haftalik)
    {
        int rekor = KYTGameFree.GetBestHeight();
        if (haftalik) return Haftaliklar(rekor);
        var aday = new List<Gorev>
        {
            new Gorev { tur = (int)GorevTuru.Koy, hedef = Random.Range(4, 8) * 10, odul = 20 },
            new Gorev { tur = (int)GorevTuru.Coin, hedef = 3, odul = 20 },
            new Gorev { tur = (int)GorevTuru.Oyna, hedef = 3, odul = 20 },
            new Gorev { tur = (int)GorevTuru.Kat, hedef = Mathf.Max(5, Mathf.RoundToInt(rekor * 0.6f)), odul = 25 }
        };
        // Sıyıran tehditler 6. katta başlar; oraya çıkmamış oyuncuya verilmez
        if (rekor >= 10) aday.Add(new Gorev { tur = (int)GorevTuru.Siyir, hedef = 2, odul = 25 });
        var bloklar = System.Array.FindAll(UCUZ, KYTBlok.Var);
        if (bloklar.Length > 0)
            aday.Add(new Gorev { tur = (int)GorevTuru.OzelKoy, hedef = 20, odul = 30, blok = bloklar[Random.Range(0, bloklar.Length)].ToString() });
        return aday;
    }

    // Haftalık görev tek oyunda bitmez: hepsi birikir. Günde ~5 oyunla 3-5 gün sürer; iyi oyuncunun hedefi de büyür.
    static List<Gorev> Haftaliklar(int rekor)
    {
        float guc = Mathf.Clamp(rekor / 20f, 0.5f, 2.5f); // 1 = rekoru 20 kat olan oyuncu
        var aday = new List<Gorev>
        {
            new Gorev { tur = (int)GorevTuru.Koy, hedef = Mathf.RoundToInt(10 * guc) * 100 },
            new Gorev { tur = (int)GorevTuru.Coin, hedef = Mathf.RoundToInt(5 * guc) * 10 },
            new Gorev { tur = (int)GorevTuru.Oyna, hedef = 25 },
            new Gorev { tur = (int)GorevTuru.Tirman, hedef = Mathf.RoundToInt(6 * guc) * 50 },
            new Gorev { tur = (int)GorevTuru.GunuBitir, hedef = 4 }
        };
        if (rekor >= 10) aday.Add(new Gorev { tur = (int)GorevTuru.Siyir, hedef = Mathf.RoundToInt(5 * guc) * 10 });
        foreach (var g in aday) g.odul = HAFTALIK_ODUL;
        return aday;
    }

    static void Isle(GorevTuru tur, System.Func<Gorev, int> yeni)
    {
        bool gunBitmisti = Getir(false).HepsiBitti;
        IlerlemeYaz(tur, yeni);
        if (!gunBitmisti && Getir(false).HepsiBitti) IlerlemeYaz(GorevTuru.GunuBitir, g => g.ilerleme + 1);
    }

    static void IlerlemeYaz(GorevTuru tur, System.Func<Gorev, int> yeni)
    {
        for (int i = 0; i < 2; i++)
            foreach (var g in Getir(i == 1).gorevler)
            {
                if (g.tur != (int)tur || g.Bitti) continue;
                g.ilerleme = Mathf.Min(g.hedef, yeni(g));
                _yeniBiten |= g.Bitti;
            }
    }

    // OYUNDAN BİLDİRİLENLER — kayıt oyun sonunda ve arkaya alınınca yazılır (Kaydet)
    public static void BlokKondu(NameOfCubeMaterial ad, int yukseklik)
    {
        Isle(GorevTuru.Koy, g => g.ilerleme + 1);
        Isle(GorevTuru.OzelKoy, g => g.blok == ad.ToString() ? g.ilerleme + 1 : g.ilerleme);
        Isle(GorevTuru.Kat, g => Mathf.Max(g.ilerleme, yukseklik));
    }
    public static void Tirmandi(int kat) { if (kat > 0) Isle(GorevTuru.Tirman, g => g.ilerleme + kat); }
    public static void Siyrildi() { Isle(GorevTuru.Siyir, g => g.ilerleme + 1); }
    public static void CoinAlindi() { Isle(GorevTuru.Coin, g => g.ilerleme + 1); }
    public static void OyunBitti(int blok) { if (blok >= EN_AZ_BLOK) Isle(GorevTuru.Oyna, g => g.ilerleme + 1); }

    // Son sorulduğundan beri biten görev var mı (oyunda bir kez haber verilir)
    public static bool YeniBiten()
    {
        bool v = _yeniBiten;
        _yeniBiten = false;
        return v;
    }

    public static void Kaydet()
    {
        for (int i = 0; i < 2; i++)
            if (_listeler[i] != null) PlayerPrefs.SetString(ANAHTAR[i], JsonUtility.ToJson(_listeler[i]));
        PlayerPrefs.Save();
    }

    // ÖDÜLLER
    public static bool Al(bool haftalik, int no) => Al(haftalik, Getir(haftalik), no);
    static bool Al(bool haftalik, Liste l, int no)
    {
        Gorev g = l.gorevler[no];
        if (!g.Bitti || g.alindi) return false;
        g.alindi = true;
        KYTCoin.Ekle(g.odul);
        Kaydet();
        return true;
    }

    // Üç görevin hepsi bitince ek ödül: elmas, elmas sandığı açılmadıysa coin
    public static bool HepsiElmas => KYTSandik.Acik(SandikOdul.Elmas);
    public static int HepsiOdulu(bool haftalik) => (HepsiElmas ? HEPSI_ELMAS : HEPSI_COIN)[haftalik ? 1 : 0];
    public static bool HepsiniAl(bool haftalik) => HepsiniAl(haftalik, Getir(haftalik));
    static bool HepsiniAl(bool haftalik, Liste l)
    {
        if (!l.HepsiBitti || l.hepsiAlindi) return false;
        l.hepsiAlindi = true;
        if (HepsiElmas) KYTElmas.Ekle(HepsiOdulu(haftalik)); else KYTCoin.Ekle(HepsiOdulu(haftalik));
        Kaydet();
        return true;
    }

    public static bool OdulVar(bool haftalik)
    {
        Liste l = Getir(haftalik);
        return l.gorevler.Exists(g => g.Bitti && !g.alindi) || l.HepsiBitti && !l.hepsiAlindi;
    }
    public static bool AlinacakVar => KYTGunluk.HediyeHazir || OdulVar(false) || OdulVar(true);

    public static string Yazi(Gorev g)
    {
        switch ((GorevTuru)g.tur)
        {
            case GorevTuru.Koy: return "PLACE " + g.hedef + " BLOCKS";
            case GorevTuru.OzelKoy:
                foreach (var ad in KYTBlok.HEPSI)
                    if (ad.ToString() == g.blok) return "PLACE " + g.hedef + " " + KYTGameFree.GetGorunenAd(ad);
                return "PLACE " + g.hedef;
            case GorevTuru.Siyir: return "DODGE " + g.hedef + " THREATS";
            case GorevTuru.Kat: return "REACH HEIGHT " + g.hedef;
            case GorevTuru.Tirman: return "CLIMB " + g.hedef + " FLOORS";
            case GorevTuru.GunuBitir: return "FINISH " + g.hedef + " DAYS";
            case GorevTuru.Coin: return "CATCH " + g.hedef + " COINS";
            default: return "PLAY " + g.hedef + " GAMES";
        }
    }
}
