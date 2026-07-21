using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using XLua;

public class LuaUIManager
{
    private static LuaUIManager _instance = new LuaUIManager();
    public static LuaUIManager Instance => _instance;

    private Dictionary<string, LuaPanel> _panelDict = new Dictionary<string, LuaPanel>();

    private Transform _canvasTrans;

    LuaUIManager()
    {
        GameObject canvas = Object.Instantiate(Resources.Load<GameObject>("Prefabs/UI/Canvas"));
        _canvasTrans = canvas.transform;
        Object.DontDestroyOnLoad(canvas);
    }

    // 打开面板
    public LuaPanel ShowPanel(string panelName, LuaTable luaTable)
    {
        if (_panelDict.TryGetValue(panelName, out var existPanel))
            return existPanel;

        GameObject panelObj = Object.Instantiate(Resources.Load<GameObject>("Prefabs/UI/" + panelName));
        panelObj.transform.SetParent(_canvasTrans, false);

        LuaPanel panel = panelObj.GetComponent<LuaPanel>();
        panel.Initialize(luaTable);
        _panelDict.Add(panelName, panel);
        panel.OnShow();

        return panel;
    }

    // 隐藏面板
    public void ClosePanel(string panelName)
    {

        if (_panelDict.ContainsKey(panelName))
        {
            _panelDict[panelName].OnClose();
            Object.Destroy(_panelDict[panelName].gameObject);
            _panelDict.Remove(panelName);
        }
    }
}
