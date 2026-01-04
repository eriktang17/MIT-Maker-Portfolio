using UnityEngine;

public class RoomTransition : MonoBehaviour
{
    public string nextSceneName;
    public Vector2 spawnPosition; // where player appears in next room
    private GameManager gameManager;

    void Awake()
    {
        gameManager = GameManager.Instance;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Player"))
        {
            gameManager.UpdatePlayerPosition(spawnPosition);
            gameManager.LoadScene(nextSceneName);
        }
    }
}
