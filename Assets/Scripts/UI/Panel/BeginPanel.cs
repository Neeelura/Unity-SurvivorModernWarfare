using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 主菜单面板
/// </summary>
public class BeginPanel : BasePanel
{
    [Header("按钮")]
    public Button btnStart;
    public Button btnContinue;
    public Button btnQuit;

    public override void Init()
    {
        btnStart.onClick.AddListener(() =>
        {
            SaveSystem.IsContinueMode = false;
            SaveSystem.ClearRuntimeState();

            Time.timeScale = 1f;
            UIManager.Instance.HidePanel<BeginPanel>();
            Boot.Instance.LoadScene(Boot.GameSceneLocation);
        });

        btnContinue.onClick.AddListener(() =>
        {
            SaveData data = SaveSystem.Load();
            if (!data.CanContinue) return;

            SaveSystem.IsContinueMode = true;

            Time.timeScale = 1f;
            UIManager.Instance.HidePanel<BeginPanel>();
            Boot.Instance.LoadScene(Boot.GameSceneLocation);
        });

        btnQuit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
