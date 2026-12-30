using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public enum SIRALAMA_TURU { Yukseklik, Blok }
public enum GONDERIM { Tamam, Reddedildi, Ulasilamadi }

public class SIRALAMA_SATIRI
{
    public string id, ad, ulke;
    public int puan;
    public bool ben, gizli; // gizli: adı yasaklandı, "PLAYER" görünür
}

public class SIRALAMA_SONUCU
{
    public List<SIRALAMA_SATIRI> satirlar = new List<SIRALAMA_SATIRI>();
    public long benimSiram; // 0: bu dönemde skorum yok
}

// Sıralamanın sunucusu: Google Firebase (Authentication isimsiz giriş + Firestore), doğrudan internet adresinden.
// Firebase'in Unity paketi bilerek yok: 71 MB, reklam paketiyle aynı yardımcıyı farklı sürümde istiyor ve
// kendi istatistik toplayıcısını getiriyor.
// {kök}/{dönem}/oyuncular/{kimlik} → { ad, ulke, yukseklik, blok, guncelleme } · sınırlar: Firebase/firestore.rules
public static class FIREBASE
{
    // Resources/siralama_ayar.json: depoya girmez (.gitignore). Yoksa sıralama hiç görünmez.
    [Serializable] class Ayar { public string proje, anahtar, kimlikAdresi, tokenAdresi, veriAdresi; }

    // Editörde ve deneme sürümünde oynanan oyunlar gerçek tabloya karışmaz
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    const string KOK = "siralama_test", SIKAYET = "sikayetler_test";
#else
    const string KOK = "siralama", SIKAYET = "sikayetler";
#endif
    const int SURE = 10; // sn
    const float YASAKLI_TAZELIK = 600;

    static Ayar _ayar;
    static bool _okundu;
    static string _token, _kimlik;
    static float _tokenBiter, _yasakliOkundu = -YASAKLI_TAZELIK;
    static Task<bool> _giris;
    static readonly HashSet<string> _yasakli = new HashSet<string>();

