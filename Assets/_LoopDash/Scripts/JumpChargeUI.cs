using TMPro;
using UnityEngine;

/// <summary>Shows whether the active cube can spend its extra jump charge.</summary>
public sealed class JumpChargeUI : MonoBehaviour
{
    [SerializeField] private CubeMovement movement;
    [SerializeField] private UnityEngine.UI.Image fillImage;
    [SerializeField] private TMP_Text statusLabel;
    [SerializeField] private Color availableColor = new Color(1f, 0.72f, 0.16f);
    [SerializeField] private Color emptyColor = new Color(0.12f, 0.16f, 0.23f);

    private GameObject resolvedPlayer;
    private bool hasDisplayedState;
    private bool displayedCharge;

    private void OnEnable()
    {
        hasDisplayedState = false;
        ResolveMovement();
        Refresh();
    }

    private void Update()
    {
        ResolveMovement();
        Refresh();
    }

    private void ResolveMovement()
    {
        PlayerModeManager manager = PlayerModeManager.Instance;
        if (manager != null)
        {
            if (resolvedPlayer == manager.CurrentPlayer) return;

            resolvedPlayer = manager.CurrentPlayer;
            movement = resolvedPlayer != null
                ? resolvedPlayer.GetComponent<CubeMovement>()
                : null;
        }
        else if (movement == null)
        {
            movement = FindAnyObjectByType<CubeMovement>();
        }
    }

    private void Refresh()
    {
        bool hasCharge = movement != null && movement.HasExtraJump;
        if (hasDisplayedState && displayedCharge == hasCharge) return;

        fillImage.color = hasCharge ? availableColor : emptyColor;
        statusLabel.text = hasCharge ? "1/1" : "0/1";

        displayedCharge = hasCharge;
        hasDisplayedState = true;
    }
}
