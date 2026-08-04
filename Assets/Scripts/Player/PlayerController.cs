using UnityEngine;

/// <summary>
/// 玩家控制器，处理玩家移动、攻击、受击等核心逻辑
/// </summary>
public class PlayerController : MonoBehaviour, IDamageable
{
    [Header("基础属性")]
    public int maxHp = 100;                 // 最大生命值
    public float baseSpeed = 5f;            // 基础移动速度
    public float turnSpeed = 10f;           // 转向速度
    public float basePickupRange = 2f;      // 基础拾取范围
    public float baseAttackRange = 3f;      // 基础攻击索敌范围

    [Header("受伤保护")]
    [Min(0f)]
    public float damageCooldown = 0.3f;     // 避免密集敌人在同一帧叠加伤害

    [Header("暴击属性")]
    [Range(0f, 1f)]
    public float critRate = 0.05f;          // 暴击率
    public float critMultiplier = 1.5f;     // 暴击伤害倍率

    public WeaponData dagger;               // 匕首武器数据
    public Transform attackPoint;           // 攻击判定中心点
    public LayerMask enemyLayers;           // 敌人所在的层

    private CharacterController controller; // 角色移动控制器
    private Camera mainCamera;              // 主摄像机引用
    private bool isDead;                    // 防止死亡逻辑重复触发
    private float nextDamageTime;
    private WaveManager waveManager;
    private PlayerLevel playerLevel;
    private PlayerStats playerStats;
    private CombatFeedback combatFeedback;
    [HideInInspector] public PlayerAnimController animController;   // 动画控制器引用

    public float PickupRange => playerStats?.TotalPickupRange ?? basePickupRange;

    // 伤害判定缓存
    private Collider[] hitResults = new Collider[10];

    // FSM 状态机
    public StateMachine FSM { get; private set; }               // 状态机实例
    public PlayerState_Idle idleState { get; private set; }     // 空闲状态
    public PlayerState_Move moveState { get; private set; }     // 移动状态
    public PlayerState_Attack attackState { get; private set; } // 攻击状态

    private void Awake()
    {
        // 初始化状态机和所有状态实例
        FSM = new StateMachine();
        idleState = new PlayerState_Idle(this, FSM);
        moveState = new PlayerState_Move(this, FSM);
        attackState = new PlayerState_Attack(this, FSM);

        // 获取子对象的动画控制器（Animator 所在的子物体）
        animController = GetComponentInChildren<PlayerAnimController>();
    }

    void Start()
    {
        // 获取组件引用
        controller = GetComponent<CharacterController>();
        mainCamera = Camera.main;

        // 设置初始状态为空闲
        FSM.ChangeState(idleState);
    }

    void Update()
    {
        // 每帧更新状态机
        FSM.Update();
    }

    public void Init(WaveManager waveManager, PlayerLevel playerLevel, PlayerStats playerStats, CombatFeedback combatFeedback)
    {
        if (waveManager == null || playerLevel == null || playerStats == null || combatFeedback == null)
        {
            Debug.LogError("[PlayerController] 相关组件或未初始化", this);
            return;
        }

        this.waveManager = waveManager;
        this.playerLevel = playerLevel;
        this.playerStats = playerStats;
        this.combatFeedback = combatFeedback;
    }

    public void GainExp(int amount)
    {
        playerLevel?.GainExp(amount);
    }

    public void Heal(int amount)
    {
        playerStats?.Heal(amount);
    }

    /// <summary>
    /// 处理玩家移动
    /// </summary>
    public void DoMove(float h, float v)
    {
        // 计算世界坐标系下的移动方向
        Vector3 worldMoveDir = new Vector3(h, 0, v);

        float moveSpeed = playerStats?.TotalSpeed ?? baseSpeed;
        controller.Move((worldMoveDir.normalized * moveSpeed + Physics.gravity) * Time.deltaTime);
    }

    /// <summary>
    /// 鼠标瞄准
    /// </summary>
    public void DoAim()
    {
        // 从摄像机位置发射一条射线，经过鼠标位置
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        // 创建一个水平面（y=0），用于检测射线与地面的交点
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        // 计算射线与平面的交点
        if (groundPlane.Raycast(ray, out float enter))
        {
            // 获取交点位置
            Vector3 hitPoint = ray.GetPoint(enter);
            // 保持角色在当前高度，只改变水平朝向
            hitPoint.y = transform.position.y;

            // 计算目标旋转（朝向交点方向）
            Quaternion targetRotation = Quaternion.LookRotation(hitPoint - transform.position);
            // turnSpeed * Time.deltaTime: 每帧旋转的角度比例
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// 执行攻击判定，对攻击范围内所有敌人造成伤害
    /// 伤害公式：武器基础伤害 × (1+攻击加成) × (1+伤害加成) × 暴击倍率 × 随机波动
    /// </summary>
    public void DoAttack()
    {
        // 在攻击点周围球体范围内检测敌人
        int hitCount = Physics.OverlapSphereNonAlloc(
            attackPoint.position,      // 检测中心
            playerStats.CalculateAttackRange(dagger.attackRange),        // 检测半径
            hitResults,                // 结果缓存数组
            enemyLayers                // 只检测敌人层
        );

        // 遍历检测到的敌人，逐一结算伤害
        for (int i = 0; i < hitCount; i++)
        {
            IDamageable target = hitResults[i].GetComponent<IDamageable>();
            if (target != null)
            {
                int finalDamage;
                bool isCritical = false;

                finalDamage = playerStats.CalculateDamage(dagger.baseDamage, out isCritical);

                Vector3 hitPos = hitResults[i].transform.position;
                target.TakeDamage(finalDamage, hitPos);
                combatFeedback.ShowDamage(hitPos, finalDamage, isCritical);
            }
        }
    }

    /// <summary>
    /// 玩家受伤
    /// </summary>
    /// <param name="damage">原始伤害值</param>
    /// <param name="hitPoint">受击点位置</param>
    public void TakeDamage(int damage, Vector3 hitPoint)
    {
        if (isDead || Time.time < nextDamageTime) return;

        nextDamageTime = Time.time + damageCooldown;

        // 检查是否死亡
        if (playerStats.ApplyDamage(damage) == 0)
        {
            isDead = true;
            DoDie();
        }
    }

    /// <summary>
    /// 玩家死亡逻辑
    /// </summary>
    public void DoDie()
    {
        // 通知波次系统
        waveManager?.StopGame();
    }
}
