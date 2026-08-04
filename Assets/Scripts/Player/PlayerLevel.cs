using UnityEngine;

/// <summary>
/// 玩家等级与经验系统
/// </summary>
public class PlayerLevel
{
    private static  PlayerLevel instance = new PlayerLevel();
    public static PlayerLevel Instance => instance;

    public int level = 1;               // 当前等级
    public int currentExp;              // 当前经验值
    public int expToNextLevel;          // 升到下一级所需的总经验

    public int Level => level;
    public int CurrentExp => currentExp;
    public int ExpToNextLevel => expToNextLevel;

    public event System.Action<int, int> ExpChanged;
    public event System.Action<int> LevelUp;

    private PlayerLevel()
    {
        // 根据当前等级计算升级所需经验
        expToNextLevel = CalculateExpRequired(level);
    }

    /// <summary>
    /// 计算指定等级升级所需的经验值
    /// </summary>
    /// <param name="lvl">当前等级</param>
    /// <returns>升到下一级所需经验</returns>
    public int CalculateExpRequired(int lvl)
    {
        return 50 + lvl * 10;
    }

    /// <summary>
    /// 增加经验值，达到阈值自动升级
    /// 支持一次性获得大量经验连续升级
    /// </summary>
    /// <param name="amount">获得的经验值</param>
    public void GainExp(int amount)
    {
        currentExp += amount;

        ExpChanged?.Invoke(currentExp, expToNextLevel);

        // 检查是否升级
        while (currentExp >= expToNextLevel)
        {
            // 扣除当前等级所需经验，溢出部分计入下一级
            currentExp -= expToNextLevel;
            level++;

            // 重新计算下一级所需经验
            expToNextLevel = CalculateExpRequired(level);

            LevelUp?.Invoke(level);

            ExpChanged?.Invoke(currentExp, expToNextLevel);

            // 每5级触发武器抽取
            if (level % 5 == 0)
            {
                EventCenter.Broadcast(GameEvents.WeaponSelectionRequested);
            }
        }
    }

    /// <summary>
    /// 重置经验和等级
    /// </summary>
    public void ResetProgress()
    {
        RestoreProgress(1, 0);
    }

    /// <summary>
    /// 复原经验和等级
    /// </summary>
    public void RestoreProgress(int savedLevel, int savedExp)
    {
        level = Mathf.Max(1, savedLevel);
        expToNextLevel = CalculateExpRequired(level);
        currentExp = Mathf.Clamp(savedExp, 0, expToNextLevel - 1);

        LevelUp?.Invoke(level);
        ExpChanged?.Invoke(currentExp, expToNextLevel);
    }
}
