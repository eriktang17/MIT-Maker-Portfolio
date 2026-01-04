using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [Header("References")]
    public GameObject pauseUI;  // drag PausePanel here

    [Header("Settings")]
    public string mainMenuSceneName = "MainMenu";

    private bool isPaused = false;

    void Awake()
    {
        // Ensure UI is hidden at scene start
        if (pauseUI != null)
            pauseUI.SetActive(false);

        // Just in case previous scene left the game paused
        Time.timeScale = 1f;

        isPaused = false;

        // Subscribe to scene load to auto-reset pause states
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Always unpause on scene change
        Time.timeScale = 1f;
        isPaused = false;

        // Hide pause UI if it exists in new scene
        if (pauseUI != null)
            pauseUI.SetActive(false);
    }

    // Called by input or buttons
    public void Toggle()
    {
        if (isPaused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        if (pauseUI != null)
            pauseUI.SetActive(true);

        Time.timeScale = 0f;
        isPaused = true;
    }

    public void Resume()
    {
        if (pauseUI != null)
            pauseUI.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;
    }

    public void ReturnToMenu()
    {
        // Ensure time is resumed
        Time.timeScale = 1f;
        isPaused = false;

        // Hide UI just in case
        if (pauseUI != null)
            pauseUI.SetActive(false);

        SceneManager.LoadScene(mainMenuSceneName);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        isPaused = false;

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
