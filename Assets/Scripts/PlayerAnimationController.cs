using UnityEngine;

// управляет анимациями тела игрока и оружия
public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator bodyAnimator; // аниматор персонажа 
    [SerializeField] private Animator gunAnimator;  // аниматор оружия 

    private void Awake() // если не заданы в инспекторе ищет в дочерних обьектах
    {
        if (bodyAnimator == null)
        {
            Transform body = transform.Find("Body");
            if (body != null)
                bodyAnimator = body.GetComponent<Animator>();
        }

        if (gunAnimator == null)
        {
            Transform gun = transform.Find("ArmPivot/Gun");
            if (gun != null)
                gunAnimator = gun.GetComponent<Animator>();
        }
    }

    public void UpdateMovement(float horizontalSpeed, bool isGrounded) // передаёт скорость и статус земли в аниматор тела
    {
        if (bodyAnimator == null) return;
        bodyAnimator.SetFloat("Speed", Mathf.Abs(horizontalSpeed)); // направление не важно, нужен только модуль скорости
        bodyAnimator.SetBool("IsGrounded", isGrounded);
    }

    public void TriggerJump() // запускает анимацию прыжка
    {
        if (bodyAnimator != null)
            bodyAnimator.SetTrigger("Jump");
    }

    public void TriggerShoot() // запускает триггер Shoot у пушки, если он существует в контроллере
    {
        if (gunAnimator == null) return;

        // защита от предупреждения Unity, если у аниматора оружия нет триггера Shoot
        foreach (var param in gunAnimator.parameters)
        {
            if (param.name == "Shoot" && param.type == AnimatorControllerParameterType.Trigger)
            {
                gunAnimator.SetTrigger("Shoot");
                return;
            }
        }
    }
}
