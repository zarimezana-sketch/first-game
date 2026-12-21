using System.Collections; // корутины для пошагового сценария катсцены
using UnityEngine;
using UnityEngine.SceneManagement; // переход на уровень после катсцены

// управляет постановкой вступительной катсцены, камерой, тревогой и пропуском сцены
public class StoryIntroCutscene : MonoBehaviour
{
    [Header("Переход после катсцены")]
    [SerializeField] private string nextSceneName = "Level_01"; // имя следующей сцены 
    [SerializeField] private bool canSkip = true; // разрешить пропуск по space/esc

    [Header("Паузы и тайминги")]
    [SerializeField] private float standStillAfterStopPause = 0.45f; //пауза после остановки героев
    [SerializeField] private float pauseAfterTurnBeforeStep = 0.25f; // пауза после разворота героя
    [SerializeField] private float pauseAfterStepBeforeAim = 0.2f; // пауза перед подъёмом ствола
    [SerializeField] private float pauseAfterAimBeforeRetreat = 0.15f; // пауза перед отходом конвоира

    [Header("Герой и ствол")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform heroWalkTarget;
    [SerializeField] private float heroWalkSpeed = 2.5f;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private string speedParam = "Speed";
    [SerializeField] private string hitTrigger = "Hurt";
    [SerializeField] private float hurtPause = 0.65f;
    [SerializeField] private bool hideGunDuringHurt = true; // скрыть ствол во время анимации урона
    [SerializeField] private string shootTrigger = "Attack";
    [SerializeField] private Transform gunPivot;
    [SerializeField] private Transform muzzlePoint;
    [SerializeField] private Vector2 muzzleFallbackLocalOffset = new Vector2(1.1f, 0.08f); // запасная точка ствола
    [SerializeField] private Vector2 gunStartLocalPos = new Vector2(0.275f, -0.079f);
    [SerializeField] private float gunStartZ = -33.622f;
    [SerializeField] private Vector2 gunAimLocalPos = new Vector2(0.35f, 0.32f);
    [SerializeField] private float gunAimZ = 0f;
    [SerializeField] private float gunMoveSpeed = 12f;
    [SerializeField] private Transform firstVillainHitPoint;

    [Header("Первый злодей (конвоир)")]
    [SerializeField] private Transform firstVillain;
    [SerializeField] private Transform villainWalkTarget;
    [SerializeField] private Transform villainStepForwardTarget;
    [SerializeField] private Transform villainStepBackTarget;
    [SerializeField] private float villainSpeed = 2.5f;
    [SerializeField] private Animator firstVillainAnimator;
    [SerializeField] private string villainDieTrigger = "Die";
    [SerializeField] private float villainDieDuration = 0.3f;
    [SerializeField] private GameObject firstVillainObject;

    [Header("Камера")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Transform cameraHeroView;
    [SerializeField] private Transform cameraButtonView;
    [SerializeField] private float cameraLerpSpeed = 5f;

    [Header("Второй злодей, кнопка и пуля")]
    [SerializeField] private Transform secondVillain;
    [SerializeField] private Transform buttonTargetPoint;
    [SerializeField] private float runnerSpeed = 4.5f;
    [SerializeField] private Animator secondVillainAnimator;
    [SerializeField] private string pressButtonTrigger = "PressButton";
    [SerializeField] private string runnerDieTrigger = "Die";
    [SerializeField] private float earlyBulletLeadTime = 0.18f; // за сколько секунд до кнопки пускать пулю с упреждением
    [SerializeField] private float runnerDieDuration = 0.3f;

    [Header("Пуля и тревога")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private Transform bulletTargetPoint;
    [SerializeField] private float bulletSpeed = 42f;
    [SerializeField] private GameObject alarmObject;
    [SerializeField] private float alarmBlinkInterval = 0.2f;

    private Coroutine storyRoutine; // основная корутина сценария
    private Coroutine alarmRoutine; // корутина мигания тревоги
    private bool alarmActive; // идёт ли сейчас тревога
    private bool isTransitioning; // защита от повторного запуска перехода на уровень

    private void Start() // ставит камеру на героя, прячет тревогу, задаёт стартовую позу ствола и запускает сцену
    {
        Time.timeScale = 1f;

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera != null && cameraHeroView != null)
        {
            mainCamera.transform.position = new Vector3(
                cameraHeroView.position.x,
                cameraHeroView.position.y,
                mainCamera.transform.position.z
            );
        }

        if (alarmObject != null)
        {
            alarmObject.SetActive(false);
        }

        ApplyGunPoseImmediate(gunStartLocalPos, gunStartZ);
        storyRoutine = StartCoroutine(PlayStory());
    }

    private void Update() // смотрит были ли нажаты клавищи для пропуска катсцены
    {
        if (!isTransitioning && canSkip && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape)))
        {
            SkipCutscene();
        }
    }

