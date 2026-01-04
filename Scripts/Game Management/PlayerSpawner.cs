using UnityEngine;using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab;

    private GameManager gameManager;

    void Awake()
    {
        gameManager = GameManager.Instance;

        // If there's no player in the scene, spawn one
        if (GameObject.FindGameObjectWithTag("Player") == null)
        {
            Instantiate(playerPrefab, gameManager.playerPosition, Quaternion.identity);
        }
    }
}
