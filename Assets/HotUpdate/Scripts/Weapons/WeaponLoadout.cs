using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 负责添加、升级、恢复和查询武器槽
/// </summary>
public sealed class WeaponLoadout
{
    private readonly List<WeaponSlot> slots;
    private readonly int maxSlots;

    private readonly IReadOnlyList<WeaponData> availableWeapons;

    public WeaponLoadout(List<WeaponSlot> slots, int maxSlots, IReadOnlyList<WeaponData> availableWeapons)
    {
        this.slots = slots;
        this.maxSlots = maxSlots;
        this.availableWeapons = availableWeapons;
    }

    /// <summary>
    /// 添加新武器
    /// </summary>
    /// <param name="slotIndex">添加的武器索引</param>
    /// <returns></returns>
    public void AddWeapon(WeaponData weapon, out int slotIndex)
    {
        slots.Add(new WeaponSlot
        {
            weaponData = weapon,
            level = 1,
            cooldownTimer = 0f,
        });

        slotIndex = slots.Count - 1;
    }

    /// <summary>
    /// 升级武器
    /// </summary>
    public bool TryUpgradeWeapon(WeaponData weapon, out WeaponSlot slot)
    {
        slot = null;

        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].weaponData == weapon)
            {
                slot = slots[i];
                break;
            }
        }

        if (!slot.CanUpgrade)
            return false;

        slot.level++;
        slot.cooldownTimer = 0f;
        return true;
    }

    /// <summary>
    /// 从存档中恢复武器
    /// </summary>
    public void RestoreSlots(List<WeaponSlotData> savedSlots)
    {
        slots.Clear();

        if (savedSlots.Count == 0)
            return;

        for (int i = 0; i < savedSlots.Count && slots.Count < maxSlots; i++)
        {
            WeaponSlotData savedSlot = savedSlots[i];
            WeaponData weapon = FindWeapon(availableWeapons, savedSlot.weaponName);

            if (weapon == null)
            {
                Debug.LogWarning($"[WeaponLoadout] 存档中的武器不存在，已跳过：{savedSlot.weaponName}");
                continue;
            }

            slots.Add(new WeaponSlot
            {
                weaponData = weapon,
                level = savedSlot.level,
                cooldownTimer = 0f,
            });
        }
    }

    public bool HasEmptySlot()
    {
        return slots.Count < maxSlots;
    }

    public bool IsWeaponEquipped(WeaponData weapon)
    {
        for (int i = 0; i < slots.Count; i++)
        {
            WeaponSlot slot = slots[i];
            if (slot.weaponData == weapon)
                return true;
        }

        return false;
    }

    private static WeaponData FindWeapon(IReadOnlyList<WeaponData> weapons, string weaponName)
    {
        for (int i = 0; i < weapons.Count; i++)
        {
            if (weapons[i].weaponName == weaponName)
                return weapons[i];
        }
        return null;
    }
}
