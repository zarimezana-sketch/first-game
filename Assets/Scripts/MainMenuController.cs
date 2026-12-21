using UnityEngine;
using UnityEngine.SceneManagement; // загрузка сцены игры
using UnityEngine.UI;// работа с Image для иконки звука
using TMPro; // работа с TextMeshProUGUI для текста кнопки

// управление глвного меню игры, звук и выход
public class MainMenuController : MonoBehaviour
{//настройки в инспекторе
    [SerializeField] private string gameSceneName = "MainLevel"; // имя стартовой сцены 
    [SerializeField] private TextMeshProUGUI soundButtonLabel; // текст на кнопке звука
    [SerializeField] private Image soundButtonImage; // картинка на кнопке звука
    [SerializeField] private Sprite soundOnSprite; // картинка для включённого звука
    [SerializeField] private Sprite soundOffSprite;// картинка для выключенного звука

    private bool isMuted; // текущее состояние

    private void Start() // загружает сохранённый статус звука и сразу применяет его к UI и AudioListener
    {
        isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
        ApplySoundState();
    }

    public void PlayGame() // сбрасывает масштаб времени и запускает сцену игры
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void ToggleSound() // переключает звук, сохраняет в PlayerPrefs и обновляет кнопку
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplySoundState();
    }

    public void QuitGame() // выходит из игры
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void ApplySoundState() // применяет громкость, спрайт и подпись кнопки звука
    {
        AudioListener.volume = isMuted ? 0f : 1f;

        if (soundButtonImage != null)
        {
            if (!isMuted && soundOnSprite != null)
            {
                soundButtonImage.sprite = soundOnSprite;
            }
            else if (isMuted && soundOffSprite != null)
            {
                soundButtonImage.sprite = soundOffSprite;
            }
        }

        if (soundButtonLabel != null)
        {
            soundButtonLabel.text = isMuted ? "Звук: Выкл" : "Звук: Вкл";
        }
    }
}
