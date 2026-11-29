using UnityEngine;

[CreateAssetMenu(menuName = "Loop Runner/Progression/Effects/Ship Bullet Count")]
public sealed class ShipBulletCountEffect : UpgradeEffect
{
    private const int BaseBulletCount = 1;
    private const int BulletsPerLevel = 1;
    private const int MaximumBulletCount = 5;

    public int GetBulletCount(int level)
    {
        return Mathf.Clamp(BaseBulletCount + BulletsPerLevel * level, BaseBulletCount, MaximumBulletCount);
    }

    public override string FormatValue(int level)
    {
        int count = GetBulletCount(level);
        return count == 1 ? "1 bullet" : $"{count} bullets";
    }
}
