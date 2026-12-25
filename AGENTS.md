# Demo 项目开发与目录约定（AGENTS 指南）

Unity **6000.3.21f1** + URP 2D 横版动作 RPG Demo。详细玩法与系统说明见 [README.md](README.md)。

## 目录结构红线

- `Assets/` 顶层**严格只保留 4 个目录**，禁止在 `Assets/` 根目录放散落文件：
  - `Assets/_Project/`：全部自研资产与代码（`Animations/`、`Animators/`、`Art/`、`Audio/`、`Configs/`、`Prefabs/`、`Scenes/`、`Scripts/`、`Tiles/`）
  - `Assets/Settings/`：URP、Volume、InputSystem、PhysicsMaterial2D 及 `AddressableAssetsData/`（**禁止**让 Addressables 在 `Assets/` 根下生成默认目录）等全局配置
  - `Assets/TextMesh Pro/`：依赖 `Resources` 路径加载，**不可移动**
  - `Assets/ThirdParty/`：所有第三方美术素材包统一收拢在此
- `_Project/Prefabs/` 按职责分目录：`Combat/`、`Enemies/`、`EnemyDrop/`、`ItemButton/`、`Map/`、`Mission/`、`NPC/`、`UI/`。
- `_Project/Animations/` 顶层目录与子目录统一使用 **PascalCase**（`Enemy/`、`NPC/`、`Player/`、`Text/`）。

## 代码与程序集约束

- 程序集单向依赖：`Demo.Runtime` → `Demo.Core`，**禁止** `Demo.Core` 引用业务层脚本。
- Build Settings 场景路径固定为 `Assets/_Project/Scenes/0.unity`（索引 0）与 `Assets/_Project/Scenes/SampleScene.unity`（索引 1）。
- `_Project/Scripts/Runtime/` 已完成代码瘦身：移除教学 `TODO` 与长 XML 注释，只保留精炼单行原理注释；后续修改保持紧凑排版，避免恢复冗余注释与空行。

## 核心战斗、对象池与场景约定

