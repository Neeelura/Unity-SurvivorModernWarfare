using UnityEngine;

/// <summary>
/// 医疗包 — 拾取后恢复生命值
/// </summary>
public class Medkit : PickupBase
{
    public int healAmount = 30;

    protected override void OnPickup()
    {
        PlayerStats.Instance.hp = Mathf.Min(
            PlayerStats.Instance.hp + healAmount,
            PlayerStats.Instance.MaxHp);
        EventCenter.Broadcast<int>("PlayerHpChanged", PlayerStats.Instance.hp);
    }
}
