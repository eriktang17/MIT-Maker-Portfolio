using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    public GameObject hitboxVisualPrefab;
    private GameObject activeVisual;

    // ADDED: slash animation prefab + instance
    [Header("Slash Visual")]
    public GameObject slashPrefab;      // prefab with SpriteRenderer + Animator
    public float xScale = -1f;
    public float yScale = 1f;
    private GameObject activeSlash;     // currently spawned slash

    [Header("Attack")]
    public int damage = 1;
    public float cooldown = 0.25f;
    public float activeTime = 0.08f;
    public LayerMask targetMask;
    public float knockbackStrength = 6f;

    [Header("Side Attack")]
    public Vector2 sideHitboxSize = new Vector2(1.0f, 0.6f);
    public Vector2 sideHitboxOffset = new Vector2(0.6f, 0.0f); // forward

    [Header("Up Attack")]
    public Vector2 upHitboxSize = new Vector2(0.8f, 1.0f);
    public float upOffsetY = 0.7f;

    [Header("Down Attack")]
    public Vector2 downHitboxSize = new Vector2(0.8f, 1.0f);
    public float downOffsetY = -0.7f;

    public bool showHitbox = false;

    // runtime
    private float lastAttackTime = -999f;
    private bool isActive;
    private float activeUntil;

    // input
    private InputAction moveAction;          // read Move each frame
    private Vector2 moveSnapshot;            // last read Move value
    private int lastHorizontalDir = 1;       // -1 left, +1 right

    // current attack frame data
    private Vector2 currentCenter;
    private Vector2 currentSize;
    private Vector2 currentDir;              // normalized: up or left/right

    private HashSet<Collider2D> hitThisSwing = new();
    private PlayerMovement movement;

    private InputAction attackAction;


    void Awake()
    {
        var pi = GetComponent<PlayerInput>();
        moveAction = pi.actions["Move"]; // make sure it's named exactly "Move"
        movement = GetComponent<PlayerMovement>();
        attackAction = GetComponent<PlayerInput>().actions["Attack"];
    }

    // New Input System (Send Messages): called when Attack is pressed/released
    public void OnAttack(InputValue v)
    {
        TryStartAttack();
    }


    void TryStartAttack()
    {
        if (Time.time < lastAttackTime + cooldown) return;
        if (!attackAction.WasPressedThisFrame()) return;

        lastAttackTime = Time.time;
        isActive = true;
        activeUntil = Time.time + activeTime;
        hitThisSwing.Clear();

        moveSnapshot = moveAction.ReadValue<Vector2>();

        lastHorizontalDir = movement.facing;

        bool up = moveSnapshot.y > 0.5f;
        bool down = moveSnapshot.y < -0.5f;

        // 3) Decide attack direction
        if (up)
        {
            currentDir = Vector2.up;
            currentSize = upHitboxSize;
            currentCenter = (Vector2)transform.position + new Vector2(0f, upOffsetY);
        }
        else if (!movement.isGrounded() && down)
        {
            currentDir = Vector2.down;
            currentSize = downHitboxSize;
            currentCenter = (Vector2)transform.position + new Vector2(0f, downOffsetY);
        }
        else
        {
            currentDir = new Vector2(lastHorizontalDir, 0f);
            currentSize = sideHitboxSize;

            currentCenter = (Vector2)transform.position +
                            new Vector2(sideHitboxOffset.x * currentDir.x, sideHitboxOffset.y);
        }

        // Debug visual (original)
        if (hitboxVisualPrefab != null && showHitbox)
        {
            if (activeVisual) Destroy(activeVisual);
            activeVisual = Instantiate(hitboxVisualPrefab, currentCenter, Quaternion.identity, transform);
            activeVisual.SetActive(true);
            activeVisual.transform.localScale = new Vector3(currentSize.x, currentSize.y, 1f);
        }

        // Slash animation visual
        if (slashPrefab != null)
        {
            if (activeSlash) Destroy(activeSlash);
            activeSlash = Instantiate(slashPrefab, currentCenter, Quaternion.identity);
            ActiveSlashUpdate(true);
            activeSlash.SetActive(true);

            var anim = activeSlash.GetComponent<Animator>();
            anim.ResetTrigger("Play");
            anim.SetTrigger("Play");
        }
    }

    private void ActiveSlashUpdate(bool initial) {
        activeSlash.transform.position = currentCenter;
        if (!initial) return;
        if (currentDir == Vector2.up) {
            activeSlash.transform.localScale = new Vector3(movement.facing*xScale*currentSize.y, yScale*currentSize.x, 1f);
            activeSlash.transform.eulerAngles = new Vector3(0f, 0f, lastHorizontalDir * 90f);
        }
        else if (currentDir == Vector2.down) {
            activeSlash.transform.localScale = new Vector3(movement.facing*xScale*currentSize.y, yScale*currentSize.x, 1f);
            activeSlash.transform.eulerAngles = new Vector3(0f, 0f, -lastHorizontalDir * 90f);
        }
        else {
            activeSlash.transform.localScale = new Vector3(movement.facing*xScale*currentSize.x, yScale*currentSize.y, 1f);
            activeSlash.transform.eulerAngles = new Vector3(0f, 0f, 0f);
        }
    }

    void FixedUpdate()
    {
        if (!isActive) return;

        // Recompute center each physics step so it follows player
        if (currentDir == Vector2.up)
        {
            currentCenter = (Vector2)transform.position + new Vector2(0f, upOffsetY);
        }
        else if (currentDir == Vector2.down)
        {
            currentCenter = (Vector2)transform.position + new Vector2(0f, downOffsetY);
        }
        else
        {
            currentCenter = (Vector2)transform.position +
                            new Vector2(sideHitboxOffset.x * currentDir.x, sideHitboxOffset.y);
        }

        if (activeVisual != null)
        {
            activeVisual.transform.position = currentCenter;
            activeVisual.transform.localScale = new Vector3(currentSize.x, currentSize.y, 1f);
        }

        // ADDED: keep slash following the hitbox center
        if (activeSlash != null)
        {
            ActiveSlashUpdate(false);
        }

        // Damage query (axis-aligned box is fine for up/side)
        var hits = Physics2D.OverlapBoxAll(currentCenter, currentSize, 0f, targetMask);
        foreach (var h in hits)
        {
            if (hitThisSwing.Contains(h)) continue;

            // Example: call your IDamageable if/when you wire it in:
            var dmg = h.GetComponent<IDamageable>();
            if (dmg != null)
            {
                dmg.TakeDamage(damage, currentDir, knockbackStrength, (Vector2)transform.position);
                hitThisSwing.Add(h);
            }
            if (currentDir == Vector2.down) {
                movement.pogo();
            }
            
        }

        // End of active frames
        if (Time.time >= activeUntil)
        {
            isActive = false;
            if (activeVisual != null)
            {
                Destroy(activeVisual);
                activeVisual = null;
            }

            // ADDED: clean up slash when attack ends
            if (activeSlash != null)
            {
                Destroy(activeSlash);
                activeSlash = null;
            }
        }
    }
}