    public void SkipCutscene() // досрочно переводит на следующий уровень
    {
        if (isTransitioning) return;
        GoToNextScene();
    }

    private IEnumerator PlayStory() // основной сценарий катсцены от прохода героев до перехода на уровень
    {
        // герой и враг идут вперёд в стартовой позе ствола и полностью останавливаются
        ApplyGunPoseImmediate(gunStartLocalPos, gunStartZ);

        if (player != null && heroWalkTarget != null && firstVillain != null && villainWalkTarget != null)
        {
            yield return MoveTwoAlongX(
                player, playerAnimator, heroWalkTarget.position.x, heroWalkSpeed,
                firstVillain, firstVillainAnimator, villainWalkTarget.position.x, villainSpeed
            );
        }
        else if (firstVillain != null && villainWalkTarget != null)
        {
            yield return MoveAlongX(firstVillain, firstVillainAnimator, villainWalkTarget.position.x, villainSpeed);
        }

        SetSpeed(playerAnimator, 0f);
        SetSpeed(firstVillainAnimator, 0f);

        if (standStillAfterStopPause > 0f)
        {
            yield return new WaitForSeconds(standStillAfterStopPause);
        }

        // герой получает ранение. пушку скрывается, чтобы не накладывалась на спрайт урона
        if (hideGunDuringHurt && gunPivot != null)
        {
            gunPivot.gameObject.SetActive(false);
        }

        TriggerAnim(playerAnimator, hitTrigger);
        yield return new WaitForSeconds(hurtPause);

        if (gunPivot != null)
        {
            gunPivot.gameObject.SetActive(true);
            ApplyGunPoseImmediate(gunStartLocalPos, gunStartZ);
        }

        // герой разворачивается, враг подходит после чего герой поднимает пушку, враг отходит и происходит выстрел
        FlipToward(player, firstVillain);

        if (pauseAfterTurnBeforeStep > 0f)
        {
            yield return new WaitForSeconds(pauseAfterTurnBeforeStep);
        }

        if (firstVillain != null && villainStepForwardTarget != null)
        {
            yield return MoveAlongX(firstVillain, firstVillainAnimator, villainStepForwardTarget.position.x, villainSpeed * 0.85f);
        }

        if (pauseAfterStepBeforeAim > 0f)
        {
            yield return new WaitForSeconds(pauseAfterStepBeforeAim);
        }

        yield return MoveGunPoseTo(gunAimLocalPos, gunAimZ);

        if (pauseAfterAimBeforeRetreat > 0f)
        {
            yield return new WaitForSeconds(pauseAfterAimBeforeRetreat);
        }

        if (firstVillain != null && villainStepBackTarget != null)
        {
            yield return MoveAlongX(firstVillain, firstVillainAnimator, villainStepBackTarget.position.x, villainSpeed);
        }

        TriggerAnim(playerAnimator, shootTrigger);

        Vector3 shotStart = GetHeroMuzzleWorldPosition();
        Vector3 shotEnd = firstVillainHitPoint != null
            ? firstVillainHitPoint.position
            : (firstVillain != null
                ? new Vector3(firstVillain.position.x, shotStart.y, firstVillain.position.z)
                : shotStart + Vector3.left * 3f);

        if (bulletPrefab != null && firstVillain != null)
        {
            yield return FlyBullet(shotStart, shotEnd);
        }

        TriggerAnim(firstVillainAnimator, villainDieTrigger);
        yield return new WaitForSeconds(villainDieDuration);

        if (firstVillainObject != null)
        {
            firstVillainObject.SetActive(false);
        }

        yield return new WaitForSeconds(0.5f);

        // камера переводится на второго злодея.  он бежит, нажимает на тревогу и умирает от пули 
        if (mainCamera != null && cameraButtonView != null)
        {
            yield return MoveCameraTo(cameraButtonView.position);
        }

        if (secondVillain != null && buttonTargetPoint != null)
        {
            if (secondVillainAnimator != null)
            {
                secondVillainAnimator.applyRootMotion = false; // двигает вручную по x, чтобы анимация не сбивала путь
            }

            FlipToward(secondVillain, buttonTargetPoint);
            TriggerAnim(secondVillainAnimator, pressButtonTrigger);

            Coroutine bulletRoutine = null;
            bool alarmTriggered = false;

            while (Mathf.Abs(secondVillain.position.x - buttonTargetPoint.position.x) > 0.05f)
            {
                float remainingDist = Mathf.Abs(secondVillain.position.x - buttonTargetPoint.position.x);
                float estimatedTimeLeft = remainingDist / Mathf.Max(runnerSpeed, 0.01f);

                // синхрон по времени: пуля летит с заданной точки заранее, но тревога срабатывает только в самом конце
                if (!alarmTriggered && estimatedTimeLeft <= Mathf.Max(0.05f, earlyBulletLeadTime))
                {
                    alarmTriggered = true;
                    if (bulletPrefab != null && bulletSpawnPoint != null && bulletTargetPoint != null)
                    {
                        bulletRoutine = StartCoroutine(FlyBullet(bulletSpawnPoint.position, bulletTargetPoint.position));
                    }
                }

                float newX = Mathf.MoveTowards(
                    secondVillain.position.x,
                    buttonTargetPoint.position.x,
                    runnerSpeed * Time.deltaTime
                );
                secondVillain.position = new Vector3(newX, secondVillain.position.y, secondVillain.position.z);
                yield return null;
            }

            secondVillain.position = new Vector3(
                buttonTargetPoint.position.x,
                secondVillain.position.y,
                secondVillain.position.z
            );

            // тревога включается ровно когда злодей дошёл до кнопки
            StartAlarm();
            MusicManager.Instance?.SwitchToMainTrack();

            if (bulletRoutine != null)
            {
                yield return bulletRoutine;
            }
        }
        else
        {
            Coroutine bulletRoutine = TriggerAlarmAndBullet();
            if (bulletRoutine != null)
            {
                yield return bulletRoutine;
            }
        }

        TriggerAnim(secondVillainAnimator, runnerDieTrigger);
        yield return new WaitForSeconds(runnerDieDuration);

        if (secondVillain != null)
        {
            secondVillain.gameObject.SetActive(false);
        }

        yield return new WaitForSeconds(0.6f);

        if (mainCamera != null && cameraHeroView != null)
        {
            yield return MoveCameraTo(cameraHeroView.position);
            yield return new WaitForSeconds(0.4f);
        }

        GoToNextScene();
    }
//запасной вариант
    private Coroutine TriggerAlarmAndBullet() // сразу включает тревогу и пускает пулю
    {
        StartAlarm();
        if (bulletPrefab != null && bulletSpawnPoint != null && bulletTargetPoint != null)
        {
            return StartCoroutine(FlyBullet(bulletSpawnPoint.position, bulletTargetPoint.position));
        }
        return null;
    }

