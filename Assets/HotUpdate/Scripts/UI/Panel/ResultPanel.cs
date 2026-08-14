using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 结算面板
/// 游戏结束（死亡或通关）时显示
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

    public override void Init()
    {
        btnPlayAgain.onClick.AddListener(() =>
        {
            SaveSystem.IsContinueMode = false;
            SaveSystem.ClearRuntimeState();
            Boot.Instance.LoadScene(Boot.GameSceneLocation);
        });

        btnMainMenu.onClick.AddListener(() =>
        {
            Boot.Instance.LoadScene(Boot.BeginSceneLocation);
        });
    }

    /// <summary>
    /// 显示结算界面
    /// </summary>
    protected override void OnOpen()
    {
        Time.timeScale = 0f;

        int waves = WaveManager.Instance.CurrentWave;
        int kills = WaveManager.Instance.TotalKills;
        int level = PlayerLevel.Instance.Level;

        txtWaves.text = $"存活波次: {waves} / {WaveManager.Instance.TotalWaves}";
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
