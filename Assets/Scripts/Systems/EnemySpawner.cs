using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 敌人生成器
/// 监听 "WaveStart" 事件，按波次规则持续生成敌人
/// 生成位置：玩家周围 spawnRadius 距离的随机 NavMesh 点
/// 使用对象池管理敌人实例
/// </summary>
public class EnemySpawner : MonoBehaviour
{
    [Header("敌人生成配置")]
    [Tooltip("敌人生成位置距离玩家的最小距离")]
    public float spawnRadius = 15f;

    [Tooltip("每个敌人之间的生成间隔（秒）")]
    public float spawnInterval = 0.3f;

    [Tooltip("NavMesh 位置采样最大尝试次数")]
    public int maxSpawnAttempts = 10;

    [Tooltip("NavMesh 采样最大距离")]
    public float navMeshSampleDist = 5f;

    // 敌人类型数据
    private List<EnemyData> enemyTypes;

    // 内部状态
    private PlayerController player;
    private Transform playerTransform;

    private void Awake()
    {
        // 加载敌人配置
        enemyTypes = new List<EnemyData>(
        Resources.LoadAll<EnemyData>("Data/Enemies"));

        EventCenter.AddListener<int>("WaveStart", OnWaveStart);
    }

    private void Start()
    {
        TryCachePlayer();
    }

    private void OnDestroy()
    {
        EventCenter.RemoveListener<int>("WaveStart", OnWaveStart);
    }

    /// <summary>
    /// 波次开始回调
    /// 启动生成协程，按 EnemySpawner.enemyCount 逐个生成敌人
    /// </summary>
    private void OnWaveStart(int wave)
    {
        if (!TryCachePlayer())
        {
            Debug.LogError("[EnemySpawner] 未找到 PlayerController");
            return;
        }

        if (WaveManager.Instance != null)
        {
            int count = WaveManager.Instance.EnemiesToSpawn;
            StartCoroutine(SpawnWave(wave, count));
        }
    }

    /// <summary>
    /// 波次生成协程
    /// 逐个生成敌人，每个之间间隔 spawnInterval 秒
    /// </summary>
    private IEnumerator SpawnWave(int wave, int totalCount)
    {
        WaitForSeconds spawnWait = new WaitForSeconds(spawnInterval);

        for (int i = 0; i < totalCount; i++)
        {
            EnemyData data = SelectEnemyType(wave);
            bool spawned = false;

            if (data != null && TryGetSpawnPosition(out Vector3 position))
                spawned = SpawnEnemy(data, position, wave);
            else
                Debug.LogError($"[EnemySpawner] 波次 {wave} 第 {i + 1} 个敌人生成条件无效");

            WaveManager.Instance?.OnEnemySpawnAttemptCompleted(spawned);
            yield return spawnWait;
        }
        Debug.Log($"[EnemySpawner] 波次 {wave} 敌人生成完毕，共 {totalCount} 个");
    }

    /// <summary>
    /// 根据波次选择敌人类型
    /// </summary>
    private EnemyData SelectEnemyType(int wave)
    {
        if (enemyTypes == null || enemyTypes.Count == 0)
            return null;

        float totalWeight = 0f;
        EnemyData firstAvailable = null;
        EnemyData lastWeightedEnemy = null;

        // 第一遍：计算当前波次可用敌人的总权重
        for (int enemyIndex = 0; enemyIndex < enemyTypes.Count; enemyIndex++)
        {
            EnemyData data = enemyTypes[enemyIndex];

            if (data == null || !data.IsAvailableAtWave(wave))
                continue;

            if (firstAvailable == null)
                firstAvailable = data;

            if (data.spawnWeight <= 0f)
                continue;

            totalWeight += data.spawnWeight;
            lastWeightedEnemy = data;
        }

        // 当前波次没有可用敌人
        if (firstAvailable == null)
            return null;

        // 所有可用敌人的权重都小于或等于 0
        if (totalWeight <= 0f)
            return firstAvailable;

        float randomWeight = Random.Range(0f, totalWeight);
        float cumulativeWeight = 0f;

        // 第二遍：根据随机权重选择敌人
        for (int enemyIndex = 0; enemyIndex < enemyTypes.Count; enemyIndex++)
        {
            EnemyData data = enemyTypes[enemyIndex];

            if (data == null ||
                !data.IsAvailableAtWave(wave) ||
                data.spawnWeight <= 0f)
            {
                continue;
            }

            cumulativeWeight += data.spawnWeight;

            if (randomWeight < cumulativeWeight)
                return data;
        }

        return lastWeightedEnemy;
    }

    /// <summary>
    /// 从对象池生成一个敌人并初始化
    /// </summary>
    private bool SpawnEnemy(EnemyData data, Vector3 position, int wave)
    {
        GameObject obj = PoolManager.Instance.Spawn(
            data.prefab, position, Quaternion.identity);

        EnemyController enemy = obj.GetComponent<EnemyController>();

        // 从对象池取出敌人实例
        if (enemy == null)
        {
            PoolManager.Instance.Despawn(obj);
            return false;
        }

        // 初始化敌人属性（根据类型和波次配置）
        if (!enemy.Initialize(data, wave, player))
        {
            PoolManager.Instance.Despawn(obj);
            return false;
        }

        return true;
    }

    private bool TryGetSpawnPosition(out Vector3 position)
    {
        if (playerTransform != null)
        {
            for (int i = 0; i < maxSpawnAttempts; i++)
            {
                Vector2 circle = Random.insideUnitCircle.normalized * spawnRadius;
                Vector3 candidate = playerTransform.position + new Vector3(circle.x, 0f, circle.y);

                if (NavMesh.SamplePosition(candidate, out NavMeshHit hit,
                        navMeshSampleDist, NavMesh.AllAreas))
                {
                    position = hit.position;
                    return true;
                }
            }
        }

        position = default;
        return false;
    }

    private bool TryCachePlayer()
    {
        if (player != null)
            return true;

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject == null)
            return false;

        player = playerObject.GetComponent<PlayerController>();
        playerTransform = playerObject.transform;
        return player != null;
    }
}
