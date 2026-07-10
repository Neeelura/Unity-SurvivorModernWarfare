using System;
using UnityEngine;
using UnityEngine.UI;
using XLua;

[LuaCallCSharp]
public class LuaPanel : MonoBehaviour
{
    private LuaTable _luaTable;
    private Action<LuaTable, LuaPanel> _luaOnShow;
    private Action<LuaTable, LuaPanel> _luaOnClose;

    /// <summary>
    /// 设置 Lua 表和类名，用于绑定生命周期方法
    /// </summary>
    /// <param name="luaTable">Lua 表</param>
    public void Initialize(LuaTable luaTable)
    {
        _luaTable = luaTable;
        // 获取 Lua 类的生命周期方法
        // 由于 Lua 调用方法时需要传入 self 参数，所以这里使用 Action<LuaTable, LuaPanel>
        _luaOnShow = _luaTable.Get<Action<LuaTable, LuaPanel>>("OnShow");
        _luaOnClose = _luaTable.Get<Action<LuaTable, LuaPanel>>("OnClose");
    }

    /// <summary>
    /// 供 UIManager 调用：显示面板
    /// </summary>
    public void OnShow()
    {
        gameObject.SetActive(true);
        _luaOnShow?.Invoke(_luaTable, this);
    }

    /// <summary>
    /// 供 UIManager 调用：隐藏面板
    /// </summary>
    public void OnClose()
    {
        _luaOnClose?.Invoke(_luaTable, this);
        gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        _luaOnShow = null;
        _luaOnClose = null;

        _luaTable?.Dispose();
        _luaTable = null;
    }


    // 查找 UI 控件
    public T FindComponent<T>(string path) where T : Component
    {
        Transform target = transform.Find(path);
        return target?.GetComponent<T>();
    }
    public Button FindButton(string path) => FindComponent<Button>(path);
    public Text FindText(string path) => FindComponent<Text>(path);
    public Image FindImage(string path) => FindComponent<Image>(path);
    public Slider FindSlider(string path) => FindComponent<Slider>(path);
    public Toggle FindToggle(string path) => FindComponent<Toggle>(path);
    public Transform FindTransform(string path) => transform.Find(path);

    // Button 事件绑定
    public void AddButtonListener(Button btn, Action callback)
    {
        if (btn == null) return;
        btn.onClick.AddListener(() =>
        {
            if (_luaTable != null) callback?.Invoke();
        });
    }
    // Toggle 事件绑定
    public void AddToggleListener(Toggle toggle, Action<bool> callback)
    {
        if (toggle == null) return;
        toggle.onValueChanged.AddListener((isOn) =>
        {
            if (_luaTable != null) callback?.Invoke(isOn);
        });
    }

    // Slider 事件绑定
    public void AddSliderListener(Slider slider, Action<float> callback)
    {
        if (slider == null) return;
        slider.onValueChanged.AddListener((value) =>
        {
            if (_luaTable != null) callback?.Invoke(value);
        });
    }
}
