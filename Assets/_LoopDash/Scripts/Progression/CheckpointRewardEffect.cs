using UnityEngine;

[CreateAssetMenu(menuName = "Loop Runner/Progression/Effects/Checkpoint Reward")]
public sealed class CheckpointRewardEffect : UpgradeEffect
{
    [SerializeField, Min(0)] private int coinsPerLevel = 5;

    public int GetCoinsPerCheckpoint(int level)
    {
        return coinsPerLevel * level;
    }

    public override string FormatValue(int level)
    {
        return $"+{GetCoinsPerCheckpoint(level)} coins";
    }
}
