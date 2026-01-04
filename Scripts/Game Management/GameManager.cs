using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // Live game data
    public int playerHealth;
    public Vector2 playerPosition;
    public string currentSceneName;
    

    //save game data
    public string saveSceneName;
    public Vector2 lastSavePosition;
    public bool mossKnightDefeated;
    public bool hasSpear;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // --------- CONVERT BETWEEN GameManager FIELDS AND SaveData ---------

    private SaveData ToSaveData()
    {
        return new SaveData 
        {
            lastSavePosition = this.lastSavePosition,
            saveSceneName = this.saveSceneName,
            mossKnightDefeated = this.mossKnightDefeated,
            hasSpear = this.hasSpear
        };
    }

    public bool ResumeGame()
    {
        if (SaveSystem.TryLoad(out SaveData data))
        {
            lastSavePosition = data.lastSavePosition;
            saveSceneName = data.saveSceneName;
            mossKnightDefeated = data.mossKnightDefeated;
            hasSpear = data.hasSpear;


            playerPosition = lastSavePosition;
            currentSceneName = saveSceneName;
            LoadScene(currentSceneName);
            return true;
        }
        return false;
    }

    public void NewGame() {
        lastSavePosition = playerPosition;
        mossKnightDefeated = false;
        saveSceneName = "StartRoom";
        hasSpear = false;
        
        playerHealth = 5;
        playerPosition = new Vector2(0f, 0f);
        currentSceneName = saveSceneName;
        SaveToDisk();
        LoadScene(currentSceneName);
    }

    private void SaveToDisk()
    {
        SaveData data = ToSaveData();
        SaveSystem.Save(data);
    }

    // --------- METHODS OTHER SCRIPTS CALL ---------

    public void UpdatePlayerHealth(int current)
    {
        playerHealth = current;
    }

    public void UpdatePlayerPosition(Vector2 pos)
    {
        playerPosition = pos;
    }

    public void LoadScene(string nextSceneName) {
        currentSceneName = nextSceneName;
        SceneManager.LoadScene(nextSceneName);
    }

    public void ActivateCampfire(Vector2 campfirePosition) {
        saveSceneName = currentSceneName;
        lastSavePosition = campfirePosition;
        SaveToDisk();
    }

    public void MossKnightDefeated() {
        mossKnightDefeated = true;
        SaveToDisk();
    }

    public void ObtainedSpear() {
        hasSpear = true;
        SaveToDisk();
    }
}
