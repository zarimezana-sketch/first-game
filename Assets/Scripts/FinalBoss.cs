using System.Collections;// нужен для корутин типа пауз и задержек
using UnityEngine;
// по функционала точно также как у обычного врага, только добавилась доп атака у босса
[RequireComponent(typeof(Rigidbody2D))]
public class FinalBoss : MonoBehaviour
{
    [Header("Движение / Патруль")]
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float arriveThreshold = 0.25f;

    [Header("Атака 1 — Обычный удар")]
    [SerializeField] private float attackRange = 3.2f;
    [SerializeField] private float attackCooldown = 1.6f;
    [SerializeField] private float hitDelay = 0.35f;

    [Header("Атака 2 — Special (таран после предупреждения)")]
    [SerializeField] private float specialDetectRange = 8f; //дистанция рывка
    [SerializeField] private float specialChargeDelay = 0.65f; //пауза предупреждение перед рывком
    [SerializeField] private float dashSpeed = 8.5f; // скорость рывка
    [SerializeField] private float dashDuration = 0.55f; // длительность рывка

    [Header("Здоровье и смерть")]
    [SerializeField] private int maxHealth = 15;
    [SerializeField] private float deathDestroyDelay = 1.4f;

    [Header("Аниматор")]
    [SerializeField] private Animator animator;

    private int currentHealth;
    private bool isDead;
    public bool IsDead => isDead; //свойство для проверки смерти
    private bool isAttacking;
    private bool isDashing; //флаг фазы рывка
    private float attackCooldownTimer;

    private Rigidbody2D rb;
    private Transform currentTarget;
    private int moveDir = 1;
    private Transform playerTransform;
    private PlayerDeath playerDeath;

    private bool canUseSpecial = true; // запрет на два рывка подряд

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        attackCooldownTimer = 1.2f; //стартовая задержка перед первой атакой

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
    }

    private void Update()
    {
        if (isDead) return;

        if (attackCooldownTimer > 0f)
            attackCooldownTimer -= Time.deltaTime;

        bool targetDead = playerDeath != null && playerDeath.IsDead;

        if (playerTransform != null && !targetDead && !isAttacking && attackCooldownTimer <= 0f)
        {
            float distX = Mathf.Abs(playerTransform.position.x - transform.position.x); //дистанция только по X

            if (distX <= attackRange)
            {
                canUseSpecial = true; //возвращает рывок после ближней атаки
                StartCoroutine(NormalAttackRoutine());
            }
            else if (distX <= specialDetectRange && canUseSpecial)
            {
                canUseSpecial = false; //блокирует повторный рывок подряд
                StartCoroutine(SpecialDashRoutine());
            }
        }

        if (animator != null)
        {
            float currentSpeed = (isAttacking && !isDashing) ? 0f : Mathf.Abs(rb.linearVelocity.x); // учёт isDashing в аниматоре
            animator.SetFloat("Speed", currentSpeed);
        }
    }

    private void FixedUpdate()
    {
        if (isDead || isAttacking) return;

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
        else if (playerTransform != null)
        {
            FaceToward(playerTransform.position.x);
        }
    }

    private IEnumerator NormalAttackRoutine()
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
            float distXAfter = Mathf.Abs(playerTransform.position.x - transform.position.x);

            if (distXAfter <= attackRange + 1.2f)
            {
                KillPlayer(playerTransform.gameObject);
            }
        }

        isAttacking = false;
    }

    private IEnumerator SpecialDashRoutine() // вся корутина рывка
    {
        isAttacking = true;
        attackCooldownTimer = attackCooldown + 0.6f;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        int dashDir = 1;
        if (playerTransform != null)
        {
            FaceToward(playerTransform.position.x);
            dashDir = (playerTransform.position.x >= transform.position.x) ? 1 : -1;
        }

        if (animator != null)
            animator.SetTrigger("Special");

        yield return new WaitForSeconds(specialChargeDelay);

        if (!isDead)
        {
            isDashing = true;
            float elapsed = 0f;

            while (elapsed < dashDuration && !isDead)
            {
                rb.linearVelocity = new Vector2(dashDir * dashSpeed, rb.linearVelocity.y);
                elapsed += Time.fixedDeltaTime;
                yield return new WaitForFixedUpdate();
            }

            isDashing = false;
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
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
        else if (!isDashing) // не сбивает анимацию рывка триггером Hurt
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
        isDashing = false;
        StopAllCoroutines();

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;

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

    private void KillPlayer(GameObject target)
    {
        PlayerDeath death = target.GetComponentInParent<PlayerDeath>();
        if (death != null && !death.IsDead)
            death.Kill();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, specialDetectRange); // жёлтый круг детекта рывка
    }
}
