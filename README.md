# 恶魔之魂（2D 横版动作 RPG 校招作品集 Demo）

基于 **Unity 6（6000.3.21f1）+ URP 2D + Cinemachine 3.1 + Addressables 5.0** 构建的 2D 横版动作 RPG 完整可玩竖切片。  
覆盖 **主菜单 → 170m 横版关卡探索（NPC 交互 / 宝箱 / 机关陷阱）→ 4 类差异化杂兵战（含 2D 空间俯冲飞行 AI）→ 独立 Boss 战 → 死亡/通关结算 → JSON 原子存档与跨场景读档自愈** 全闭环。

---

## 一、快速运行与操作指南

### 1. 编辑器运行
1. 使用 Unity **`6000.3.21f1`** 打开工程根目录。
2. 打开主菜单场景 `Assets/_Project/Scenes/0.unity`（Build Settings 已按 `0: 0.unity`、`1: SampleScene.unity` 注册）。
3. 点击 **Play** 即可完整体验新游戏、战斗、任务、背包换装与跨场景存取档。

### 2. Windows 独立可执行包（`.exe`）
- 构建输出路径：`Builds/Windows/Demo.exe`
- 已配置 **Addressables 随包自动构建（`BuildWithPlayer`）**，构建后自动在 `Demo_Data/StreamingAssets/aa/` 下产出配置表 AssetBundle 与 `catalog.bin`，可直接一键 `Build` 产出独立运行包。

### 3. 键位操作说明

| 按键 | 行为说明 |
| :--- | :--- |
| `A` / `D`（或 `←` / `→`） | 左右移动 |
| `Space` | 跳跃 |
| `J` | 近战挥砍攻击 |
| `K` | 举盾防御（举盾期间受击自动触发 **1.5 倍伤害格挡弹反** + 重顿帧震屏，带独立 CD） |
| `LeftShift` | 冲刺位移（支持空中冲刺，带独立 CD） |
| `E` | 与场景 NPC 对话 / 开启宝箱（自动推进主线任务） |
| `Esc` | **栈式弹窗导航**：有弹窗时按后进先出（LIFO）逐层关闭栈顶面板；空栈时呼出设置菜单 |

---

## 二、系统分层与核心架构图

工程通过 `.asmdef` 严格拆分为 **`Demo.Core`（零业务依赖基础设施层）** 与 **`Demo.Runtime`（业务与表现层）**，强制单向依赖 `Demo.Runtime → Demo.Core`，杜绝底层框架反向耦合业务逻辑。

```mermaid
flowchart TD
    subgraph Core["Demo.Core（纯基础设施程序集 · 零业务引用）"]
        EC["EventCenter + GameEvents<br/>泛型结构体事件总线（零装箱）"]
        FSM["IState + StateMachine<br/>通用面向对象状态机"]
        POOL["IPoolable + GameObjectPool<br/>预制体对象池（4账本防脏数据/防连坐销毁）"]
        RD["RedDotSystem<br/>纯 C# 树形路径冒泡红点系统"]
        SAVE["JsonSaveSystem<br/>原子写入 (.tmp→.bak→Move) 与损坏自愈"]
    end

    subgraph Runtime["Demo.Runtime（玩法、AI、UI 与资源编排层）"]
        GM["GameManager（跨场景常驻协调器）<br/>Addressables 异步配置加载 & 全状态存档快照"]
        DATA["ItemConfig / EnemyConfig / InventoryModel<br/>JSON 数据驱动仓库与纯 C# 背包模型"]
        PLAYER["PlayerController + 8 个独立状态类<br/>Unity 6 OverlapBox 零 GC 地面检测 & 格挡弹反"]
        ENEMY["EnemyController + 6 状态 & Monster4<br/>地面巡逻追击 + 2D 空间航线俯冲飞行 AI"]
        BOSS["独立 BossController + 6 专属状态<br/>对称索敌触发器 + 远程技能特效"]
        FEEL["CombatFeelController + SpriteHitFlash<br/>Cinemachine Finalize 震屏 + 真实时间顿帧 + 共享材质闪白"]
        UI["UIManager（HUD / Popup栈 / System层）<br/>UIBackpack 格子缓存复用 + UIRedDotBinder"]
    end

    GM -->|"LoadAssetAsync / Release"| DATA
    GM -->|"SaveAtomic / TryLoad"| SAVE
    DATA -->|"InventoryChangedEvent"| EC
    PLAYER & ENEMY & BOSS -->|"复用状态机"| FSM
    PLAYER & ENEMY & BOSS -->|"攻击盒 / 飘字 / 掉落物 / 技能特效"| POOL
    PLAYER & ENEMY & BOSS -->|"HitFeedback / BossHealth / DeadEvent"| EC
    EC -->|"订阅驱动"| FEEL
    EC -->|"订阅驱动"| UI
    UI -->|"路径绑定 Main/Backpack & Main/Mission"| RD
```

