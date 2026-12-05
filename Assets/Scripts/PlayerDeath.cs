using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    [Header("Анимация и компоненты")]
    [SerializeField] private Animator bodyAnimator;
    [SerializeField] private GameObject weaponObject; 
    [SerializeField] private float restartDelay = 1.2f;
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

        StartCoroutine(RestartLevelRoutine());
    }

    private IEnumerator RestartLevelRoutine()
    {
        yield return new WaitForSeconds(restartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool IsDead => isDead;
}