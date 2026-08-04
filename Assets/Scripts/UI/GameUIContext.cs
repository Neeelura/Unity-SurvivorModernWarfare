/// <summary>
/// 供 UI 侧的依赖集合
/// </summary>
public sealed class GameUIContext
{
    public WaveManager SessionState { get; }
    public WeaponManager WeaponLoadout { get; }
    public PlayerLevel PlayerProgress { get; }
    public PlayerStats PlayerStats { get; }

    public GameUIContext(
        WaveManager sessionState,
        WeaponManager weaponLoadout,
        PlayerLevel playerProgress,
        PlayerStats playerStats)
    {
        SessionState = sessionState;
        WeaponLoadout = weaponLoadout;
        PlayerProgress = playerProgress;
        PlayerStats = playerStats;
    }
}
