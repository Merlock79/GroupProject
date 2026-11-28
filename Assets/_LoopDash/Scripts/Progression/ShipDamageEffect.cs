using System.Globalization;
using UnityEngine;

[CreateAssetMenu(menuName = "Loop Runner/Progression/Effects/Ship Damage")]
public sealed class ShipDamageEffect : UpgradeEffect
{
    [SerializeField, Min(0f)] private float baseDamage = 1f;
    [SerializeField, Min(0f)] private float damagePerLevel = 1f;

    public float GetDamage(int level)
    {
        return baseDamage + damagePerLevel * level;
    }

    public override string FormatValue(int level)
    {
        return GetDamage(level).ToString("0.##", CultureInfo.InvariantCulture) + " damage";
    }
}
