using UnityEngine;


public static class SessionInit
{
    // Runs once per app launch, before any scene loads
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        PlayerPrefs.DeleteAll();   // or DeleteKey(...) if you only want some keys
        PlayerPrefs.Save();
        Debug.Log("[SessionInit] PlayerPrefs cleared once at app start.");
    }
}
