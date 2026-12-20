using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectUI : MonoBehaviour
{
    [Tooltip("Назви сцен рівнів по порядку. Мають збігатися з Build Settings.")]
    [SerializeField] private string[] levelScenes = { "Level 1", "Level 2", "Level 3", "Level 4" };
    [SerializeField] private UnityEngine.UI.Button[] levelButtons;

    public event Action Closed;

    private void OnEnable()
    {
        RefreshButtons();
        levelButtons[0].Select();
    }

    private void RefreshButtons()
    {
        for (int i = 0; i < levelButtons.Length; i++)
            levelButtons[i].interactable = i < levelScenes.Length && IsUnlocked(i);
    }

    private bool IsUnlocked(int index)
    {
        return index == 0 || LevelProgress.IsCompleted(levelScenes[index - 1]);
    }

    /// <summary>Для кнопок рівнів: OnClick → SelectLevel, в полі число 0, 1, ...</summary>
    public void SelectLevel(int index)
    {
        if (index < 0 || index >= levelScenes.Length)
        {
            Debug.LogError($"[LevelSelect] Немає рівня з індексом {index}");
            return;
        }

        if (!IsUnlocked(index)) return;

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

    /// <summary>Скидає відкриті рівні. Викликається з налаштувань.</summary>
    [ContextMenu("Reset Level Progress")]
    public void ResetAllProgress()
    {
        foreach (string scene in levelScenes) LevelProgress.Reset(scene);
        PlayerPrefs.Save();
        RefreshButtons();
        Debug.Log("[LevelSelect] Прогрес рівнів скинуто");
    }
}
