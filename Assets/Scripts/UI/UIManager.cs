using System.Collections.Generic;
using UnityEngine;
using YooAsset;

/// <summary>
/// UI 管理器
/// </summary>
public class UIManager : MonoBehaviour
{
    private static UIManager instance;

    public static UIManager Instance
    {
        get
        {
            if (instance == null)
            {
                ResourcePackage package = YooAssets.GetPackage(PackageName);
                AssetHandle handle = package.LoadAssetSync<GameObject>(CanvasLocation);
                GameObject canvas = handle.InstantiateSync();
                instance = canvas.AddComponent<UIManager>();
                instance.canvasHandle = handle;
            }
            return instance;
        }
    }

    private const string PackageName = "GamePackage";
    private const string CanvasLocation = "UI_Canvas";

    private readonly Dictionary<string, BasePanel> panelDic = new Dictionary<string, BasePanel>();
    private readonly Dictionary<string, AssetHandle> panelHandleDic = new Dictionary<string, AssetHandle>();

    private ResourcePackage package;
    private AssetHandle canvasHandle;
    private Transform canvasTrans;

    public DamagePopup DamagePopup { get; private set; }

    private void Awake()
    {
        package = YooAssets.GetPackage(PackageName);
        canvasTrans = transform;
        DamagePopup = GetComponent<DamagePopup>();

        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        foreach (BasePanel panel in panelDic.Values)
            panel.Close();

        foreach (var handle in panelHandleDic.Values)
            handle.Release();

        canvasHandle?.Release();

        if (instance == this)
            instance = null;
    }

    /// <summary>
    /// 打开面板
    /// </summary>
    public T ShowPanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.TryGetValue(panelName, out BasePanel existingPanel))
            return existingPanel as T;

        string location = $"UI_{panelName}";
        AssetHandle handle = package.LoadAssetSync<GameObject>(location);

        GameObject panelObj = handle.InstantiateSync(new InstantiateOptions(true, canvasTrans, false));
        T panel = panelObj.GetComponent<T>();
        panelDic.Add(panelName, panel);
        panelHandleDic.Add(panelName, handle);


        panel.Init();
        panel.Open();
        return panel;
    }

    /// <summary>
    /// 关闭并释放面板
    /// </summary>
    public void ClosePanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (!panelDic.TryGetValue(panelName, out BasePanel panel))
            return;

        panel.Close();
        Destroy(panel.gameObject);
        panelHandleDic[panelName].Release();
        panelDic.Remove(panelName);
        panelHandleDic.Remove(panelName);
    }

    public void CloseAllPanels()
    {
        foreach (BasePanel panel in panelDic.Values)
        {
            panel.Close();
            Destroy(panel.gameObject);
        }
        foreach (AssetHandle handle in panelHandleDic.Values)
        {
            handle.Release();
        }

        panelDic.Clear();
        panelHandleDic.Clear();
    }
}
