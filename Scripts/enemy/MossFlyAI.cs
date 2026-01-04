using UnityEngine;
using Pathfinding;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Seeker))]
[RequireComponent(typeof(AIPath))]
[RequireComponent(typeof(AIDestinationSetter))]
public class MossFlyAI : MonoBehaviour
{
    [Header("Detection")]
    public float detectionRadius = 6f;      // start chasing when player is within this
    public float returnRadius = 9f;
    public float homeStopDistance = 0.3f;   // distance from home where we consider "back home"

    [Header("Hover")]
    public float hoverAmplitude = 0.25f;    // idle bob amount
    public float hoverFrequency = 2f;       // idle bob speed

    private Rigidbody2D rb;
    private AIPath aiPath;
    private AIDestinationSetter destSetter;
    private Transform player;
    private Transform homePoint;            // where we pathfind back to

    private float hoverPhaseOffset;

    private enum State { IdleHover, ChasePlayer, ReturnHome }
    private State state = State.IdleHover;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        aiPath = GetComponent<AIPath>();
        destSetter = GetComponent<AIDestinationSetter>();

        // Create an invisible "home" point at the spawn position
        GameObject homeObj = new GameObject(name + "_HomePoint");
        homeObj.transform.position = transform.position;
        homePoint = homeObj.transform;

        // Find player
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }
        else
        {
            Debug.LogWarning("FlyingEnemyPathfindHome: No GameObject with tag 'Player' found.");
        }

        hoverPhaseOffset = Random.Range(0f, Mathf.PI * 2f);

        // Start idle at home
        state = State.IdleHover;
        aiPath.canMove = false;
        destSetter.target = homePoint;  // default target when not chasing
    }

    void Update()
    {
        if (player == null) return;

        float distToPlayer = Vector2.Distance(transform.position, player.position);
        float distToHome   = Vector2.Distance(transform.position, homePoint.position);

        // STATE DECISION -----------------------
        if (distToPlayer < detectionRadius)
        {
            // Player close enough ⇒ chase
            state = State.ChasePlayer;
        }
        else if (distToPlayer > returnRadius)
        {
            // Player too far
            if (distToHome > homeStopDistance)
            {
                // Not at home yet ⇒ pathfind back home
                state = State.ReturnHome;
            }
            else
            {
                // Close to home ⇒ idle hover
                state = State.IdleHover;
            }
        }

        // APPLY STATE --------------------------
        switch (state)
        {
            case State.ChasePlayer:
                if (destSetter.target != player)
                    destSetter.target = player;

                aiPath.canMove = true;
                break;

            case State.ReturnHome:
                if (destSetter.target != homePoint)
                    destSetter.target = homePoint;

                aiPath.canMove = true;
                break;

            case State.IdleHover:
                aiPath.canMove = false; // we will move manually to hover
                break;
        }

        // Sprite flipping based on movement / desiredVelocity
        Vector2 vel = Vector2.zero;

        if (state == State.ChasePlayer || state == State.ReturnHome)
        {
            vel = aiPath.desiredVelocity;
        }

        if (vel.x > 0.01f || vel.x < -0.01f)
        {
            Vector3 scale = transform.localScale;
            scale.x = Mathf.Sign(vel.x) * Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
    }

    void FixedUpdate()
    {
        if (state != State.IdleHover) return;

        // Idle hover around the home point, not raw start position
        Vector2 currentPos = transform.position;
        float hover = Mathf.Sin((Time.time + hoverPhaseOffset) * hoverFrequency) * hoverAmplitude;

        Vector2 hoverTarget = (Vector2)homePoint.position + Vector2.up * hover;

        // Smooth movement toward hover position
        float returnSpeed = 2f; // tweak if you want
        Vector2 newPos = Vector2.Lerp(currentPos, hoverTarget, returnSpeed * Time.fixedDeltaTime);

        rb.MovePosition(newPos);
    }

    void OnDrawGizmosSelected()
    {
        // Detection radius
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        // Home point (only draws in play mode if created)
        if (homePoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(homePoint.position, 0.2f);
        }
    }
}