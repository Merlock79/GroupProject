using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectUI : MonoBehaviour
{
    [Tooltip("Назви сцен рівнів по порядку. Мають збігатися з Build Settings.")]
    [SerializeField] private string[] levelScenes = { "TestLevel", "Level2" };
    [SerializeField] private UnityEngine.UI.Button firstLevelButton;

    public event Action Closed;

    private void OnEnable()
    {
        if (firstLevelButton != null) firstLevelButton.Select();
    }

    /// <summary>Для кнопок рівнів: OnClick → SelectLevel, в полі число 0, 1, ...</summary>
    public void SelectLevel(int index)
    {
        if (index < 0 || index >= levelScenes.Length)
        {
            Debug.LogError($"[LevelSelect] Немає рівня з індексом {index}");
            return;
        }

        // Рівень відкритий, якщо він перший або попередній пройдено. Інакше клік мовчки ігнорується.
        if (index > 0 && !LevelProgress.IsCompleted(levelScenes[index - 1])) return;

        string scene = levelScenes[index];
        if (!Application.CanStreamedLevelBeLoaded(scene))
        {
            Debug.LogError($"[LevelSelect] Сцену '{scene}' не знайдено в Build Settings.");
            return;
        }

        Level.ResetAttempts();
        CheckpointManager.ClearRun();
        SceneManager.LoadScene(scene);
    }

    /// <summary>Для кнопки «Назад».</summary>
    public void Close()
    {
        gameObject.SetActive(false);
        Closed?.Invoke();
    }

    [ContextMenu("Reset Level Progress")]
    private void ResetProgress()
    {
        foreach (string scene in levelScenes) LevelProgress.Reset(scene);
        Debug.Log("[LevelSelect] Прогрес рівнів скинуто");
    }
}