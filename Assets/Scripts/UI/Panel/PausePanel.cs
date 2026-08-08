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
            UIManager.Instance.HidePanel<PausePanel>();
            Time.timeScale = 1f;
        });

        btnRestart.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            UIManager.Instance.HidePanel<PlayerHUDPanel>();
            UIManager.Instance.HidePanel<PausePanel>();
            Boot.Instance.LoadScene(Boot.GameSceneLocation);
        });

        btnMainMenu.onClick.AddListener(() =>
        {
            Time.timeScale = 1f;
            UIManager.Instance.HidePanel<PlayerHUDPanel>();
            UIManager.Instance.HidePanel<PausePanel>();
            Boot.Instance.LoadScene(Boot.BeginSceneLocation);
        });
    }

    protected override void OnShow()
    {
        base.OnShow();
        Time.timeScale = 0f; // 暂停游戏
    }

    protected override void OnHide()
    {
        base.OnHide();
        Time.timeScale = 1f; // 恢复游戏
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UIManager.Instance.HidePanel<PausePanel>();
        }
    }
}
