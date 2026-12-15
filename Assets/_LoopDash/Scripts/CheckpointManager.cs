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

    [SerializeField] private Level level;
    [SerializeField] private UpgradeDefinition countUpgrade;
    [SerializeField] private UpgradeDefinition rewardUpgrade;

    private readonly List<GameObject> markers = new List<GameObject>();
    private InputAction setAction;
    private InputAction restartAction;
    private bool runEnded;

    public static CheckpointManager Instance => instance;
    public int Capacity { get; private set; }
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
        CheckpointCountEffect effect = (CheckpointCountEffect)countUpgrade.Effect;
        Capacity = effect.GetCapacity(ProgressionManager.Instance.GetActiveLevel(countUpgrade));
        setAction = new InputAction("Set Checkpoint", InputActionType.Button, "<Keyboard>/x");
        restartAction = new InputAction("Restart Level", InputActionType.Button, "<Keyboard>/z");
    }

    private void OnEnable()
    {
        Level.LevelCompleted += HandleLevelCompleted;
        setAction.performed += Set;
        restartAction.performed += Restart;
        setAction.Enable();
        restartAction.Enable();
        RebuildMarkers();
    }

    private void OnDisable()
    {
        Level.LevelCompleted -= HandleLevelCompleted;
        setAction.performed -= Set;
        restartAction.performed -= Restart;
        setAction.Disable();
        restartAction.Disable();
        ClearMarkers();
    }

    private void OnDestroy()
    {
        setAction.Dispose();
        restartAction.Dispose();
        if (instance == this) instance = null;
    }

    private void HandleLevelCompleted(Level completedLevel)
    {
        if (runEnded || completedLevel != level) return;

        runEnded = true;
        CheckpointRewardEffect effect = (CheckpointRewardEffect)rewardUpgrade.Effect;
        int rewardLevel = ProgressionManager.Instance.GetActiveLevel(rewardUpgrade);
        int bonus = Remaining * effect.GetCoinsPerCheckpoint(rewardLevel);
        if (bonus > 0)
            CoinStorage.AddCoins(bonus);
    }

    private void Set(InputAction.CallbackContext context)
    {
        PlayerModeManager manager = PlayerModeManager.Instance;
        if (runEnded || Remaining == 0 || manager.CurrentPlayer == null) return;

        GameObject player = manager.CurrentPlayer;
        if ((player.TryGetComponent(out CubeController cube) && cube.IsDead) ||
            (player.TryGetComponent(out ShipController ship) && ship.IsDead)) return;

        Vector3 position = player.transform.position;
        history.Add(new Checkpoint(position, manager.CurrentMode));
        AddMarker(position);
    }

    private void Restart(InputAction.CallbackContext context)
    {
        if (runEnded) return;

        runEnded = true;
        level.RestartLevel();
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
