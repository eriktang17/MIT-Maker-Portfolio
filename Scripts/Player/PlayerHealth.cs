using UnityEngine;
using System;

public class PlayerHealth : MonoBehaviour
{
    public int maxHP = 5;
    public int currentHP = 5;
    public float invulnTime = 1f;
    public float inputFreezeTime = 0.5f;
    private float invulnTimer = 0f;

    [Header("UI Effects")]
    [SerializeField] private DamageVignetteUI damageVignette;

    public event Action OnHealthChanged;
    private PlayerMovement movement;
    public bool inputFrozen = false;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();

        // Auto-find the vignette in the scene if not wired in Inspector
        if (damageVignette == null)
        {
            damageVignette = FindObjectOfType<DamageVignetteUI>();
            if (damageVignette == null)
                Debug.LogWarning("PlayerHealth: No DamageVignetteUI found in scene.");
        }

        if (GameManager.Instance != null)
        {
            OnHealthChanged += () =>
                GameManager.Instance.UpdatePlayerHealth(currentHP);
        }

        currentHP = GameManager.Instance.playerHealth;

        // Notify any listeners of initial HP
        OnHealthChanged?.Invoke();
    }

    void Update()
    {
        if (invulnTimer > 0f)
            invulnTimer -= Time.deltaTime;

        // Unfreeze input after part of the invuln period
        if (invulnTimer < invulnTime - inputFreezeTime)
            inputFrozen = false;
    }

    public void TriggerDamageVignette()
    {
        if (damageVignette != null)
        {
            damageVignette.Flash();
        }
        else
        {
            Debug.LogWarning("PlayerHealth: Tried to trigger vignette but DamageVignetteUI is null.");
        }
    }

    public void Heal(int amount)
    {
        currentHP = Mathf.Min(currentHP + amount, maxHP);
        OnHealthChanged?.Invoke();
        Debug.Log($"Player healed {amount}. HP = {currentHP}");
    }

    public void Damage(int amount, float knockback, Vector2 center)
    {
        if (invulnTimer > 0f) return; // i-frames

        currentHP = Mathf.Max(0, currentHP - amount);
        invulnTimer = invulnTime;
        OnHealthChanged?.Invoke();

        movement.knockback(knockback, center);
        inputFrozen = true;

        if (currentHP <= 0)
        {
            Die();
        }

        Debug.Log("new hp: " + currentHP);

        TriggerDamageVignette();
    }

    private void Die()
    {
        Debug.Log("Player died!");
        // disable controls, play animation, respawn, etc.
    }
}
