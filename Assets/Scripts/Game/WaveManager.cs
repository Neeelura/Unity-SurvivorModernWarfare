using System.Collections;
using UnityEngine;

/// <summary>
/// 波次管理器
/// 负责波次状态流转、敌人数量计算、波次切换事件广播
/// </summary>
public class WaveManager : MonoBehaviour
{

    [Header("波次配置")]
    public int totalWaves = 25;          // 总波次数
    public float waveDelay = 5f;         // 波次间准备时间
    public float startDelay = 3f;        // 游戏开始到第一波的延迟

    [Header("敌人数量额外倍率")]
    [Range(0.5f, 3f)]
    public float enemyCountMulti = 1f;

    // 当前状态
    public int CurrentWave { get; private set; } = 0;   // 当前波次
    public int EnemiesAlive { get; private set; } = 0;  // 当前存活敌人数量
    public int EnemiesSpawned { get; private set; } = 0; // 已生成敌人数量
    public int EnemiesToSpawn { get; private set; } = 0; // 本波需要生成的敌人总数
    public int TotalKills { get; private set; } = 0;       // 累计击杀数
    public bool IsWaveActive { get; private set; } = false; // 波次进行中
    public bool IsGameOver { get; private set; } = false;   // 游戏是否结束
    public int TotalWaves => totalWaves;

    public event System.Action<int> WaveStarted;

    private WeaponManager weaponManager;
    private PlayerLevel playerLevel;
    private PlayerStats playerStats;
    private UIManager navigation;
    private bool isInit;


    /// <summary>
    /// 初始化
    /// </summary>
    public void Init(WeaponManager weaponManager, PlayerLevel playerLevel, PlayerStats playerStats, UIManager navigation)
    {
        if (isInit) return;

        if (weaponManager == null || playerLevel == null || playerStats == null || navigation == null)
        {
            Debug.LogError("[WaveManager] 相关组件或未初始化", this);
            return;
        }

        this.weaponManager = weaponManager;
        this.playerLevel = playerLevel;
        this.playerStats = playerStats;
        this.navigation = navigation;
        EventCenter.AddListener(GameEvents.EnemyDied, OnEnemyDied);
        isInit = true;
    }

    public void BeginSession()
    {
        if (!isInit)
        {
            Debug.LogError("[WaveManager] 尚未初始化", this);
            return;
        }

        bool continueMode = SaveSystem.IsContinueMode;
        SaveSystem.IsContinueMode = false;

        // 检查是否为"继续游戏"模式
        if (continueMode)
            ContinueGame();
        else
            StartGame();
    }

    private void OnDestroy()
    {
        if (isInit)
            EventCenter.RemoveListener(GameEvents.EnemyDied, OnEnemyDied);
    }


    /// <summary>
    /// 开始新游戏，启动第一波
    /// </summary>
    public void StartGame()
    {
        // 如果当前波次正在进行则返回
        if (IsWaveActive) return;

        // 重置刷新相关数据
        playerLevel.ResetProgress();

        IsGameOver = false;
        CurrentWave = 0;
        TotalKills = 0;

        playerStats.Recalculate();

        navigation.ShowPanel<PlayerHUDPanel>();

        // 开始第一波
        StartCoroutine(WaveLoop(1));
    }

    /// <summary>
    /// 从存档恢复并继续游戏
    /// 从上次保存的波次的下一波开始
    /// </summary>
    public void ContinueGame()
    {
        if (IsWaveActive) return;

        SaveData data = SaveSystem.Load();
        if (!data.CanContinue) return;

        // 恢复玩家等级与经验
        playerLevel.RestoreProgress(data.playerLevel, data.playerExp);

        // 恢复武器槽位
        weaponManager.RestoreSlots(data.weaponSlots);

        // 重算属性
        playerStats.Recalculate();

        IsGameOver = false;
        CurrentWave = data.resumeWave;
        TotalKills = data.totalKills;

        navigation.ShowPanel<PlayerHUDPanel>();

        Debug.Log($"[WaveManager] 继续游戏：从波次 {data.resumeWave} 开始，等级 Lv.{data.playerLevel}，武器 {data.weaponSlots.Count} 把");

        StartCoroutine(WaveLoop(data.resumeWave));
    }

    /// <summary>
    /// 波次循环协程
    /// </summary>
    private IEnumerator WaveLoop(int startWave)
    {
        // 新游戏第一波之前有准备时间
        if (startWave == 1)
            yield return new WaitForSeconds(startDelay);

        for (int wave = startWave; wave <= totalWaves; wave++)
        {
            if (IsGameOver) yield break;

            CurrentWave = wave;
            IsWaveActive = true;

            // 计算本波敌人数量
            EnemiesToSpawn = GetEnemyCount(wave);
            EnemiesSpawned = 0;
            EnemiesAlive = 0;

            Debug.Log($"[WaveManager] 波次 {wave}/{totalWaves} 开始，敌人总数: {EnemiesToSpawn}");

            WaveStarted?.Invoke(wave);

            // 等待本波所有敌人生成并被击杀
            while (EnemiesAlive > 0 || EnemiesSpawned < EnemiesToSpawn)
            {
                yield return null;
            }

            // 波次结束
            IsWaveActive = false;

            Debug.Log($"[WaveManager] 波次 {wave}/{totalWaves} 结束");

            // 最后一波结束后不再等待
            if (wave >= totalWaves)
            {
                Debug.Log("[WaveManager] 全部波次通关！");
                SaveSystem.ClearRuntimeState();
                navigation.ShowPanel<ResultPanel>();
                yield break;
            }

            // 每波结束自动存档
            SaveSystem.SaveRuntimeState(
                wave + 1,
                TotalKills,
                playerLevel.Level,
                playerLevel.CurrentExp,
                weaponManager.Slots);

            // 下一波之前的等待时间
            yield return new WaitForSeconds(waveDelay);
        }
    }

    /// <summary>
    /// 通知 WaveManager 一个敌人生成完毕
    /// </summary>
    public void SpawnEnemyFinish(bool spawned)
    {
        EnemiesSpawned++;
        if (spawned)
        {
            EnemiesAlive++;
        }
    }

    /// <summary>
    /// 敌人死亡回调
    /// </summary>
    private void OnEnemyDied()
    {
        EnemiesAlive--;
        TotalKills++;
        if (EnemiesAlive < 0) EnemiesAlive = 0;
    }

    /// <summary>
    /// 停止游戏
    /// </summary>
    public void StopGame()
    {
        if (IsGameOver) return;

        IsGameOver = true;
        IsWaveActive = false;

        SaveSystem.ClearRuntimeState();

        navigation.ShowPanel<ResultPanel>();
    }

    /// <summary>
    /// 计算指定波次的敌人总数
    /// </summary>
    public int GetEnemyCount(int wave)
    {
        int count = 25 + wave * 8 + (int)(wave * wave * 0.5f);
        count = Mathf.RoundToInt(count * enemyCountMulti);
        return Mathf.Max(count, 1);  // 至少 1 个敌人
    }
}
