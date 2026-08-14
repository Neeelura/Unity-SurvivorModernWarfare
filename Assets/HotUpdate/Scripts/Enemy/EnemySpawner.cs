using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 敌人生成器
/// 监听 WaveManager 的波次开始事件，按波次规则持续生成敌人
/// 使用对象池管理敌人实例
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    private static EnemySpawner instance;

    public static EnemySpawner Instance => instance;

    [Header("敌人生成配置")]
    [Tooltip("敌人生成位置距离玩家的最小距离")]
    public float spawnRadius = 15f;
    [Tooltip("第一波每个敌人之间的生成间隔")]
    public float spawnInterval = 0.35f;
    [Tooltip("最后一波每个敌人之间的生成间隔")]
    public float lateSpawnInterval = 0.12f;
    [Tooltip("NavMesh 位置采样最大尝试次数")]
    public int maxSpawnAttempts = 10;
    [Tooltip("NavMesh 采样最大距离")]
    public float navMeshSampleDist = 5f;

    // 敌人类型数据
    [Header("敌人数据")]
    [SerializeField] private List<EnemyData> enemyTypes = new List<EnemyData>();

    // 内部状态
    private PlayerController player;
    private Transform playerTransform;
    private DropSystem dropSystem;
    private PoolManager objectPool;

    public void Init(PlayerController player, DropSystem dropSystem, PoolManager objectPool)
    {
        this.player = player;
        playerTransform = player.transform;
        this.dropSystem = dropSystem;
        this.objectPool = objectPool;

        WaveManager.Instance.WaveStarted += OnWaveStart;
    }

    private void Awake()
    {
        instance = this;
    }

    private void OnDestroy()
    {
        if (WaveManager.Instance != null)
            WaveManager.Instance.WaveStarted -= OnWaveStart;

        if (instance == this)
            instance = null;
    }

    /// <summary>
    /// 波次开始回调
    /// 启动生成协程，按 EnemySpawner.enemyCount 逐个生成敌人
    /// </summary>
    private void OnWaveStart(int wave)
    {
        StartCoroutine(SpawnWave(wave, WaveManager.Instance.EnemiesToSpawn));
    }

    /// <summary>
    /// 波次生成协程
    /// 逐个生成敌人，每个之间间隔 spawnInterval 秒
    /// </summary>
    private IEnumerator SpawnWave(int wave, int totalCount)
    {
        float waveProgress = Mathf.InverseLerp(1f, WaveManager.Instance.TotalWaves, wave);
        float curSpawnInterval = Mathf.Lerp(spawnInterval, lateSpawnInterval, waveProgress);
        WaitForSeconds spawnWait = new WaitForSeconds(curSpawnInterval);

        for (int i = 0; i < totalCount; i++)
        {
            if (WaveManager.Instance.IsGameOver)
                yield break;

            EnemyData data = SelectEnemyType(wave);
            bool spawned = false;

            if (data != null && TryGetSpawnPosition(out Vector3 position))
                spawned = SpawnEnemy(data, position, wave);
            else
                Debug.LogError($"[EnemySpawner] 波次 {wave} 第 {i + 1} 个敌人生成条件无效");

            WaveManager.Instance.SpawnEnemyFinish(spawned);
            yield return spawnWait;
        }
        Debug.Log($"[EnemySpawner] 波次 {wave} 敌人生成完毕，共 {totalCount} 个");
    }

    /// <summary>
    /// 根据波次选择敌人类型
    /// </summary>
    private EnemyData SelectEnemyType(int wave)
    {
        float totalWeight = 0f;
        EnemyData enemyData = null;

        // 第一遍：计算当前波次可用敌人的总权重
        foreach (var data in enemyTypes)
        {
            if (!data.IsAvailable(wave))
                continue;

            if (data.spawnWeight <= 0f)
                continue;

            totalWeight += data.spawnWeight;
        }

        float randomWeight = Random.Range(0f, totalWeight);
        float cumulativeWeight = 0f;

        // 第二遍：根据随机权重选择敌人
        foreach (var data in enemyTypes)
        {
            if (!data.IsAvailable(wave) || data.spawnWeight <= 0f)
                continue;

            cumulativeWeight += data.spawnWeight;

            if (randomWeight < cumulativeWeight)
            {
                enemyData = data;
                break;
            }
        }

        return enemyData;
    }

    /// <summary>
    /// 从对象池生成一个敌人并初始化
    /// </summary>
    private bool SpawnEnemy(EnemyData data, Vector3 position, int wave)
    {
        GameObject obj = objectPool.Spawn(data.prefab, position, Quaternion.identity);

        if (obj == null)
            return false;

        EnemyController enemy = obj.GetComponent<EnemyController>();

        // 初始化敌人属性
        if (!enemy.Init(data, wave, player, dropSystem, objectPool))
        {
            objectPool.Despawn(obj);
            return false;
        }

        return true;
    }

    private bool TryGetSpawnPosition(out Vector3 position)
    {

        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector2 circle = Random.insideUnitCircle.normalized * spawnRadius;
            Vector3 candidate = playerTransform.position + new Vector3(circle.x, 0f, circle.y);

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, navMeshSampleDist, NavMesh.AllAreas))
            {
                position = hit.position;
                return true;
            }
        }

        position = default;
        return false;
    }
}
