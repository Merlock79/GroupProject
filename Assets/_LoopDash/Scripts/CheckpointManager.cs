using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CheckpointManager : MonoBehaviour
{
    public struct Checkpoint { public Vector3 Position; public PlayerMode Mode; public Checkpoint(Vector3 p, PlayerMode m) { Position = p; Mode = m; } }
    private static readonly List<Checkpoint> history = new List<Checkpoint>();
    private static int remaining = -1;
    [SerializeField, Min(0)] private int installationLimit = 3;
    [SerializeField] private float markerHeight = 1f;
    private readonly List<GameObject> markers = new List<GameObject>();
    private InputAction setAction, undoAction;
    public int Remaining => remaining;
    public IReadOnlyList<Checkpoint> History => history;
    public static Checkpoint? Active => history.Count == 0 ? (Checkpoint?)null : history[history.Count - 1];
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] private static void ResetStatics() { history.Clear(); remaining = -1; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] private static void EnsurePresent()
    {
        if (FindObjectOfType<CheckpointManager>() == null)
            new GameObject("CheckpointManager").AddComponent<CheckpointManager>();
    }
    private void Awake() { if (remaining < 0) remaining = installationLimit; setAction = new InputAction("Set Checkpoint", binding: "<Keyboard>/x"); undoAction = new InputAction("Undo Checkpoint", binding: "<Keyboard>/z"); }
    private void OnEnable() { setAction.performed += Set; undoAction.performed += Undo; setAction.Enable(); undoAction.Enable(); RebuildMarkers(); }
    private void OnDisable() { setAction.performed -= Set; undoAction.performed -= Undo; setAction.Disable(); undoAction.Disable(); }
    private void OnDestroy() { setAction.Dispose(); undoAction.Dispose(); }
    private void Set(InputAction.CallbackContext _) { var pm = PlayerModeManager.Instance; if (pm == null || pm.CurrentPlayer == null || remaining <= 0) return; var t = pm.CurrentPlayer.transform; history.Add(new Checkpoint(t.position, pm.CurrentMode)); remaining--; AddMarker(t.position); }
    private void Undo(InputAction.CallbackContext _) { if (history.Count == 0) return; history.RemoveAt(history.Count - 1); remaining = Mathf.Max(0, remaining); if (markers.Count > 0) { Destroy(markers[markers.Count - 1]); markers.RemoveAt(markers.Count - 1); } }
    private void AddMarker(Vector3 position) { var marker = GameObject.CreatePrimitive(PrimitiveType.Cylinder); marker.name = "Checkpoint Marker"; marker.transform.position = position + Vector3.up * markerHeight; marker.transform.localScale = new Vector3(.8f,.12f,.8f); Destroy(marker.GetComponent<Collider>()); var r = marker.GetComponent<Renderer>(); r.material.color = Color.cyan; markers.Add(marker); }
    private void RebuildMarkers() { foreach (var m in markers) if (m != null) Destroy(m); markers.Clear(); foreach (var cp in history) AddMarker(cp.Position); }
    public static void ClearRun() { history.Clear(); remaining = -1; }
}
