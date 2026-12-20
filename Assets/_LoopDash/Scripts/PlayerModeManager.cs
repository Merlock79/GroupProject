using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerMode { Cube, Ship }

[RequireComponent(typeof(CheckpointManager))]
public class PlayerModeManager : MonoBehaviour
{
    public static PlayerModeManager Instance { get; private set; }
    public event Action<GameObject> OnPlayerChanged;

    [SerializeField] private GameObject cubePrefab;
    [SerializeField] private GameObject shipPrefab;
    [SerializeField] private Transform startPoint;
    [SerializeField] private PlayerMode startMode = PlayerMode.Cube;
    [SerializeField] private bool debugModeSwitching = true;

    public PlayerMode CurrentMode { get; private set; }
    public GameObject CurrentPlayer { get; private set; }
    private int lastSwapFrame = -1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        CheckpointManager.BeginLevel(gameObject.scene.path);

        GameObject existing = GameObject.FindGameObjectWithTag("Player");
        CheckpointManager.Checkpoint? checkpoint = CheckpointManager.Active;
        Vector3 position = checkpoint.HasValue ? checkpoint.Value.Position : startPoint != null ? startPoint.position : existing != null ? existing.transform.position : transform.position;
        Quaternion rotation = existing != null ? existing.transform.rotation : startPoint != null ? startPoint.rotation : Quaternion.identity;
        CurrentMode = checkpoint.HasValue ? checkpoint.Value.Mode : startMode;
        GameObject prefab = GetPrefab(CurrentMode);
        if (prefab == null)
        {
            Debug.LogError($"PlayerModeManager: {startMode} prefab is not assigned", this);
            return;
        }
        CurrentPlayer = Instantiate(prefab, position, rotation);
        if (existing != null)
        {
            existing.SetActive(false);
            Destroy(existing);
        }
        ValidatePlayer(CurrentPlayer);
        OnPlayerChanged?.Invoke(CurrentPlayer);
    }

    private void Update()
    {
        if (!debugModeSwitching) return;
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame) SetMode(PlayerMode.Cube);
        if (Keyboard.current != null && Keyboard.current.f2Key.wasPressedThisFrame) SetMode(PlayerMode.Ship);
    }

    public void SetMode(PlayerMode mode)
    {
        if (CurrentPlayer != null) SetMode(mode, CurrentPlayer.transform.position);
    }

    public void SetMode(PlayerMode mode, Vector3 position)
    {
        if (!isActiveAndEnabled) return;
        if (mode == CurrentMode || lastSwapFrame == Time.frameCount || CurrentPlayer == null) return;
        if ((CurrentPlayer.TryGetComponent(out CubeController cube) && cube.IsDead) ||
            (CurrentPlayer.TryGetComponent(out ShipController ship) && ship.IsDead)) return;
        GameObject prefab = GetPrefab(mode);
        if (prefab == null) return;

        lastSwapFrame = Time.frameCount;
        Quaternion rotation = CurrentPlayer.transform.rotation;
        GameObject oldPlayer = CurrentPlayer;
        CurrentPlayer = Instantiate(prefab, position, rotation);
        CurrentMode = mode;
        oldPlayer.SetActive(false);
        Destroy(oldPlayer);
        ValidatePlayer(CurrentPlayer);
        OnPlayerChanged?.Invoke(CurrentPlayer);
        MeshBurst.ChangeMode(prefab, position, mode);
    }

    private GameObject GetPrefab(PlayerMode mode) => mode == PlayerMode.Cube ? cubePrefab : shipPrefab;

    private void ValidatePlayer(GameObject player)
    {
        if (!player.CompareTag("Player"))
            Debug.LogError($"{player.name} prefab must use the Player tag", player);
        if (player.GetComponent<HazardDetector>() == null)
            Debug.LogError($"{player.name} prefab needs a HazardDetector", player);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
