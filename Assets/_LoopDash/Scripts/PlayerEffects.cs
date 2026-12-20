using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class PlayerEffects : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private Material trailMaterial;
    [SerializeField] private Color trailColor;

    private void Awake()
    {
        Transform exhaust = new GameObject("Exhaust").transform;
        exhaust.SetParent(transform, false);
        exhaust.localPosition = new Vector3(-0.35f, 0f, 0.12f);

        TrailRenderer trail = exhaust.gameObject.AddComponent<TrailRenderer>();
        trail.sharedMaterial = trailMaterial;
        trail.shadowCastingMode = ShadowCastingMode.Off;
        trail.receiveShadows = false;
        trail.time = 0.42f;
        trail.minVertexDistance = 0.04f;
        trail.numCornerVertices = 3;
        trail.startWidth = 0.58f;
        trail.endWidth = 0f;
        trail.startColor = trailColor;
        trail.endColor = new Color(0.3f, 0.15f, 1f, 0f);
    }

    public IEnumerator PlayFinish(Vector3 destination)
    {
        Quaternion rotation = visual.localRotation;
        Vector3 scale = visual.localScale;
        Vector3 origin = visual.localPosition;
        Vector3 target = transform.InverseTransformPoint(destination);
        const float duration = 0.62f;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.deltaTime)
        {
            float t = elapsed / duration;
            float collapse = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.24f, 1f, t));
            visual.localPosition = Vector3.Lerp(origin, target, t * (2f - t));
            visual.localRotation = rotation * Quaternion.Euler(0f, 0f, -360f * t * t);
            visual.localScale = scale * (1f + 0.22f * Mathf.Sin(t * Mathf.PI)) * (1f - collapse);
            yield return null;
        }
    }
}
