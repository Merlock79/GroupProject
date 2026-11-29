using UnityEngine;

public sealed class AbilityCooldownUI : MonoBehaviour
{
    [SerializeField] private GameObject explosionIndicator;
    [SerializeField] private GameObject shootingIndicator;

    private PlayerModeManager modeManager;

    private void OnEnable()
    {
        BindManager();
    }

    private void Start()
    {
        // The HUD can be enabled before the scene's player manager has awoken.
        BindManager();
    }

    private void OnDisable()
    {
        if (modeManager != null)
            modeManager.OnPlayerChanged -= HandlePlayerChanged;
    }

    private void BindManager()
    {
        if (modeManager != null)
            modeManager.OnPlayerChanged -= HandlePlayerChanged;

        modeManager = PlayerModeManager.Instance;
        if (modeManager != null)
            modeManager.OnPlayerChanged += HandlePlayerChanged;

        RefreshVisibility();
    }

    private void HandlePlayerChanged(GameObject player)
    {
        RefreshVisibility();
    }

    private void RefreshVisibility()
    {
        bool isShip = modeManager != null && modeManager.CurrentMode == PlayerMode.Ship;
        explosionIndicator.SetActive(!isShip);
        shootingIndicator.SetActive(isShip);
    }
}
