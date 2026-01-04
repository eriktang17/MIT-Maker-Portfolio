using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float minXOffset = 0f;
    public float maxXOffset = 0f;
    public int startDirection = 1;

    private int facing;
    private Rigidbody2D rb;
    private float minX, maxX;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        facing = startDirection;
        if (facing == -1) {
            Vector2 currentScale = gameObject.transform.localScale;
            currentScale.x *= -1;
            gameObject.transform.localScale = currentScale;
        }
        Vector2 pos = rb.position;
        minX = pos.x + minXOffset;
        maxX = pos.x + maxXOffset;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 pos = rb.position;
        Vector2 vel = rb.linearVelocity;
        int prevFacing = facing;

        if (pos.x > maxX && facing == 1) {
            facing = -1;
        }
        else if (pos.x < minX && facing == -1) {
            facing = 1;
        }

        if (prevFacing != facing) {
            Vector2 currentScale = gameObject.transform.localScale;
            currentScale.x *= -1;
            gameObject.transform.localScale = currentScale;
        }

        if (Mathf.Abs(vel.y) < 0.01f) {
            vel.x = moveSpeed * facing;
        }
        rb.linearVelocity = vel;
    }
}