using UnityEngine;

public class Campfire : MonoBehaviour
{
    
    private Vector2 savePosition;
    private GameManager gameManager;

    void Awake()
    {
        savePosition = transform.position;
        gameManager = GameManager.Instance;
    }

    public void SetSavePoint() {
        Debug.Log("set save point");
        gameManager.ActivateCampfire(savePosition);
    }
}
