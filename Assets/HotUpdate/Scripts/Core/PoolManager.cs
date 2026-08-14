using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 对象池管理器
/// </summary>
public class PoolManager : MonoBehaviour
{

    private const int DefaultMaxPoolSize = 50;

    private readonly Dictionary<string, Queue<GameObject>> poolDict = new();
    private GameObject poolRoot;

    private void Awake()
    {
        poolRoot = new GameObject("PoolRoot");
        poolRoot.transform.SetParent(transform, false);
    }

    private void OnDestroy()
    {
        poolDict.Clear();
        poolRoot = null;
    }

    /// <summary>
    /// 生成对象，如果池中有可用对象则复用，否则实例化新对象
    /// </summary>
    /// <param name="prefab">生成的对象</param>
    /// <param name="position">生成位置</param>
    /// <param name="rotation">生成角度</param>
    /// <returns></returns>
    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        string poolKey = prefab.name;
        if (!poolDict.ContainsKey(poolKey))
        {
            poolDict[poolKey] = new Queue<GameObject>();
        }

        GameObject obj;

        if (poolDict[poolKey].Count > 0)
        {
            obj = poolDict[poolKey].Dequeue();
        }
        else
        {
            obj = Instantiate(prefab, position, rotation);
            obj.name = prefab.name;
        }

        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.transform.SetParent(null);
        obj.SetActive(true);

        return obj;
    }

    /// <summary>
    /// 销毁对象，将其返回池中以供复用，如果池已满则真正销毁对象
    /// </summary>
    /// <param name="obj">销毁的对象</param>
    public void Despawn(GameObject obj)
    {
        string poolKey = obj.name;

        if (!poolDict.ContainsKey(poolKey))
        {
            poolDict.Add(poolKey, new Queue<GameObject>());
        }

        if (poolDict[poolKey].Count >= DefaultMaxPoolSize)
        {
            Destroy(obj);
            return;
        }

        obj.SetActive(false);
        obj.transform.SetParent(poolRoot.transform);
        poolDict[poolKey].Enqueue(obj);
    }
}
