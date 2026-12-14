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

## Unity 资产操作避坑

- **移动/重命名必须连同 `.meta` 成对操作**，严禁丢弃或重建 `.meta`（会导致场景/预制体/Animator 的 GUID 断链）。
- Windows NTFS 大小写不敏感，纯大小写重命名目录或文件时必须通过临时名两步 `git mv` 完成，确保 Git 索引与文件系统大小写一致。
- 禁止在仓库根目录残留 `_scratch/`、`_trash_*/`、`_restore_backup_*/` 等临时目录（已在 `.gitignore` 中排除）。
