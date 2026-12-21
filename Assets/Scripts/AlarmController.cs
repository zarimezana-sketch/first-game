using UnityEngine;
using UnityEngine.UI; // нужно для работы с UI Image

// контроллер тревоги (мигание)
public class AlarmController : MonoBehaviour
{// поля для inspector
    [Header("Визуал")]
    [SerializeField] private Image alarmOverlay; //ссылка на UI Image поверх экрана
    [SerializeField] private Color activeColor = new Color(1f, 0f, 0f, 0.25f); //цвет и прозрачность
    [SerializeField] private float blinkInterval = 0.4f; //интервал мигания

    [Header("Автозапуск")]
    [SerializeField] private bool playOnStart = true; 
// внутреннее состояние
    private bool _isActive; //активность тревоги
    private float _timer;// счетчик времени
    private bool _blinkState;//текущая фаза

    private void Awake()
    {//сразу включен красный фон
        ApplyOverlayState(false);
    }

    private void Start() //автозапуск
    {
        if (playOnStart)
            StartAlarm();
    }

    private void Update() //цикл который запускает каждый кадр
    {
        if (!_isActive || alarmOverlay == null) return; //проверка если тревога активна или картинка не привязана

        _timer += Time.unscaledDeltaTime; //секнудомер , тревога работает даже при паузе
        if (_timer >= blinkInterval)
        {
            _timer = 0f;
            _blinkState = !_blinkState;
            ApplyOverlayState(_blinkState);
        }
    }

    public void StartAlarm()// показывает обьект сразу, чтоб не было в начале большой паузы
    {
        _isActive = true;
        _timer = 0f;
        _blinkState = true;

        ApplyOverlayState(true);
    }

    public void StopAlarm() //выключает тревогу и убирает подсветку
    {
        _isActive = false;
        _timer = 0f;
        _blinkState = false;

        ApplyOverlayState(false);
    }

    private void ApplyOverlayState(bool visible) //меняет только прозрачность, не трогая сам цвет
    {
        if (alarmOverlay == null) return;

        alarmOverlay.color = visible
            ? activeColor
            : new Color(activeColor.r, activeColor.g, activeColor.b, 0f);
    }

    private void OnDisable() //гасит тревогу при переходе на след уровень
    {
        StopAlarm();
    }
}