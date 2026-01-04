using UnityEngine;
using UnityEngine.SceneManagement;

public class CameraFollow : MonoBehaviour
{
    public Transform target;      // Player's transform
    public Vector3 offset;        // Offset from the player

    void Awake()
    {
        // Subscribe to scene load event
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDestroy()
    {
        // Unsubscribe when destroyed
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        // Try to get the player once all Awake calls have finished
        FindPlayer();
    }

    // Called after a scene loads
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Player is destroyed and recreated, so re-find it
        FindPlayer();

        // Snap camera to player instantly
        if (target != null)
            transform.position = target.position + offset;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Follow player
        transform.position = target.position + offset;
    }

    private void FindPlayer()
    {
        if (target != null) return;

        GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
        if (playerGO != null)
            target = playerGO.transform;
        else
            Debug.LogWarning("CameraFollow: No Player found in scene!");
    }
}
