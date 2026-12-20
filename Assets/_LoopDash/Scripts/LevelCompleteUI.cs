using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Shows the completion panel when the active level raises its completion event.</summary>
public class LevelCompleteUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text attemptsLabel;
    [SerializeField] private Button retryButton;

    [Header("Наступний рівень")]
    [SerializeField] private Button nextLevelButton;
    [Tooltip("Назва сцени наступного рівня. Порожньо = кнопка прихована (останній рівень).")]
    [SerializeField] private string nextSceneName;

    private Level completedLevel;

    private void OnEnable()
    {
        if (panel != null) panel.SetActive(false);
        Level.FinishAnimationCompleted += HandleLevelCompleted;
        if (retryButton != null) retryButton.onClick.AddListener(RetryLevel);

        if (nextLevelButton != null)
        {
            nextLevelButton.gameObject.SetActive(!string.IsNullOrEmpty(nextSceneName));
            nextLevelButton.onClick.AddListener(LoadNextLevel);
        }
    }

    private void OnDisable()
    {
        Level.FinishAnimationCompleted -= HandleLevelCompleted;
        if (retryButton != null) retryButton.onClick.RemoveListener(RetryLevel);
        if (nextLevelButton != null) nextLevelButton.onClick.RemoveListener(LoadNextLevel);
    }

    private void HandleLevelCompleted(Level level)
    {
        completedLevel = level;
        if (attemptsLabel != null)
            attemptsLabel.text = $"Витрачено спроб: {level.Attempts}";
        if (panel != null) panel.SetActive(true);
    }

    private void RetryLevel()
    {
        if (completedLevel != null) completedLevel.RestartLevel();
    }

    private void LoadNextLevel()
    {
        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError($"[LevelComplete] Сцену '{nextSceneName}' не знайдено в Build Settings.");
            return;
        }

        Level.ResetAttempts();
        CheckpointManager.ClearRun();
        SceneManager.LoadScene(nextSceneName);
    }
}
