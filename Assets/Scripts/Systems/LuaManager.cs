using System.IO;
using UnityEngine;
using XLua;

/// <summary>
/// Lua 管理器
/// 提供 xLua 解析器
/// </summary>
public class LuaManager
{
    private static LuaManager instance = new LuaManager();
    public static LuaManager Instance => instance;

    private LuaEnv luaEnv;

    // _G 表
    public LuaTable Global => luaEnv.Global;

    /// <summary>
    /// LuaManager 初始化
    /// </summary>
    public void Init()
    {
        if (luaEnv != null)
        {
            return;
        }
        luaEnv = new LuaEnv();

        luaEnv.AddLoader((ref string filepath) =>
        {
            Debug.Log(filepath);

            string path = Application.dataPath + "/Lua/" + filepath + ".lua";

            if (File.Exists(path))
            {
                return File.ReadAllBytes(path);
            }
            else
            {
                Debug.LogError($"Lua file not found: {path}");
            }

            return null;
        });

        luaEnv.AddLoader((ref string filepath) =>
        {
            TextAsset luaText = ABManager.GetInstance().LoadResource<TextAsset>("lua", filepath + ".lua");
            if (luaText != null)
            {
                return luaText.bytes;
            }
            else
            {
                Debug.LogError($"Lua file not found in AB: {filepath}");
            }
            return null;
        });
    }

    /// <summary>
    /// 执行 Lua 脚本
    /// </summary>
    /// <param name="str">脚本名</param>
    private void DoString(string str)
    {
        if (luaEnv == null)
        {
            Debug.LogError("LuaEnv is not initialized. Call LuaManager.Instance.Init() first.");
            return;
        }
        luaEnv.DoString(str);
    }

    public void DoLuaFile(string fileName)
    {
        string str = string.Format("require('{0}')", fileName);
        DoString(str);
    }

    /// <summary>
    /// Lua 垃圾回收
    /// </summary>
    public void Tick()
    {
        if (luaEnv == null)
        {
            Debug.LogError("LuaEnv is not initialized. Call LuaManager.Instance.Init() first.");
            return;
        }
        luaEnv.Tick();
    }

    /// <summary>
    /// 销毁 Lua 解析器
    /// </summary>
    public void Dispose()
    {
        if (luaEnv == null)
        {
            Debug.LogError("LuaEnv is not initialized. Call LuaManager.Instance.Init() first.");
            return;
        }
        luaEnv.Dispose();
    }
}
