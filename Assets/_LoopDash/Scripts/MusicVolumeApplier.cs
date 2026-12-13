using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicVolumeApplier : MonoBehaviour
{
    private AudioSource source;
    private float baseVolume;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        baseVolume = source.volume;
    }

    private void OnEnable()
    {
        MusicSettings.Changed += Apply;
        Apply();
    }

    private void OnDisable() => MusicSettings.Changed -= Apply;

    private void Apply() => source.volume = baseVolume * MusicSettings.Effective;
}