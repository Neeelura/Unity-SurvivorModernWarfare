using UnityEngine;

/// <summary>
/// UI 面板基类
/// </summary>
public abstract class BasePanel : MonoBehaviour
{
    /// <summary>
    /// 面板初始化
    /// 由 UIManager 在实例化后、Open() 前调用，只执行一次
    /// </summary>
    public abstract void Init();

    /// <summary>
    /// 打开面板
    /// </summary>
    public virtual void Open()
    {
        gameObject.SetActive(true);
        OnOpen();
    }

    /// <summary>
    /// 关闭面板
    /// </summary>
    public virtual void Close()
    {
        OnClose();
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 面板打开时调用
    /// </summary>
    protected virtual void OnOpen() { }

    /// <summary>
    /// 面板关闭时调用
    /// </summary>
    protected virtual void OnClose() { }
}
