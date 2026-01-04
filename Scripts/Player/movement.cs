using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpSpeed = 5f;

    [Header("Animations")]
    public Animator _animator;

    [Header("Jump Timing")]
    public float jumpBufferTime = 0.12f;
    public float coyoteTime = 0.1f;

    [Header("Ground Check")]
    public float raycastDistance = 0.2f;
    public LayerMask groundMask;
    public Vector2 groundCheckOffset = new Vector2(0f, -0.05f);
    public float raycastRadius = 0.49f;

    [Header("Pogo")]
    public float pogoVel = 5f;
    public LayerMask pogoMask;


    private PauseMenu pauseMenuScript;
    

    private Vector2 moveInput;
    private Rigidbody2D rb;
    private bool jumpPressed;
    private InputAction jumpAction;
    private InputAction menuAction;
    private InputAction interactAction;
    private InputAction spearAction;

    private float lastJumpPressedTime = -999f;
    private float lastGroundedTime = -999f;
    public int facing = 1;
    private bool jumpReleased = false;
    private PlayerHealth playerHealth;
    private PlayerSpearAbility spearAbility;

    private Campfire nearbyCampfire;

    public static event Action OnInteractPressed;


    public static PlayerMovement Instance { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerHealth = GetComponent<PlayerHealth>();
        spearAbility = GetComponent<PlayerSpearAbility>();
        pauseMenuScript = FindObjectOfType<PauseMenu>();

        jumpAction = GetComponent<PlayerInput>().actions["Jump"];
        menuAction = GetComponent<PlayerInput>().actions["Menu"];
        interactAction = GetComponent<PlayerInput>().actions["Interact"];
        spearAction = GetComponent<PlayerInput>().actions["Ability"];

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }


        // This is the original
        Instance = this;        
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
        
    }

    public bool isGrounded() {
        Vector2 origin = rb.position + groundCheckOffset;
        RaycastHit2D hit = Physics2D.CircleCast(origin, raycastRadius, Vector2.down, raycastDistance, groundMask);
        return hit.collider != null && Mathf.Abs(rb.linearVelocity.y) < 0.01f;
    }

    public void pogo() {
        Vector2 vel = rb.linearVelocity;
        vel.y = pogoVel;
        rb.linearVelocity = vel;
    }

    public void knockback(float kb, Vector2 sourceCenter) {
        Vector2 pos = rb.position;
        Vector2 vel = rb.linearVelocity;
        vel = kb * new Vector2((pos-sourceCenter).x < 0 ? -1 : 1, 2.0f).normalized;
        rb.linearVelocity = vel;

    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Campfire"))
            return;

        nearbyCampfire = other.GetComponent<Campfire>();
        if (nearbyCampfire != null)
        {
            Debug.Log("Entered campfire trigger");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Campfire"))
            return;

        if (nearbyCampfire == other.GetComponent<Campfire>())
            nearbyCampfire = null;
    }

    void Update() {
        if (jumpAction.WasPressedThisFrame()) {
            lastJumpPressedTime = Time.time;
        }

        if (jumpAction.WasReleasedThisFrame()) {
            jumpReleased = true;
        }

        if (isGrounded()){
            lastGroundedTime = Time.time;
        }

        if (menuAction.WasPressedThisFrame()) {
            pauseMenuScript.Toggle();
        }


        if (interactAction.WasPressedThisFrame()) {
            OnInteractPressed?.Invoke();
            if (nearbyCampfire != null)
            {
                nearbyCampfire.SetSavePoint();
            }
        }

        if (spearAction.WasPressedThisFrame()) {
            spearAbility.TryShootSpear();
        }
    }

    void FixedUpdate()
    {
        if (playerHealth.inputFrozen) {
            if (isGrounded()) {
                Vector2 a = rb.linearVelocity;
                a.x = 0;
                rb.linearVelocity = a;
            }
            return;
        }
        Vector2 vel = rb.linearVelocity;
        vel.x = moveInput.x * moveSpeed;

        bool canJump = 
            (Time.time - lastJumpPressedTime <= jumpBufferTime) &&
            (Time.time - lastGroundedTime <= coyoteTime);

        

        if (canJump)
        {
            vel.y = jumpSpeed;
            // clear buffer so it doesn’t re-trigger
            lastJumpPressedTime = -999f;
            lastGroundedTime = -999f;
        }

        else if (vel.y > 0f && jumpReleased) {
            vel.y = 0;
        }
        jumpReleased = false;


        rb.linearVelocity = vel;

        if (Mathf.Abs(moveInput.x) > 0.01f) {
            _animator.SetBool("isRunning", true);
        }
        else {
            _animator.SetBool("isRunning", false);
        }

        _animator.SetFloat("velY", vel.y);

        // Track last non-zero horizontal to remember facing
        if (Mathf.Abs(moveInput.x) > 0.01f) {
            if (facing != (moveInput.x > 0 ? 1 : -1)) {
                Vector2 currentScale = gameObject.transform.localScale;
                currentScale.x *= -1;
                gameObject.transform.localScale = currentScale;
                facing = moveInput.x > 0 ? 1 : -1;
            }
        }
            

        
    }
}
