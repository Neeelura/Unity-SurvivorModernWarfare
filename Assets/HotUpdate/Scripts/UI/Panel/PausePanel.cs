using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 暂停菜单面板
/// ESC 键呼出/关闭
/// </summary>
public class PausePanel : BasePanel
{
    [Header("按钮")]
    public Button btnContinue;
    public Button btnRestart;
    public Button btnMainMenu;

    public override void Init()
    {
        btnContinue.onClick.AddListener(() =>
        {
            UIManager.Instance.ClosePanel<PausePanel>();
            Time.timeScale = 1f;
        });

        btnRestart.onClick.AddListener(() =>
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

    protected override void OnOpen()
    {
        Time.timeScale = 0f; // 暂停游戏
    }

    protected override void OnClose()
    {
        Time.timeScale = 1f; // 恢复游戏
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UIManager.Instance.ClosePanel<PausePanel>();
        }
    }
}
