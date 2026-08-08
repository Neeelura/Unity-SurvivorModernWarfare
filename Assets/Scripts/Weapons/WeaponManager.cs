using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 武器槽位数据
/// </summary>
[System.Serializable]
public class WeaponSlot
{
    public WeaponData weaponData;   //武器数据
    public int level = 1;       //武器等级
    public float cooldownTimer;     //武器攻击间隔

    public bool CanUpgrade => level < 5;        //是否可以被升级

    /// <summary>
    /// 计算实际攻击间隔
    /// </summary>
    public float GetAttackInterval()
    {
        WeaponLevelData data = weaponData.GetLevelData(level);
        float frequency = Mathf.Max(data.frequencyMultiplier, 0.1f);
        return weaponData.attackInterval / frequency;
    }

    /// <summary>
    /// 获取实际武器伤害
    /// </summary>
    public int GetBaseDamage()
    {
        WeaponLevelData data = weaponData.GetLevelData(level);
        return Mathf.RoundToInt(weaponData.baseDamage * data.damageMultiplier);
    }
}

/// <summary>
/// 武器槽位管理器
/// </summary>
public class WeaponManager : MonoBehaviour
{
    [Header("全部武器配置")]
    [SerializeField] private WeaponData[] availableWeapons;

    public IReadOnlyList<WeaponData> AvailableWeapons => availableWeapons;

    // 定义 4 个武器槽
    public const int MAX_SLOTS = 4;
    // 公开给 Unity 进行序列化
    public List<WeaponSlot> slots = new List<WeaponSlot>();
    // 供其他系统使用
    public IReadOnlyList<WeaponSlot> Slots => slots;


    public event System.Action Changed;

    // 武器模型挂载位置
    public Transform[] weaponModelParents = new Transform[MAX_SLOTS];

    // 初始化子系统
    private WeaponLoadout loadout;
    private WeaponCombat combat;
    private WeaponModelPresenter modelPresenter;
    private PlayerStats playerStats;



    public void Init(PlayerController player,PlayerStats playerStats,CombatFeedback combatFeedback)
    {
        if (player == null || playerStats == null || combatFeedback == null)
        {
            Debug.LogError("[WeaponManager] 相关组件或未初始化", this);
            return;
        }

        if (modelPresenter != null)
            modelPresenter.Clear();

        loadout = new WeaponLoadout(slots, MAX_SLOTS, availableWeapons);
        combat = new WeaponCombat(player, playerStats, combatFeedback);
        modelPresenter = new WeaponModelPresenter(weaponModelParents);
        this.playerStats = playerStats;

        loadout.NormalizeSlots();
        modelPresenter.RefreshAll(slots);
    }

    /// <summary>
    /// 每帧调用攻击系统
    /// </summary>
    private void Update()
    {
        combat?.Tick(slots, Time.deltaTime);
    }

    /// <summary>
    /// 添加新武器
    /// </summary>
    public bool AddWeapon(WeaponData weapon)
    {
        // 添加失败
        if (!GetLoadout().TryAddWeapon(weapon, out int slotIndex, out bool upgraded))
            return false;

        // 当前武器不存在，添加模型
        if (!upgraded)
            modelPresenter?.Refresh(slotIndex, slots);

        // 重新计算相关属性
        playerStats.Recalculate();
        Changed?.Invoke();

        WeaponSlot slot = slots[slotIndex];
        if (upgraded)
            Debug.Log($"[WeaponManager] {slot.weaponData.weaponName} 升级到 Lv.{slot.level}");
        else
            Debug.Log($"[WeaponManager] 装备新武器: {weapon.weaponName} Lv.1 → 槽位 {slotIndex}");

        return true;
    }

    /// <summary>
    /// 从存档中恢复武器
    /// </summary>
    public void RestoreSlots(List<WeaponSlotData> savedSlots)
    {
        modelPresenter?.Clear();
        GetLoadout().RestoreSlots(savedSlots);
        modelPresenter?.RefreshAll(slots);
        Changed?.Invoke();

        if (savedSlots != null && savedSlots.Count > 0)
            Debug.Log($"[WeaponManager] 从存档恢复了 {slots.Count} 把武器");
    }

    /// <summary>
    /// 升级武器
    /// </summary>
    public bool UpgradeWeapon(int slotIndex)
    {
        if (!GetLoadout().TryUpgradeWeapon(slotIndex, out WeaponSlot slot))
            return false;

        playerStats.Recalculate();
        Changed?.Invoke();
        Debug.Log($"[WeaponManager] {slot.weaponData.weaponName} 升级到 Lv.{slot.level}");
        return true;
    }

    /// <summary>
    /// 是否存在空武器槽
    /// </summary>
    public bool HasEmptySlot()
    {
        return GetLoadout().HasEmptySlot();
    }

    /// <summary>
    /// 获取有效装备列表
    /// </summary>
    public List<WeaponSlot> GetEquippedSlots()
    {
        return GetLoadout().GetEquippedSlots();
    }

    /// <summary>
    /// 该武器是否被装备
    /// </summary>
    public bool IsWeaponEquipped(WeaponData weapon)
    {
        return GetLoadout().IsWeaponEquipped(weapon);
    }

    private WeaponLoadout GetLoadout()
    {
        if (loadout == null)
            loadout = new WeaponLoadout(slots, MAX_SLOTS, availableWeapons);

        return loadout;
    }
}
