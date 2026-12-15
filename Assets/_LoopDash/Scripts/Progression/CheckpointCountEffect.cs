using UnityEngine;

[CreateAssetMenu(menuName = "Loop Runner/Progression/Effects/Checkpoint Count")]
public sealed class CheckpointCountEffect : UpgradeEffect
{
    public int GetCapacity(int level)
    {
        return level;
    }

    public override string FormatValue(int level)
    {
        return GetCapacity(level).ToString();
    }
}
