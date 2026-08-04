using System.Collections.Generic;

[System.Serializable]
public class SaveData
{
    public bool CanContinue => resumeWave > 0;

    // 历史最佳
    public int bestWave;
    public int bestKills;

    // 运行时状态
    public int resumeWave;
    public int totalKills;
    public int playerLevel;
    public int playerExp;
    public List<WeaponSlotData> weaponSlots;

    public SaveData()
    {
        bestWave = 0;
        bestKills = 0;
        resumeWave = 0;
        totalKills = 0;
        playerLevel = 1;
        playerExp = 0;
        weaponSlots = new List<WeaponSlotData>();
    }
}

/// <summary>
/// 武器槽位存档数据
/// </summary>
[System.Serializable]
public class WeaponSlotData
{
    public string weaponName;
    public int level;
}
