using TMPro;
using UnityEngine;

public sealed class ShipWeaponCooldownUI : MonoBehaviour
{
    [SerializeField] private UnityEngine.UI.Image fillImage;
    [SerializeField] private TMP_Text statusLabel;

    private GameObject resolvedPlayer;
    private ShipWeapon weapon;
    private RectTransform fillRect;

    private void Awake()
    {
        fillRect = fillImage.rectTransform;
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        PlayerModeManager manager = PlayerModeManager.Instance;
        GameObject player = manager != null ? manager.CurrentPlayer : null;
        if (player != resolvedPlayer)
        {
            resolvedPlayer = player;
            weapon = player != null ? player.GetComponent<ShipWeapon>() : null;
        }

        bool hasWeapon = weapon != null && weapon.isActiveAndEnabled;
        float progress = hasWeapon ? weapon.CooldownProgress : 0f;
        fillRect.anchorMax = new Vector2(progress, 1f);

        if (!hasWeapon)
            statusLabel.text = "—";
        else if (weapon.IsReady)
            statusLabel.text = "ГОТОВО";
        else
            statusLabel.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }
}
