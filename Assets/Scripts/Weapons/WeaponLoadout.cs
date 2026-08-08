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

    public void NormalizeSlots()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            WeaponSlot slot = slots[i];
            if (slot == null || slot.weaponData == null)
                continue;

            if (slot.level < 1)
                slot.level = 1;
        }
    }

    /// <summary>
    /// 尝试添加武器
    /// </summary>
    /// <param name="slotIndex">添加的武器索引</param>
    /// <param name="upgraded">是否可升级</param>
    /// <returns></returns>
    public bool TryAddWeapon(WeaponData weapon, out int slotIndex, out bool upgraded)
    {
        slotIndex = -1;
        upgraded = false;

        if (weapon == null)
            return false;

        for (int i = 0; i < slots.Count; i++)
        {
            WeaponSlot slot = slots[i];
            if (slot == null || slot.weaponData == null)
                continue;

            if (slot.weaponData.weaponName != weapon.weaponName)
                continue;

            if (!TryUpgradeWeapon(i, out _))
                return false;

            slotIndex = i;
            upgraded = true;
            return true;
        }

        if (slots.Count >= maxSlots)
        {
            Debug.LogWarning($"[WeaponManager] 槽位已满（{maxSlots}个），无法装备新武器 {weapon.weaponName}");
            return false;
        }

        slots.Add(new WeaponSlot
        {
            weaponData = weapon,
            level = 1,
            cooldownTimer = 0f,
        });

        slotIndex = slots.Count - 1;
        return true;
    }

    /// <summary>
    /// 尝试升级武器
    /// </summary>
    public bool TryUpgradeWeapon(int slotIndex, out WeaponSlot slot)
    {
        slot = null;

        if (slotIndex < 0 || slotIndex >= slots.Count)
            return false;

        slot = slots[slotIndex];
        if (slot == null || slot.weaponData == null)
            return false;

        if (!slot.CanUpgrade)
        {
            Debug.LogWarning($"[WeaponManager] {slot.weaponData.weaponName} 已达到最大等级 Lv.5");
            return false;
        }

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

        if (savedSlots == null || savedSlots.Count == 0)
            return;

        for (int i = 0; i < savedSlots.Count && slots.Count < maxSlots; i++)
        {
            WeaponSlotData savedSlot = savedSlots[i];
            if (string.IsNullOrEmpty(savedSlot.weaponName))
                continue;

            WeaponData weapon = FindWeapon(availableWeapons, savedSlot.weaponName);
            if (weapon == null)
            {
                Debug.LogWarning($"[WeaponManager] RestoreSlots: 未找到武器 {savedSlot.weaponName}");
                continue;
            }

            slots.Add(new WeaponSlot
            {
                weaponData = weapon,
                level = Mathf.Clamp(savedSlot.level, 1, 5),
                cooldownTimer = 0f,
            });
        }
    }

    public bool HasEmptySlot()
    {
        return slots.Count < maxSlots;
    }

    public List<WeaponSlot> GetEquippedSlots()
    {
        List<WeaponSlot> equippedSlots = new List<WeaponSlot>();

        for (int i = 0; i < slots.Count; i++)
        {
            WeaponSlot slot = slots[i];
            if (slot != null && slot.weaponData != null)
                equippedSlots.Add(slot);
        }

        return equippedSlots;
    }

    public bool IsWeaponEquipped(WeaponData weapon)
    {
        if (weapon == null)
            return false;

        for (int i = 0; i < slots.Count; i++)
        {
            WeaponSlot slot = slots[i];
            if (slot != null &&
                slot.weaponData != null &&
                slot.weaponData.weaponName == weapon.weaponName)
            {
                return true;
            }
        }

        return false;
    }

    private static WeaponData FindWeapon(IReadOnlyList<WeaponData> weapons, string weaponName)
    {
        for (int i = 0; i < weapons.Count; i++)
        {
            if (weapons[i] != null && weapons[i].weaponName == weaponName)
                return weapons[i];
        }
        return null;
    }
}
