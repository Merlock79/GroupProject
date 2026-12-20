using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class GameModePortal : MonoBehaviour
{
    [SerializeField] private PlayerMode targetMode;
    [SerializeField] private Renderer portalVisual;
    [SerializeField] private Color cubeColor = new Color(0.2f, 1f, 0.35f, 1f);
    [SerializeField] private Color shipColor = new Color(0.65f, 0.25f, 1f, 1f);

    public PlayerMode TargetMode { get => targetMode; set => targetMode = value; }
    private BoxCollider opening;

    private void Awake()
    {
        opening = GetComponent<BoxCollider>();
        MaterialPropertyBlock properties = new MaterialPropertyBlock();
        properties.SetColor("_Color", targetMode == PlayerMode.Cube ? cubeColor : shipColor);
        properties.SetFloat("_Ship", targetMode == PlayerMode.Ship ? 1f : 0f);
        portalVisual.SetPropertyBlock(properties);
    }

    private void OnTriggerStay(Collider other)
    {
        PlayerModeManager manager = PlayerModeManager.Instance;
        if (manager == null || manager.CurrentPlayer == null || manager.CurrentMode == targetMode) return;
        if (other.transform.root.gameObject != manager.CurrentPlayer) return;
        // The nose touches the trigger before the player's center enters the gate.
        Vector3 center = other.bounds.center;
        if (!opening.bounds.Contains(center)) return;

        // The cube needs more clearance than the ship at either edge.
        if (targetMode == PlayerMode.Cube)
            center.y = Mathf.Clamp(center.y, opening.bounds.min.y + 0.5f, opening.bounds.max.y - 0.5f);

        manager.SetMode(targetMode, center);
    }
}
