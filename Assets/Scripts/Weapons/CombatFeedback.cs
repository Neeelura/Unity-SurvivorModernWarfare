using UnityEngine;

/// <summary>
/// 攻击反馈管理
/// </summary>
public sealed class CombatFeedback
{
    private readonly DamagePopup damagePopup;
    private readonly WeaponVFX weaponVFX;

    public CombatFeedback(DamagePopup damagePopup, WeaponVFX weaponVFX)
    {
        this.damagePopup = damagePopup ??
            throw new System.ArgumentNullException(nameof(damagePopup));
        this.weaponVFX = weaponVFX ??
            throw new System.ArgumentNullException(nameof(weaponVFX));
    }

    /// <summary>
    /// 显示伤害飘字
    /// </summary>
    public void ShowDamage(Vector3 position, int damage, bool isCritical)
    {
        damagePopup.ShowDamage(position, damage, isCritical);
    }

    /// <summary>
    /// 普通子弹特效
    /// </summary>
    public void FireBullet(GameObject prefab, Vector3 start, Vector3 end)
    {
        weaponVFX.FireBullet(prefab, start, end);
    }

    /// <summary>
    /// 火箭筒特效
    /// </summary>
    public void FireRocket(GameObject bulletPrefab, GameObject explosionPrefab, Vector3 start, Vector3 end)
    {
        weaponVFX.FireRocket(bulletPrefab, explosionPrefab, start, end);
    }

    /// <summary>
    /// 火焰特效
    /// </summary>
    public void FireFlame(GameObject prefab, Vector3 start, Vector3 target)
    {
        weaponVFX.FireFlame(prefab, start, target);
    }
}
