using UnityEngine;

// Zeminin kaç karesi alındı. 3x3 bedava gelir; kareler tek tek, hep aynı sırayla eklenir ve 5x5'te biter.
// Anahtar metni ve SIRA yayına çıktıktan sonra DEĞİŞMEZ (oyuncunun aldığı toprak kaybolur ya da yer değiştirir).
public static class KYTZemin
{
    const string EK_KARE = "land tiles";
    public const int YARIM = 2; // kareler -2..2 arasında
    const int ILK = 9;

    // Önce sağ sütun, sonra ön sıra (4x4 biter), sonra sol sütun, sonra arka sıra (5x5 biter; kule yine ortada kalır)
    static readonly Vector2Int[] SIRA =
    {
        new Vector2Int(2, 1), new Vector2Int(2, 0), new Vector2Int(2, -1),
        new Vector2Int(-1, -2), new Vector2Int(0, -2), new Vector2Int(1, -2), new Vector2Int(2, -2),
        new Vector2Int(-2, 1), new Vector2Int(-2, 0), new Vector2Int(-2, -1), new Vector2Int(-2, -2),
        new Vector2Int(-2, 2), new Vector2Int(-1, 2), new Vector2Int(0, 2), new Vector2Int(1, 2), new Vector2Int(2, 2)
    };
    // İlk ikisi coin, sonrası elmas
    const int COINLE = 2;
    static readonly int[] FIYAT = { 250, 500, 5, 7, 10, 14, 18, 25, 35, 45, 60, 80, 105, 140, 190, 250 };

    public static event System.Action Degisti;

    static int Ek => Mathf.Clamp(PlayerPrefs.GetInt(EK_KARE, 0), 0, SIRA.Length);
    public static int Kare => ILK + Ek;
    public static int EnCok => ILK + SIRA.Length;
    public static bool Bitti => Ek >= SIRA.Length;
    public static int Fiyat => Bitti ? 0 : FIYAT[Ek];
    public static bool ElmasIster => Ek >= COINLE;
    public static bool Yeter => !Bitti && (ElmasIster ? KYTElmas.Toplam : KYTCoin.Toplam) >= Fiyat;

    // Karenin alınma sırası: 0 = baştan var
    static int No(int x, int z)
    {
        if (Mathf.Abs(x) <= 1 && Mathf.Abs(z) <= 1) return 0;
        int i = System.Array.IndexOf(SIRA, new Vector2Int(x, z));
        return i < 0 ? int.MaxValue : i + 1;
    }
    public static bool Var(int x, int z) => No(x, z) <= Ek;
    public static bool Siradaki(int x, int z) => No(x, z) == Ek + 1;

    // Kulenin merkezinden zeminin en uzak köşesine
    public static float Yaricap()
    {
        float enCok = 0;
        for (int x = -YARIM; x <= YARIM; x++)
            for (int z = -YARIM; z <= YARIM; z++)
                if (Var(x, z)) enCok = Mathf.Max(enCok, new Vector2(Mathf.Abs(x) + 0.5f, Mathf.Abs(z) + 0.5f).magnitude);
        return enCok;
    }

    public static bool SatinAl()
    {
        if (Bitti || !(ElmasIster ? KYTElmas.Harca(Fiyat) : KYTCoin.Harca(Fiyat))) return false;
        PlayerPrefs.SetInt(EK_KARE, Ek + 1);
        PlayerPrefs.Save();
        Degisti?.Invoke();
        return true;
    }
}
