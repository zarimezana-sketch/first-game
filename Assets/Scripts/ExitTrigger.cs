using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitTrigger : MonoBehaviour
{
    [SerializeField] private string nextSceneName = "Level_02";
    [SerializeField] private float delayBeforeLoad = 1.4f;

    private bool _triggered;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_triggered || !other.CompareTag("Player")) return;
        _triggered = true;

        Time.timeScale = 1f;
        Invoke(nameof(LoadNext), delayBeforeLoad);
    }

    private void LoadNext()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}