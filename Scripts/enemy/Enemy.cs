using UnityEngine;
using System;

public class Enemy : MonoBehaviour, IDamageable
{
    [Header("Health")]
    public int maxHP = 3;
    private int currentHP;

    [Header("Knockback")]
    public float knockbackDuration = 0.30f;
    public float knockbackDrag = 0.0f;        // optional drag during knockback
    public MonoBehaviour[] movementScripts;   // drag movement/AI scripts here
    public bool knockbackEnabled = true;

    [Header("On Death")]
    public int healOnDeath = 1;

    private PlayerHealth playerHealth;

    private bool isKnocked;
    private float knockTimer;

    private Rigidbody2D rb;
    private float originalDrag;

    public event Action OnDied;

    void Awake()
    {
        currentHP = maxHP;
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
            originalDrag = rb.linearDamping;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerHealth = player.GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (isKnocked)
        {
            knockTimer -= Time.deltaTime;
            if (knockTimer <= 0f)
                EndKnockback();
        }
    }

    // Required by IDamageable
    public void TakeDamage(int amount, Vector2 hitDirection, float knockbackStrength, Vector2 sourcePos)
    {
        currentHP -= amount;
        Debug.Log($"{name} took {amount} damage! HP = {currentHP}");

        // Apply knockback
        if (knockbackEnabled)
            ApplyKnockback(hitDirection, knockbackStrength);

        if (currentHP <= 0)
            Die();
    }

    // ----------------------------
    // KNOCKBACK LOGIC
    // ----------------------------
    private void ApplyKnockback(Vector2 dir, float knockbackStrength)
    {
        if (rb == null) return;
        if (dir.sqrMagnitude < 0.01f) return;

        isKnocked = true;
        knockTimer = knockbackDuration;

        // Disable movement scripts
        foreach (var script in movementScripts)
        {
            if (script != null)
                script.enabled = false;
        }

        // Optional: modify drag to reduce sliding
        rb.linearDamping = knockbackDrag;

        // Reset velocity so knockback is clean
        Vector2 vel = Vector2.zero;

        // Apply knockback force
        if (dir == Vector2.up) {
            vel.y = knockbackStrength;
        }
        else if (dir == Vector2.down) {
            vel.y = -knockbackStrength;
        }
        else {
            vel.x = dir.x * knockbackStrength;
            vel.y = 0.5f * knockbackStrength;
        }

        rb.linearVelocity = vel;
    }

    private void EndKnockback()
    {
        isKnocked = false;

        // Restore original drag
        if (rb != null)
            rb.linearDamping = originalDrag;

        // Re-enable movement scripts
        foreach (var script in movementScripts)
        {
            if (script != null)
                script.enabled = true;
        }
    }

    // ----------------------------
    // DIE
    // ----------------------------
    void Die()
    {
        if (playerHealth != null && healOnDeath > 0)
        {
            playerHealth.Heal(healOnDeath);
        }

        OnDied?.Invoke();
        Destroy(gameObject);
    }
}
