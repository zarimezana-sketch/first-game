using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 18f;
    [SerializeField] private float lifeTime = 2f;
    [SerializeField] private int damage = 1;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction)
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction.normalized * speed;
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null) return;

        if (other.TryGetComponent<EnemyHealth>(out var enemy))
            enemy.TakeDamage(damage);

        Destroy(gameObject);
    }
}

public class EnemyHealth : MonoBehaviour
{
    public void TakeDamage(int amount) { }
}