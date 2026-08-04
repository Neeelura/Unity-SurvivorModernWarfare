using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 武器战斗相关
/// </summary>
public sealed class WeaponCombat
{
    private readonly PlayerController player;
    private readonly PlayerStats playerStats;
    private readonly CombatFeedback combatFeedback;
    private readonly Collider[] hitResults = new Collider[20];

    public WeaponCombat(PlayerController player, PlayerStats playerStats, CombatFeedback combatFeedback)
    {
        this.player = player ?? throw new System.ArgumentNullException(nameof(player));
        this.playerStats = playerStats ??
            throw new System.ArgumentNullException(nameof(playerStats));
        this.combatFeedback = combatFeedback ??
            throw new System.ArgumentNullException(nameof(combatFeedback));
    }

    /// <summary>
    /// 每帧调用，判断是否可以执行攻击
    /// </summary>
    public void Tick(IReadOnlyList<WeaponSlot> slots, float deltaTime)
    {
        for (int i = 0; i < slots.Count; i++)
        {
            WeaponSlot slot = slots[i];
            if (slot == null || slot.weaponData == null)
                continue;

            slot.cooldownTimer -= deltaTime;

            if (slot.cooldownTimer <= 0f && ExecuteWeapon(slot))
                slot.cooldownTimer = slot.GetAttackInterval();
        }
    }

    /// <summary>
    /// 执行攻击
    /// </summary>
    private bool ExecuteWeapon(WeaponSlot slot)
    {
        WeaponData weapon = slot.weaponData;
        // 计算武器范围
        float effectiveRange = playerStats.CalculateAttackRange(weapon.attackRange);
        // 寻找范围内最近目标
        Transform nearestEnemy = FindNearestEnemy(effectiveRange);

        if (nearestEnemy == null)
            return false;

        // 根据武器类型不同执行不同攻击效果
        switch (weapon.weaponEffect)
        {
            case WeaponEffect.Penetrate:
                ExecutePenetrate(slot, nearestEnemy, effectiveRange);
                break;
            case WeaponEffect.Scatter:
                ExecuteScatter(slot, effectiveRange);
                break;
            case WeaponEffect.AOE:
                ExecuteAOE(slot, nearestEnemy.position);
                break;
            case WeaponEffect.DOT:
                ExecuteDOT(slot, nearestEnemy);
                break;
            default:
                ExecuteSingleTarget(slot, nearestEnemy);
                break;
        }

        return true;
    }

    // 计算最终伤害
    private int CalculateFinalDamage(WeaponSlot slot, out bool isCritical)
    {
        return playerStats.CalculateDamage(slot.GetBaseDamage(), out isCritical);
    }

    /// <summary>
    /// 单体攻击
    /// </summary>
    private void ExecuteSingleTarget(WeaponSlot slot, Transform target)
    {
        int damage = CalculateFinalDamage(slot, out bool isCritical);
        IDamageable damageable = target.GetComponent<IDamageable>();
        damageable?.TakeDamage(damage, target.position);
        combatFeedback.ShowDamage(target.position, damage, isCritical);
        combatFeedback.FireBullet(slot.weaponData.bulletPrefab, player.transform.position, target.position);
    }

    /// <summary>
    /// 穿透攻击
    /// </summary>
    private void ExecutePenetrate(WeaponSlot slot, Transform firstTarget, float effectiveRange)
    {
        WeaponData weapon = slot.weaponData;
        Vector3 direction = (firstTarget.position - player.transform.position).normalized;

        int hitCount = Physics.OverlapSphereNonAlloc(
            player.transform.position,
            effectiveRange,
            hitResults,
            player.enemyLayers);

        List<(IDamageable damageable, Vector3 position)> penetrated = new List<(IDamageable, Vector3)>();

        for (int i = 0; i < hitCount; i++)
        {
            Vector3 enemyPosition = hitResults[i].transform.position;
            Vector3 toEnemy = enemyPosition - player.transform.position;
            float dot = Vector3.Dot(toEnemy.normalized, direction);

            if (dot > 0.7f)
            {
                IDamageable damageable = hitResults[i].GetComponent<IDamageable>();
                if (damageable != null)
                    penetrated.Add((damageable, enemyPosition));
            }

            if (penetrated.Count >= weapon.effectParam)
                break;
        }

        int damage = CalculateFinalDamage(slot, out bool isCritical);

        for (int i = 0; i < penetrated.Count; i++)
        {
            penetrated[i].damageable.TakeDamage(damage, penetrated[i].position);
            combatFeedback.ShowDamage(penetrated[i].position, damage, isCritical);
            combatFeedback.FireBullet(slot.weaponData.bulletPrefab, player.transform.position, penetrated[i].position);
        }
    }

