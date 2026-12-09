using UnityEngine;

public class BossTrigger : MonoBehaviour
{
    public GameObject boss; // —ам босс
    public GameObject bossHealthBar; // UI полоска босса
    public AudioClip bossMusic; // ћузыка босса

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // ¬ключаем босса (если он спал)
            if (boss != null) boss.SetActive(true);

            // ¬ключаем полоску здоровь€
            if (bossHealthBar != null)
            {
                bossHealthBar.SetActive(true);
                bossHealthBar.GetComponent<BossHealthBar>().ShowBar();
            }

            // ¬ключаем музыку (если есть AudioManager)
            if (AudioManager.instance != null && bossMusic != null)
            {
                AudioManager.instance.PlayMusic(bossMusic);
            }

            // ”дал€ем триггер, чтобы он не сработал дважды
            Destroy(gameObject);
        }
    }
}