using System.Collections;
using UnityEngine;
using YooAsset;

/// <summary>
/// BeginScene 启动器
/// 触发 UIManager 初始化并显示主菜单
/// </summary>
public class BeginBootstrap : MonoBehaviour
{
    private IEnumerator Start()
    {
        yield return UIManager.Instance.ShowPanelAsync<BeginPanel>(
            YooAssets.GetPackage("GamePackage"), "UI_BeginPanel");
    }
}
