using UnityEngine;
using System;

public class HealthSystem : MonoBehaviour
{
    public float maxHealth = 100f;
    private float currentHealth;
    public event Action<float, float> OnHealthChanged; // Событие для обновления UI

    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        // Вызываем событие, чтобы UI обновился
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        // Если это босс, вызываем экран победы
        if (gameObject.CompareTag("Boss") && UIManager.instance != null)
        {
            UIManager.instance.ShowVictory();
        }
        Destroy(gameObject); // Уничтожаем объект
    }
}