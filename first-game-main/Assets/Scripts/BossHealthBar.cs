using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar : MonoBehaviour
{
    public Image fillImage; // Сюда перетащишь красную полоску UI
    public HealthSystem bossHealth; // Сюда перетащишь босса

    void Start()
    {
        // Подписываемся на изменение здоровья босса
        if (bossHealth != null)
        {
            bossHealth.OnHealthChanged += UpdateBar;
        }
        gameObject.SetActive(false); // Скрываем полоску до начала боя
    }

    public void ShowBar()
    {
        gameObject.SetActive(true);
    }

    void UpdateBar(float current, float max)
    {
        fillImage.fillAmount = current / max;
    }
}