using UnityEngine;

// Sandıkların sırası = kayıttaki sıra. DEĞİŞMEZ; yeni özellik sona eklenir.
// İlk üçü Esya ile aynı sırada: eşyanın kilidi aynı numaralı sandıktır.
public enum SandikOdul { Bomba, Zaman, Radar, Elmas, Toprak }

// Özellikler baştan kilitli gelir, oyunda belli katlara çıkınca sandıktan çıkar.
// Eski rekor sayılmaz: güncellemeyi alan eski oyuncu da sandıkları kendi açar.
// Anahtar metni yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun açtıkları kilitlenir).
public static class KYTSandik
{
    const string ACILAN = "chests opened";
    static readonly int[] KAT = { 5, 10, 15, 20, 25 };
    public const int ELMAS_HEDIYESI = 5;

    public static event System.Action Degisti;

    static int Acilan => Mathf.Clamp(PlayerPrefs.GetInt(ACILAN, 0), 0, KAT.Length);
    public static bool Bitti => Acilan >= KAT.Length;
    public static int SiradakiKat => Bitti ? int.MaxValue : KAT[Acilan];
    public static bool Acik(SandikOdul o) => (int)o < Acilan;
    public static int Kat(SandikOdul o) => KAT[(int)o];

    public static SandikOdul Ac()
    {
        var odul = (SandikOdul)Acilan;
        PlayerPrefs.SetInt(ACILAN, Acilan + 1);
        PlayerPrefs.Save();
        if (odul == SandikOdul.Elmas) KYTElmas.Ekle(ELMAS_HEDIYESI);
        Degisti?.Invoke();
        return odul;
    }
}
