# 幸存者：现代战争 (Survivor: Modern Warfare)

一个基于 Unity 的 2.5D 俯视角生存 Roguelite Demo，玩法为“击杀敌人、获取经验、升级武器、挑战 25 波敌潮”。

核心循环：**击杀敌人 → 获取经验 → 武器升级抽选 → 强化构筑 → 生存至更高波次**。

## 项目概况

| 项目 | 当前配置 |
|------|----------|
| Unity | 2022.3.62f3 |
| 目标平台 | Windows PC (`StandaloneWindows64`) |
| 渲染管线 | Built-in Render Pipeline |
| 编程语言 | C# |
| UI | UGUI |
| 资源管理 | YooAsset 3.0.5 |
| 热更新 | HybridCLR |
| 输入 | Legacy Input Manager |
| AI | NavMesh / NavMeshAgent |
| 数据 | ScriptableObject |

## 启动流程

入口为 `BootScene`，BeginScene 和 GameScene 由 YooAsset 以资源场景方式加载：

```text
BootScene
  └─ Boot (GameAOT)
       ├─ 初始化 YooAsset / GamePackage
       ├─ 加载 Code_HotUpdate.dll
       ├─ Windows Player 加载 AOT 补充元数据
       ├─ 反射调用 HotUpdate.Entry.Run()
       ├─ 加载 Scenes_BeginScene
       └─ 由 BeginBoot / UI 进入 Scenes_GameScene
```

## 目录结构

```text
Assets/
├─ AOT/
│  ├─ GameAOT.asmdef
│  ├─ Bootstrap/Boot.cs
│  └─ HybridCLRGenerate/       # AOTGenericReferences.cs、link.xml
├─ HotUpdate/
│  ├─ HotUpdate.asmdef
│  ├─ Entry.cs
│  └─ Scripts/                  # 全部业务运行时代码
├─ GameRes/                     # UI、Prefab、动画、数据、材质、Sprite 等
├─ Scenes/
│  ├─ BootScene.unity
│  ├─ BeginScene.unity
│  └─ GameScene.unity
├─ HotUpdateAssets/
│  ├─ HotUpdate.dll.bytes
│  └─ AOTMetadata/              # mscorlib、System.Core 等补充元数据
├─ BundleCollectorSetting.asset
└─ StreamingAssets/yoo/         # YooAsset 本地内置包
```

## 程序集划分

### GameAOT

`Assets/AOT/GameAOT.asmdef` 是 Player 内置程序集，包含：

- `Boot` 启动器
- YooAsset 初始化和场景切换
- HybridCLR 运行时调用
- AOT 补充元数据加载
- HybridCLR 生成的 `AOTGenericReferences` 和 `link.xml`

### HotUpdate

`Assets/HotUpdate/HotUpdate.asmdef` 是 HybridCLR 热更新程序集，包含：

- BeginBoot / GameBoot
- FSM、事件、对象池
- 玩家、敌人、武器、掉落物和波次系统
- UIManager、BasePanel 和各 UI Panel
- `HotUpdate.Entry` 热更新入口

HotUpdate 引用 GameAOT，依赖方向为：

```text
HotUpdate  →  GameAOT
```

Boot 不直接引用 UI 或其它业务类型，而是通过 `BeforeSceneLoad` 回调连接热更新层。

## YooAsset 资源策略

当前 `GamePackage` 的显式收集入口位于 `Assets/BundleCollectorSetting.asset`：

| 分组 | 收集内容 | 地址示例 |
|------|----------|----------|
| UI | `Assets/GameRes/Prefabs/UI` | `UI_BeginPanel` |
| Scenes | BeginScene、GameScene | `Scenes_BeginScene` |
| Code | HotUpdate DLL、AOTMetadata | `Code_HotUpdate.dll` |

场景和 Prefab 引用的材质、贴图、动画、模型、ScriptableObject 等依赖会由 YooAsset 自动进入共享依赖 Bundle。

当前 UI 由 `UIManager` 根据地址动态加载：

```text
UI_Canvas
UI_BeginPanel
UI_PausePanel
UI_PlayerHUDPanel
UI_ResultPanel
UI_WeaponSelectPanel
UI_WeaponCard
UI_DamagePopup
```

## 已实现功能

- FSM 状态机：玩家和敌人共享基础状态机框架。
- 事件与流程：波次开始、升级、经验、生命值、武器选择等状态同步。
- 玩家成长：经验升级、属性计算、存档与继续游戏。
- 武器系统：6 把武器、5 级成长、近战连击、远程自动攻击。
- 武器效果：穿透、散射、AOE、DOT。
- 敌人系统：Wanderer、Runner、Brute 三种敌人，25 波递增难度。
- 对象池：敌人、掉落物、飘字、武器特效复用。
- UI：开始、暂停、HUD、武器选择、结果等面板。
- 本地热更新链路：BootScene → GamePackage → HotUpdate.dll → 反射入口 → 资源场景。
- Windows IL2CPP 所需的 AOT 补充元数据链路。

## 当前数值基线

### 玩家与升级

| 项目 | 当前值 |
|------|--------|
| 最大生命值 | 100 |
| 基础移速 | 5 |
| 暴击 | 5% 概率 / 150% 伤害 |
| 受伤保护 | 0.3 秒 |
| 升级经验 | `50 + level × 10` |
| 等级伤害 | 每级 +1%，累计最高 +100% |
| 武器抽选 | 每 5 级一次；4 槽位；每把最高 5 级 |

### 敌人与掉落

| 敌人 | 基础 HP | 基础伤害 | 基础移速 | EXP | 每波 HP / 伤害 / 移速成长 |
|------|--------:|---------:|---------:|----:|--------------------------:|
| Wanderer | 80 | 10 | 3 | 8 | 15% / 3% / 1% |
| Runner | 60 | 15 | 6 | 12 | 15% / 3% / 1% |
| Brute | 200 | 30 | 3 | 22 | 18% / 3% / 1% |

### 武器升级

| 武器等级 | 1 | 2 | 3 | 4 | 5 |
|---------|--:|--:|--:|--:|--:|
| 伤害倍率 | 1.00 | 1.30 | 1.65 | 2.05 | 2.50 |
| 攻击频率倍率 | 1.00 | 1.12 | 1.25 | 1.40 | 1.60 |
| 综合 DPS 倍率 | 1.00 | 1.46 | 2.06 | 2.87 | 4.00 |

## 本地构建提示

1. 使用 Unity `2022.3.62f3` 打开项目。
2. 等待脚本编译和资源导入完成。
3. HybridCLR 代码变更后执行 `HybridCLR/Generate/All`。
4. 编译 HotUpdate DLL，并更新 `Assets/HotUpdateAssets/HotUpdate.dll.bytes`。
5. 更新 AOT 补充元数据，目标平台为 `StandaloneWindows64`。
6. 使用 YooAsset 构建 `GamePackage`，确认版本 Manifest 和 Bundle 已复制到 `Assets/StreamingAssets/yoo/GamePackage`。
7. 构建 Windows IL2CPP Player，从 `BootScene` 验证启动和场景切换。