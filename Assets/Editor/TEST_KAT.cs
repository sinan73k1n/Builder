using UnityEditor;
using UnityEditor.SceneManagement;

// Editör menüsü (tablette aynı iş: TEST_PANELI). Oyunu doğrudan yüksek kattan başlatır ki yukarıdaki bölgeler denenebilsin.
// Seçim Unity kapanana kadar geçerli; "normal" seçilince oyun yine en alttan başlar.
public static class TEST_KAT
{
    [MenuItem("Builder/Test/Start at height 47 (asteroid belt)")] static void Asteroit() { Basla(47); }
    [MenuItem("Builder/Test/Start at height 62 (red planet)")] static void Kizil() { Basla(62); }
    [MenuItem("Builder/Test/Start at height 77 (alien space)")] static void Uzayli() { Basla(77); }
    [MenuItem("Builder/Test/Start at height 97 (black hole)")] static void KaraDelik() { Basla(97); }
    [MenuItem("Builder/Test/Start normal")] static void Normal() { Basla(0); }

    static void Basla(int kat)
    {
        TEST_PANELI.Kat = kat;
        if (EditorApplication.isPlaying)
        {
            UnityEngine.Time.timeScale = 1;
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameFree");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.OpenScene("Assets/_SCENES/GameFree.unity");
        EditorApplication.isPlaying = true;
    }
}
