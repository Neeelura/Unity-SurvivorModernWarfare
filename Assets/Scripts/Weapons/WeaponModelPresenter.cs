using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 武器模型管理
/// </summary>
public sealed class WeaponModelPresenter
{
    private readonly Transform[] modelParents;
    private readonly List<GameObject> modelInstances = new List<GameObject>();

    public WeaponModelPresenter(Transform[] modelParents)
    {
        this.modelParents = modelParents;
    }

    public void RefreshAll(IReadOnlyList<WeaponSlot> slots)
    {
        for (int i = 0; i < slots.Count; i++)
            Refresh(i, slots);
    }

    public void Refresh(int slotIndex, IReadOnlyList<WeaponSlot> slots)
    {
        while (modelInstances.Count <= slotIndex)
            modelInstances.Add(null);

        if (modelInstances[slotIndex] != null)
        {
            Object.Destroy(modelInstances[slotIndex]);
            modelInstances[slotIndex] = null;
        }

        if (modelParents == null ||
            slotIndex >= modelParents.Length ||
            modelParents[slotIndex] == null)
        {
            Debug.LogWarning($"[WeaponManager] 槽位 {slotIndex} 的挂载点未配置，跳过模型实例化");
            return;
        }

        WeaponSlot slot = slots[slotIndex];
        if (slot == null ||
            slot.weaponData == null ||
            slot.weaponData.weaponModelPrefab == null)
        {
            return;
        }

        GameObject model = Object.Instantiate(
            slot.weaponData.weaponModelPrefab,
            modelParents[slotIndex]);
        model.transform.localPosition = Vector3.zero;
        modelInstances[slotIndex] = model;
    }

    public void Clear()
    {
        for (int i = 0; i < modelInstances.Count; i++)
        {
            if (modelInstances[i] != null)
                Object.Destroy(modelInstances[i]);
        }

        modelInstances.Clear();
    }
}
