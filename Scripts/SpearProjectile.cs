using UnityEngine;

public class SpearProjectile : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 2f;
    public int damage = 1;
    public float knockbackStrength = 3f;

    private int _direction = 1;
    private Rigidbody2D _rb;

    public void SetDirection(int dir)
    {
        _direction = dir;
        _rb.linearVelocity = new Vector2(_direction * speed, 0);
    }

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.linearVelocity = new Vector2(_direction * speed, 0);
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Change "Enemy" and damage logic to match your project
        if (other.gameObject.layer != LayerMask.NameToLayer("Enemy"))
            return;

        var enemyHealth = other.GetComponent<IDamageable>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage, _direction > 0f ? Vector2.right : Vector2.left, knockbackStrength, (Vector2)transform.position);
        }
    }
}
