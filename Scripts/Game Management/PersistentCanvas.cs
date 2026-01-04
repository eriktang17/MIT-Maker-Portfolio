using UnityEngine;

public class PersistentCanvas : MonoBehaviour
{
    public static PersistentCanvas Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // If another persistent canvas already exists, destroy this duplicate
            Destroy(gameObject);
            return;
        }

        // Make this the single persistent instance
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
