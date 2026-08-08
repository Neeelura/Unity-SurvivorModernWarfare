using System;
using System.Collections;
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
        instance = this;
        package = YooAssets.GetPackage(PackageName);
        canvasTrans = transform;
        DamagePopup = GetComponent<DamagePopup>();

        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        foreach (var handle in panelHandleDic.Values)
        {
            handle.Release();
        }
        canvasHandle?.Release();

        if (instance == this)
            instance = null;
    }

    /// <summary>
    /// 面板显示
    /// </summary>
    public T ShowPanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            panelDic[panelName].Show();
            return panelDic[panelName] as T;
        }

        string location = $"UI_{panelName}";
        AssetHandle handle = package.LoadAssetSync<GameObject>(location);

        GameObject panelObj = handle.InstantiateSync(new InstantiateOptions(true, canvasTrans, false));
        T panel = panelObj.GetComponent<T>();
        panelDic.Add(panelName, panel);
        panelHandleDic.Add(panelName, handle);


        panel.Init();
        panel.Show();
        return panel;
    }

    /// <summary>
    /// 隐藏面板
    /// </summary>
    public void HidePanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            panelDic[panelName].Hide();
            Destroy(panelDic[panelName].gameObject);

            panelDic.Remove(panelName);
            panelHandleDic[panelName].Release();
            panelHandleDic.Remove(panelName);
        }
    }

    public void HideAllPanels()
    {
        foreach (BasePanel panel in panelDic.Values)
        {
            panel.Hide();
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