    private Vector3 GetHeroMuzzleWorldPosition() // возвращает мировую точку вылета пули у героя
    {
        if (muzzlePoint != null)
        {
            return muzzlePoint.position;
        }

        if (gunPivot != null)
        {
            return gunPivot.TransformPoint(new Vector3(muzzleFallbackLocalOffset.x, muzzleFallbackLocalOffset.y, 0f));
        }

        return player != null ? player.position + Vector3.up * 0.4f : Vector3.zero;
    }

    private IEnumerator MoveGunPoseTo(Vector2 targetLocalPos, float targetZ) // поднимает ствол 
    {
        if (gunPivot == null) yield break;

        Vector3 startLocalPos = gunPivot.localPosition;
        Vector3 goalLocalPos = new Vector3(targetLocalPos.x, targetLocalPos.y, startLocalPos.z);
        float startZ = NormalizeAngle(gunPivot.localEulerAngles.z);
        float progress = 0f;

        while (progress < 1f)
        {
            progress += Time.deltaTime * gunMoveSpeed;
            float t = Mathf.Clamp01(progress);

            Vector3 nextPos = Vector3.Lerp(startLocalPos, goalLocalPos, t);
            float nextZ = Mathf.LerpAngle(startZ, targetZ, t);

            gunPivot.localPosition = nextPos;
            SetGunAngleImmediate(nextZ);

            yield return null;
        }

        ApplyGunPoseImmediate(targetLocalPos, targetZ);
    }

