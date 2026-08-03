/// <summary>
/// 敌人的追击状态，生成后直接锁定玩家并持续追击，永不返回巡逻。
/// </summary>
public class EnemyState_Chase : EnemyState_Base
{
    private const float PATH_UPDATE_INTERVAL = 0.2f;
    private float pathUpdateTimer;

    public EnemyState_Chase(EnemyController enemy, StateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void OnEnter()
    {
        base.OnEnter();
        enemy.animController.DoMove(true);
        pathUpdateTimer = 0f;
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        // 进入攻击范围则切换攻击
        if (nowTargetSqrDist <= enemy.attackRangeSqr)
        {
            stateMachine.ChangeState(enemy.attackState);
            return;
        }

        pathUpdateTimer -= UnityEngine.Time.deltaTime;
        if (pathUpdateTimer <= 0f)
        {
            enemy.DoMove(enemy.player.transform.position);
            pathUpdateTimer = PATH_UPDATE_INTERVAL;
        }
    }
}
