using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public GameObject gameOverPanel; // Сюда перетащим нашу панель

    void Awake()
    {
        if (instance == null) instance = this;
    }

    public void ShowGameOver()
    {
        gameOverPanel.SetActive(true); // Включаем экран смерти
    }

    public void RestartGame()
    {
        // Перезапуск текущей сцены
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        // Пока просто выводим текст в консоль, так как сцены меню еще нет
        Debug.Log("Переход в главное меню (сцена пока не создана)");
    }
    [Header("Victory")]
    public GameObject victoryPanel; // Твоя панель победы

    public void ShowVictory()
    {
        victoryPanel.SetActive(true);
    }
}