# 恶魔之魂（2D 横版动作 RPG Demo）

基于 **Unity 6（6000.3.21f1）+ URP 2D + Cinemachine 3.1 + Addressables 5.0** 构建的 2D 横版动作 RPG 可玩竖切片。  
覆盖 **主菜单 → 170m 关卡探索（NPC / 宝箱 / 机关）→ 4 类小怪与飞行 AI → 独立 Boss 战 → 结算与跨场景存取档** 核心玩法闭环。

---

## 一、游戏画面展示

| 主菜单界面 | 多怪实战与战斗 HUD |
| :---: | :---: |
| ![主菜单界面](docs/images/menu.png) | ![多怪实战与战斗 HUD](docs/images/battle.png) |
| 暗黑像素风主界面，集成开始游戏、读取存档、音画设置与退出入口 | 横版多怪实战（哥布林 / 蘑菇怪 / 飞行眼魔 / 持盾骷髅），展示连招提示与技能冷却 HUD |

| 关卡探索与 NPC 对话 | 主线任务系统 |
| :---: | :---: |
| ![关卡探索与 NPC 对话](docs/images/dialogue.png) | ![主线任务系统](docs/images/mission.png) |
| 与洞穴 NPC 交互推进主线剧情，右上角任务图标实时联动树形红点提示 | 统一暖羊皮纸金九宫格面板，支持主线任务列表状态追踪与详情查看 |

| 背包与角色属性 | 音画设置与存档管理 |
| :---: | :---: |
| ![背包与角色属性](docs/images/backpack.png) | ![音画设置与存档管理](docs/images/settings.png) |
| 展示角色立绘、ATK / HP 属性、装备槽位与 4×5 池化复用物品栏 | 支持 BGM / 音效调节、无边框/全屏/窗口与多档分辨率切换，以及原子存取档 |

---

## 二、快速运行与操作指南

### 运行方式
- **编辑器运行**：使用 Unity `6000.3.21f1` 打开工程，运行主菜单场景 `Assets/_Project/Scenes/0.unity`（已与 `SampleScene.unity` 注册至 Build Settings）。
- **独立可执行包**：输出位于 `Builds/Windows/Demo.exe`，已配置 Addressables 随包自动构建（`BuildWithPlayer`），可直接一键打包运行。

### 键位说明

| 按键 | 功能 |
| :--- | :--- |
| `A` / `D`（`←` / `→`） | 左右移动 |
| `Space` | 跳跃 |
| `J` | 近战挥砍攻击 |
| `K` | 举盾防御（受击触发 1.5 倍伤害格挡弹反，带独立 CD） |
| `LeftShift` | 冲刺位移（支持空中冲刺，带独立 CD） |
| `E` | 与 NPC 对话 / 开启宝箱（推进主线任务） |
| `Esc` | 逐层关闭弹窗 / 空栈时呼出设置菜单 |

---

## 三、核心架构与技术亮点

- **程序集分层**：通过 `.asmdef` 拆分为 `Demo.Core`（零业务依赖基础设施层）与 `Demo.Runtime`（玩法与表现层），强制单向依赖，避免底层反向耦合业务。
- **零装箱事件中心（`EventCenter`）**：泛型结构体事件总线解耦战斗、UI、红点与打击感，消除值类型装箱 GC 与场景硬引用。
- **多态状态机与差异化 AI**：通用面向对象状态机；玩家 8 状态拆分；小怪基类衍生 2D 俯冲飞行 AI（`Monster4`）；独立 Boss 状态机与远程技能。
- **对象池与 Zero-GC 优化**：`GameObjectPool` 复用攻击盒、飘字、掉落物与特效并防止父节点连坐销毁；地面检测使用预分配 `Physics2D.OverlapBox` 实现 0 GC。
- **战斗打击感**：结合真实时间顿帧、Cinemachine `Finalize` 阶段震屏与共享材质受击闪白（无材质泄漏）。
- **UI 栈式管理与持久化**：三层 `UIManager`（HUD / LIFO 弹窗栈 / System）、背包格子缓存复用、纯 C# 树形红点；Addressables 异步加载配置表 + `.tmp → .bak` 原子写入自愈存档。

---

## 四、实测性能对比（Play 模式）

在 Unity `6000.3.21f1` 下，通过 `ProfilerRecorder` 与 `Stopwatch` 对改造前后进行的同场景压测结果：

| 测试场景 | 优化前 | 优化后 | 实测收益 |
| :--- | :--- | :--- | :--- |
| **600 帧地面检测** | 每帧分配临时数组，耗时 `0.471 ms` | **`0 B` GC**，`0.257 ms` | 真 0 GC，耗时 `-45.4%` |
| **300 次攻击盒借还** | 频繁克隆/销毁产生托管堆碎片 | **`0 B` GC**，`1.82 ms` | 0 GC 分配 |
| **100 轮综合战斗爆发** | **`572 ~ 912 KB`** GC，`18.54 ms` | **`12.00 KB`** GC，`10.86 ms` | GC 降低 `97.9% ~ 98.7%`，耗时 `-41.4%` |

---

## 五、工程目录结构

```text
Unity-2D-ActionRPG-Demo/
├── Assets/
│   ├── _Project/            # 自研代码与业务资产
│   │   ├── Scenes/          # 0.unity（主菜单）/ SampleScene.unity（170m 主关卡）
│   │   ├── Configs/         # Addressables 配置表（Items.json / Enemies.json）
│   │   ├── Prefabs/         # 模块化预制体（Combat / Enemies / EnemyDrop / NPC / UI 等）
│   │   ├── Scripts/Core/    # Demo.Core（EventCenter / StateMachine / Pool / RedDot / Save）
│   │   ├── Scripts/Runtime/ # Demo.Runtime（Audio / Boss / Data / Enemy / Game / Player / UI / World）
│   │   └── ...              # Animations / Animators / Art / Audio / Tiles
│   ├── Settings/            # URP / Volume / InputSystem / AddressableAssetsData 等全局配置
│   ├── TextMesh Pro/        # TMP 核心运行时资源（固定路径，不可移动）
│   └── ThirdParty/          # 第三方美术素材包统一收拢目录
├── docs/images/             # README 游戏画面展示截图
└── README.md
```

---

## 六、素材与版权说明

- `Assets/ThirdParty/` 下的角色、瓦片与图标资源取自公开学习素材包（Bandits、Cainos、TWD 等），仅作非商业个人技术作品集演示。
- 游戏架构设计、C# 核心框架与业务代码、关卡搭建、AI 调优及性能优化均由本人独立完成与实测验证。
