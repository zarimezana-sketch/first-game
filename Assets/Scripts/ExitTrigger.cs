using UnityEngine;
using UnityEngine.SceneManagement; // Нужно для загрузки сцен через SceneManager
//тригер выхода, переход на след уровень
public class ExitTrigger : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Level_02"; // имя след уровня
    [SerializeField] private float delayBeforeLoad = 1.4f; // задержка перед сменой уровня

    private bool _triggered; // защита от повторного срабатывания перехода

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Игнорирует повторный вход
        if (_triggered || !other.CompareTag("Player")) return;
        _triggered = true;

        // возвращает нормальное время если была паууза паузы 
        Time.timeScale = 1f;

        // загрузку сцены через delayBeforeLoad 
        Invoke(nameof(LoadNext), delayBeforeLoad);
    }

    private void LoadNext()
    {
        // загрузка целевую сцену
        SceneManager.LoadScene(nextSceneName);
    }
}
