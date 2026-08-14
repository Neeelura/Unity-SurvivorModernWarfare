using System.Collections;
using UnityEngine;

/// <summary>
/// 武器视觉特效管理器
/// 负责子弹飞行、爆炸和火焰效果
/// </summary>
public class WeaponVFX : MonoBehaviour
{
    [Header("子弹飞行速度")]
    public float bulletSpeed = 20f;         // 普通子弹/火箭弹飞行速度
    public float flameDuration = 0.6f;      // 火焰持续时间

    private PoolManager objectPool;

    public void Init(PoolManager objectPool)
    {
        this.objectPool = objectPool;
    }

    /// <summary>
    /// 发射一颗子弹：从发射点直线飞向目标，到达后消失
    /// 用于手枪、步枪、霰弹枪、狙击枪
    /// </summary>
    public void FireBullet(GameObject prefab, Vector3 start, Vector3 end)
    {
        if (prefab == null) return;
        StartCoroutine(BulletRoutine(prefab, start, end, null));
    }

    /// <summary>
    /// 发射火箭弹：飞到目标后播放爆炸特效
    /// 用于火箭筒
    /// </summary>
    public void FireRocket(GameObject bulletPrefab, GameObject explosionPrefab, Vector3 start, Vector3 end)
    {
        if (bulletPrefab == null) return;
        StartCoroutine(BulletRoutine(bulletPrefab, start, end, explosionPrefab));
    }

    /// <summary>
    /// 喷射火焰：在起点向目标方向生成火焰特效，持续 flameDuration 秒
    /// 用于火焰喷射器
    /// </summary>
    public void FireFlame(GameObject flamePrefab, Vector3 start, Vector3 target)
    {
        if (flamePrefab == null) return;
        StartCoroutine(FlameRoutine(flamePrefab, start, target));
    }

    /// <summary>
    /// 协程
    /// </summary>
    private IEnumerator BulletRoutine(GameObject prefab, Vector3 start, Vector3 end, GameObject explosionPrefab)
    {
        GameObject bullet = objectPool.Spawn(prefab, start, Quaternion.identity);

        // 朝向目标
        Vector3 dir = (end - start).normalized;
        if (dir != Vector3.zero)
            bullet.transform.forward = dir;

        float dist = Vector3.Distance(start, end);
        float duration = dist / bulletSpeed;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            bullet.transform.position = Vector3.Lerp(start, end, t);
            yield return null;
        }

        bullet.transform.position = end;

        // 爆炸特效
        if (explosionPrefab != null)
        {
            GameObject explosion = objectPool.Spawn(explosionPrefab, end, Quaternion.identity);
            StartCoroutine(RecycleAfterDelay(explosion, 1f));
        }

        objectPool.Despawn(bullet);
    }

    private IEnumerator FlameRoutine(GameObject prefab, Vector3 start, Vector3 target)
    {
        GameObject flame = objectPool.Spawn(prefab, start, Quaternion.identity);

        // 朝向目标
        Vector3 dir = (target - start).normalized;
        if (dir != Vector3.zero)
            flame.transform.forward = dir;

        yield return new WaitForSeconds(flameDuration);

        objectPool.Despawn(flame);
    }

    private IEnumerator RecycleAfterDelay(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        objectPool.Despawn(obj);
    }
}