    static Ayar A
    {
        get
        {
            if (_okundu) return _ayar;
            _okundu = true;
            TextAsset dosya = Resources.Load<TextAsset>("siralama_ayar");
            _ayar = dosya ? JsonUtility.FromJson<Ayar>(dosya.text) : null;
            if (_ayar == null || string.IsNullOrEmpty(_ayar.proje)) return _ayar = null;
            if (string.IsNullOrEmpty(_ayar.kimlikAdresi)) _ayar.kimlikAdresi = "https://identitytoolkit.googleapis.com/v1/";
            if (string.IsNullOrEmpty(_ayar.tokenAdresi)) _ayar.tokenAdresi = "https://securetoken.googleapis.com/v1/";
            if (string.IsNullOrEmpty(_ayar.veriAdresi)) _ayar.veriAdresi = "https://firestore.googleapis.com/v1/";
            return _ayar;
        }
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Sifirla()
    {
        _okundu = false; _ayar = null; _token = _kimlik = null; _giris = null; _yasakli.Clear(); _yasakliOkundu = -YASAKLI_TAZELIK;
    }

    public static bool Var => A != null;
    static string Belgeler => "projects/" + A.proje + "/databases/(default)/documents";

    // GİRİŞ: oyuncu hesap açmaz; telefona bir kez isimsiz kimlik verilir, sonra hep aynı kimlikle gelinir
    static Task<bool> Gir()
    {
        if (_token != null && Time.realtimeSinceStartup < _tokenBiter) return Task.FromResult(true);
        if (_giris != null && !_giris.IsCompleted) return _giris;
        return _giris = GirIc();
    }

    [Serializable] class Kimlik { public string idToken, localId, refreshToken, expiresIn; }
    [Serializable] class Token { public string id_token, user_id, refresh_token, expires_in; }

    static async Task<bool> GirIc()
    {
        string oturum = KYTSiralama.Oturum;
        if (oturum != "")
        {
            var form = new WWWForm();
            form.AddField("grant_type", "refresh_token");
            form.AddField("refresh_token", oturum);
            Cevap y = await Gonder(UnityWebRequest.Post(A.tokenAdresi + "token?key=" + A.anahtar, form), null);
            if (y.kod == 200)
            {
                Token t = JsonUtility.FromJson<Token>(y.metin);
                Girildi(t.id_token, t.user_id, t.refresh_token, t.expires_in);
                return true;
            }
            // Yalnız sunucu "bu kimlik yok" derse yenisi alınır; internet hatasında eski kimlik durur
            if (y.kod != 400 || !(y.metin.Contains("USER_NOT_FOUND") || y.metin.Contains("INVALID_REFRESH_TOKEN") || y.metin.Contains("TOKEN_EXPIRED"))) return false;
            KYTSiralama.HepsiYenidenGitsin();
        }
        Cevap c = await Post(A.kimlikAdresi + "accounts:signUp?key=" + A.anahtar, "{\"returnSecureToken\":true}", null);
        if (c.kod != 200) return false;
        Kimlik k = JsonUtility.FromJson<Kimlik>(c.metin);
        Girildi(k.idToken, k.localId, k.refreshToken, k.expiresIn);
        return true;
    }

    static void Girildi(string token, string kimlik, string oturum, string sure)
    {
        _token = token;
        _kimlik = kimlik;
        int.TryParse(sure, out int sn);
        _tokenBiter = Time.realtimeSinceStartup + Mathf.Max(60, sn - 120);
        if (KYTSiralama.Oturum != oturum) KYTSiralama.Oturum = oturum;
    }

    // YAZMA. ad, ulke ve dönem yalnız harf, rakam, boşluk ve # içerir: JSON'da kaçış gerekmez
    public static async Task<GONDERIM> SkorGonder(DONEM_SKORU s, string ad, string ulke)
    {
        if (!Var || !await Gir()) return GONDERIM.Ulasilamadi;
        string alanlar = Alan("ad", ad) + "," + Alan("ulke", ulke) + ",\"yukseklik\":{\"integerValue\":\"" + s.yukseklik + "\"},\"blok\":{\"integerValue\":\"" + s.blok + "\"}";
        return await Yaz(KOK + "/" + s.donem + "/oyuncular/" + _kimlik, alanlar, "guncelleme");
    }

    public static async Task<bool> SikayetEt(SIRALAMA_SATIRI satir, string donem)
    {
        if (KYTSiralama.SikayetEdildi(satir.id, satir.ad)) return true;
        if (!Var || !await Gir()) return false;
        string alanlar = string.Join(",", Alan("hedef", satir.id), Alan("ad", satir.ad), Alan("sikayetci", _kimlik), Alan("donem", donem), Alan("durum", "bekliyor"));
        if (await Yaz(SIKAYET + "/" + satir.id + "_" + _kimlik, alanlar, "tarih") != GONDERIM.Tamam) return false;
        KYTSiralama.SikayetYaz(satir.id, satir.ad);
        return true;
    }

    static string Alan(string ad, string deger) => "\"" + ad + "\":{\"stringValue\":\"" + deger + "\"}";

    static async Task<GONDERIM> Yaz(string yol, string alanlar, string zamanAlani)
    {
        string govde = "{\"writes\":[{\"update\":{\"name\":\"" + Belgeler + "/" + yol + "\",\"fields\":{" + alanlar +
            "}},\"updateTransforms\":[{\"fieldPath\":\"" + zamanAlani + "\",\"setToServerValue\":\"REQUEST_TIME\"}]}]}";
        Cevap c = await Post(A.veriAdresi + Belgeler + ":commit", govde, _token);
        if (c.kod == 200) return GONDERIM.Tamam;
        Not("yazılamadı " + yol + " " + c.kod + " " + c.metin);
        return c.kod == 403 ? GONDERIM.Reddedildi : GONDERIM.Ulasilamadi;
    }

    // OKUMA
    [Serializable] class Deger { public string stringValue, integerValue; public Dizi arrayValue; }
    [Serializable] class Dizi { public Oge[] values; }
    [Serializable] class Oge { public string stringValue; }
    [Serializable] class Alanlar { public Deger ad, ulke, yukseklik, blok, adlar, kimlikler, adet; }
    [Serializable] class Belge { public string name; public Alanlar fields; }
    [Serializable] class Sayim { public Alanlar aggregateFields; }
    [Serializable] class SatirCevabi { public Belge document; public Sayim result; }
    [Serializable] class Liste { public SatirCevabi[] l; }

    // ulke null: dünya. Ulaşılamazsa null döner.
    public static async Task<SIRALAMA_SONUCU> Getir(string donem, SIRALAMA_TURU tur, string ulke, int adet, int benimPuanim)
    {
        if (!Var || !await Gir()) return null;
        await YasaklilariOku();
        string alan = tur == SIRALAMA_TURU.Yukseklik ? "yukseklik" : "blok";
        Cevap c = await Post(A.veriAdresi + Belgeler + "/" + KOK + "/" + donem + ":runQuery", "{\"structuredQuery\":" + Sorgu(alan, ulke, null) + ",\"limit\":" + adet + "}}", _token);
        if (c.kod != 200) { Not("okunamadı " + c.kod + " " + c.metin); return null; }

        var sonuc = new SIRALAMA_SONUCU();
        foreach (var x in Coz(c.metin))
        {
            if (x.document == null || string.IsNullOrEmpty(x.document.name)) continue;
            Alanlar f = x.document.fields;
            string id = x.document.name.Substring(x.document.name.LastIndexOf('/') + 1);
            if (_yasakli.Contains("id:" + id) && id != _kimlik) continue; // hileci: listede hiç görünmez, kendisi fark etmez
            bool gizli = AdYasakli(f.ad.stringValue);
            sonuc.satirlar.Add(new SIRALAMA_SATIRI
            {
                id = id, ad = gizli ? "PLAYER" : f.ad.stringValue, gizli = gizli, ulke = f.ulke.stringValue, ben = id == _kimlik,
                puan = Sayi(tur == SIRALAMA_TURU.Yukseklik ? f.yukseklik : f.blok)
            });
        }

        int yerim = sonuc.satirlar.FindIndex(x => x.ben);
        if (yerim >= 0) sonuc.benimSiram = yerim + 1;
        else if (benimPuanim > 0)
        {
            // Benden yüksek kaç kişi var: sunucu sayar, satırlar inmez
            c = await Post(A.veriAdresi + Belgeler + "/" + KOK + "/" + donem + ":runAggregationQuery",
                "{\"structuredAggregationQuery\":{\"structuredQuery\":" + Sorgu(alan, ulke, benimPuanim) + "},\"aggregations\":[{\"alias\":\"adet\",\"count\":{}}]}}", _token);
            if (c.kod == 200)
                foreach (var x in Coz(c.metin))
                    if (x.result != null && x.result.aggregateFields != null && x.result.aggregateFields.adet != null) sonuc.benimSiram = Sayi(x.result.aggregateFields.adet) + 1;
        }
        return sonuc;
    }

    // Kapanış süslü parantezi eksik döner: çağıran sınır (limit) ekleyebilsin
    static string Sorgu(string alan, string ulke, int? ustunde)
    {
        var sartlar = new List<string>();
        if (ulke != null) sartlar.Add("{\"fieldFilter\":{\"field\":{\"fieldPath\":\"ulke\"},\"op\":\"EQUAL\",\"value\":{\"stringValue\":\"" + ulke + "\"}}}");
        if (ustunde != null) sartlar.Add("{\"fieldFilter\":{\"field\":{\"fieldPath\":\"" + alan + "\"},\"op\":\"GREATER_THAN\",\"value\":{\"integerValue\":\"" + ustunde + "\"}}}");
        string sart = sartlar.Count == 0 ? "" : ",\"where\":{\"compositeFilter\":{\"op\":\"AND\",\"filters\":[" + string.Join(",", sartlar) + "]}}";
        return "{\"from\":[{\"collectionId\":\"oyuncular\"}],\"orderBy\":[{\"field\":{\"fieldPath\":\"" + alan + "\"},\"direction\":\"DESCENDING\"}]" + sart;
    }

    static SatirCevabi[] Coz(string metin) => JsonUtility.FromJson<Liste>("{\"l\":" + metin + "}").l ?? new SatirCevabi[0];
    static int Sayi(Deger d) => d != null && int.TryParse(d.integerValue, NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) ? v : 0;

    public static bool AdYasakli(string ad) => _yasakli.Contains("ad:" + ad);

    // siralama_ayar/yasakli: { adlar: [..], kimlikler: [..] }. Sinan Firebase sayfasından ekler, herkeste gizlenir.
    static async Task YasaklilariOku()
    {
        if (Time.realtimeSinceStartup - _yasakliOkundu < YASAKLI_TAZELIK) return;
        Cevap c = await Gonder(UnityWebRequest.Get(A.veriAdresi + Belgeler + "/siralama_ayar/yasakli"), _token);
        if (c.kod != 200 && c.kod != 404) return;
        _yasakliOkundu = Time.realtimeSinceStartup;
        _yasakli.Clear();
        if (c.kod == 404) return;
        Belge b = JsonUtility.FromJson<Belge>(c.metin);
        Topla("ad:", b.fields?.adlar);
        Topla("id:", b.fields?.kimlikler);
    }
    static void Topla(string on, Deger d)
    {
        if (d?.arrayValue?.values == null) return;
        foreach (var o in d.arrayValue.values) _yasakli.Add(on + o.stringValue);
    }

    // İNTERNET
    struct Cevap { public long kod; public string metin; }

    static Task<Cevap> Post(string adres, string json, string token)
    {
        var istek = new UnityWebRequest(adres, "POST") { uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(json)), downloadHandler = new DownloadHandlerBuffer() };
        istek.SetRequestHeader("Content-Type", "application/json");
        return Gonder(istek, token);
    }

    static Task<Cevap> Gonder(UnityWebRequest istek, string token)
    {
        if (token != null) istek.SetRequestHeader("Authorization", "Bearer " + token);
        istek.timeout = SURE;
        var bitti = new TaskCompletionSource<Cevap>();
        istek.SendWebRequest().completed += _ =>
        {
            var c = new Cevap { kod = istek.responseCode, metin = istek.downloadHandler?.text ?? "" };
            istek.Dispose();
            bitti.SetResult(c);
        };
        return bitti.Task;
    }

    static void Not(string s) { if (Debug.isDebugBuild) Debug.Log("SIRALAMA " + s); }
}
