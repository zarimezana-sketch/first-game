using UnityEngine;

//обрабатывает смерть игрока. блокирует управление, прячет оружие, играет анимацию и вызывает GameOver
public class PlayerDeath : MonoBehaviour
{
    [Header("Анимация и компоненты")]
    [SerializeField] private Animator bodyAnimator; // аниматор тела игрока
    [SerializeField] private GameObject weaponObject; // объект оружия (скрывается при смерти)
    [SerializeField] private float fallDownSpeed = -3f; //падает вниз

    private bool isDead; // флаг что игрок уже мёртв 
    private Rigidbody2D rb; // физическое тело игрока
    private PlayerMovement movement; // скрипт движения
    private LaserWeapon weapon;// скрипт стрельбы

    private void Awake() // кэширует компоненты и при необходимости находит дочерний Body с аниматором
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        weapon = GetComponent<LaserWeapon>();

        if (bodyAnimator == null)
        {
            Transform body = transform.Find("Body");
            if (body != null)
                bodyAnimator = body.GetComponent<Animator>();
        }
    }

    public void Kill() // переводит игрока в состояние смерти и запускает экран поражения
    {
        if (isDead) return;
        isDead = true;
        Debug.Log("PlayerDeath.Kill()");

        // Отключаем управление и стрельбу
        if (movement != null)
            movement.enabled = false;

        if (weapon != null)
            weapon.enabled = false;

        if (weaponObject != null)
            weaponObject.SetActive(false);

        // обнуляет горизонтальную скорость и задаём падение
        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, fallDownSpeed);
        }

        // запускаем анимацию смерти, получения урона
        if (bodyAnimator != null)
        {
            bodyAnimator.SetBool("IsDead", true);
            bodyAnimator.SetTrigger("Hurt");
        }

        // сообщает GameManager о поражении 
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerGameOver();
        }
        else
        {
            GameManager gm = FindAnyObjectByType<GameManager>();
            if (gm != null)
            {
                gm.TriggerGameOver();
            }
            else
            {
                Debug.LogError("[PlayerDeath] GameManager на сцене не найден!");
            }
        }
    }

    public bool IsDead => isDead; // публичное чтение статуса смерти для врагов и босса
}
