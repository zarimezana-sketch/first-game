using System.Collections; // нужен для корутин типа пауз и задержек
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] // всегда есть физическое тело Rigidbody2D
public class Enemy : MonoBehaviour
{
    // настройки в инспекторе
    [Header("Патруль")]
    [SerializeField] private float moveSpeed = 2.5f; // скорость
    [SerializeField] private Transform pointA; // точки маршрута врага
    [SerializeField] private Transform pointB;
    [SerializeField] private float arriveThreshold = 0.2f; // враг считывает, что дошёл до точки

    [Header("Атака кулаками")]
    [SerializeField] private float attackRange = 1.6f; // с какого расстояния враг бьёт
    [SerializeField] private float attackCooldown = 1.2f; // пауза между атаками
    [SerializeField] private float hitDelay = 0.25f; // задержка от начала анимации удара до проверки попадания

    [Header("Здоровье и смерть")]
    [SerializeField] private int maxHealth = 3; // сколько хп
    [SerializeField] private float deathDestroyDelay = 0.9f; // через сколько секунд после смерти объект удалится

    [Header("Аниматор")]
    [SerializeField] private Animator animator;

    private int currentHealth; // текущее здоровье
    private bool isDead; // флаг смерти
    private bool isAttacking; // флаг активной атаки
    private float attackCooldownTimer; // время перезарядки перед следующей атакой

    private Rigidbody2D rb; // физическое тело
    private Transform currentTarget; // текущая точка патруля, к которой идёт враг
    private int moveDir = 1; // направление движения 
    private Transform playerTransform; // позиция игрока
    private PlayerDeath playerDeath; // компонент смерти игрока

    private void Awake()
    {
        // берет физическое тело и задает полное здоровье
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;

        // проверка если не добавили аниматор, ищет в дочерних обьектах
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player != null) //находит игрока и сохраняет ссылки playerTransform и playerDeath
        {
            playerTransform = player.transform; 
            playerDeath = player.GetComponentInParent<PlayerDeath>();
        }

        // задается точка к которой пойдет сперва враг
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

        // перезарядка между атаками
        if (attackCooldownTimer > 0f)
            attackCooldownTimer -= Time.deltaTime;

        bool targetDead = playerDeath != null && playerDeath.IsDead;

        // если игрок жив, враг не бьёт и перезарядка прошла то проверяется дистанция и начинается атака
        if (playerTransform != null && !targetDead && !isAttacking && attackCooldownTimer <= 0f)
        {
            float dist = Vector2.Distance(transform.position, playerTransform.position);
            if (dist <= attackRange)
            {
                StartCoroutine(AttackRoutine());
            }
        }

        // передается скорость в аниматор чтобы не было подергивания
        if (animator != null)
        {
            float currentSpeed = isAttacking ? 0f : Mathf.Abs(rb.linearVelocity.x);
            animator.SetFloat("Speed", currentSpeed);
        }
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        // остановка во время атаки, смотрит наигрока
        if (isAttacking)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            if (playerTransform != null)
                FaceToward(playerTransform.position.x);
            return;
        }

        // патрклирование по точкам а и б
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
            // если точек нет идет в заданном направлении
            FaceToward(transform.position.x + moveDir);
            rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);
        }
    }

    private IEnumerator AttackRoutine()
    {
        // запуск атаки, остановка героя
        isAttacking = true;
        attackCooldownTimer = attackCooldown;
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

        // поворот к игроку перед замахом и запуск анимации удара
        if (playerTransform != null)
            FaceToward(playerTransform.position.x);

        if (animator != null)
            animator.SetTrigger("Attack");

        yield return new WaitForSeconds(hitDelay); // ждется момент срабатывания удара

        // проверка что враг ещё жив и игрок не успел отойти 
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
        // разворот врага через знак localScale.x чобы не было дрожания при развороте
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
            // если ещё жив проигрываем анимацию получения урона
            if (animator != null)
                animator.SetTrigger("Hurt");
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        isAttacking = false;
        StopAllCoroutines(); // оставливает атаку

        rb.linearVelocity = Vector2.zero; 
        rb.bodyType = RigidbodyType2D.Kinematic; //остановка и присваивается тип тела кинематиик чтоб при смерти враг не падал скозь пол  

        // выключает коллайдеры чтобы мёртвый враг не мешал и не бил игрока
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

        // ищет PlayerDeath вверх по иерархии если задели дочерний коллайдер
        PlayerDeath death = target.GetComponentInParent<PlayerDeath>();
        if (death != null && !death.IsDead)
        {
            death.Kill();
            IgnoreCollisionWithPlayer(death.gameObject);
        }
    }

    private void IgnoreCollisionWithPlayer(GameObject playerObj)
    {
        // отключение физического столкновения между всеми коллайдерами врага и игрока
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
        // радиус атаки в окне Scene при выделении врага
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
