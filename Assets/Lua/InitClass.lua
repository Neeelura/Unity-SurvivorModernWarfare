-- 常用类别名
-- 面向对象支持
require("Object")
-- 字符串拆分
require("Tools/SplitTools")
-- Json 解析
Json = require("Tools/JsonUtility")

-- Unity 相关
GameObject = CS.UnityEngine.GameObject
Resources = CS.UnityEngine.Resources
Transform = CS.UnityEngine.Transform
RectTransform = CS.UnityEngine.RectTransform
TextAsset = CS.UnityEngine.TextAsset
SceneManager = CS.UnityEngine.SceneManagement.SceneManager
Application = CS.UnityEngine.Application


SpriteAtlas = CS.UnityEngine.U2D.SpriteAtlas

Vector2 = CS.UnityEngine.Vector2
Vector3 = CS.UnityEngine.Vector3

-- UI 相关
UI = CS.UnityEngine.UI
Image = UI.Image
Text = UI.Text
Button = UI.Button
Toggle = UI.Toggle
ScrollRect = UI.ScrollRect

-- 自定义脚本相关
UIManager = CS.LuaUIManager.Instance
ABManager = CS.ABManager:GetInstance()
SaveSystem = CS.SaveSystem