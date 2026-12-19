using System.Collections;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [Header("Треки по порядку")]
    [SerializeField] private AudioClip trackBeforeAlarm; // 1-й трек (до нажатия кнопки/тревоги)
    [SerializeField] private AudioClip trackMainGame;    // 2-й трек (на всю остальную игру)
    [SerializeField] private float volume = 0.6f;

    private AudioSource audioSource;
    private bool isMuted;

    private void Awake()
    {
        // Гарантируем, что музыкальный менеджер только один и не уничтожается при смене сцен
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // 2D-звук
        audioSource.volume = volume;
        audioSource.mute = isMuted;
    }

    private void Start()
    {
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence()
    {
        // 1. Играем первый трек один раз
        if (trackBeforeAlarm != null)
        {
            audioSource.loop = false;
            audioSource.clip = trackBeforeAlarm;
            audioSource.Play();

            // Ждём, пока он полностью доиграет
            yield return new WaitWhile(() => audioSource.isPlaying);
        }

        // 2. Сразу после него запускаем второй трек по кругу
        if (trackMainGame != null)
        {
            audioSource.loop = true;
            audioSource.clip = trackMainGame;
            audioSource.Play();
        }
    }

    // Если нужно переключить на 2-й трек принудительно (например, из катсцены в момент нажатия кнопки)
    public void SwitchToMainTrack()
    {
        if (trackMainGame == null) return;
        if (audioSource.clip == trackMainGame && audioSource.isPlaying) return;

        StopAllCoroutines();
        audioSource.loop = true;
        audioSource.clip = trackMainGame;
        audioSource.Play();
    }

    // Вызов из твоей кнопки звука в MainMenu
    public void SetMute(bool muted)
    {
        isMuted = muted;
        if (audioSource != null)
        {
            audioSource.mute = isMuted;
        }
    }
}