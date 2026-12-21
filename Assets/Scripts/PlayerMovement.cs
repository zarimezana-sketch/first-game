using UnityEngine;

// отвечает за бег, разворот, прыжок, проверку земли и анимацию движения игрока
[RequireComponent(typeof(Rigidbody2D))] // гарантирует наличие физического тела 2д на объекте
public class PlayerMovement : MonoBehaviour
{ //настройки в инспекторе
    [Header("Движение")]
    [SerializeField] private float moveSpeed = 6f;// скорость бега 
    [SerializeField] private float jumpForce = 12f;// физика прыжка 
    [SerializeField] private bool startFacingRight = true;// начальное положение игрока вправо/влево

    [Header("Проверка земли")]
    [SerializeField] private Transform groundCheck;//точка у ног для проверки земли
    [SerializeField] private float groundCheckRadius = 0.15f;// радиус круга проверки земли
    [SerializeField] private LayerMask groundLayer; // слои, которые считаются землёй

    [Header("Анимация")]
    [SerializeField] private PlayerAnimationController animController; // контроллер анимаций тела и оружия

    private Rigidbody2D rb;// физ тело
    private float moveInput;// текущий разворот
    private bool isGrounded;// стоит ли игрок на земле
    private bool facingRight; // смотрит ли персонаж вправо

    private void Awake() // кэширует компоненты и задаёт стартовый разворот спрайта
    {
        rb = GetComponent<Rigidbody2D>();
        if (animController == null)
            animController = GetComponent<PlayerAnimationController>();

        facingRight = startFacingRight;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (facingRight ? 1f : -1f);
        transform.localScale = scale;
    }

    private void Update() // читает ввод, разворачивает персонажа, проверяет землю и запускает прыжок
    {
        // не обрабатывает управление во время паузы или экранов конца игры
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        moveInput = Input.GetAxisRaw("Horizontal");

        // разворачиваем персонажа при смене направления
        if (moveInput > 0f && !facingRight)
            Flip();
        else if (moveInput < 0f && facingRight)
            Flip();

        // проверяет прикосновение с землёй в точке groundCheck
        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // прыжок только с земли
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            animController?.TriggerJump();
        }

        // обновляет параметры бега и IsGrounded в аниматоре
        animController?.UpdateMovement(moveInput, isGrounded);
    }

    private void FixedUpdate() // применяет гориз. скорость на шаге
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void Flip() // отражает персонажа по оси X
{
    facingRight = !facingRight;
    Vector3 scale = transform.localScale;
    scale.x = Mathf.Abs(scale.x) * (facingRight ? 1f : -1f);
    transform.localScale = scale;
}
        
}