# 幸存者：现代战争 (Survivor: Modern Warfare)

**类吸血鬼幸存者 × 俯视角生存 Roguelite × 现代军事题材**

---

## 一、项目简介

本作是一款基于 Unity 引擎开发的 2.5D 俯视角生存 Roguelite 游戏 Demo。玩家操控角色在僵尸浪潮中生存，通过击杀敌人获取经验升级、收集并强化武器，最终存活至第 25 波或战死沙场。

核心玩法循环：**击杀僵尸 → 获取经验 → 升级抽选武器 → 变强 → 击杀更多僵尸**。单局长约 15–30 分钟，提供"割草爽感 + 构筑策略 + 成长反馈"的复合体验。

---

## 二、技术栈

| 层级 | 技术方案 |
|------|---------|
| 游戏引擎 | Unity 2022.3 LTS |
| 编程语言 | C# |
| 架构模式 | FSM 有限状态机 / 事件驱动 / 单例模式 / 对象池 |
| 数据管线 | ScriptableObject 配置武器与敌人数值，策划可脱离代码调参 |
| AI 寻路 | Unity NavMesh + NavMeshAgent |
| UI 系统 | UGUI + 动态面板管理 |
| 动画 | Animator + 动画事件回调驱动攻击判定 |
| 版本管理 | Git |

### 核心架构设计

```
Bootstrap/  (组合入口)    GameBootstrapper / MenuBootstrap
Core/       (基础设施)    EventCenter / StateMachine / PoolManager / ABManager
Player/     (玩家域)      PlayerController / PlayerLevel / PlayerStats / States
Enemy/      (敌人域)      EnemyController / EnemySpawner / States
Weapons/    (武器域)      WeaponManager / WeaponLoadout / WeaponCombat / WeaponVFX
Game/       (流程与存档)  WaveManager / SaveSystem / CameraController
Data/       (数据配置)    WeaponData(SO) / EnemyData(SO) / SaveData
UI/         (界面)        UIManager / BasePanel / GameUIContext / Panels
Pickups/    (掉落物)      DropSystem / PickupBase / ExpOrb / Medkit
```

### 技术亮点

**1. FSM 有限状态机**

- 通用 `StateMachine` 支持 `OnEnter/OnUpdate/OnExit` 生命周期和优先级打断
- 玩家 5 层 FSM 继承链（Base → Grounded → CanAttack → Idle/Move），攻击状态独立，static comboIndex 跨状态保持三段连击，任意状态均可攻击
- 敌人 4 状态（Chase → Attack ⇄ Hit → Dead），受击硬直 Priority=10，死亡 Priority=100 不可打断
- 玩家与敌人共用同一套 FSM 框架

**2. 事件驱动架构**

- 系统自身状态使用类型安全事件：`WaveStarted`、`LevelUp`、`ExpChanged`、`HpChanged`、`WeaponManager.Changed`
- 静态 `EventCenter` 仅保留 `EnemyDied` 和 `WeaponSelectionRequested` 两个跨系统通知，避免所有通信都依赖全局事件中心
- `GameBootstrapper` 在场景启动时集中组装玩家、波次、刷怪、武器、UI、对象池和战斗反馈依赖

**3. 数据驱动的武器系统**

- 基于 ScriptableObject 的 `WeaponData` 配置 6 把武器 × 5 级升级树
- `WeaponLevelData` 结构体封装每级独立的伤害倍率、攻击频率、属性加成
- `WeaponManager` 管理 4 个被动武器槽位，各自独立 CD 自动索敌释放
- 近战走 FSM 手动三段攻击，远程武器走 CD 自动释放

**4. 四种武器特殊效果**
- **穿透**（狙击枪）：OverlapSphereNonAlloc + 点积筛选，沿射击方向穿透多个目标
- **散射**（霰弹枪）：扇形范围内命中指定数量敌人，额外子弹飞向随机方向（纯视觉）
- **AOE**（火箭筒）：命中点周围球形范围伤害，附带火箭弹飞行 + 爆炸特效
- **DOT**（火焰喷射器）：即时伤害 + 敌人身上挂灼烧 Buff，每秒跳伤害不触发受击硬直

**5. 对象池**

- 三层对象池：`PoolManager`（敌人/掉落物，每类回收上限 50）+ `DamagePopup`（飘字初始容量 20）+ `WeaponVFX`（子弹/爆炸/火焰特效，每类回收上限 50）
- 所有攻击判定使用 `Physics.OverlapSphereNonAlloc` 预分配数组（Player=10, Weapon=20），避免运行时 GC 抖动

**6. 完整的战斗数值体系**

- 护甲非线性衰减：`实际伤害 = 原始伤害 × 100/(100+护甲)`，超 200 收益减半
- 暴击系统：基础 5% 暴击率 + 150% 暴击倍率 + 随机波动 0.9~1.1
- 玩家生命固定为 100；受伤后有 0.3 秒伤害接收间隔，避免高密度敌人同帧叠加伤害
- 每级提供 1% 攻击加成，累计最高 100%；经验需求为 `50 + level × 10`
- 每 5 级触发一次武器选择，目标完整流程等级约 Lv.104，对应 20 次有效选择

**7. 波次与敌人生成系统**

