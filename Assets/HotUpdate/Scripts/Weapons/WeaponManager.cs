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

    public bool CanUpgrade => level < WeaponData.MaxLevel; // 是否可以被升级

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
    private static WeaponManager instance;

    public static WeaponManager Instance => instance;

    [Header("全部武器配置")]
    [SerializeField] private WeaponData[] availableWeapons;

    public IReadOnlyList<WeaponData> AvailableWeapons => availableWeapons;

    // 定义 4 个武器槽
    public const int MaxSlots = 4;
    public List<WeaponSlot> slots = new List<WeaponSlot>();
    public IReadOnlyList<WeaponSlot> Slots => slots;


    public event System.Action Changed;

    // 武器模型挂载位置
    public Transform[] weaponModelParents = new Transform[MaxSlots];

    // 初始化子系统
    private WeaponLoadout loadout;
    private WeaponCombat combat;
    private WeaponModelPresenter modelPresenter;



    public void Init(PlayerController player, DamagePopup damagePopup, WeaponVFX weaponVFX)
    {
        if (modelPresenter != null)
            modelPresenter.Clear();

        loadout = new WeaponLoadout(slots, MaxSlots, availableWeapons);
        combat = new WeaponCombat(player, damagePopup, weaponVFX);
        modelPresenter = new WeaponModelPresenter(weaponModelParents);

        modelPresenter.RefreshAll(slots);
    }

    private void Awake()
    {
        instance = this;
    }

    /// <summary>
    /// 每帧调用攻击系统
    /// </summary>
    private void Update()
    {
        combat.Tick(slots, Time.deltaTime);
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    /// <summary>
    /// 添加新武器
    /// </summary>
    public void AddWeapon(WeaponData weapon)
    {
        loadout.AddWeapon(weapon, out int slotIndex);
        modelPresenter.Refresh(slotIndex, slots);
        PlayerStats.Instance.Recalculate();
        Changed?.Invoke();
        Debug.Log($"[WeaponManager] 装备新武器: {weapon.weaponName} Lv.1 → 槽位 {slotIndex}");
    }

    /// <summary>
    /// 从存档中恢复武器
    /// </summary>
    public void RestoreSlots(List<WeaponSlotData> savedSlots)
    {
        modelPresenter.Clear();
        loadout.RestoreSlots(savedSlots);
        modelPresenter.RefreshAll(slots);
        Changed?.Invoke();

        if (savedSlots != null && savedSlots.Count > 0)
            Debug.Log($"[WeaponManager] 从存档恢复了 {slots.Count} 把武器");
    }

    /// <summary>
    /// 升级武器
    /// </summary>
    public bool UpgradeWeapon(WeaponData weapon)
    {
        if (!loadout.TryUpgradeWeapon(weapon, out WeaponSlot slot))
            return false;

        PlayerStats.Instance.Recalculate();
        Changed?.Invoke();
        Debug.Log($"[WeaponManager] {slot.weaponData.weaponName} 升级到 Lv.{slot.level}");
        return true;
    }

    /// <summary>
    /// 是否存在空武器槽
    /// </summary>
    public bool HasEmptySlot()
    {
        return loadout.HasEmptySlot();
    }

    /// <summary>
    /// 该武器是否被装备
    /// </summary>
    public bool IsWeaponEquipped(WeaponData weapon)
    {
        return loadout.IsWeaponEquipped(weapon);
    }
}
