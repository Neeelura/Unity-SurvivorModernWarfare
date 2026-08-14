using UnityEngine;

/// <summary>
/// 玩家攻击状态
/// 支持三段连击：在攻击动画播放期间缓存玩家输入，
/// 动画结束后如果有缓存输入且未到第三段，则切换到下一段攻击。
/// 伤害判定由动画帧事件 OnAttackHit 触发
/// </summary>
public class PlayerState_Attack : PlayerState_Base
{
    public override int Priority => 1;

    // 0/1/2 分别对应三段攻击动画
    private int comboIndex;
    private bool pendingComboInput;

    public PlayerState_Attack(PlayerController player, StateMachine stateMachine) : base(player, stateMachine) { }

    public override void OnEnter()
    {
        pendingComboInput = false;

        player.animController.OnAttackHitEvent += OnAttackHit;
        player.animController.OnAttackEndEvent += OnAttackEnd;
        player.animController.DoAttack(comboIndex);
    }

    public override void OnUpdate()
    {
        player.DoMove(0, 0);
        player.animController.DoMove(0, 0);

        if (Input.GetMouseButtonDown(0))
            pendingComboInput = true;
    }

    public override void OnExit()
    {
        player.animController.OnAttackHitEvent -= OnAttackHit;
        player.animController.OnAttackEndEvent -= OnAttackEnd;
    }

    /// <summary>
    /// 动画帧事件回调：在攻击动画的打击帧触发
    /// 此时武器挥到最前方，执行伤害判定
    /// </summary>
    public void OnAttackHit()
    {
        player.DoAttack();
    }

    /// <summary>
    /// 动画帧事件回调：在攻击动画接近结束时触发
    /// 检查是否有缓存的连击输入，决定切换到下一段还是回到 Idle
    /// </summary>
    public void OnAttackEnd()
    {
        if (pendingComboInput && comboIndex < 2)
        {
            comboIndex++;
            stateMachine.ChangeState(player.attackState);
        }
        else
        {
            comboIndex = 0;
            stateMachine.ChangeState(player.idleState);
        }
    }
}
