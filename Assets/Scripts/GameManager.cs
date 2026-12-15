using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        Paused,
        GameOver,
        Victory
    }

    public static GameManager Instance { get; private set; }

    [Header("Задержки перед показом экранов")]
    [SerializeField] private float gameOverDelay = 1.2f;
    [SerializeField] private float victoryDelay = 1.4f;

    [Header("Панели UI")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject pausePanel;

    [Header("Названия сцен")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public GameState CurrentState { get; private set; } = GameState.Playing;

    public event Action<GameState> OnGameStateChanged;

    private Coroutine endStateRoutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
        SetState(GameState.Playing);

        ResolvePanelsIfMissing();

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (victoryPanel != null) victoryPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void Update()
    {
        bool escapePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

        if (escapePressed)
        {
            if (CurrentState == GameState.Playing)
                PauseGame();
            else if (CurrentState == GameState.Paused)
                ResumeGame();
        }
    }

    public void TriggerGameOver()
    {
        Debug.Log($"[GM] TriggerGameOver вызван. State={CurrentState}, Panel={(gameOverPanel != null ? gameOverPanel.name : "NULL")}, Delay={gameOverDelay}");

        if (CurrentState != GameState.Playing && CurrentState != GameState.Paused)
        {
            Debug.LogWarning($"[GM] Выход из TriggerGameOver — неверное состояние: {CurrentState}");
            return;
        }

        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);

        SetState(GameState.GameOver);

        if (endStateRoutine != null) StopCoroutine(endStateRoutine);
        endStateRoutine = StartCoroutine(ShowPanelAfterDelay(gameOverPanel, gameOverDelay));
    }

    public void TriggerVictory()
    {
        if (CurrentState != GameState.Playing && CurrentState != GameState.Paused)
            return;

        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);

        SetState(GameState.Victory);

        if (endStateRoutine != null) StopCoroutine(endStateRoutine);
        endStateRoutine = StartCoroutine(ShowPanelAfterDelay(victoryPanel, victoryDelay));
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing) return;

        SetState(GameState.Paused);
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused) return;

        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        SetState(GameState.Playing);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void ResolvePanelsIfMissing()
    {
        if (gameOverPanel == null)
            gameOverPanel = GameObject.Find("GameOverPanel");
        if (victoryPanel == null)
            victoryPanel = GameObject.Find("VictoryPanel");
        if (pausePanel == null)
            pausePanel = GameObject.Find("PausePanel");
    }

    private IEnumerator ShowPanelAfterDelay(GameObject panel, float delay)
    {
        Debug.Log($"[GM] Ждём {delay} сек перед показом {(panel != null ? panel.name : "NULL")}");
        yield return new WaitForSecondsRealtime(delay);
        Debug.Log($"[GM] Показываем панель {(panel != null ? panel.name : "NULL")}");
        if (panel != null)
            panel.SetActive(true);
    }

    private void SetState(GameState newState)
    {
        CurrentState = newState;
        OnGameStateChanged?.Invoke(newState);
    }
}