---

## 三、核心工程亮点与技术细节

### 1. 强类型零装箱事件中心（`EventCenter`）
- 采用 `Dictionary<Type, Delegate>` + `where T : struct` 泛型约束，消除传统 `Dictionary<string, Action<object>>` 带来的值类型装箱（Boxing）GC 与字符串拼写隐患。
- 所有 UI（死亡面板、通关面板、Boss 顶部血条、背包刷新、任务进度、红点提醒）与相机打击感均通过事件订阅驱动，彻底消除玩法脚本对 UI 的 `FindObjectOfType` 硬耦合。

### 2. 多态面向对象状态机与差异化敌人 AI
- **玩家 8 状态拆分**：将原本臃肿的单文件控制器拆分为 `Idle / Run / Jump / Dash / Attack / Defend / TakeDamage / Dead` 8 个独立状态类，规范 `Enter / Update / FixedUpdate / Exit` 生命周期收尾。
- **小怪继承体系与 2D 飞行 AI**：`EnemyController` 抽象基类封装 6 个通用状态并实现 `IDamageable`；飞行怪 `Monster4` 通过重写 `virtual` 移动与距离判定方法，实现任意 `(x, y)` 2D 航线巡逻、向玩家身体高度俯冲追击及 `OnDrawGizmos` 航线可视化。
- **独立 Boss 架构**：`BossController` 脱离小怪继承树直接实现 `IDamageable`，拥有专属 `Skill` 远程技能状态与事件驱动血条 `UIBossHealthBar`。

### 3. 通用对象池与 Unity 6 Zero-GC 性能优化
- **`GameObjectPool` 四账本设计**：按 Prefab `InstanceID` 分桶（`Dictionary<int, Stack<GameObject>>`）、克隆体反查表、`HashSet<int>` 防重复回收、静态复用 `List<IPoolable>` 零 GC 触发 `OnSpawnFromPool / OnReturnToPool`（彻底清理旧速度、已命中集合等脏数据）。
- **防父节点连坐销毁**：回收时统一脱离怪物 `HPcanvas` 等原父节点挂回 `[GameObjectPool]` 容器，避免怪物死亡销毁时把正在复用的伤害飘字一并销毁。
- **Unity 6 物理检测升级**：弃用已标记 `[Obsolete]` 的 `OverlapBoxNonAlloc`，改用预分配 `Collider2D[8]` + `ContactFilter2D` + `Physics2D.OverlapBox` 实例重载，实现持续帧检测 **0 B GC Alloc**。

### 4. 打击感三件套（顿帧 + 绕阻尼相机震屏 + 零泄漏闪白）
- **相机震屏避坑**：针对 Cinemachine 3.x `PositionComposer` 开启阻尼（`Damping`）与死区（`DeadZone`）会吞掉微小偏移的问题，采用 `CinemachineCameraOffset` 挂载于 `CinemachineCore.Stage.Finalize` 阶段直接叠加高频随机震屏。
- **真实时间顿帧**：使用 `Time.timeScale` 缩放配合 `WaitForSecondsRealtime` 恢复，避免 `WaitForSeconds` 受 `timeScale = 0` 影响永久卡死。
- **共享材质受击闪白**：全场角色共用单份静态 `GUI/Text Shader` 纯白材质（非每次受击访问 `.material` 隐式 `new` 材质球）；该着色器属于引擎 `unity default resources` 常驻资源（带 `HideAndDontSave` 标记，打包自动内置，切勿误塞入 `Always Included Shaders` 导致 `unity_builtin_extra` 序列化失败）。

### 5. 三层栈式 `UIManager`、背包格子复用与树形红点
- **分层弹窗栈**：划分 `HUD`（常驻底层）、`Popup`（`_popupStack` 维护 LIFO 栈与 `SetAsLastSibling()` 自动置顶，支持 `Esc` 逐层关闭与空栈呼出设置）、`System`（死亡/通关弹出时自动清空底层弹窗并锁死 `Esc`）。
- **背包 `0 Destroy` 刷新**：`UIBackpack` 通过 `_slotCache` 按 `itemId` 缓存格子实例，数量归零仅 `SetActive(false)` 隐藏复用。
- **纯 C# 树形红点**：`RedDotSystem` 支持 `"Main/Backpack"`、`"Main/Mission"` 等路径自动向父节点冒泡汇总计数，UI 仅通过 `UIRedDotBinder` 轻量绑定。

