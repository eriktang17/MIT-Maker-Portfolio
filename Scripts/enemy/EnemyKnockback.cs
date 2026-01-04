using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyKnockback : MonoBehaviour
{
    [Header("Knockback Settings")]
    public float knockbackForce = 8f;
    public float knockbackDuration = 0.15f;

    [Header("Movement Scripts To Disable During Knockback")]
    public MonoBehaviour[] movementScripts;

    private Rigidbody2D rb;
    private bool isKnockedBack;
    private float knockbackTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!isKnockedBack) return;

        knockbackTimer -= Time.deltaTime;
        if (knockbackTimer <= 0f)
        {
            EndKnockback();
        }
    }

    /// <summary>
    /// Knock the enemy away from the given source position (e.g. player).
    /// </summary>
    public void ApplyKnockbackFrom(Vector2 sourcePosition)
    {
        Vector2 dir = ((Vector2)transform.position - sourcePosition).normalized;
        StartKnockback(dir);
    }

    /// <summary>
    /// Knock the enemy in a given direction (normalized automatically).
    /// </summary>
    public void ApplyKnockbackDirection(Vector2 direction)
    {
        if (direction.sqrMagnitude < 0.0001f) return;
        StartKnockback(direction.normalized);
    }

    private void StartKnockback(Vector2 direction)
    {
        isKnockedBack = true;
        knockbackTimer = knockbackDuration;

        // turn off normal movement / AI
        for (int i = 0; i < movementScripts.Length; i++)
        {
            if (movementScripts[i] != null)
                movementScripts[i].enabled = false;
        }

        // reset velocity so knockback is consistent
        rb.linearVelocity = Vector2.zero;

        // Apply impulse knockback
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);
    }

    private void EndKnockback()
    {
        isKnockedBack = false;

        // optional: stop horizontal sliding after knockback
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        // turn movement / AI back on
        for (int i = 0; i < movementScripts.Length; i++)
        {
            if (movementScripts[i] != null)
                movementScripts[i].enabled = true;
        }
    }

    public bool IsKnockedBack()
    {
        return isKnockedBack;
    }
}
