using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 结算面板
/// 游戏结束（死亡或通关）时显示
/// 数据通过 GameUIContext 注入，不依赖其他面板实例
/// </summary>
public class ResultPanel : BasePanel
{
    [Header("结果展示")]
    public Text txtWaves;
    public Text txtKills;
    public Text txtLevel;

    [Header("历史最佳")]
    public Text txtBestWaves;
    public Text txtBestKills;

    [Header("按钮")]
    public Button btnPlayAgain;
    public Button btnMainMenu;

    private WaveManager sessionState;
    private PlayerLevel playerProgress;

    public override void BindContext(GameUIContext context)
    {
        sessionState = context.SessionState;
        playerProgress = context.PlayerProgress;
    }

    public override void Init()
    {
        btnPlayAgain.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("GameScene");
            Navigation.HidePanel<PlayerHUDPanel>();
            Navigation.HidePanel<ResultPanel>();
        });

        btnMainMenu.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("BeginScene");
            Navigation.HidePanel<PlayerHUDPanel>();
            Navigation.HidePanel<ResultPanel>();
        });
    }

    /// <summary>
    /// 显示结算界面
    /// </summary>
    protected override void OnShow()
    {
        if (sessionState == null || playerProgress == null)
        {
            Debug.LogError("[ResultPanel] Missing GameUIContext.", this);
            return;
        }

        Time.timeScale = 0f;

        int waves = sessionState.CurrentWave;
        int kills = sessionState.TotalKills;
        int level = playerProgress.Level;

        txtWaves.text = $"存活波次: {waves} / {sessionState.TotalWaves}";
        txtKills.text = $"击杀数: {kills}";
        txtLevel.text = $"最高等级: {level}";

        SaveData save = SaveSystem.Load();
        save.bestWave = Mathf.Max(save.bestWave, waves);
        save.bestKills = Mathf.Max(save.bestKills, kills);
        SaveSystem.Save(save);

        txtBestWaves.text = $"最佳波次: {save.bestWave}";
        txtBestKills.text = $"最佳击杀: {save.bestKills}";
    }
}
