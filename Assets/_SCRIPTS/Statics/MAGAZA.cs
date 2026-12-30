using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;

// Google Play ödemesi. Oyun buraya doğrudan sormaz, SATIS'a sorar; ürün yalnız SATIS.Ver ile verilir.
// Mağazaya ulaşılamazsa oyun aynen çalışır, yalnız satış satırları görünmez.
public static class MAGAZA
{
    // Verilen ödemelerin numaraları. Oyun tam ödeme sırasında kapanırsa Google aynı ödemeyi yeniden bildirir:
    // burada varsa ikinci kez verilmez. Anahtar yayına çıktıktan sonra DEĞİŞMEZ.
    const string VERILENLER = "purchases given";
    const int HATIRLANAN = 30;
    const float TEKRAR = 30; // sn; bağlantı bundan sık denenmez

    static StoreController _magaza;
    static float _sonDeneme = -TEKRAR;
    static readonly Dictionary<Urun, Action> _bekleyen = new Dictionary<Urun, Action>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Kur()
    {
        if (!REKLAM.TestModu) Baglan();
    }

    static Product Bul(Urun u) => _magaza?.GetProducts().FirstOrDefault(p => p.definition.id == SATIS.KIMLIK[(int)u]);

    public static bool Satilir(Urun u)
    {
        Product p = Bul(u);
        return p != null && p.availableToPurchase;
    }
    public static string FiyatYazi(Urun u) => Bul(u)?.metadata.localizedPriceString ?? "-";
    public static decimal FiyatSayi(Urun u) => Bul(u)?.metadata.localizedPrice ?? 0;

    public static bool Hazir
    {
        get
        {
            if (_magaza != null && _magaza.GetProducts().Any(p => p.availableToPurchase)) return true;
            Baglan();
            return false;
        }
    }

    static async void Baglan()
    {
        if (Time.realtimeSinceStartup - _sonDeneme < TEKRAR) return;
        _sonDeneme = Time.realtimeSinceStartup;
        try
        {
            if (_magaza == null)
            {
                _magaza = UnityIAPServices.StoreController();
                _magaza.OnPurchasePending += Onaylandi;
                _magaza.OnPurchaseFailed += Olmadi;
                _magaza.OnPurchaseDeferred += s => Unut(s); // nakit ödeme: para yatınca Onaylandi gelir
                _magaza.OnProductsFetched += l => _magaza.FetchPurchases();
                _magaza.OnProductsFetchFailed += h => Yaz("ürünler gelmedi: " + h.FailureReason);
                _magaza.OnPurchasesFetched += GeriYukle;
                _magaza.OnPurchasesFetchFailed += h => Yaz("eski alışverişler gelmedi: " + h.Message);
                _magaza.OnStoreDisconnected += h => Yaz("mağaza bağlantısı yok: " + h.Message);
                _magaza.ProcessPendingOrdersOnPurchasesFetched(true); // yarım kalan ödemeler de Onaylandi'ya gelir
            }
            await _magaza.Connect();
            var liste = new List<ProductDefinition>();
            for (int i = 0; i < SATIS.KIMLIK.Length; i++)
                liste.Add(new ProductDefinition(SATIS.KIMLIK[i], (Urun)i == Urun.Reklamsiz ? ProductType.NonConsumable : ProductType.Consumable));
            _magaza.FetchProducts(liste);
        }
        catch (Exception e) { Yaz("mağazaya bağlanamadı: " + e.Message); }
    }

    public static void Al(Urun u, Action bitti)
    {
        Product p = Bul(u);
        if (p == null || !p.availableToPurchase) { SoundBox.instance.PlayOneShot(NamesOfSound.fail); return; }
        _bekleyen[u] = bitti;
        _magaza.PurchaseProduct(p);
    }

    // Para çekildi: önce ver ve kaydet, sonra Google'a "verdim" de. Denmezse Google üç günde parayı iade eder.
    static void Onaylandi(PendingOrder siparis)
    {
        string no = siparis.Info.TransactionID;
        var verilenler = PlayerPrefs.GetString(VERILENLER, "").Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        bool yeni = string.IsNullOrEmpty(no) || !verilenler.Contains(no);
        if (yeni && !string.IsNullOrEmpty(no))
        {
            verilenler.Add(no);
            // Ver'in kaydıyla birlikte diske gider: ya ikisi de yazılır ya hiçbiri
            PlayerPrefs.SetString(VERILENLER, string.Join("|", verilenler.Skip(Mathf.Max(0, verilenler.Count - HATIRLANAN))));
        }
        foreach (Urun u in Urunler(siparis))
        {
            if (yeni) SATIS.Ver(u);
            if (_bekleyen.TryGetValue(u, out Action bitti)) { _bekleyen.Remove(u); bitti?.Invoke(); }
        }
        _magaza.ConfirmPurchase(siparis);
    }

    static void Olmadi(FailedOrder siparis)
    {
        Yaz("ödeme olmadı: " + siparis.FailureReason + " " + siparis.Details);
        Unut(siparis);
        if (siparis.FailureReason != PurchaseFailureReason.UserCancelled) SoundBox.instance.PlayOneShot(NamesOfSound.fail);
        // Google "bunu zaten almıştın" diyorsa yarım kalan alışverişi çek
        if (siparis.FailureReason == PurchaseFailureReason.DuplicateTransaction || siparis.FailureReason == PurchaseFailureReason.ExistingPurchasePending)
            _magaza.FetchPurchases();
    }

    // Telefon değiştiren ya da oyunu silip kuran oyuncuya reklamsız geri gelir (coin ve elmas harcanan şeylerdir, gelmez)
    static void GeriYukle(Orders siparisler)
    {
        if (!SATIS.Reklamsiz && siparisler.ConfirmedOrders.Any(s => Urunler(s).Contains(Urun.Reklamsiz))) SATIS.Ver(Urun.Reklamsiz);
    }

    static void Unut(Order siparis) { foreach (Urun u in Urunler(siparis)) _bekleyen.Remove(u); }

    static List<Urun> Urunler(Order siparis) => siparis.CartOrdered.Items()
        .Select(k => Array.IndexOf(SATIS.KIMLIK, k.Product.definition.id)).Where(i => i >= 0).Select(i => (Urun)i).ToList();

    static void Yaz(string s) { if (REKLAM.TestModu) Debug.Log("MAGAZA " + s); }
}