    private void ApplyGunPoseImmediate(Vector2 localPos, float zAngle) // мгновенно ставит ствол в заданную позицию и угол
    {
        if (gunPivot == null) return;
        gunPivot.localPosition = new Vector3(localPos.x, localPos.y, gunPivot.localPosition.z);
        SetGunAngleImmediate(zAngle);
    }

    private IEnumerator MoveTwoAlongX( // параллельно ведёт двух персонажей к своим точкам 
        Transform a, Animator animA, float targetAX, float speedA,
        Transform b, Animator animB, float targetBX, float speedB)
    {
        SetSpeed(animA, 1f);
        SetSpeed(animB, 1f);

        while (true)
        {
            bool doneA = a == null || Mathf.Abs(a.position.x - targetAX) <= 0.05f;
            bool doneB = b == null || Mathf.Abs(b.position.x - targetBX) <= 0.05f;

            if (!doneA)
            {
                float nextX = Mathf.MoveTowards(a.position.x, targetAX, speedA * Time.deltaTime);
                a.position = new Vector3(nextX, a.position.y, a.position.z);
            }
            else
            {
                SetSpeed(animA, 0f);
            }

            if (!doneB)
            {
                float nextX = Mathf.MoveTowards(b.position.x, targetBX, speedB * Time.deltaTime);
                b.position = new Vector3(nextX, b.position.y, b.position.z);
            }
            else
            {
                SetSpeed(animB, 0f);
            }

            if (doneA && doneB) break;
            yield return null;
        }

        SetSpeed(animA, 0f);
        SetSpeed(animB, 0f);
    }

    private IEnumerator MoveAlongX(Transform target, Animator anim, float targetX, float speed) // ведёт один объект до цели
    {
        if (target == null) yield break;

        SetSpeed(anim, 1f);

        while (Mathf.Abs(target.position.x - targetX) > 0.05f)
        {
            float newX = Mathf.MoveTowards(target.position.x, targetX, speed * Time.deltaTime);
            target.position = new Vector3(newX, target.position.y, target.position.z);
            yield return null;
        }

        SetSpeed(anim, 0f);
        target.position = new Vector3(targetX, target.position.y, target.position.z);
    }

