using UnityEngine;

/// <summary>
/// 掉落物基类
/// 统一吸附、碰撞检测逻辑，子类接收实际拾取玩家并定义拾取效果
/// </summary>
[RequireComponent(typeof(Collider))]
public abstract class PickupBase : MonoBehaviour
{
    [Header("吸附配置")]
    public float moveSpeed = 8f;         // 吸附移动速度
    public float attractDelay = 0.3f;    // 掉落后延迟吸附时间

    // 内部状态
    private bool isAttracted;
    private float spawnTime;

    // 缓存的玩家引用
    private static PlayerController cachedPlayer;
    protected PlayerController player;
    private PoolManager objectPool;

    public void BindPool(PoolManager targetObjectPool)
    {
        objectPool = targetObjectPool ??
            throw new System.ArgumentNullException(nameof(targetObjectPool));
    }

    private void OnEnable()
    {
        spawnTime = Time.time;
        isAttracted = false;

        if (cachedPlayer == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                cachedPlayer = playerObject.GetComponent<PlayerController>();
        }

        player = cachedPlayer;
    }

    private void Update()
    {
        if (Time.time - spawnTime < attractDelay) return;
        if (player == null) return;

        if (!isAttracted)
        {
            float pickupRange = player.PickupRange;
            float distanceSqr =
                (transform.position - player.transform.position).sqrMagnitude;

            if (distanceSqr <= pickupRange * pickupRange)
                isAttracted = true;
        }

        if (isAttracted)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.transform.position + Vector3.up,
                moveSpeed * Time.deltaTime
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController collectingPlayer =
            other.GetComponent<PlayerController>() ??
            other.GetComponentInParent<PlayerController>();
        if (collectingPlayer == null)
            return;

        if (objectPool == null)
        {
            Debug.LogError("[PickupBase] Object pool is not bound.", this);
            return;
        }

        cachedPlayer = collectingPlayer;
        player = collectingPlayer;
        OnPickup(collectingPlayer);
        objectPool.Despawn(gameObject);
    }

    /// <summary>
    /// 拾取效果
    /// </summary>
    protected abstract void OnPickup(PlayerController collectingPlayer);
}