- 25 波递增难度，3 种敌人类型（游荡者/奔跑者/壮汉）加权随机生成
- 敌人总数公式：`25 + wave × 8 + floor(wave² × 0.5)`，25 波合计约 5981 个敌人
- 生成间隔从第一波 0.35 秒逐步缩短至最后一波 0.12 秒；同时存活上限从 30 增长至 120
- 普通敌人每波生命成长 15%，Brute 为 18%；全部敌人伤害成长 3%、移速成长 1%
- NavMesh 动态采样生成位置，对象池管理实例

**8. 动态 UI 面板管理**
- `UIManager` 纯 C# 单例 + `Resources.Load` 动态实例化面板 Prefab
- `BasePanel` 抽象基类统一 `Init() → Show()/Hide()` 生命周期
- `DamagePopup` 伤害飘字系统：对象池 + Coroutine 上浮淡出动画，暴击放大变红
- `WeaponVFX` 武器特效系统：对象池 + Coroutine 直线飞行，火箭弹爆炸，火焰柱持续

---

## 三、已实现功能模块

| Phase | 模块 | 状态 |
|-------|------|------|
| 1 | 框架搭建（FSM/EventCenter/对象池） | ✅ |
| 2 | 角色属性系统 | ✅ |
| 3 | 经验与升级系统 | ✅ |
| 4 | 武器系统（6 武器 × 5 级 + 4 特效） | ✅ |
| 5 | 波次与敌人生成（3 种 × 25 波） | ✅ |
| 6 | UI 系统（5 面板 + 飘字） | ✅ |
| 7 | 存档系统（JSON 运行时状态） | ✅ |
| 8 | 继续游戏（等级/武器/波次恢复） | ✅ |

---

## 四、当前数值基线

### 玩家与升级

| 项目 | 当前值 |
|------|--------|
| 最大生命值 | 固定 100 |
| 基础移速 | 5 |
| 暴击 | 5% 概率 / 150% 伤害 |
| 受伤保护 | 0.3 秒 |
| 升级经验 | `50 + level × 10` |
| 等级伤害 | 每级 +1%，累计最高 +100% |
| 武器抽选 | 每 5 级一次；4 槽位，每把最高 5 级 |
| 预期结算等级 | 约 Lv.104 |

### 敌人与掉落

| 敌人 | 基础 HP | 基础伤害 | 基础移速 | EXP | HP/伤害/移速每波成长 |
|------|--------:|---------:|---------:|----:|----------------------:|
| Wanderer | 80 | 10 | 3 | 8 | 15% / 3% / 1% |
| Runner | 60 | 15 | 6 | 12 | 15% / 3% / 1% |
| Brute | 200 | 30 | 3 | 22 | 18% / 3% / 1% |

- 每个敌人死亡后最多生成一个掉落物：1% 为恢复 30 HP 的医疗包，其余为对应 EXP 的经验球
- EXP ≥ 20 使用大经验球表现，因此当前只有 Brute 使用大经验球
- 按当前敌人数量与生成权重估算，完整 25 波可获得约 59015 EXP

### 武器升级

| 武器等级 | 1 | 2 | 3 | 4 | 5 |
|---------|--:|--:|--:|--:|--:|
| 伤害倍率 | 1.00 | 1.30 | 1.65 | 2.05 | 2.50 |
| 攻击频率倍率 | 1.00 | 1.12 | 1.25 | 1.40 | 1.60 |
| 综合 DPS 倍率 | 1.00 | 1.46 | 2.06 | 2.87 | 4.00 |

- Assault Rifle 的全局伤害被动为 5% / 8% / 12% / 18% / 25%
- Flamethrower 的移速被动为 8% / 11% / 15% / 20% / 25%

---

## 五、个人感想

**Situation**  
作为一名软件工程专业本科生，我独立发起并主导了这个从零搭建的游戏项目，目标是完整落地一款类吸血鬼幸存者玩法的 Roguelite 游戏 Demo。

**Task**  
设计可扩展的游戏框架，实现战斗、成长、波次、UI 等功能模块，构建数据驱动的武器与敌人配置管线，确保后期大量敌人生成时不出现 GC 抖动。

**Action**  
自研 FSM 状态机并保留精简的跨系统事件中心，通过 `GameBootstrapper` 集中组装运行时依赖；基于 ScriptableObject 建立数据管线，用对象池 + NonAlloc API 控制高频生成与物理查询开销，并使用系统自身的类型安全事件同步 UI 和状态变化。

**Result**  
完成了一个架构清晰、模块职责明确的游戏 Demo。当前 25 波共约 5981 个敌人，最后一波约 537 个、同时存活上限 120；通过这个项目深入理解了游戏框架设计、性能优化、数据管线与设计模式的工程应用。性能结论仍需以后续完整流程的 Profiler 数据为准。

---

## 六、后续开发方向

| 方向 | 说明 |
|------|------|
| **更多敌人 / Boss 战** | 每 5 波增加 Boss 战、更多敌人种类（远程/自爆/召唤）与攻击模式 |
| **HybridCLR 热更新** | 包已引入，后续仍需完成热更新程序集、AOT 元数据、构建与版本交付流程 |
| **对象池预热** | PoolManager 在波次间隙异步预充敌人实例，平滑加载曲线 |
