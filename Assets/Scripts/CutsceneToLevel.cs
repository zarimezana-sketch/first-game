using UnityEngine;
using UnityEngine.SceneManagement;

public class CutsceneToLevel : MonoBehaviour
{
    [SerializeField] private string levelSceneName = "Level_01";
    [SerializeField] private float duration = 4f;
    [SerializeField] private bool allowSkip = true;

    private float _timer;
    private bool _loading;

    private void Update()
    {
        if (_loading) return;

        if (allowSkip && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape)))
        {
            GoToLevel();
            return;
        }

        _timer += Time.deltaTime;
        if (_timer >= duration)
        {
            GoToLevel();
        }
    }

    public void GoToLevel()
    {
        if (_loading) return;
        _loading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelSceneName);
    }
}