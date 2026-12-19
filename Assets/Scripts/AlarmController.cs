using UnityEngine;
using UnityEngine.UI;
//контроллер тревоги, просто
public class AlarmController : MonoBehaviour
{
    [Header("Звук")]
    [SerializeField] private AudioSource alarmAudio;
    [SerializeField] private AudioClip alarmClip;

    [Header("Визуал (опционально)")]
    [SerializeField] private Image alarmOverlay;
    [SerializeField] private Color activeColor = new Color(1f, 0f, 0f, 0.25f);
    [SerializeField] private float blinkInterval = 0.4f;

    [Header("Автозапуск")]
    [SerializeField] private bool playOnStart = true;

    private bool _isActive;
    private float _timer;
    private bool _blinkState;

    private void Awake()
    {
        if (alarmAudio == null)
            alarmAudio = GetComponent<AudioSource>();

        ApplyOverlayState(false);
    }

    private void Start()
    {
        if (playOnStart)
            StartAlarm();
    }

    private void Update()
    {
        if (!_isActive || alarmOverlay == null) return;

        _timer += Time.unscaledDeltaTime;
        if (_timer >= blinkInterval)
        {
            _timer = 0f;
            _blinkState = !_blinkState;
            ApplyOverlayState(_blinkState);
        }
    }

    public void StartAlarm()
    {
        _isActive = true;
        _timer = 0f;
        _blinkState = true;

        ApplyOverlayState(true);

        if (alarmAudio != null)
        {
            alarmAudio.loop = true;
            if (alarmClip != null) alarmAudio.clip = alarmClip;
            if (!alarmAudio.isPlaying) alarmAudio.Play();
        }
    }

    public void StopAlarm()
    {
        _isActive = false;
        _timer = 0f;
        _blinkState = false;

        if (alarmAudio != null && alarmAudio.isPlaying)
            alarmAudio.Stop();

        ApplyOverlayState(false);
    }

    private void ApplyOverlayState(bool visible)
    {
        if (alarmOverlay == null) return;

        alarmOverlay.color = visible
            ? activeColor
            : new Color(activeColor.r, activeColor.g, activeColor.b, 0f);
    }

    private void OnDisable()
    {
        StopAlarm();
    }
}