using UnityEngine;
// отвечает за движение пули, её урон по врагам и боссу и удаление при попадании или смерти
public class Bullet : MonoBehaviour
{ // настройки в инспекторе
    [SerializeField] private float speed = 18f; //скорость
    [SerializeField] private int damage = 1; // урон
    [SerializeField] private float lifeTime = 3f; // через сколько исчезнет если в никого не попадет
// внутр состояние
    private Rigidbody2D rb; //ссылка на риджибоди пули
    private Vector2 moveDir = Vector2.right; // текщее направление пули

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifeTime); //автоудаление пули
    }
//заупскает пулю в заданном направлении 
    public void Launch(Vector2 direction)
    {
        if (direction.sqrMagnitude > 0.0001f)//проверка что вектор направления не нулевой 
            moveDir = direction.normalized; // задает одинаковую скорость во время всего полета

        if (rb != null) 
            rb.linearVelocity = moveDir * speed; //задает скорость
    }

    private void OnTriggerEnter2D(Collider2D other) // взамодействие с другими коллайдарами
    {
        //игнорирует играка
        if (other.GetComponentInParent<PlayerMovement>() != null) return;
//при боссе и обычном враге вызывает TakeDamage и уничтожает пулю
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

        
        if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}