    /// <summary>
    /// 范围攻击
    /// </summary>
    private void ExecuteScatter(WeaponSlot slot, float effectiveRange)
    {
        WeaponData weapon = slot.weaponData;

        int hitCount = Physics.OverlapSphereNonAlloc(
            player.transform.position,
            effectiveRange,
            hitResults,
            player.enemyLayers);

        int damage = CalculateFinalDamage(slot, out bool isCritical);
        int hitCountSoFar = 0;
        List<Vector3> hitPositions = new List<Vector3>();

        for (int i = 0; i < hitCount && hitCountSoFar < weapon.effectParam; i++, hitCountSoFar++)
        {
            IDamageable damageable = hitResults[i].GetComponent<IDamageable>();
            if (damageable == null)
                continue;

            Vector3 position = hitResults[i].transform.position;
            damageable.TakeDamage(damage, position);
            combatFeedback.ShowDamage(position, damage, isCritical);
            hitPositions.Add(position);
        }

        for (int i = 0; i < weapon.effectParam; i++)
        {
            Vector3 target;

            if (i < hitPositions.Count)
            {
                target = hitPositions[i];
            }
            else
            {
                Vector3 randomDirection =
                    Quaternion.Euler(0, Random.Range(-30f, 30f), 0) *
                    player.transform.forward;
                target = player.transform.position + randomDirection * effectiveRange;
            }

            combatFeedback.FireBullet(slot.weaponData.bulletPrefab, player.transform.position, target);
        }
    }

    /// <summary>
    /// AOE 攻击
    /// </summary>
    private void ExecuteAOE(WeaponSlot slot, Vector3 center)
    {
        WeaponData weapon = slot.weaponData;

        int hitCount = Physics.OverlapSphereNonAlloc(
            center,
            weapon.effectParam,
            hitResults,
            player.enemyLayers);

        int damage = CalculateFinalDamage(slot, out bool isCritical);

        for (int i = 0; i < hitCount; i++)
        {
            IDamageable damageable = hitResults[i].GetComponent<IDamageable>();
            damageable?.TakeDamage(damage, hitResults[i].transform.position);
            combatFeedback.ShowDamage(hitResults[i].transform.position, damage, isCritical);
        }

        combatFeedback.FireRocket(
            slot.weaponData.bulletPrefab,
            slot.weaponData.explosionPrefab,
            player.transform.position,
            center);
    }

    /// <summary>
    /// DOT 伤害
    /// </summary>
    private void ExecuteDOT(WeaponSlot slot, Transform target)
    {
        int damage = CalculateFinalDamage(slot, out bool isCritical);
        IDamageable damageable = target.GetComponent<IDamageable>();
        damageable?.TakeDamage(damage, target.position);
        combatFeedback.ShowDamage(target.position, damage, isCritical);

        combatFeedback.FireFlame(slot.weaponData.bulletPrefab, player.transform.position, target.position);

        EnemyController enemy = target.GetComponent<EnemyController>();
        if (enemy != null)
            enemy.ApplyDOT(slot.GetBaseDamage(), slot.weaponData.effectParam);
    }

    /// <summary>
    /// 寻找最近的敌人
    /// </summary>
    private Transform FindNearestEnemy(float range)
    {
        int hitCount = Physics.OverlapSphereNonAlloc(
            player.transform.position,
            range,
            hitResults,
            player.enemyLayers);

        float minimumSqrDistance = float.MaxValue;
        Transform nearestEnemy = null;

        for (int i = 0; i < hitCount; i++)
        {
            float sqrDistance =
                (hitResults[i].transform.position - player.transform.position).sqrMagnitude;

            if (sqrDistance >= minimumSqrDistance)
                continue;

            minimumSqrDistance = sqrDistance;
            nearestEnemy = hitResults[i].transform;
        }

        return nearestEnemy;
    }
}
