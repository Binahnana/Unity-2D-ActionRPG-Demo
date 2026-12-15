# Demo 项目开发与目录约定（AGENTS 指南）

Unity **6000.3.21f1** + URP 2D 横版动作 RPG Demo。详细玩法与系统说明见 [README.md](README.md)。

## 目录结构红线

- `Assets/` 顶层**严格只保留 4 个目录**，禁止在 `Assets/` 根目录放散落文件：
  - `Assets/_Project/`：全部自研资产与代码（`Animations/`、`Animators/`、`Art/`、`Audio/`、`Configs/`、`Prefabs/`、`Scenes/`、`Scripts/`、`Tiles/`）
  - `Assets/Settings/`：URP、Volume、InputSystem、PhysicsMaterial2D 等全局配置
  - `Assets/TextMesh Pro/`：依赖 `Resources` 路径加载，**不可移动**
  - `Assets/ThirdParty/`：所有第三方美术素材包统一收拢在此
- `_Project/Prefabs/` 按职责分目录：`Combat/`、`Enemies/`、`EnemyDrop/`、`ItemButton/`、`Map/`、`Mission/`、`NPC/`、`UI/`。
- `_Project/Animations/` 顶层目录与子目录统一使用 **PascalCase**（`Enemy/`、`NPC/`、`Player/`、`Text/`）。

## 代码与程序集约束

- 程序集单向依赖：`Demo.Runtime` → `Demo.Core`，**禁止** `Demo.Core` 引用业务层脚本。
- Build Settings 场景路径固定为 `Assets/_Project/Scenes/0.unity`（索引 0）与 `Assets/_Project/Scenes/SampleScene.unity`（索引 1）。

## 怪物状态机与教学 TODO 约定

- 小怪状态机在 `Assets/_Project/Scripts/Runtime/Enemy/States/`（`EnemyStateBase` + 6 个基础状态），`EnemyController` 实现 `Demo.Core.IDamageable`，不再包含 Boss 的 Skill 扩展钩子。
- **Boss 已完全独立**：`Assets/_Project/Scripts/Runtime/Boss/` 内为 `BossController`（直接继承 `MonoBehaviour, IDamageable`，不继承 `EnemyController`）、独立 `StateMachine`、`BossStateBase` + 6 个专属状态与 `BossTriggerZone`；Boss 大血条在 `Runtime/UI/UIBossHealthBar.cs` 通过 `BossBattleStartedEvent` / `BossHpChangedEvent` / `BossDefeatedEvent` / `PlayerDeadEvent` 驱动。
- 旧版 `Enemy/Boss.cs` 与 `Enemy/States/BossSkillState.cs` 在场景组件迁移完成前**保留不删**（旧状态类因同名冲突改名为 `LegacyBossSkillState`，文件保留），避免场景出现 Missing Script / 丢引用。
- 怪物与 Boss 数值配置统一来自 `Assets/_Project/Configs/Enemies.json` + `EnemyConfig` / `EnemyConfigRepository`（按 `enemyId` 查询），由 `GameManager.EnemyConfigs` 提供；`BossController.ApplyConfig()` 已完整实现，可作为标准范例。
- **刻意保留给用户手敲的练习 TODO（不要代为补全）**：`EnemyController.ApplyConfig()` 与旧 `Boss.ApplyConfig()`（练习1：把 `EnemyConfig` 数值写入组件字段）；`EnemyController.TakeDamage()` 末尾 TODO 注释处及 `PlayerController.TakeDamage()/CounterAttack()`（练习2：`SpriteHitFlash` 受击闪白与 `HitFeedbackEvent` 命中反馈）。

## Unity 资产操作避坑

- **移动/重命名必须连同 `.meta` 成对操作**，严禁丢弃或重建 `.meta`（会导致场景/预制体/Animator 的 GUID 断链）。
- Windows NTFS 大小写不敏感，纯大小写重命名目录或文件时必须通过临时名两步 `git mv` 完成，确保 Git 索引与文件系统大小写一致。
- 禁止在仓库根目录残留 `_scratch/`、`_trash_*/`、`_restore_backup_*/` 等临时目录（已在 `.gitignore` 中排除）。
