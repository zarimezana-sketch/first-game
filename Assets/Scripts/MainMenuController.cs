using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "MainLevel";
    [SerializeField] private TextMeshProUGUI soundButtonLabel;
    [SerializeField] private Image soundButtonImage;
    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    private bool isMuted;

    private void Start()
    {
        isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
        ApplySoundState();
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void ToggleSound()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplySoundState();
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void ApplySoundState()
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