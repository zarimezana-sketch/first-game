using UnityEngine;

// отвечает за стрельбу игрока, перезарядка, направление по взгляду и спавн пули
public class LaserWeapon : MonoBehaviour
{
    [SerializeField] private Transform muzzlePoint; // откуда вылетает пуля
    [SerializeField] private GameObject bulletPrefab; // префаб пули
    [SerializeField] private PlayerAnimationController animController; // контроллер анимаций игрока
    [SerializeField] private float fireCooldown = 0.25f; // пауза между выстрелами 

    private float nextFireTime; // время, когда можно выстрелить снова
    private PlayerMovement playerMovement; // ссылка на движение игрока 

    private void Awake() // находит контроллер анимаций и движение игрока, если их не назначили в инспекторе
    {
        if (animController == null)
            animController = GetComponentInParent<PlayerAnimationController>();

        playerMovement = GetComponentInParent<PlayerMovement>();
    }

    private void Update() // проверяет состояние игры
    {
        // не стреляет на паузе, при поражении или победе
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        if ((Input.GetMouseButton(0) || Input.GetKey(KeyCode.J)) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireCooldown;
            Shoot();
        }
    }

    private void Shoot() // запускает анимацию, определяет направление по scale и создаёт пулю
    {
        if (muzzlePoint == null || bulletPrefab == null) return;

        animController?.TriggerShoot();

        //  вылет пули зависит от того куда смотрит игрок, задается знак поворота 1 или -1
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
