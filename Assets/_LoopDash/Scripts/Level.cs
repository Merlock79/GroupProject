using System.Collections;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Level : MonoBehaviour
{
    public static event Action<Level> LevelCompleted;
    public static event Action<Level> FinishAnimationCompleted;
    [Header("Посилання")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform finishPoint;

    [Header("Перезапуск")]
    [SerializeField, Min(0f)] private float restartDelay = 1f;

    [Header("Прогрес")]
    [SerializeField] private bool logProgress = true;

    private static int deathCount;

    private HazardDetector hazardDetector;
    private InputAction returnToMenuAction;
    private bool deathHandled;
    private bool finished;

    private float startX;
    private int lastLoggedPercent = -1;

    public float Progress { get; private set; }
    public int Attempts => deathCount + 1;

    public static void ResetAttempts() => deathCount = 0;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        deathCount = 0;
        LevelCompleted = null;
        FinishAnimationCompleted = null;
    }

    private void Awake()
    {
        returnToMenuAction = new InputAction("Return to Menu", InputActionType.Button, "<Keyboard>/escape");
    }

    private void OnEnable()
    {
        returnToMenuAction.performed += ReturnToMenu;
        returnToMenuAction.Enable();

        if (PlayerModeManager.Instance != null)
        {
            PlayerModeManager.Instance.OnPlayerChanged -= HandlePlayerChanged;
            PlayerModeManager.Instance.OnPlayerChanged += HandlePlayerChanged;
            if (PlayerModeManager.Instance.CurrentPlayer != null)
                HandlePlayerChanged(PlayerModeManager.Instance.CurrentPlayer);
            return;
        }

        InitializePlayer(player != null ? player.gameObject : null);
    }

    private void HandlePlayerChanged(GameObject newPlayer) => InitializePlayer(newPlayer);

    private void InitializePlayer(GameObject newPlayer)
    {
        if (hazardDetector != null) hazardDetector.OnHazardDetected -= HandleHazard;
        player = newPlayer != null ? newPlayer.transform : null;
        hazardDetector = newPlayer != null ? newPlayer.GetComponent<HazardDetector>() : null;
        if (player == null || hazardDetector == null)
        {
            Debug.LogError("Level: active player or HazardDetector is missing", this);
            return;
        }
        hazardDetector.OnHazardDetected += HandleHazard;
    }

    private void Start()
    {
        // Scene Awake ordering is unspecified, so bind again once every manager has awoken.
        if (PlayerModeManager.Instance != null)
        {
            PlayerModeManager.Instance.OnPlayerChanged -= HandlePlayerChanged;
            PlayerModeManager.Instance.OnPlayerChanged += HandlePlayerChanged;
            HandlePlayerChanged(PlayerModeManager.Instance.CurrentPlayer);
        }

        if (player == null || finishPoint == null)
        {
            Debug.LogError("Level: призначте Player і FinishPoint в Inspector", this);
            enabled = false;
            return;
        }

        startX = player.position.x;
        if (finishPoint.position.x <= startX)
        {
            Debug.LogError("Level: FinishPoint має бути правіше за старт гравця по X", this);
            enabled = false;
            return;
        }

        Progress = 0f;
        lastLoggedPercent = -1;
    }

    private void OnDisable()
    {
        if (PlayerModeManager.Instance != null)
            PlayerModeManager.Instance.OnPlayerChanged -= HandlePlayerChanged;
        returnToMenuAction.Disable();
        returnToMenuAction.performed -= ReturnToMenu;
        if (hazardDetector != null)
            hazardDetector.OnHazardDetected -= HandleHazard;
    }

    private void OnDestroy()
    {
        returnToMenuAction.Dispose();
    }

    private void ReturnToMenu(InputAction.CallbackContext context)
    {
        StopAllCoroutines();
        deathCount = 0;
        CheckpointManager.ClearRun();
        SceneManager.LoadScene("MainMenu");
    }

    private void HandleHazard(GameObject hazard)
    {
        if (deathHandled || finished) return;
        deathHandled = true;

        deathCount++;
        Debug.Log($"Смерть №{deathCount} (від {hazard.name}), прогрес {Progress:F0}%. Перезапуск через {restartDelay} с");

        StartCoroutine(RestartAfterDelay());
    }

    private IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSeconds(restartDelay);
        ReloadCurrentScene();
    }

    public void RestartLevel()
    {
        StopAllCoroutines();
        finished = true;
        deathCount = 0;
        CheckpointManager.ClearRun();
        ReloadCurrentScene();
    }

    private static void ReloadCurrentScene()
    {
        var activeScene = SceneManager.GetActiveScene();
        if (activeScene.buildIndex >= 0)
        {
            SceneManager.LoadScene(activeScene.buildIndex);
            return;
        }

#if UNITY_EDITOR
        // Test scenes are often opened directly in the editor and are not included
        // in Build Settings, so their buildIndex is -1. Reload them by asset path.
        if (!string.IsNullOrEmpty(activeScene.path))
        {
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(
                activeScene.path,
                new LoadSceneParameters(LoadSceneMode.Single));
            return;
        }
#endif

        Debug.LogError($"Cannot reload scene '{activeScene.name}': it is not included in Build Settings.");
    }

    private void Update()
    {
        if (player == null || finishPoint == null) return;
        UpdateProgress();

        if (finished || deathHandled) return;

        if (player.position.x >= finishPoint.position.x)
        {
            finished = true;
            Debug.Log("Перемога! Рівень пройдено.");
            LevelProgress.MarkCompleted(SceneManager.GetActiveScene().name);
            LevelCompleted?.Invoke(this);
            StartCoroutine(FinishRun());
        }
    }

    private IEnumerator FinishRun()
    {
        if (PlayerModeManager.Instance != null)
            PlayerModeManager.Instance.enabled = false;

        player.GetComponent<Collider>().enabled = false;
        foreach (MonoBehaviour behaviour in player.GetComponents<MonoBehaviour>())
        {
            if (behaviour is not PlayerEffects)
                behaviour.enabled = false;
        }

        if (player.TryGetComponent(out PlayerEffects effects))
            yield return effects.PlayFinish(finishPoint.position);

        player.gameObject.SetActive(false);
        finishPoint.gameObject.SetActive(false);
        FinishAnimationCompleted?.Invoke(this);
    }

    private void UpdateProgress()
    {
        float finishX = finishPoint.position.x;
        float t = Mathf.InverseLerp(startX, finishX, player.position.x);
        Progress = t * 100f;

        if (!logProgress) return;

        int percent = Mathf.FloorToInt(Progress);
        if (percent != lastLoggedPercent)
        {
            lastLoggedPercent = percent;
            Debug.Log($"Прогрес: {percent}%");
        }
    }

    private void OnDrawGizmos()
    {
        if (finishPoint == null) return;
        Gizmos.color = Color.green;
        Vector3 p = finishPoint.position;
        Gizmos.DrawLine(p + Vector3.down * 20f, p + Vector3.up * 20f);
    }
}
