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
                GameObject canvas = Instantiate(Resources.Load<GameObject>("Prefabs/UI/Canvas"));
                instance = canvas.AddComponent<UIManager>();
            }
            return instance;
        }
    }

    private readonly Dictionary<string, BasePanel> panelDic = new Dictionary<string, BasePanel>();
    private readonly Dictionary<string, AssetHandle> panelHandleDic = new Dictionary<string, AssetHandle>();
    private Transform canvasTrans;

    public DamagePopup DamagePopup { get; private set; }

    private void Awake()
    {
        instance = this;
        canvasTrans = transform;
        DamagePopup = GetComponent<DamagePopup>();

        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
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

        GameObject panelObj = Instantiate(Resources.Load<GameObject>("Prefabs/UI/" + panelName));
        panelObj.transform.SetParent(canvasTrans, false);

        T panel = panelObj.GetComponent<T>();
        panel.Init();
        panelDic.Add(panelName, panel);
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

    public IEnumerator ShowPanelAsync<T>(ResourcePackage package, string location) where T : BasePanel
    {
        string panelName = typeof(T).Name;

        if (panelDic.ContainsKey(panelName))
        {
            panelDic[panelName].Show();
            yield break;
        }

        AssetHandle handle = package.LoadAssetAsync<GameObject>(location);

        yield return handle;

        InstantiateOperation operation =
            handle.InstantiateAsync(new InstantiateOptions(true, canvasTrans, false));

        yield return operation;

        T panel = operation.Result.GetComponent<T>();

        panelDic.Add(panelName, panel);
        panelHandleDic.Add(panelName, handle);
        panel.Init();
        panel.Show();
    }
}
