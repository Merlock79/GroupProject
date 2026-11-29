using System;
using UnityEngine;

public sealed class ShipWeapon : MonoBehaviour
{
    [SerializeField] private ShipBullet bulletPrefab;
    [SerializeField] private Transform muzzle;
    [SerializeField] private UpgradeDefinition unlockUpgrade;
    [SerializeField] private UpgradeDefinition damageUpgrade;
    [SerializeField] private UpgradeDefinition bulletCountUpgrade;
    [SerializeField, Min(0f)] private float cooldown = 0.3f;
    [SerializeField] private float[] shotAngles = { 0f, -15f, 15f, -30f, 30f };

    private float nextAllowedTime;
    private ShipWeaponUnlockEffect unlockEffect;
    private ShipDamageEffect damageEffect;
    private ShipBulletCountEffect bulletCountEffect;

    public bool IsUnlocked => unlockEffect.IsUnlocked(ProgressionManager.Instance.GetActiveLevel(unlockUpgrade));
    public bool IsReady => isActiveAndEnabled && IsUnlocked && Time.time >= nextAllowedTime;
    public float CooldownRemaining => Mathf.Max(0f, nextAllowedTime - Time.time);
    public float CooldownProgress
    {
        get
        {
            if (!IsUnlocked) return 0f;
            return cooldown <= 0f ? 1f : Mathf.Clamp01(1f - CooldownRemaining / cooldown);
        }
    }

    private void Awake()
    {
        if (unlockUpgrade == null || !(unlockUpgrade.Effect is ShipWeaponUnlockEffect weaponUnlockEffect))
            throw new InvalidOperationException("ShipWeapon needs a ShipWeaponUnlockUpgrade with a ShipWeaponUnlockEffect.");

        unlockEffect = weaponUnlockEffect;

        if (damageUpgrade == null || !(damageUpgrade.Effect is ShipDamageEffect effect))
            throw new InvalidOperationException("ShipWeapon needs a ShipDamageUpgrade with a ShipDamageEffect.");

        damageEffect = effect;

        if (bulletCountUpgrade == null || !(bulletCountUpgrade.Effect is ShipBulletCountEffect countEffect))
            throw new InvalidOperationException("ShipWeapon needs a ShipBulletCountUpgrade with a ShipBulletCountEffect.");

        bulletCountEffect = countEffect;
        if (shotAngles == null || shotAngles.Length < bulletCountEffect.GetBulletCount(bulletCountUpgrade.MaxLevel))
            throw new InvalidOperationException("ShipWeapon needs one configured shot angle for each projectile count level.");
    }

    public bool Shoot()
    {
        if (!IsReady)
            return false;

        nextAllowedTime = Time.time + cooldown;
        ProgressionManager progression = ProgressionManager.Instance;
        int damageLevel = progression.GetActiveLevel(damageUpgrade);
        int bulletCountLevel = progression.GetActiveLevel(bulletCountUpgrade);
        float currentDamage = damageEffect.GetDamage(damageLevel);
        int projectileCount = bulletCountEffect.GetBulletCount(bulletCountLevel);
        for (int i = 0; i < projectileCount; i++)
        {
            Vector3 direction = Quaternion.AngleAxis(shotAngles[i], Vector3.forward) * muzzle.right;
            ShipBullet bullet = Instantiate(bulletPrefab, muzzle.position, Quaternion.identity);
            bullet.Initialize(direction, currentDamage, transform);
        }

        return true;
    }
}