    private float NormalizeAngle(float angle) // переводит угол в диапазон [-180..180] для корректного lerpangle
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        return angle;
    }

    private void SetGunAngleImmediate(float zAngle) // задаёт локальный поворот ствола по z
    {
        if (gunPivot == null) return;
        Vector3 euler = gunPivot.localEulerAngles;
        euler.z = zAngle;
        gunPivot.localEulerAngles = euler;
    }

    private IEnumerator MoveCameraTo(Vector3 targetPos) // переводит камеру
    {
        if (mainCamera == null) yield break;

        Vector3 goal = new Vector3(targetPos.x, targetPos.y, mainCamera.transform.position.z);
        while (Vector3.Distance(mainCamera.transform.position, goal) > 0.05f)
        {
            mainCamera.transform.position = Vector3.Lerp(
                mainCamera.transform.position,
                goal,
                cameraLerpSpeed * Time.deltaTime
            );
            yield return null;
        }

        mainCamera.transform.position = goal;
    }

    private IEnumerator FlyBullet(Vector3 startPos, Vector3 endPos) // спавнит пулю, поворачивает по полёту и уничтожает у цели
    {
        GameObject bullet = Instantiate(bulletPrefab, startPos, Quaternion.identity);
        Vector2 dir = (endPos - startPos).normalized;
        if (dir.sqrMagnitude > 0.0001f)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            bullet.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        while (bullet != null && Vector2.Distance(bullet.transform.position, endPos) > 0.08f)
        {
            bullet.transform.position = Vector2.MoveTowards(
                bullet.transform.position,
                endPos,
                bulletSpeed * Time.deltaTime
            );
            yield return null;
        }

        if (bullet != null)
        {
            Destroy(bullet);
        }
    }

    private void StartAlarm() // включает мигание тревоги и переключает музыку на основной трек
    {
        if (alarmObject == null || alarmActive) return;
        alarmActive = true;
        MusicManager.Instance?.SwitchToMainTrack();
        alarmRoutine = StartCoroutine(AlarmBlinkRoutine());
    }

    private void StopAlarm() // останавливает мигание и выключает объект тревоги
    {
        alarmActive = false;
        if (alarmRoutine != null)
        {
            StopCoroutine(alarmRoutine);
            alarmRoutine = null;
        }
        if (alarmObject != null)
        {
            alarmObject.SetActive(false);
        }
    }

    private IEnumerator AlarmBlinkRoutine() // циклически включает и выключает объект тревоги
    {
        float interval = Mathf.Max(0.02f, alarmBlinkInterval);
        while (alarmActive && alarmObject != null)
        {
            alarmObject.SetActive(true);
            yield return new WaitForSeconds(interval);
            if (!alarmActive || alarmObject == null) yield break;
            alarmObject.SetActive(false);
            yield return new WaitForSeconds(interval);
        }
    }

    private void FlipToward(Transform actor, Transform target) // разворачивает персонажа лицом к цели по 
    {
        if (actor == null || target == null) return;
        Vector3 scale = actor.localScale;
        float dir = Mathf.Sign(target.position.x - actor.position.x);
        if (dir != 0f)
        {
            scale.x = Mathf.Abs(scale.x) * dir;
            actor.localScale = scale;
        }
    }

    private void SetSpeed(Animator anim, float value) // задаёт float-параметр скорости в аниматоре
    {
        if (anim == null || string.IsNullOrEmpty(speedParam)) return;
        if (HasParameter(anim, speedParam, AnimatorControllerParameterType.Float))
        {
            anim.SetFloat(speedParam, value);
        }
    }

    private void TriggerAnim(Animator anim, string triggerName) // запускает trigger в аниматоре
    {
        if (anim == null || string.IsNullOrEmpty(triggerName)) return;
        if (HasParameter(anim, triggerName, AnimatorControllerParameterType.Trigger))
        {
            anim.SetTrigger(triggerName);
        }
    }

    private bool HasParameter(Animator anim, string paramName, AnimatorControllerParameterType type) // проверяет наличие нужного параметра у аниматора
    {
        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == paramName && param.type == type)
            {
                return true;
            }
        }
        return false;
    }

    private void GoToNextScene() // гасит тревогу, останавливает сценарий и грузит следующую сцену
    {
        if (isTransitioning) return;
        isTransitioning = true;

        StopAlarm();
        MusicManager.Instance?.SwitchToMainTrack();
        if (storyRoutine != null)
        {
            StopCoroutine(storyRoutine);
            storyRoutine = null;
        }

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene("Level_01");
        }
    }
}