- 小怪状态机在 `Assets/_Project/Scripts/Runtime/Enemy/States/`（`EnemyStateBase` + 6 个基础状态），`EnemyController` 为 `abstract` 基类并实现 `Demo.Core.IDamageable`，子类为 `Monster1`~`Monster4`。
- **Boss 已完全独立**：`Assets/_Project/Scripts/Runtime/Boss/` 内为 `BossController`（直接实现 `IDamageable`）、独立 `StateMachine`、`BossStateBase` + 6 个专属状态与 `BossTriggerZone`（旧 `Enemy/Boss.cs` 已移除）；支持半血二阶段狂暴（`phase2*` 参数来自 `Enemies.json`，触发转阶段霸体、暗红底色 `SpriteHitFlash.SetBaseColor`、提速 `AnimSpeed`、镰刀二连斩与三连追踪暗影柱），顶部血条 `Runtime/UI/UIBossHealthBar.cs` 监听 `BossPhaseChangedEvent` 切换狂暴表现。
- **玩家连招、空斩与冷却 HUD**：`PlayerController` 统一采集 `J`（轻击）/ `U`（重击）`0.22s` 输入缓冲，实现「轻1 → 轻2 → 重终结」三段连招与空中劈砍（`PlayerAnim.controller` 通过 `IsAttacking == false` 护卫 `AnyState -> JUMP`、`AttackSpeed` 控制变速，`PlayerJumpState` 用 `SkipNextJumpImpulse` 防止空斩/空冲回归触发二次起跳）；冲刺/举盾/弹反冷却与招式状态通过 `AbilityCooldownEvent` / `ComboStateChangedEvent` 驱动 `Canvas/Normal/CombatCooldownHUD`（`UICombatCooldownHUD`）。
- 怪物与 Boss 数值统一来自 `Assets/_Project/Configs/Enemies.json` + `EnemyConfigRepository`（在 `EnemyController.ApplyConfig()` 与 `BossController.ApplyConfig()` 中按 `enemyId` 应用）。
- **打击感组件**：相机震屏与顿帧由 `/CinemachineCamera` 上的 `CombatFeelController` 监听 `HitFeedbackEvent` 执行（`Update` + `unscaledDeltaTime` 零 GC，且重叠时保留最强反馈），震屏必须走 `CinemachineCameraOffset`（`Stage.Finalize`），不可改 `PositionComposer.TargetOffset`（会被阻尼平滑吞掉）；角色受击闪白统一挂载 `SpriteHitFlash`（共享静态材质 + `unscaledDeltaTime` 零 GC，支持 `SetBaseColor` 保留自定义底色）。
- **通用对象池与 Zero-GC**：高频生成物（`PlayerAttackbox`、`EnemyAttackbox`、`BossSkillEffect`、`MYtext` 伤害飘字、`EnemyDrop` 掉落物）均已实现 `Demo.Core.IPoolable` 并通过 `Demo.Core.GameObjectPool.Get/Release` 复用；场景 `/MapDamage/` 下的常驻陷阱判定盒 `Isdestroy = false` 不进池。Unity 6 物理检测统一使用 `Physics2D.OverlapBox(center, size, angle, ContactFilter2D, Collider2D[])`（`OverlapBoxNonAlloc` 已标记 `[Obsolete]`）。
- **UI 分层栈式管理、统一美术规范与红点系统**：主 UI `Canvas`（`SampleScene.unity` 的 `/Canvas` 与 `0.unity` 的 `/Menu` 均已升级为 `ScreenSpaceOverlay` + `ScaleWithScreenSize`，参考分辨率 `3840×2160`、`Expand` 适配模式，新增 HUD 控件仍按 `3840×2160` 坐标系排版；注意场景中另有同名的 WorldSpace `Canvas`，查找时请定位 `UIManager` 所在节点）统一管理 `UILayer.Popup`（`Setting`、`Backpack`、`Mission` 入栈置顶 + `Esc` 后进先出关闭 / 空栈呼出 `Setting`）与 `UILayer.System`（`DeathPanel`、`VictoryPanel` 自动收起所有普通弹窗并置顶）；`UIBackpack` 通过 `_slotCache` 与 `_emptySlotPool`（`minSlotCount = 20` / `4×5` 固定铆钉底槽）池化复用背包格子（`0 Destroy`）。全项目 UI 视觉严格统一使用 `Assets/_Project/Art/UI/Unified/`（`ui_panel_frame` / `ui_button_plate` / `ui_slot_frame` 九宫格 + `UI_SolidWhite` 凹槽底 `#120E0DE6`）与 `SimHei SDF` / `SimHei.ttf` 暖羊皮纸金配色（`#EFE4CE` / `#C7B69B` / 选态金 `#FFE28A`），**禁止**再引用 `Assets/ThirdParty/TWD/` 蓝/绿渐变贴图。树形红点逻辑在 `Demo.Core.RedDotSystem`（路径 `"Main/Backpack"`、`"Main/Mission"`），HUD 按钮通过 `UIRedDotBinder` 绑定显示。
- **屏幕分辨率与显示模式设置**：`Runtime/Game/DisplaySettingsManager.cs` 统一管理去重降序后的本机可用分辨率（`>= 1024×600`）与显示模式（`FullScreenWindow` / `ExclusiveFullScreen` / `Windowed`），通过 `PlayerPrefs` 持久化并在 `AfterSceneLoad` 自动恢复（越界分辨率自动回退），变更时广播 `DisplaySettingsChangedEvent`。双场景设置弹窗复用预制体 `Assets/_Project/Prefabs/UI/DisplaySettingsSection.prefab`（`UIDisplaySettingsView` 池化复用分辨率列表按钮，并在 `LateUpdate` 延迟执行首次打开的 `ScrollRect` 定位，避免父级 `OnEnable` 早于子级 `LayoutGroup` 导致高度为 0）。
- **结构化 JSON 原子存档与 Addressables 配置加载**：`Demo.Core.JsonSaveSystem` 采用 `.tmp` 临时写入 → 旧档备份 `.bak` → `File.Move` 原子转正（损坏自动回退 `.bak` 自愈），`SaveData`（`Application.persistentDataPath/save.json`）持久化版本号、时间戳、玩家属性/装备/坐标、背包快照、已完成任务、已开宝箱 `ChestId` 与 BGM/SFX 音量；`Items.json` 与 `Enemies.json` 已注册 Addressables 逻辑地址 `"Config/Items"`、`"Config/Enemies"`，由 `GameManager` 异步加载并在 `OnDestroy`（仅 `Instance == this` 时）`Addressables.Release` 归还句柄。
- **关卡 Tilemap 规范**：`SampleScene.unity` 地形统一按「底层 `pfc_cave_tile_26` 泥土填至 `y = -30` + 顶面 `pfc_ice_32x16_01` 石块 + 立面 `pfc_ice_tile_05` 转角与 `pfc_ice_15x32_01/02` 左右石壁」铺设；禁止将 `3×3` 尺寸的 `pfc_cave_48x48_01` 按 `1×1` 格逐格平铺。

## Unity 资产操作避坑

- **移动/重命名必须连同 `.meta` 成对操作**，严禁丢弃或重建 `.meta`（会导致场景/预制体/Animator 的 GUID 断链）。
- Windows NTFS 大小写不敏感，纯大小写重命名目录或文件时必须通过临时名两步 `git mv` 完成，确保 Git 索引与文件系统大小写一致。
- 禁止在仓库根目录残留 `_scratch/`、`_trash_*/`、`_restore_backup_*/` 等临时目录（已在 `.gitignore` 中排除）。
- 统计 `.cs` 行数时用 `[System.IO.File]::ReadAllLines` 或 `git show`；Windows PowerShell 5.1 的 `Get-Content` 默认按 ANSI 解码无 BOM UTF-8 中文，行数会失真。
