using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup menuControls;
    [SerializeField] private ProgressionTreeUI progressionTree;
    [SerializeField] private UnityEngine.UI.Button progressionButton;

    [Header("Вибір рівня")]
    [SerializeField] private LevelSelectUI levelSelect;
    [SerializeField] private UnityEngine.UI.Button playButton;

    private void OnEnable()
    {
        progressionTree.Closed += RestoreMenuControls;
        if (levelSelect != null) levelSelect.Closed += RestoreFromLevelSelect;
    }

    private void OnDisable()
    {
        progressionTree.Closed -= RestoreMenuControls;
        if (levelSelect != null) levelSelect.Closed -= RestoreFromLevelSelect;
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

    public void Exit()
    {
        Application.Quit();
    }
}