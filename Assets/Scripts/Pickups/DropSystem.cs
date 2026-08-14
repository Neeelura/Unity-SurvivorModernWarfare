using UnityEngine;

/// <summary>
/// 掉落系统
/// 管理敌人死亡后的掉落物生成
/// </summary>
public sealed class DropSystem
{
    private readonly PlayerController player;
    private readonly PoolManager objectPool;

    // 掉落物预制体
    private readonly GameObject expOrbSmallPrefab;
    private readonly GameObject expOrbLargePrefab;
    private readonly GameObject medkitPrefab;

    public float medkitChance = 0.01f;
    public int largeOrbThreshold = 20;

    // 掉落散落半径
    public float dropRadius = 1f;

    public DropSystem(PlayerController player, PoolManager objectPool,
        GameObject expOrbSmallPrefab, GameObject expOrbLargePrefab, GameObject medkitPrefab)
    {
        this.player = player;
        this.objectPool = objectPool;
        this.expOrbSmallPrefab = expOrbSmallPrefab;
        this.expOrbLargePrefab = expOrbLargePrefab;
        this.medkitPrefab = medkitPrefab;
    }

    /// <summary>
    /// 在指定位置生成掉落物
    /// </summary>
    public void SpawnDrops(Vector3 position, int experienceReward)
    {
        Vector2 randomOffset = Random.insideUnitCircle * dropRadius;
        Vector3 dropPos = position + new Vector3(randomOffset.x, 0, randomOffset.y);

        // 是否生成医疗包
        if (Random.value < medkitChance && medkitPrefab != null)
        {
            SpawnDrop(medkitPrefab, dropPos);
            return;
        }

        // 决定生成大/小经验球模型
        GameObject experiencePrefab = experienceReward >= largeOrbThreshold
            ? expOrbLargePrefab : expOrbSmallPrefab;
        experiencePrefab ??= expOrbSmallPrefab ?? expOrbLargePrefab;

        // 创建掉落物
        GameObject instance = SpawnDrop(experiencePrefab, dropPos);
        ExpOrb experienceOrb = instance.GetComponent<ExpOrb>();

        // 设置经验球实际经验
        experienceOrb.SetExperienceValue(experienceReward);
    }

    private GameObject SpawnDrop(GameObject prefab, Vector3 position)
    {
        GameObject instance = objectPool.Spawn(prefab, position, Quaternion.identity);
        PickupBase pickup = instance.GetComponent<PickupBase>();
        pickup.Init(player, objectPool);
        return instance;
    }
}
