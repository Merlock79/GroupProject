using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CheckpointManager : MonoBehaviour
{
    public readonly struct Checkpoint
    {
        public readonly Vector3 Position;
        public readonly PlayerMode Mode;

        public Checkpoint(Vector3 position, PlayerMode mode)
        {
            Position = position;
            Mode = mode;
        }
    }

    private static readonly List<Checkpoint> history = new List<Checkpoint>();
    private static string levelScenePath;
    private static CheckpointManager instance;

    [SerializeField, Min(0)] private int installationLimit = 3;

    private readonly List<GameObject> markers = new List<GameObject>();
    private InputAction setAction;
    private InputAction undoAction;

    public static CheckpointManager Instance => instance;
    public int Capacity => installationLimit;
    public int Remaining => Mathf.Max(0, Capacity - history.Count);
    public IReadOnlyList<Checkpoint> History => history;
    public static Checkpoint? Active => history.Count == 0 ? (Checkpoint?)null : history[history.Count - 1];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        history.Clear();
        levelScenePath = null;
        instance = null;
    }

    internal static void BeginLevel(string scenePath)
    {
        if (levelScenePath == scenePath) return;

        ClearRun();
        levelScenePath = scenePath;
    }

    private void Awake()
    {
        instance = this;
        setAction = new InputAction("Set Checkpoint", InputActionType.Button, "<Keyboard>/x");
        undoAction = new InputAction("Undo Checkpoint", InputActionType.Button, "<Keyboard>/z");
    }

    private void OnEnable()
    {
        setAction.performed += Set;
        undoAction.performed += Undo;
        setAction.Enable();
        undoAction.Enable();
        RebuildMarkers();
    }

    private void OnDisable()
    {
        setAction.performed -= Set;
        undoAction.performed -= Undo;
        setAction.Disable();
        undoAction.Disable();
        ClearMarkers();
    }

    private void OnDestroy()
    {
        setAction.Dispose();
        undoAction.Dispose();
        if (instance == this) instance = null;
    }

    private void Set(InputAction.CallbackContext context)
    {
        PlayerModeManager manager = PlayerModeManager.Instance;
        if (manager.CurrentPlayer == null || Remaining == 0) return;

        GameObject player = manager.CurrentPlayer;
        if ((player.TryGetComponent(out CubeController cube) && cube.IsDead) ||
            (player.TryGetComponent(out ShipController ship) && ship.IsDead)) return;

        Vector3 position = player.transform.position;
        history.Add(new Checkpoint(position, manager.CurrentMode));
        AddMarker(position);
    }

    private void Undo(InputAction.CallbackContext context)
    {
        if (history.Count == 0) return;

        history.RemoveAt(history.Count - 1);
        RebuildMarkers();
    }

    private void AddMarker(Vector3 position)
    {
        GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        marker.name = "Checkpoint Marker";
        marker.transform.SetParent(transform, false);
        marker.transform.position = position;
        marker.transform.localScale = new Vector3(0.8f, 0.12f, 0.8f);
        Collider markerCollider = marker.GetComponent<Collider>();
        markerCollider.enabled = false;
        Destroy(markerCollider);
        Renderer markerRenderer = marker.GetComponent<Renderer>();
        markerRenderer.material.color = Color.cyan;
        markers.Add(marker);
    }

    private void RebuildMarkers()
    {
        ClearMarkers();
        foreach (Checkpoint checkpoint in history)
        {
            AddMarker(checkpoint.Position);
        }
    }

    private void ClearMarkers()
    {
        foreach (GameObject marker in markers)
        {
            Destroy(marker.GetComponent<Renderer>().sharedMaterial);
            Destroy(marker);
        }
        markers.Clear();
    }

    public static void ClearRun()
    {
        history.Clear();
        if (instance != null) instance.ClearMarkers();
    }
}
