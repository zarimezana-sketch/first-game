using UnityEngine;

// зона победы. засчитывает прохождение уровня при выполнении условий
public class EscapeZone : MonoBehaviour
{ //поля в инспекторе
    [Header("Условия победы")]
    [SerializeField] private bool requireBossDefeated = true; // требовать ли победу над боссом
    [SerializeField] private bool requireAllEnemiesDefeated = true; // требовать ли зачистку всех обычных врагов
    [SerializeField] private FinalBoss boss;  // ссылка на босса уровня

    private bool triggered; // защита от повторного срабатывания победы

    private void Awake()
    {
        // проверка на наличии босса в инспекторе, если нет то на сцене
        if (boss == null)
            boss = FindAnyObjectByType<FinalBoss>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return; //выход если победа уже засчитана

        // проверка что игрок живой
        PlayerDeath playerDeath = other.GetComponentInParent<PlayerDeath>();
        PlayerMovement playerMovement = other.GetComponentInParent<PlayerMovement>();
        if (playerDeath == null || playerMovement == null || playerDeath.IsDead) return;

        // не пропустит пока все не будет выполнено
        if (!AreVictoryConditionsMet())
        {
            Debug.Log("[EscapeZone] Не все враги/босс побеждены — победа ещё не засчитана.");
            return;
        }

        // фиксирует победу и отключает управление игрока, запускает окошко победы
        triggered = true;
        playerMovement.enabled = false;

        if (GameManager.Instance != null)
            GameManager.Instance.TriggerVictory();
    }

    private bool AreVictoryConditionsMet()
    {
        // если босс не убит, то условие не выполнено
        if (requireBossDefeated && boss != null && !boss.IsDead)
            return false;

        // проверка на наличии оставшихся врагов
        if (requireAllEnemiesDefeated)
        {
            Enemy[] enemies = FindObjectsByType<Enemy>();
            foreach (Enemy enemy in enemies)
            {
                if (enemy != null && enemy.gameObject.activeInHierarchy)
                    return false;
            }
        }

        return true;
    }
}
