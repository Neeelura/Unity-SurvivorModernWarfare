using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 武器选择面板
/// 每 5 级弹出，展示 3 张武器卡片（新武器或升级）
/// 弹出时游戏暂停，玩家必须选择一把武器后才恢复游戏
///
/// 选项生成规则：
///   - 有空槽位时：优先新武器，不足 3 张时用升级选项补齐
///   - 槽位满 4 时：只出已装备武器的升级选项
/// </summary>
public class WeaponSelectPanel : BasePanel
{
    [Header("卡片 UI")]
    public WeaponCard[] cards = new WeaponCard[3];

    private List<WeaponData> allWeapons;

    public override void Init()
    {
        allWeapons = new List<WeaponData>();

        foreach (WeaponData weapon in WeaponManager.Instance.AvailableWeapons)
        {
            if (weapon.weaponType == WeaponType.Ranged)
                allWeapons.Add(weapon);
        }
    }

    protected override void OnOpen()
    {
        Time.timeScale = 0f;

        List<WeaponCardData> options = GenerateOptions();
        if (options.Count == 0)
        {
            UIManager.Instance.ClosePanel<WeaponSelectPanel>();
            return;
        }

        for (int i = 0; i < cards.Length; i++)
        {
            bool visible = i < options.Count;
            cards[i].gameObject.SetActive(visible);

            if (visible)
                cards[i].Setup(options[i], ApplySelection);
        }
    }

    protected override void OnClose()
    {
        Time.timeScale = 1f;
    }

    /// <summary>
    /// 生成 3 个武器选项
    /// </summary>
    private List<WeaponCardData> GenerateOptions()
    {
        List<WeaponCardData> options = new List<WeaponCardData>();
        bool hasEmptySlots = WeaponManager.Instance.HasEmptySlot();

        // 收集可升级的武器
        List<WeaponSlot> upgradable = new List<WeaponSlot>();
        foreach (WeaponSlot slot in WeaponManager.Instance.Slots)
        {
            if (slot.CanUpgrade)
                upgradable.Add(slot);
        }

        // 收集未装备的武器
        List<WeaponData> unequipped = new List<WeaponData>();
        foreach (WeaponData weapon in allWeapons)
        {
            if (!WeaponManager.Instance.IsWeaponEquipped(weapon))
                unequipped.Add(weapon);
        }

        if (hasEmptySlots)
        {
            Shuffle(unequipped);
            for (int i = 0; i < unequipped.Count && options.Count < cards.Length; i++)
            {
                options.Add(new WeaponCardData
                {
                    weaponData = unequipped[i],
                    isUpgrade = false,
                    currentLevel = 0,
                    newLevel = 1,
                });
            }
        }

        Shuffle(upgradable);
        for (int i = 0; i < upgradable.Count && options.Count < cards.Length; i++)
        {
            WeaponSlot slot = upgradable[i];
            options.Add(new WeaponCardData
            {
                weaponData = slot.weaponData,
                isUpgrade = true,
                currentLevel = slot.level,
                newLevel = slot.level + 1,
            });
        }

        return options;
    }

    private void ApplySelection(WeaponCardData data)
    {
        bool success = true;
        if (data.isUpgrade)
            success = WeaponManager.Instance.UpgradeWeapon(data.weaponData);
        else
            WeaponManager.Instance.AddWeapon(data.weaponData);

        if (success)
            UIManager.Instance.ClosePanel<WeaponSelectPanel>();
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
