using UnityEngine;

/// <summary>
/// 医疗包 — 拾取后恢复生命值
/// </summary>
public class Medkit : PickupBase
{
    public int healAmount = 30;

    protected override void OnPickup(PlayerController collectingPlayer)
    {
        collectingPlayer.Heal(healAmount);
    }
}
