using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 18f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifeTime = 3f;

    private Rigidbody2D rb;
    private Vector2 moveDir = Vector2.right;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifeTime);
    }

    public void Launch(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0.0001f)
            moveDir = direction.normalized;

        if (rb != null)
            rb.linearVelocity = moveDir * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Игнорируем самого игрока, если вдруг коллайдер заденет
        if (other.GetComponentInParent<PlayerMovement>() != null) return;

        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }
        
        FinalBoss boss = other.GetComponentInParent<FinalBoss>();
        if (boss != null)
        {
            boss.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Уничтожаем пулю об стены/землю (если это не триггер вроде проверки земли)
        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}