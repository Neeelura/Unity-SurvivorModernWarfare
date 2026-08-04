using System.Collections.Generic;
using UnityEngine;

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
            if (instance != null)
                return instance;

            instance = FindObjectOfType<UIManager>();
            if (instance != null)
                return instance;

            GameObject canvasPrefab =
                Resources.Load<GameObject>("Prefabs/UI/Canvas");
            if (canvasPrefab == null)
            {
                Debug.LogError(
                    "[UIManager] Missing Resources/Prefabs/UI/Canvas prefab.");
                return null;
            }

            GameObject canvas = Instantiate(canvasPrefab);
            instance = canvas.GetComponent<UIManager>();
            if (instance == null)
                instance = canvas.AddComponent<UIManager>();

            return instance;
        }
    }

    private readonly Dictionary<string, BasePanel> panelDic =
        new Dictionary<string, BasePanel>();
    private Transform canvasTrans;
    private GameUIContext gameContext;

    public DamagePopup DamagePopup { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        canvasTrans = transform;
        DamagePopup = GetComponent<DamagePopup>();

        if (DamagePopup == null)
        {
            Debug.LogError(
                "[UIManager] Canvas root requires a DamagePopup component.",
                this);
        }

        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    public void Configure(GameUIContext context)
    {
        gameContext = context ??
            throw new System.ArgumentNullException(nameof(context));

        foreach (BasePanel panel in panelDic.Values)
        {
            if (panel != null)
                panel.BindContext(gameContext);
        }
    }

    /// <summary>
    /// 面板显示
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public T ShowPanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            T existingPanel = panelDic[panelName] as T;
            BindPanel(existingPanel);
            return existingPanel;
        }

        GameObject panelObj = Object.Instantiate(Resources.Load<GameObject>("Prefabs/UI/" + panelName));
        panelObj.transform.SetParent(canvasTrans, false);

        T panel = panelObj.GetComponent<T>();
        BindPanel(panel);
        panel.Init();
        panelDic.Add(panelName, panel);
        panel.Show();
        return panel;
    }

    /// <summary>
    /// 隐藏面板
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public void HidePanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        if (panelDic.ContainsKey(panelName))
        {
            panelDic[panelName].Hide();
            Object.Destroy(panelDic[panelName].gameObject);
            panelDic.Remove(panelName);
        }
    }

    public bool IsPanelVisible<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;
        return panelDic.TryGetValue(panelName, out BasePanel panel) &&
               panel != null &&
               panel.gameObject.activeSelf;
    }

    private void BindPanel(BasePanel panel)
    {
        if (panel == null)
            return;

        panel.BindNavigation(this);
        if (gameContext != null)
            panel.BindContext(gameContext);
    }
}
