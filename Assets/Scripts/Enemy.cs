using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("Патруль")]
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float arriveThreshold = 0.2f;

    [Header("Атака кулаками")]
    [SerializeField] private float attackRange = 1.6f;
    [SerializeField] private float attackCooldown = 1.2f;
    [SerializeField] private float hitDelay = 0.25f;

    [Header("Здоровье и смерть")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float deathDestroyDelay = 0.9f;

    [Header("Аниматор")]
    [SerializeField] private Animator animator;

    private int currentHealth;
    private bool isDead;
    private bool isAttacking;
    private float attackCooldownTimer;

    private Rigidbody2D rb;
    private Transform currentTarget;
    private int moveDir = 1;
    private Transform playerTransform;
    private PlayerDeath playerDeath;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
       if (player != null)
       {
        playerTransform = player.transform;
        playerDeath = player.GetComponentInParent<PlayerDeath>();
        }

        if (pointA != null && pointB != null)
        {
            currentTarget = pointB;
            FaceToward(currentTarget.position.x);
        }
        else
        {
            FaceToward(transform.position.x + moveDir);
        }
    }

    private void Update()
    {
        if (isDead) return;

        if (attackCooldownTimer > 0f)
            attackCooldownTimer -= Time.deltaTime;

       bool targetDead = playerDeath != null && playerDeath.IsDead;

       if (playerTransform != null && !targetDead && !isAttacking && attackCooldownTimer <= 0f)
       {
            float dist = Vector2.Distance(transform.position, playerTransform.position);
            if (dist <= attackRange)
            {
                StartCoroutine(AttackRoutine());
            }
            
        }

        if (animator != null)
        {
            float currentSpeed = isAttacking ? 0f : Mathf.Abs(rb.linearVelocity.x);
            animator.SetFloat("Speed", currentSpeed);
        }
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        if (isAttacking)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (playerTransform != null)
                FaceToward(playerTransform.position.x);
            return;
        }

        if (pointA != null && pointB != null && currentTarget != null)
        {
            float dx = currentTarget.position.x - transform.position.x;
            if (Mathf.Abs(dx) <= arriveThreshold)
            {
                currentTarget = (currentTarget == pointA) ? pointB : pointA;
                dx = currentTarget.position.x - transform.position.x;
            }

            moveDir = dx >= 0f ? 1 : -1;
            FaceToward(currentTarget.position.x);
            rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            FaceToward(transform.position.x + moveDir);
            rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        }
    }

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        attackCooldownTimer = attackCooldown;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        if (playerTransform != null)
            FaceToward(playerTransform.position.x);

        if (animator != null)
            animator.SetTrigger("Attack");

        yield return new WaitForSeconds(hitDelay);

        if (!isDead && playerTransform != null)
        {
            float distAfterDelay = Vector2.Distance(transform.position, playerTransform.position);
            if (distAfterDelay <= attackRange + 0.4f)
            {
                KillPlayer(playerTransform.gameObject);
            }
        }

        isAttacking = false;
    }

    private void FaceToward(float targetX)
    {
        float dx = targetX - transform.position.x;
        if (Mathf.Abs(dx) < 0.01f) return;

        int sign = dx >= 0f ? 1 : -1;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * sign;
        transform.localScale = scale;
    }

    public void TakeDamage(int damage)
    {
        if (isDead || damage <= 0) return;

        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            if (animator != null)
                animator.SetTrigger("Hurt");
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        isAttacking = false;
        StopAllCoroutines();

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Выключаем коллайдеры, чтобы мёртвый враг не мешал и не бил игрока,
        // но при этом не падает сквозь пол благодаря Kinematic
        foreach (var col in GetComponentsInChildren<Collider2D>())
        {
            col.enabled = false;
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", 0f);
            animator.SetTrigger("Die");
        }

        Destroy(gameObject, deathDestroyDelay);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;
        KillPlayer(collision.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;
        KillPlayer(other.gameObject);
    }

    private void KillPlayer(GameObject target)
    {
        if (isDead) return;

        PlayerDeath death = target.GetComponentInParent<PlayerDeath>();
        if (death != null && !death.IsDead)
        {
            death.Kill();
            IgnoreCollisionWithPlayer(death.gameObject);
        }
    }

    private void IgnoreCollisionWithPlayer(GameObject playerObj)
    {   
        var enemyCols = GetComponentsInChildren<Collider2D>();
        var playerCols = playerObj.GetComponentsInChildren<Collider2D>();

        foreach (var eCol in enemyCols)
        {
            foreach (var pCol in playerCols)
            {
                if (eCol != null && pCol != null)
                    Physics2D.IgnoreCollision(eCol, pCol, true);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}