using UnityEngine;
using UnityEngine.SceneManagement; // нужен для переключения сцен через SceneManager.LoadScene()
// отвечает за переход на 1 левел после катсцены либо автоматически 
// по истечении времени либо при нажатии эскейп или пробел
public class CutsceneToLevel : MonoBehaviour
{ //поля настроек в инспекторе
    [SerializeField] private string levelSceneName = "Level_01"; //имя сцены которой нужно загрузить
    [SerializeField] private float duration = 4f; // время перехода
    [SerializeField] private bool allowSkip = true; // пропуск

    private float _timer; //счетчик
    private bool _loading; // защита от повторного запуска

    private void Update()
    {
        if (_loading) return; // проверка что переход уже запущен, сразу выходит

        if (allowSkip && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))) // если нажаты клавишы, вызывает GoToLevel
        {
            GoToLevel();
            return;
        }

        _timer += Time.deltaTime; //иначе до истечения времени вызывает GoToLevel
        if (_timer >= duration)
        {
            GoToLevel();
        }
    }

    public void GoToLevel() //запускает переход на нужный уровень
    {
        if (_loading) return; 
        _loading = true;
        Time.timeScale = 1f; 
        SceneManager.LoadScene(levelSceneName);
    }
}