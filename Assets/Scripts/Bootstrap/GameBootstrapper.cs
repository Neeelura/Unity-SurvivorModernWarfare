using System.Collections;
using UnityEngine;

/// <summary>
/// GameScene 的组合入口，优先被初始化
/// 负责组件的绑定与初始化
/// </summary>
[DefaultExecutionOrder(-1000)]
public class GameBootstrapper : MonoBehaviour
{
    // 组件的引用
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private PlayerController player;
    [SerializeField] private WeaponManager weaponManager;
    [SerializeField] private PoolManager objectPool;
    [SerializeField] private WeaponVFX weaponVFX;

    private UIManager navigation;

    private void Awake()
    {
        ResolveDepend();

        if (!ValidDepend())
        {
            enabled = false;
            return;
        }

        // 获取本局共享状态
        PlayerLevel playerLevel = PlayerLevel.Instance;
        PlayerStats playerStats = PlayerStats.Instance;

        // 为 UI 装载数据上下文
        GameUIContext uiContext = new GameUIContext(waveManager, weaponManager, playerLevel, playerStats);

        UIManager uiManager = UIManager.Instance;
        if (uiManager == null || uiManager.DamagePopup == null)
        {
            Debug.LogError("[GameBootstrapper] UIManager 或 DamagePopup 缺失", this);
            enabled = false;
            return;
        }

        uiManager.Configure(uiContext);
        navigation = uiManager;

        // 战斗反馈系统和掉落物系统
        CombatFeedback combatFeedback = new CombatFeedback(uiManager.DamagePopup, weaponVFX);
        DropSystem dropSpawner = new DropSystem(objectPool);

        // 链接武器选择事件
        EventCenter.AddListener(GameEvents.WeaponSelectionRequested, ShowWeaponSelection);

        // 初始化队列
        weaponManager.Init(player, playerStats, combatFeedback);
        playerStats.Init(player, weaponManager.Slots, playerLevel);
        playerStats.Recalculate();
        player.Init(waveManager, playerLevel, playerStats, combatFeedback);
        enemySpawner.Init(player, waveManager, dropSpawner, objectPool);
        waveManager.Init(weaponManager, playerLevel, playerStats, navigation);
    }

    private IEnumerator Start()
    {
        yield return null;
        waveManager.BeginSession();
    }

    private void OnDestroy()
    {
        if (navigation != null)
        {
            EventCenter.RemoveListener(
                GameEvents.WeaponSelectionRequested,
                ShowWeaponSelection);
        }
    }

    private void ShowWeaponSelection()
    {
        navigation.ShowPanel<WeaponSelectPanel>();
    }

    private void ResolveDepend()
    {
        if (waveManager == null)
            waveManager = GetComponent<WaveManager>();

        if (enemySpawner == null)
            enemySpawner = GetComponent<EnemySpawner>();

        if (objectPool == null)
            objectPool = GetComponent<PoolManager>();

        if (weaponVFX == null)
            weaponVFX = GetComponent<WeaponVFX>();

        if (player == null)
            player = FindObjectOfType<PlayerController>();

        if (weaponManager == null && player != null)
            weaponManager = player.GetComponent<WeaponManager>();
    }

    /// <summary>
    /// 校验场景配置，如果没有找到相关脚本，则直接返回
    /// </summary>
    /// <returns></returns>
    private bool ValidDepend()
    {
        bool isValid = true;

        if (waveManager == null)
        {
            Debug.LogError("[GameBootstrapper] WaveManager 缺失", this);
            isValid = false;
        }

        if (enemySpawner == null)
        {
            Debug.LogError("[GameBootstrapper] EnemySpawner 缺失", this);
            isValid = false;
        }

        if (objectPool == null)
        {
            Debug.LogError("[GameBootstrapper] PoolManager 缺失", this);
            isValid = false;
        }

        if (weaponVFX == null)
        {
            Debug.LogError("[GameBootstrapper] WeaponVFX 缺失", this);
            isValid = false;
        }

        if (player == null)
        {
            Debug.LogError("[GameBootstrapper] PlayerController 缺失", this);
            isValid = false;
        }

        if (weaponManager == null)
        {
            Debug.LogError("[GameBootstrapper] WeaponManager 缺失", this);
            isValid = false;
        }

        return isValid;
    }
}
