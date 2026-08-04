using UnityEngine;

/// <summary>
/// 角色属性管理器
/// 统一管理玩家的所有属性：基础攻击力、护甲、移速、伤害加成、攻击范围、拾取范围。
/// </summary>
public class PlayerStats
{
    private static PlayerStats instance = new PlayerStats();
    public static PlayerStats Instance => instance;

    public int hp;                       // 当前生命值
    public int CurrentHp => hp;
    public int MaxHp { get; private set; }
    public event System.Action<int> HpChanged;
    private float baseSpeed;            // 基础移动速度
    private float basePickupRange;        // 基础拾取范围
    private System.Collections.Generic.IReadOnlyList<WeaponSlot> weaponSlots = System.Array.Empty<WeaponSlot>();
    private PlayerLevel playerLevel;

    private float critRate;             // 暴击率
    private float critMulti;            // 暴击伤害倍率

    // 计算后的最终属性
    // 每次装备/卸下武器或升级时，调用 Recalculate() 重新计算

    // 最终护甲值
    public int TotalArmor { get; private set; }
    // 最终移动速度
    public float TotalSpeed { get; private set; }
    // 最终伤害加成
    public float TotalDamageBonus { get; private set; }
    // 最终攻击范围
    public float AttackRangeMulti { get; private set; } = 1f;
    // 最终拾取范围
    public float TotalPickupRange { get; private set; }

    private PlayerStats() { }

    public void Init(
        PlayerController player,
        System.Collections.Generic.IReadOnlyList<WeaponSlot> equippedSlots,
        PlayerLevel targetPlayerProgress)
    {
        if (player == null || targetPlayerProgress == null)
            throw new System.ArgumentNullException(
                player == null ? nameof(player) : nameof(targetPlayerProgress));

        if (playerLevel != null)
            playerLevel.LevelUp -= OnLevelUp;

        // 初始化基础属性
        MaxHp = Mathf.Max(1, player.maxHp);
        hp = MaxHp;
        baseSpeed = player.baseSpeed;
        basePickupRange = player.basePickupRange;
        critRate = player.critRate;
        critMulti = player.critMultiplier;
        weaponSlots = equippedSlots ?? System.Array.Empty<WeaponSlot>();
        playerLevel = targetPlayerProgress;
        playerLevel.LevelUp -= OnLevelUp;
        playerLevel.LevelUp += OnLevelUp;
    }

    /// <summary>
    /// 升级回调
    /// </summary>
    private void OnLevelUp(int newLevel)
    {
        Recalculate();
    }

    /// <summary>
    /// 武器更新或升级后重新计算所有最终属性加成
    /// </summary>
    public void Recalculate()
    {
        if (playerLevel == null)
            return;

        PlayerStatResult result = PlayerStatCalculator.Calculate(
            baseSpeed,
            basePickupRange,
            playerLevel.Level,
            weaponSlots);

        TotalArmor = result.Armor;
        TotalSpeed = result.Speed;
        TotalDamageBonus = result.DamageMultiplier;
        AttackRangeMulti = result.AttackRangeMultiplier;
        TotalPickupRange = result.PickupRange;
    }

    public int ApplyDamage(int damage)
    {
        int safeDamage = Mathf.Max(0, damage);
        int actualDamage = Mathf.RoundToInt(
            safeDamage * (100f / (100f + TotalArmor)));

        hp = Mathf.Max(0, hp - actualDamage);
        HpChanged?.Invoke(hp);
        return hp;
    }

    public int Heal(int amount)
    {
        hp = Mathf.Min(hp + Mathf.Max(0, amount), MaxHp);
        HpChanged?.Invoke(hp);
        return hp;
    }

    /// <summary>
    /// 计算最终伤害值
    /// 公式：武器基础伤害 × (1 + 基础攻击加成) × (1 + 伤害加成) × 暴击倍率 × 随机波动(0.9~1.1)
    /// </summary>
    /// <param name="baseDamage">武器基础伤害</param>
    /// <param name="isCritical">是否暴击</param>
    /// <returns>最终伤害值</returns>
    public int CalculateDamage(int baseDamage, out bool isCritical)
    {
        // 判定暴击：随机数 < 暴击率 则暴击
        isCritical = Random.value < critRate;
        float critMult = isCritical ? critMulti : 1f;

        // 随机波动 0.9~1.1
        float randomVariance = Random.Range(0.9f, 1.1f);

        // 完整伤害公式
        float finalDamage = baseDamage
            * TotalDamageBonus          // 伤害加成
            * critMult                  // 暴击倍率
            * randomVariance;           // 随机波动

        return Mathf.RoundToInt(finalDamage);
    }

    /// <summary>
    /// 计算最终武器攻击范围
    /// </summary>
    /// <param name="baseRange"></param>
    /// <returns></returns>
    public float CalculateAttackRange(float baseRange)
    {
        return baseRange * AttackRangeMulti;
    }
}
