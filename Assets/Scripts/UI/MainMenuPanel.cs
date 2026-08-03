using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 主菜单面板
/// </summary>
public class MainMenuPanel : BasePanel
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
            SceneManager.LoadScene("GameScene");
            UIManager.Instance.HidePanel<MainMenuPanel>();
        });

        btnContinue.onClick.AddListener(() =>
        {
            SaveData data = SaveSystem.Load();
            if (!data.CanContinue) return;

            SaveSystem.IsContinueMode = true;
            SceneManager.LoadScene("GameScene");
            UIManager.Instance.HidePanel<MainMenuPanel>();
        });

        btnQuit.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
