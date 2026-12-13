using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup menuControls;
    [SerializeField] private ProgressionTreeUI progressionTree;
    [SerializeField] private UnityEngine.UI.Button progressionButton;

    [Header("Вибір рівня")]
    [SerializeField] private LevelSelectUI levelSelect;
    [SerializeField] private UnityEngine.UI.Button playButton;

    [Header("Налаштування")]
    [SerializeField] private SettingsUI settings;
    [SerializeField] private UnityEngine.UI.Button settingsButton;

    private void OnEnable()
    {
        progressionTree.Closed += RestoreMenuControls;
        if (levelSelect != null) levelSelect.Closed += RestoreFromLevelSelect;
        if (settings != null) settings.Closed += RestoreFromSettings;
    }

    private void OnDisable()
    {
        progressionTree.Closed -= RestoreMenuControls;
        if (levelSelect != null) levelSelect.Closed -= RestoreFromLevelSelect;
        if (settings != null) settings.Closed -= RestoreFromSettings;
    }

    public void AddTestMoney()
    {
        CoinStorage.AddCoins(100f);
    }

    public void OpenProgression()
    {
        menuControls.interactable = false;
        progressionTree.gameObject.SetActive(true);
    }

    private void RestoreMenuControls()
    {
        menuControls.interactable = true;
        progressionButton.Select();
    }

    /// <summary>Велика кнопка Play: відкриває панель вибору рівня.</summary>
    public void Play()
    {
        if (levelSelect == null)
        {
            Debug.LogError("[MainMenu] Призначте Level Select в Inspector.");
            return;
        }

        menuControls.interactable = false;
        levelSelect.gameObject.SetActive(true);
    }

    private void RestoreFromLevelSelect()
    {
        menuControls.interactable = true;
        if (playButton != null) playButton.Select();
    }

    /// <summary>Кнопка-шестерня: відкриває панель налаштувань.</summary>
    public void OpenSettings()
    {
        if (settings == null)
        {
            Debug.LogError("[MainMenu] Призначте Settings в Inspector.");
            return;
        }

        menuControls.interactable = false;
        settings.gameObject.SetActive(true);
    }

    private void RestoreFromSettings()
    {
        menuControls.interactable = true;
        if (settingsButton != null) settingsButton.Select();
    }

    public void Exit()
    {
        Application.Quit();
    }
}