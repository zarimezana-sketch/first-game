using System; // нужен для Action
using System.Collections; // нужен для отложенного показа панелей
using UnityEngine;
using UnityEngine.InputSystem; // новый Input System (Keyboard.current для Esc)
using UnityEngine.SceneManagement; // перезапуск уровня и переход в главное меню

// управляет состояниями игры, паузой, экранами победы/поражения и загрузкой сцен
public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        Paused,
        GameOver,
        Victory
    }

    // 1 экземпляр менеджера на текущей сцене
    public static GameManager Instance { get; private set; }

    // поля в инспекторе
    [Header("Задержки перед показом экранов")]
    [SerializeField] private float gameOverDelay = 1.2f; // пауза перед окном поражения
    [SerializeField] private float victoryDelay = 1.4f;  // пауза перед окном победы

    [Header("Панели UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject pausePanel;

    [Header("Названия сцен")]
    [SerializeField] private string mainMenuSceneName = "MainMenu"; // должен совпадать с Build Settings

    public GameState CurrentState { get; private set; } = GameState.Playing;

    public event Action<GameState> OnGameStateChanged; // объявляет событие

    private Coroutine endStateRoutine; // текущий таймер показа GameOver/Victory

    private void Awake() // старт сцены. защита от дубля, сброс времени, поиск и скрытие панелей
    {
        // защита от случайного дубля GameManager на сцене
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
        SetState(GameState.Playing);

        ResolvePanelsIfMissing();

        // на старте все экраны должны быть скрыты
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void Update() // каждый кадр проверяет Esc и переключает паузу/игру
    {
        // переключение паузы по эскейп только во время игры или уже активной паузы
        bool escapePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

        if (escapePressed)
        {
            if (CurrentState == GameState.Playing)
                PauseGame();
            else if (CurrentState == GameState.Paused)
                ResumeGame();
        }
    }

    public void TriggerGameOver() // запускает поражение и отложенный показ окна GameOver
    {
        Debug.Log($"[GM] TriggerGameOver вызван. State={CurrentState}, Panel={(gameOverPanel != null ? gameOverPanel.name : "NULL")}, Delay={gameOverDelay}");

        // не даёт перезаписать уже наступивший GameOver или Victory
        if (CurrentState != GameState.Playing && CurrentState != GameState.Paused)
        {
            Debug.LogWarning($"[GM] Выход из TriggerGameOver — неверное состояние: {CurrentState}");
            return;
        }

        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);

        SetState(GameState.GameOver);

        // перезапуск таймера, если до этого уже шёл отсчёт финала
        if (endStateRoutine != null) StopCoroutine(endStateRoutine);
        endStateRoutine = StartCoroutine(ShowPanelAfterDelay(gameOverPanel, gameOverDelay));
    }

    public void TriggerVictory() // запускает победу и отложенный показ окна Victory
    {
        if (CurrentState != GameState.Playing && CurrentState != GameState.Paused)
            return;

        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);

        SetState(GameState.Victory);

        if (endStateRoutine != null) StopCoroutine(endStateRoutine);
        endStateRoutine = StartCoroutine(ShowPanelAfterDelay(victoryPanel, victoryDelay));
    }

    public void PauseGame() // ставит игру на паузу, останавливает время и открывает меню паузы
    {
        if (CurrentState != GameState.Playing) return;

        SetState(GameState.Paused);
        Time.timeScale = 0f; // останавливает физику и таймеры, что завязаны на timeScale
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame() // снимает с паузы, возвращает время и прячет меню паузы
    {
        if (CurrentState != GameState.Paused) return;

        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        SetState(GameState.Playing);
    }

    public void RestartLevel() // сбрасывает время и перезагружает текущую сцену
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu() // сбрасывает время и переходит в сцену главного меню
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void ResolvePanelsIfMissing() // запасной поиск панелей по имени, если не заданы в инспекторе
    {
        // работает только для уже активных объектов с такими именами
        if (gameOverPanel == null)
            gameOverPanel = GameObject.Find("GameOverPanel");
        if (victoryPanel == null)
            victoryPanel = GameObject.Find("VictoryPanel");
        if (pausePanel == null)
            pausePanel = GameObject.Find("PausePanel");
    }

    private IEnumerator ShowPanelAfterDelay(GameObject panel, float delay) // ждёт delay секунд и включает панель
    {
        Debug.Log($"[GM] Ждём {delay} сек перед показом {(panel != null ? panel.name : "NULL")}");
        yield return new WaitForSecondsRealtime(delay); // не зависит от Time.timeScale
        Debug.Log($"[GM] Показываем панель {(panel != null ? panel.name : "NULL")}");
        if (panel != null)
            panel.SetActive(true);
    }

    private void SetState(GameState newState) // обновляет CurrentState и рассылает событие подписчикам
    {
        CurrentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }
}
