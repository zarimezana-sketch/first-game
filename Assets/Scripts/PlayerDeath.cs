using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    [Header("Анимация и компоненты")]
    [SerializeField] private Animator bodyAnimator;
    [SerializeField] private GameObject weaponObject;
    [SerializeField] private float fallDownSpeed = -3f;

    private bool isDead;
    private Rigidbody2D rb;
    private PlayerMovement movement;
    private LaserWeapon weapon;
    private ArmAim armAim;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        weapon = GetComponent<LaserWeapon>();
        armAim = GetComponentInChildren<ArmAim>();

        if (bodyAnimator == null)
        {
            Transform body = transform.Find("Body");
            if (body != null)
                bodyAnimator = body.GetComponent<Animator>();
        }

        if (weaponObject == null && armAim != null)
            weaponObject = armAim.gameObject;
    }

    public void Kill()
    {
        if (isDead) return;
        isDead = true;
        Debug.Log("PlayerDeath.Kill()");

        if (movement != null)
            movement.enabled = false;

        if (weapon != null)
            weapon.enabled = false;

        if (armAim != null)
            armAim.enabled = false;

        if (weaponObject != null)
            weaponObject.SetActive(false);

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(0f, fallDownSpeed);
        }

        if (bodyAnimator != null)
        {
            bodyAnimator.SetBool("IsDead", true);
            bodyAnimator.SetTrigger("Hurt");
        }

                if (bodyAnimator != null)
        {
            bodyAnimator.SetBool("IsDead", true);
            bodyAnimator.SetTrigger("Hurt");
        }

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

    public bool IsDead => isDead;
}