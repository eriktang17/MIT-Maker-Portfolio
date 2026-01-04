using UnityEngine;

public class InteractRoomTransition : MonoBehaviour
{
    public string nextSceneName;
    public Vector2 spawnPosition; // where player appears in next room

    private GameManager gameManager;
    private bool playerInRange = false;

    void Awake()
    {
        gameManager = GameManager.Instance;
    }

    private void OnEnable()
    {
        PlayerMovement.OnInteractPressed += OnInteractPressed;
    }

    private void OnDisable()
    {
        PlayerMovement.OnInteractPressed -= OnInteractPressed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    private void OnInteractPressed()
    {
        if (!playerInRange) return;
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogWarning("RoomTransition: nextSceneName not set on " + gameObject.name);
            return;
        }

        gameManager.UpdatePlayerPosition(spawnPosition);
        gameManager.LoadScene(nextSceneName);
    }
}
