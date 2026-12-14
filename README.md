# 像素风横版动作 Demo

一个 2D 横版动作 RPG 的可玩竖切片：菜单 → 场景探索 → 杂兵战 → Boss 战 → 通关/死亡结算 → 存档读档。

Unity 6.3（6000.3.21f1）+ URP 2D，C# 运行时脚本 34 个 / 约 2300 行。

---

## 怎么跑

1. 用 Unity **6000.3.21f1** 打开本工程
2. 打开 `Assets/_Project/Scenes/0.unity`（主菜单，含"开始 / 继续"）
3. Play

Build Settings 里已登记两个场景：`0.unity`（索引 0）、`SampleScene.unity`（索引 1）。

### 操作

| 按键 | 行为 |
|---|---|
| A / D（或 ← / →） | 移动 |
| Space | 跳跃 |
| J | 攻击 |
| K | 举盾防御（举盾期间受击触发格挡反击，有独立 CD） |
| LeftShift | 冲刺（有 CD，空中可用） |
| I / Esc | 背包 / 设置（视场景配置） |

---

## 目录结构

```
Assets/
├── _Project/                 # 自己做的内容，全部在这里
│   ├── Scripts/
│   │   ├── Core/             # 无依赖基础层（事件中心、事件定义）
│   │   └── Runtime/          # 玩法层，按职责分目录
│   │       ├── Audio/        # SoundManager
│   │       ├── Data/         # 物品配置与背包数据模型
│   │       ├── Enemy/        # EnemyController + Boss + 各种怪
│   │       ├── Game/         # GameManager（存档/全局状态）
│   │       ├── Player/       # PlayerController、攻击判定盒
│   │       ├── UI/           # 菜单、背包、任务、死亡/通关
│   │       └── World/        # 场景交互、NPC、相机、视差
│   ├── Scenes/               # 0.unity（菜单）、SampleScene.unity（关卡）
│   ├── Prefabs/              # 按模块分类（Combat/Enemies/EnemyDrop/ItemButton/Map/Mission/NPC/UI）
│   ├── Animations/           # 动画片段（Enemy/NPC/Player/Text）
│   ├── Animators/            # AnimatorController
│   ├── Art/                  # 项目用字体与 UI 美术（Fonts/UI）
│   ├── Audio/                # 音频目录（BGM/Combat）
│   ├── Configs/              # 配置表（Items.json）
│   └── Tiles/                # Tilemap 瓦片资产
├── Settings/                 # URP / Volume / InputSystem / 物理材质全局配置
├── TextMesh Pro/             # TMP 必需资源（靠 Resources 路径加载，不可移动）
└── ThirdParty/               # 第三方美术素材包统一收拢目录
```

约定：**`Assets/` 顶层仅保留 `_Project`、`Settings`、`TextMesh Pro`、`ThirdParty` 四个目录，根目录零散落文件；自研内容一律放 `_Project`，第三方素材包统一放 `ThirdParty`。**

---

## 代码分层

```
Demo.Core      ← 无任何依赖（只引用 UnityEngine）
   ↑
Demo.Runtime   ← 全部玩法与 UI，引用 Core / TMP / uGUI / InputSystem
```

两个程序集定义（asmdef）把基础层钉死：`Demo.Core` 不允许引用玩法层，防止基础设施反向依赖业务。

### 解耦范式：事件中心

`Demo.Core.EventCenter` 是类型安全的事件总线（`struct` 事件 + `Action<T>` 字典，零装箱）。

```csharp
// 发布方（玩法层）只广播事实，不知道谁在听
EventCenter.Publish(new PlayerDeadEvent());

// 订阅方（UI 层）自己决定怎么响应、延迟多久弹
private void OnEnable()  => EventCenter.Subscribe<PlayerDeadEvent>(OnPlayerDead);
private void OnDisable() => EventCenter.Unsubscribe<PlayerDeadEvent>(OnPlayerDead);
```

这样 `PlayerController` 里不再需要 `FindFirstObjectByType<UIDeath>()` 去反向摸界面。
新增 UI 时零改动玩法代码——这是分层能立住的根本原因。

---

## 核心系统

| 系统 | 位置 | 说明 |
|---|---|---|
| 玩家状态机 | `Player/PlayerController.cs` | 8 状态（Idle/Run/Jump/Dash/Attack/Defend/TakeDamage/Dead），Enter/Update/Exit 三段式，切换时统一收尾 |
| 敌人状态机 | `Enemy/EnemyController.cs` | 6 状态 + 全程 `virtual`，`Boss` 只 override 技能相关方法即可扩展 |
| 战斗判定 | `*Attackbox.cs` | 攻击动画到命中帧才生成判定盒，`CancelInvoke` 保证被打断时不会"隔空补刀" |
| 格挡反击 | `PlayerController.CounterAttack` | 举盾期间受击 → 反打攻击者，伤害倍率与 CD 可配 |
| 事件总线 | `Core/EventCenter.cs` | 见上 |
| 存档 | `Game/GameManager.cs` | 明文 `key=value`，存"裸攻击力"而非含装备加成的值，避免读档把加成写死 |

---

## 已知限制 / 下一步

诚实地列出来，避免后面接手的人踩坑：

1. **输入仍是旧 Input Manager**（`Input.GetAxisRaw` + 硬编码 `KeyCode`）。项目已装 Input System 且有 `.inputactions`，迁移后可支持手柄与改键。
2. **没有对象池**：伤害飘字、判定盒、掉落物都是 `Instantiate/Destroy`，连打时会持续产生 GC。
3. **UI 与玩法仍在同一程序集**：`UIBackpack` 等直接引用 `PlayerController`。要拆成 `Demo.UI` 程序集，需先把剩余的反向查找改成事件。
4. **无自动化测试**：状态机与存档解析是最该补测试的两块。
5. **无打击感三件套**：顿帧、屏震、受击闪白都还没有。

---

## 素材说明

`Assets/ThirdParty/` 下的美术素材来自第三方素材包（Bandits、Cainos、TWD 等），仅用于学习演示；
代码、场景搭建、动画配置、数值与关卡设计为本人完成。

## 版本控制

工程使用 git 管理，`.gitignore` 为 Unity 标准配置（不提交 `Library/`、`Temp/`、`*.csproj` 等生成物）。
提交粒度按"一件事一个提交"，便于回溯。
