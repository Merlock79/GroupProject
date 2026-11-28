using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows whether the active cube can spend its extra jump charge.</summary>
public sealed class JumpChargeUI : MonoBehaviour
{
    [SerializeField] private CubeMovement movement;
    [SerializeField] private Image cellImage;
    [SerializeField] private Image chargeIcon;
    [SerializeField] private Sprite chargedCellSprite;
    [SerializeField] private Sprite emptyCellSprite;

    private bool hasDisplayedState;
    private bool displayedCharge;

    private void OnEnable()
    {
        ResolveVisuals();
        ResolveMovement();
        Refresh();
    }

    private void Update()
    {
        ResolveMovement();
        Refresh();
    }

    private void ResolveVisuals()
    {
        if (cellImage == null) cellImage = GetComponent<Image>();
        if (chargeIcon == null)
        {
            Transform iconTransform = transform.Find("JumpIcon");
            if (iconTransform != null) chargeIcon = iconTransform.GetComponent<Image>();
        }
    }

    private void ResolveMovement()
    {
        PlayerModeManager manager = PlayerModeManager.Instance;
        if (manager != null)
        {
            CubeMovement currentMovement = manager.CurrentPlayer != null
                ? manager.CurrentPlayer.GetComponent<CubeMovement>()
                : null;
            if (movement != currentMovement) movement = currentMovement;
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

        if (chargeIcon != null) chargeIcon.enabled = hasCharge;
        if (cellImage != null)
        {
            Sprite stateSprite = hasCharge ? chargedCellSprite : emptyCellSprite;
            if (stateSprite != null) cellImage.sprite = stateSprite;
        }

        displayedCharge = hasCharge;
        hasDisplayedState = true;
    }
}
