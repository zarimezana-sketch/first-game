using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator bodyAnimator;
    [SerializeField] private Animator gunAnimator;

    private void Awake()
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

    public void UpdateMovement(float horizontalSpeed, bool isGrounded)
    {
        if (bodyAnimator == null) return;
        bodyAnimator.SetFloat("Speed", Mathf.Abs(horizontalSpeed));
        bodyAnimator.SetBool("IsGrounded", isGrounded);
    }

    public void TriggerJump()
    {
        if (bodyAnimator != null)
            bodyAnimator.SetTrigger("Jump");
    }

    public void TriggerShoot()
    {
        if (gunAnimator == null) return;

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