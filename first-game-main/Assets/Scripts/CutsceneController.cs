using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class CutsceneController : MonoBehaviour
{
    public string nextSceneName = "Level_1_Factory";
    public float delayBeforeStart = 5f; // Сколько секунд висит заставка

    void Start()
    {
        StartCoroutine(WaitAndLoad());
    }

    IEnumerator WaitAndLoad()
    {
        // Ждем 5 секунд, чтобы игрок прочитал текст/посмотрел на картинку
        yield return new WaitForSeconds(delayBeforeStart);
        SceneManager.LoadScene(nextSceneName);
    }

    // Если игрок хочет пропустить катсцену
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}