### 6. JSON 原子写入自愈存档 + Addressables 异步配置加载
- **防断电坏档原子写入**：`JsonSaveSystem.SaveAtomic` 严格执行 **先写 `save.json.tmp` → 旧正式档备份为 `save.json.bak` → `File.Move` 原子转正**；读档时若主档损坏，自动回退 `.bak` 备份档并自愈修复主档。
- **全状态跨场景持久化**：`SaveData`（含 `version` 版本号与时间戳）完整保存玩家血量、裸攻击力、已穿戴武器、坐标、`List<ItemStackData>` 背包快照、已完成任务、已开启宝箱 `ChestId` 与 BGM/SFX 音量；快照还原时事件 `delta = 0` 不误触红点。
- **Addressables 引用计数闭环**：`Items.json` 与 `Enemies.json` 注册逻辑地址 `"Config/Items"`、`"Config/Enemies"`，由 `GameManager` 异步加载并在 `OnDestroy`（校验真实单例身份后）成对执行 `Addressables.Release(handle)`。

---

## 四、Unity 6000.3.21f1 Play 模式实测性能对比

在 Unity `6000.3.21f1` 环境下，通过 `ProfilerRecorder`（监控 `GC Allocated In Frame`）与 `Stopwatch` 对改造前后进行的同场景对比压测数据：

| 测试场景 | 优化前（`Instantiate/Destroy` + `OverlapBoxAll`） | 优化后（`GameObjectPool` + 预分配 `OverlapBox`） | 实测收益 |
| :--- | :--- | :--- | :--- |
| **600 帧玩家地面物理检测**（10 秒连续帧） | 每帧分配临时碰撞体数组，耗时 `0.471 ms` | **`0 B` GC Alloc**，耗时 **`0.257 ms`** | **真 0 GC，CPU 耗时降低 `45.4%`** |
| **300 次纯战斗攻击判定盒借还** | 频繁克隆/销毁产生托管堆碎片 | **`0 B` GC Alloc**，总耗时 **`1.82 ms`** | **战斗判定盒 0 GC 分配** |
| **100 轮综合战斗爆发**（攻击盒 + TMP 飘字 + 物理掉落物共 350 次生成） | 托管堆新增 **`572 ~ 912 KB`**，耗时 **`18.54 ms`** | 托管堆新增仅 **`12.00 KB`**，耗时 **`10.86 ms`** | **GC 分配暴降 `97.9% ~ 98.7%`，耗时降低 `41.4%`** |

---

## 五、工程目录结构（顶层 4 目录规范）

```text
Assets/
├── _Project/                      # 全部自研代码与业务资产
│   ├── Animations/                # 角色与 UI 动画片段（Enemy / NPC / Player / Text）
│   ├── Animators/                 # AnimatorController 状态机资产
│   ├── Art/                       # 字体与自研 UI 贴图
│   ├── Audio/                     # BGM 与战斗动作音效
│   ├── Configs/                   # Addressables 配置表（Items.json / Enemies.json）
│   ├── Prefabs/                   # 模块化预制体（Combat / Enemies / EnemyDrop / ItemButton / Map / Mission / NPC / UI）
│   ├── Scenes/                    # 0.unity（主菜单）与 SampleScene.unity（170m 主关卡）
│   ├── Scripts/
│   │   ├── Core/                  # Demo.Core 程序集（EventCenter / StateMachine / GameObjectPool / RedDotSystem / JsonSaveSystem）
│   │   └── Runtime/               # Demo.Runtime 程序集（Audio / Boss / Data / Enemy / Game / Player / UI / World）
│   └── Tiles/                     # 关卡 Tilemap 瓦片资产
├── Settings/                      # URP / Volume / InputSystem / AddressableAssetsData 等全局配置
├── TextMesh Pro/                  # TMP 核心运行时资源（依赖固定 Resources 路径，不可移动）
└── ThirdParty/                    # 第三方美术素材包统一收拢目录
```

---

## 六、素材与版权说明

- `Assets/ThirdParty/` 下的角色、瓦片与图标美术资源取自公开学习素材包（Bandits、Cainos、TWD 等），仅作非商业个人技术作品集演示。
- 全部游戏架构设计、C# 核心框架与业务代码、关卡地形重绘、AI 行为调优及性能优化均由本人独立完成与实测验证。
