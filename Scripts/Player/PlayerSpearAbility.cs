using UnityEngine;
using UnityEngine.InputSystem;   // new Input System

public class PlayerSpearAbility : MonoBehaviour
{
    [Header("Spear Setup")]
    [Tooltip("Prefab with SpearProjectile + Rigidbody2D + BoxCollider2D (isTrigger).")]
    public GameObject spearPrefab;

    [Header("Spawn Offset")]
    public Vector2 spawnOffset = new Vector2(0.7f, 0f); 

    private PlayerMovement movement;


    private GameManager gameManager;

    void Awake() {
        gameManager = GameManager.Instance;
        movement = GetComponent<PlayerMovement>();
    }

    public void TryShootSpear()
    {
        if (!gameManager.hasSpear) return;
        if (spearPrefab == null) return;

        // Decide left/right based on player facing (assuming you flip via localScale.x)
        int dir = movement.facing;

        Vector2 finalOffset = new Vector2(spawnOffset.x * dir, spawnOffset.y);

        Vector2 spawnPos = (Vector2)transform.position + finalOffset;

        // Spawn spear
        GameObject spearObj = Instantiate(
            spearPrefab,
            spawnPos,
            Quaternion.identity
        );

        // Tell spear which way to travel (uses SetDirection from your script)
        SpearProjectile spear = spearObj.GetComponent<SpearProjectile>();
        if (spear != null)
        {
            spear.SetDirection(dir);
        }

        // Optional: flip spear sprite visually
        SpriteRenderer sr = spearObj.GetComponentInChildren<SpriteRenderer>();
        if (sr != null)
        {
            // assuming spear sprite faces right by default
            sr.flipX = (dir < 0);
        }
    }
}
