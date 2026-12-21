using System.Collections; // нужен для корутины последовательного проигрывания треков
using UnityEngine;

// управляет фоновой музыкой между сценами и переключает треки по событию
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; } // единственный плеер на весь проект

    [Header("Треки по порядку")]
    [SerializeField] private AudioClip trackBeforeAlarm; // 1 трек до нажатия тревоги
    [SerializeField] private AudioClip trackMainGame;    // 2 трек на всю остальную игру
    [SerializeField] private float volume = 0.6f;// громкость фоновой музыки

    private AudioSource audioSource; // компонент воспроизведения звука
    private bool isMuted;// флаг отключения музыки

    private void Awake() // защита от дублей. сохраненяет между сценами и настройка AudioSource
    {
        // гарантирует что музыкальный менеджер только один и не уничтожается при смене сцен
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
        audioSource.spatialBlend = 0f; 
        audioSource.volume = volume;
        audioSource.mute = isMuted;
    }

    private void Start() // запускает очередь треков при старте
    {
        StartCoroutine(PlaySequence());
    }

    private IEnumerator PlaySequence() // проигрывает первый трек один раз, затем зацикливает второй
    {
        // играет первый трек один раз
        if (trackBeforeAlarm != null)
        {
            audioSource.loop = false;
            audioSource.clip = trackBeforeAlarm;
            audioSource.Play();

            // ждет пока он полностью доиграет
            yield return new WaitWhile(() => audioSource.isPlaying);
        }

        // сразу после него запускается второй трек по кругу
        if (trackMainGame != null)
        {
            audioSource.loop = true;
            audioSource.clip = trackMainGame;
            audioSource.Play();
        }
    }

    //если нужно переключить на 2 трек принудительно когда пропустили катсцену
    public void SwitchToMainTrack()
    {
        if (trackMainGame == null) return;
        if (audioSource.clip == trackMainGame && audioSource.isPlaying) return;

        StopAllCoroutines(); // обрывает ожидание 1 трека, чтобы не переключило обратно
        audioSource.loop = true;
        audioSource.clip = trackMainGame;
        audioSource.Play();
    }

    // вызов из кнопки звука в MainMenu
    public void SetMute(bool muted)
    {
        isMuted = muted;
        if (audioSource != null)
        {
            audioSource.mute = isMuted;
        }
    }
}
