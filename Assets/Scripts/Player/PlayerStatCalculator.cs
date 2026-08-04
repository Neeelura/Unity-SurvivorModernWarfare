using System;
using System.Collections.Generic;

/// <summary>
/// 角色最终属性
/// </summary>
public readonly struct PlayerStatResult
{
    public int Armor { get; }
    public float Speed { get; }
    public float DamageMultiplier { get; }
    public float AttackRangeMultiplier { get; }
    public float PickupRange { get; }

    public PlayerStatResult(
        int armor,
        float speed,
        float damageMultiplier,
        float attackRangeMultiplier,
        float pickupRange)
    {
        Armor = armor;
        Speed = speed;
        DamageMultiplier = damageMultiplier;
        AttackRangeMultiplier = attackRangeMultiplier;
        PickupRange = pickupRange;
    }
}

/// <summary>
/// 角色属性计算
/// </summary>
public static class PlayerStatCalculator
{
    public static PlayerStatResult Calculate(
        float baseSpeed,
        float basePickupRange,
        int playerLevel,
        IReadOnlyList<WeaponSlot> slots)
    {
        int weaponArmor = 0;
        float weaponSpeed = 0f;
        float weaponDamage = 0f;
        float weaponAttackRange = 0f;
        float weaponPickupRange = 0f;

        // 获取所有武器加成
        if (slots != null)
        {
            for (int i = 0; i < slots.Count; i++)
            {
                WeaponSlot slot = slots[i];
                if (slot == null || slot.weaponData == null)
                    continue;

                WeaponLevelData levelData = slot.weaponData.GetLevelData(slot.level);
                weaponArmor += levelData.bonusArmor;
                weaponSpeed += levelData.bonusSpeed;
                weaponDamage += levelData.bonusDamage;
                weaponAttackRange += levelData.bonusAttackRange;
                weaponPickupRange += levelData.bonusPickupRange;
            }
        }

        // 调整护甲值
        float adjustedArmor = weaponArmor > 200 ?
            200f + (weaponArmor - 200f) * 0.5f : weaponArmor;
        int totalArmor = (int)Math.Round(adjustedArmor, MidpointRounding.ToEven);
        // 调整最终速度
        float totalSpeed = Math.Min(baseSpeed * (1f + weaponSpeed), baseSpeed * 2f);
        // 调整伤害加成
        float attackBonus = Math.Min((playerLevel - 1) * 0.01f, 1f);

        return new PlayerStatResult(
            totalArmor,
            totalSpeed,
            (1f + weaponDamage) * (1f + attackBonus),
            1f + weaponAttackRange,
            basePickupRange * (1f + weaponPickupRange));
    }
}
