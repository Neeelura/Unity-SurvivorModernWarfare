using System.IO;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 存档系统
/// </summary>
public static class SaveSystem
{
    private static string FilePath => Path.Combine(Application.persistentDataPath, "savedata.json");

    /// <summary>
    /// 是否处于"继续游戏"模式
    /// </summary>
    public static bool IsContinueMode { get; set; }

    /// <summary>
    /// 从文件加载存档
    /// </summary>
    public static SaveData Load()
    {
        if (!File.Exists(FilePath))
            return new SaveData();

        try
        {
            string json = File.ReadAllText(FilePath);
            return JsonUtility.FromJson<SaveData>(json) ?? new SaveData();
        }
        catch (System.Exception exception)
        {
            Debug.LogWarning($"[SaveSystem] 存档读取失败，使用空存档: {exception.Message}");
            return new SaveData();
        }
    }

    /// <summary>
    /// 写入存档到文件
    /// </summary>
    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(FilePath, json);
    }

    /// <summary>
    /// 保存运行时游戏状态（每波结束调用）
    /// 合并已有最佳记录后写入
    /// </summary>
    public static void SaveRuntimeState(
        int resumeWave,
        int totalKills,
        int playerLevel,
        int playerExp,
        IReadOnlyList<WeaponSlot> weaponSlots)
    {
        SaveData data = Load();
        data.resumeWave = resumeWave;
        data.totalKills = totalKills;
        data.playerLevel = playerLevel;
        data.playerExp = playerExp;

        data.weaponSlots.Clear();
        if (weaponSlots != null)
        {
            foreach (WeaponSlot slot in weaponSlots)
            {
                if (slot != null && slot.weaponData != null)
                {
                    data.weaponSlots.Add(new WeaponSlotData
                    {
                        weaponName = slot.weaponData.weaponName,
                        level = slot.level,
                    });
                }
            }
        }

        Save(data);
    }

    /// <summary>
    /// 清空运行时进度（通关或死亡后调用），保留最佳记录
    /// </summary>
    public static void ClearRuntimeState()
    {
        SaveData data = Load();
        data.resumeWave = 0;
        data.totalKills = 0;
        data.playerLevel = 1;
        data.playerExp = 0;
        data.weaponSlots.Clear();
        Save(data);
    }
}
