using UnityEngine;

/// <summary>
/// 经验球 — 拾取后增加经验值
/// </summary>
public class ExpOrb : PickupBase
{
    public int expValue = 10;

    public void SetExperienceValue(int value)
    {
        expValue = Mathf.Max(0, value);
    }

    protected override void OnPickup(PlayerController collectingPlayer)
    {
        collectingPlayer.GainExp(expValue);
    }
}
