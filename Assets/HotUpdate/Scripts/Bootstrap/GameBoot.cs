using System.Collections;
using UnityEngine;

/// <summary>
/// GameScene 的组合入口，负责创建并连接本局运行时对象
/// </summary>
public class GameBoot : MonoBehaviour
{
    private PlayerController player;
    private PoolManager objectPool;
    private WeaponVFX weaponVFX;

    [Header("掉落物")]
    [SerializeField] private GameObject expOrbSmallPrefab;
    [SerializeField] private GameObject expOrbLargePrefab;
    [SerializeField] private GameObject medkitPrefab;

    private void Awake()
    {
        objectPool = GetComponent<PoolManager>();
        weaponVFX = GetComponent<WeaponVFX>();
        player = FindObjectOfType<PlayerController>();

        EventCenter.AddListener(GameEvents.WeaponSelectionRequested, ShowWeaponSelection);
    }

    private void Start()
    {
        DropSystem dropSystem = new DropSystem(player, objectPool, expOrbSmallPrefab, expOrbLargePrefab, medkitPrefab);
        
        weaponVFX.Init(objectPool);
        WeaponManager.Instance.Init(player, UIManager.Instance.DamagePopup, weaponVFX);
        PlayerStats.Instance.Init(player);
        PlayerStats.Instance.Recalculate();
        EnemySpawner.Instance.Init(player, dropSystem, objectPool);

        WaveManager.Instance.BeginSession();
    }

    private void OnDestroy()
    {
        EventCenter.RemoveListener(GameEvents.WeaponSelectionRequested, ShowWeaponSelection);
    }

    private void ShowWeaponSelection()
    {
        UIManager.Instance.ShowPanel<WeaponSelectPanel>();
    }
}
