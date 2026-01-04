using UnityEngine;

public class MossKnightAI : MonoBehaviour
{
    
    [Header("Behaviour")]
    public float agroDistance = 20f;
    public float swingDistance = 0f;
    public float moveSpeed = 3f;

    [Header("Swing")]
    public Vector2 swingSize = new Vector2(2f, 2f);
    public Vector2 swingOffset = new Vector2(1f, 0f);
    public float telegraphTime = 0.5f;
    public float swingTime = 0.5f;
    public float swingCooldown = 3f;

    [Header("Jump")]
    public float minX = 0f;
    public float maxX = 0f;
    public float jumpSpeed = 10f;
    public float jumpTelegraphTime = 0.5f;
    public float jumpProbability = 0.5f;
    public float playerYThreshold = 2f;

    [Header("Ground Check")]
    public float raycastDistance = 0.2f;
    public LayerMask groundMask;
    public Vector2 groundCheckOffset = new Vector2(0f, -0.05f);
    public float raycastRadius = 0.49f;

    public Gate[] gatesToOpen;

    private Transform swingHitbox;
    private enum State {NotAgro, Idle, FollowPlayer, Swing, Jump};
    private State state = State.NotAgro;

    private Rigidbody2D rb;
    private Transform player;
    
    private float lastSwingTime;
    private GameObject currentSwing;
    private int swingDirection;
    private int facingDirection;
    private float lastJumpTime;

    private bool hasJumped;
    private bool previousHasJumped;
    private float currentJumpSpeed;

    private GameManager gameManager;
    private Enemy enemy;
    private bool agro;

    void Awake()
    {
        //get swing hitbox
        swingHitbox = transform.Find("swingHitbox");
        rb = GetComponent<Rigidbody2D>();

        agro = false;

        gameManager = GameManager.Instance;
        enemy = GetComponent<Enemy>();

        if (enemy != null)
        {
            enemy.OnDied += HandleDeath;
        }
        else
        {
            Debug.LogWarning("MossKnightAI: No Enemy component found on this object.");
        }

        if (gameManager.mossKnightDefeated) {
            Destroy(gameObject);
        }

        //get player
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }
        else
        {
            Debug.LogWarning("MossKnightAI: No GameObject with tag 'Player' found.");
        }

    }

    void OnDestroy()
    {
        // Prevent memory leaks / dangling subscriptions
        if (enemy != null)
        {
            enemy.OnDied -= HandleDeath;
        }
    }

    private void HandleDeath()
    {
        // 🔹 ONLY here do we touch GameManager
        if (GameManager.Instance != null)
        {
            gameManager.MossKnightDefeated();
            // If you have a save method:
            // GameManager.Instance.SaveGame();
        }
        else
        {
            Debug.LogWarning("MossKnightAI: GameManager.Instance is null on death.");
        }

        foreach (Gate g in gatesToOpen)
        {
            if (g != null)
                g.Deactivate();
        }
        
    }

    public void Agro() {
        agro = true;
    }

    public bool isGrounded() {
        Vector2 origin = rb.position + groundCheckOffset;
        RaycastHit2D hit = Physics2D.CircleCast(origin, raycastRadius, Vector2.down, raycastDistance, groundMask);
        return hit.collider != null && Mathf.Abs(rb.linearVelocity.y) < 0.01f;
    }

    void Update()
    {
        switch (state) {

            case State.NotAgro:
                if (agro) {
                    state = State.FollowPlayer;
                    lastSwingTime = -999f;
                    lastJumpTime = -999f;
                }
                break;

            case State.Idle:
                if (Time.time - lastSwingTime > swingCooldown) {
                    state = State.Swing;
                    lastSwingTime = Time.time;
                    facingDirection = transform.position.x - player.position.x > 0 ? -1 : 1;
                    swingDirection = facingDirection;

                    currentSwing = Instantiate(swingHitbox.gameObject);
                    currentSwing.SetActive(false);
                    currentSwing.transform.localScale = swingSize;
                }
                else if (Mathf.Abs(transform.position.x - player.position.x) > swingDistance) {
                    state = State.FollowPlayer;
                }
                break;

            case State.FollowPlayer:
                if (Mathf.Abs(transform.position.x - player.position.x) < swingDistance) {
                    state = State.Idle;
                }
                facingDirection = transform.position.x - player.position.x > 0 ? -1 : 1;
                break;

            case State.Swing:
                if (Time.time - lastSwingTime > telegraphTime + swingTime) {
                    Destroy(currentSwing);
                    currentSwing = null;
                    if (Random.value < jumpProbability || player.transform.position.y - transform.position.y > playerYThreshold) {
                        state = State.Jump;
                        lastJumpTime = Time.time;
                        hasJumped = false;
                        previousHasJumped = false;
                    }
                    else {
                        state = State.FollowPlayer;
                    }
                }
                else if (Time.time - lastSwingTime > telegraphTime) {
                    currentSwing.SetActive(true);
                }
                
                break;

            case State.Jump:
                if (isGrounded() && previousHasJumped) {
                    state = State.FollowPlayer;
                }
                else if (Time.time - lastJumpTime > jumpTelegraphTime && !hasJumped) {
                    hasJumped = true;
                    currentJumpSpeed = -0.5f * (Random.Range(minX, maxX) - transform.position.x) * (Physics2D.gravity * rb.gravityScale).y / jumpSpeed;
                }
                break;
        }
    }

    void FixedUpdate()
    {
        Vector2 vel = rb.linearVelocity;

        switch (state) {

            case State.NotAgro:
                vel.x = 0f;
                break;

            case State.Idle:
                vel.x = 0f;
                break;

            case State.FollowPlayer:
                vel.x = facingDirection * moveSpeed;
                break;

            case State.Swing:
                vel.x = 0f;
                currentSwing.transform.position = (Vector2)transform.position + swingOffset * swingDirection;
                break;

            case State.Jump:
                if (hasJumped && !previousHasJumped) {
                    previousHasJumped = true;
                    vel.y = jumpSpeed;
                }
                if (hasJumped) {
                    vel.x = currentJumpSpeed;
                }
                else {
                    vel.x = 0;
                }
                break;
        }

        rb.linearVelocity = vel;
    }
}
