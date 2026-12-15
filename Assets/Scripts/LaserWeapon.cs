using UnityEngine;

public class LaserWeapon : MonoBehaviour
{
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private PlayerAnimationController animController;
    [SerializeField] private float fireCooldown = 0.25f;

    private float nextFireTime;
    private PlayerMovement playerMovement;

    private void Awake()
    {
        if (animController == null)
            animController = GetComponentInParent<PlayerAnimationController>();

        playerMovement = GetComponentInParent<PlayerMovement>();
    }

    private void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        return;

        if ((Input.GetMouseButton(0) || Input.GetKey(KeyCode.J)) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireCooldown;
            Shoot();
        }
    }

    private void Shoot()
    {
        if (muzzlePoint == null || bulletPrefab == null) return;

        animController?.TriggerShoot();

        float facingSign = 1f;
        if (playerMovement != null)
            facingSign = Mathf.Sign(playerMovement.transform.lossyScale.x);
        else
            facingSign = Mathf.Sign(transform.lossyScale.x);

        Vector2 dir = new Vector2(facingSign, 0f);

        GameObject bulletObj = Instantiate(bulletPrefab, muzzlePoint.position, Quaternion.identity);
        if (bulletObj.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.Launch(dir);
        }
    }
}