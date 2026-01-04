using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class EnemyHitbox : MonoBehaviour
{
    [Min(1)] public int damage = 1;   // how much damage to deal
    public float knockback = 0f;

    private void Awake()
    {
        // make sure collider is set up properly
        var col = GetComponent<Collider2D>();
        col.isTrigger = true; // important: should be a trigger
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        // check if the thing we touched has a PlayerHealth component
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth != null)
        {
            playerHealth.Damage(damage, knockback, (Vector2)transform.position);
        }
    }
}
