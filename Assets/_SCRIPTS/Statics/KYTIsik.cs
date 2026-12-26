using UnityEngine;

// Sıra KIMLIK ve FIYAT ile aynı; yeni efekt sona eklenir.
public enum Isik { Altin, Buz, Neon, Tarama, Ates, Gokkusagi, Yildiz }

// Yer gösteren küpün parlama efektleri: yalnız görünüş, oyunu kolaylaştırmaz. Bir kez alınır, hep kalır.
// Anahtar ve kimlik metinleri yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun aldıkları kaybolur).
public static class KYTIsik
{
    const string ALINDI = "glow owned ";
    const string SECILI = "glow chosen";
    static readonly string[] KIMLIK = { "gold", "ice", "neon", "scan", "fire", "rainbow", "stars" };
    // Eksi fiyat = elmas
    static readonly int[] FIYAT = { 0, 150, 400, 900, -15, -25, -40 };
    static readonly string[] ACIKLAMA = { "SOFT GOLDEN PULSE", "COOL BLUE PULSE", "BRIGHT DOUBLE FRAME", "RUNNING LIGHT", "BURNING PIXELS", "FLOWING COLORS", "TWINKLING NIGHT SKY" };

    public static int Adet => KIMLIK.Length;
    public static string Ad(Isik i) => KIMLIK[(int)i].ToUpperInvariant();
    public static string Aciklama(Isik i) => ACIKLAMA[(int)i];
    public static bool ElmasIster(Isik i) => FIYAT[(int)i] < 0;
    public static int Fiyat(Isik i) => Mathf.Abs(FIYAT[(int)i]);
    public static bool Var(Isik i) => i == Isik.Altin || PlayerPrefs.GetInt(ALINDI + KIMLIK[(int)i], 0) == 1;
    public static bool Yeter(Isik i) => (ElmasIster(i) ? KYTElmas.Toplam : KYTCoin.Toplam) >= Fiyat(i);

    public static Isik Secili
    {
        get
        {
            int no = System.Array.IndexOf(KIMLIK, PlayerPrefs.GetString(SECILI, KIMLIK[0]));
            return no > 0 && Var((Isik)no) ? (Isik)no : Isik.Altin;
        }
    }

    public static void Sec(Isik i)
    {
        if (!Var(i)) return;
        PlayerPrefs.SetString(SECILI, KIMLIK[(int)i]);
        PlayerPrefs.Save();
    }

    public static bool SatinAl(Isik i)
    {
        if (Var(i) || !(ElmasIster(i) ? KYTElmas.Harca(Fiyat(i)) : KYTCoin.Harca(Fiyat(i)))) return false;
        PlayerPrefs.SetInt(ALINDI + KIMLIK[(int)i], 1);
        Sec(i);
        return true;
    }

    public static Material Malzeme(Isik i) => Resources.Load<Material>("Materials/Isik/" + KIMLIK[(int)i]);
}
