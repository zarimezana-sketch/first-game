using UnityEngine;

public class EscapeZone : MonoBehaviour
{
    [Header("Условия победы")]
    [SerializeField] private bool requireBossDefeated = true;
    [SerializeField] private bool requireAllEnemiesDefeated = true;
    [SerializeField] private FinalBoss boss;

    private bool triggered;

    private void Awake()
    {
        if (boss == null)
            boss = FindAnyObjectByType<FinalBoss>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered) return;

        PlayerDeath playerDeath = other.GetComponentInParent<PlayerDeath>();
        PlayerMovement playerMovement = other.GetComponentInParent<PlayerMovement>();
        if (playerDeath == null || playerMovement == null || playerDeath.IsDead) return;

        if (!AreVictoryConditionsMet())
        {
            Debug.Log("[EscapeZone] Не все враги/босс побеждены — победа ещё не засчитана.");
            return;
        }

        triggered = true;
        playerMovement.enabled = false;

        if (GameManager.Instance != null)
            GameManager.Instance.TriggerVictory();
    }

    private bool AreVictoryConditionsMet()
    {
        if (requireBossDefeated && boss != null && !boss.IsDead)
            return false;

        if (requireAllEnemiesDefeated)
        {
            Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
            foreach (Enemy enemy in enemies)
            {
                if (enemy != null && enemy.gameObject.activeInHierarchy)
                    return false;
            }
        }

        return true;
    }
}
