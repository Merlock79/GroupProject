using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [Header("Музыка")]
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Slider volumeSlider;

    [Header("Сброс сохранений")]
    [SerializeField] private Button resetButton;
    [Tooltip("Необязательно: панелька 'Точно сбросить?' с кнопками Да/Нет.")]
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private Button confirmYesButton;
    [SerializeField] private Button confirmNoButton;
    [SerializeField] private LevelSelectUI levelSelect;

    [Header("Панель")]
    [SerializeField] private Button closeButton;

    public event Action Closed;

    private void OnEnable()
    {
        // Подставляем сохранённые значения, не вызывая обработчики
        musicToggle.SetIsOnWithoutNotify(MusicSettings.Enabled);
        volumeSlider.SetValueWithoutNotify(MusicSettings.Volume);
        volumeSlider.interactable = MusicSettings.Enabled;
        if (confirmPanel != null) confirmPanel.SetActive(false);

        musicToggle.onValueChanged.AddListener(OnToggleChanged);
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        resetButton.onClick.AddListener(OnResetPressed);
        closeButton.onClick.AddListener(Close);
        if (confirmYesButton != null) confirmYesButton.onClick.AddListener(ResetSaves);
        if (confirmNoButton != null) confirmNoButton.onClick.AddListener(HideConfirm);

        musicToggle.Select();
    }

    private void OnDisable()
    {
        musicToggle.onValueChanged.RemoveListener(OnToggleChanged);
        volumeSlider.onValueChanged.RemoveListener(OnVolumeChanged);
        resetButton.onClick.RemoveListener(OnResetPressed);
        closeButton.onClick.RemoveListener(Close);
        if (confirmYesButton != null) confirmYesButton.onClick.RemoveListener(ResetSaves);
        if (confirmNoButton != null) confirmNoButton.onClick.RemoveListener(HideConfirm);
    }

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;

        if (confirmPanel != null && confirmPanel.activeSelf) HideConfirm();
        else Close();
    }

    private void OnToggleChanged(bool on)
    {
        MusicSettings.Enabled = on;
        volumeSlider.interactable = on;
    }

    private void OnVolumeChanged(float value) => MusicSettings.Volume = value;

    public void AddTestMoney()
    {
        CoinStorage.AddCoins(100f);
    }

    private void OnResetPressed()
    {
        if (confirmPanel != null) confirmPanel.SetActive(true);
        else ResetSaves();
    }

    private void HideConfirm()
    {
        if (confirmPanel != null) confirmPanel.SetActive(false);
        resetButton.Select();
    }

    private void ResetSaves()
    {
        // Порядок важен: сначала монеты, потом дерево, чтобы UI прокачки обновился уже с нулём монет
        CoinStorage.ResetCoins();
        ProgressionManager.Instance?.ResetProgression();

        if (levelSelect != null) levelSelect.ResetAllProgress();
        else Debug.LogWarning("[Settings] Не назначен Level Select: открытые уровни не сброшены.");

        PlayerPrefs.Save();
        Debug.Log("[Settings] Сохранения сброшены");
        HideConfirm();
    }

    private void Close()
    {
        gameObject.SetActive(false);
        Closed?.Invoke();
    }
}
