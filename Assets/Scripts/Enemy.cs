using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("Движение и патруль")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float arriveThreshold = 0.15f;

    [Header("Здоровье и урон")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private bool killPlayerOnTouch = true;

    private int currentHealth;
    private Rigidbody2D rb;
    private Transform currentTarget;
    private int moveDirection = 1;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;

        if (pointA != null && pointB != null)
        {
            currentTarget = pointB;
            UpdateDirectionToTarget();
        }
        else
        {
            ApplyFacingScale(moveDirection);
        }
    }

    private void FixedUpdate()
    {
        if (pointA != null && pointB != null && currentTarget != null)
        {
            PatrolBetweenPoints();
        }
        else
        {
            rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);
        }
    }

    private void PatrolBetweenPoints()
    {
        Vector2 toTarget = currentTarget.position - transform.position;
        if (Mathf.Abs(toTarget.x) <= arriveThreshold)
        {
            currentTarget = (currentTarget == pointA) ? pointB : pointA;
            UpdateDirectionToTarget();
        }

        rb.linearVelocity = new Vector2(moveDirection * moveSpeed, rb.linearVelocity.y);
    }

    private void UpdateDirectionToTarget()
    {
        float dx = currentTarget.position.x - transform.position.x;
        moveDirection = (dx >= 0f) ? 1 : -1;
        ApplyFacingScale(moveDirection);
    }

    private void ApplyFacingScale(int dir)
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (dir >= 0 ? 1f : -1f);
        transform.localScale = scale;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;

        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Позже сюда можно добавить анимацию смерти или эффект частиц
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandlePlayerHit(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        HandlePlayerHit(other.gameObject);
    }

    private void HandlePlayerHit(GameObject other)
    {
        if (!killPlayerOnTouch) return;

        if (other.TryGetComponent<PlayerDeath>(out var playerDeath))
        {
            playerDeath.Kill();
        }
    }
}