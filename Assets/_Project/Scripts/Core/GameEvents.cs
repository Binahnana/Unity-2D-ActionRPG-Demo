
namespace Demo.Core
{
    /// <summary>
    /// 玩家血量变化事件：用于解耦 Player 逻辑与血条/背包 UI。
    /// </summary>
    public readonly struct PlayerHpChangedEvent
    {
        public readonly float CurrentHp;
        public readonly float MaxHp;

        public PlayerHpChangedEvent(float currentHp, float maxHp)
        {
            CurrentHp = currentHp;
            MaxHp = maxHp;
        }
    }

    /// <summary>
    /// 玩家死亡事件：替代 player.cs 里 FindFirstObjectByType 找死亡界面。
    /// </summary>
    public readonly struct PlayerDeadEvent
    {
    }

    /// <summary>
    /// Boss 被击杀事件：替代 Boss.cs 里 FindFirstObjectByType 找通关界面。
    /// </summary>
    public readonly struct BossDefeatedEvent
    {
    }

    /// <summary>
    /// Boss 战斗开始事件：Boss 被唤醒时广播，供 Boss 专属大血条 UI 显示血条与名字。
    /// </summary>
    public readonly struct BossBattleStartedEvent
    {
        public readonly string BossName;
        public readonly float CurrentHp;
        public readonly float MaxHp;

        public BossBattleStartedEvent(string bossName, float currentHp, float maxHp)
        {
            BossName = bossName;
            CurrentHp = currentHp;
            MaxHp = maxHp;
        }
    }

    /// <summary>
    /// Boss 血量变化事件：Boss 受伤时广播，供 Boss 专属大血条 UI 更新主血条与缓冲条。
    /// </summary>
    public readonly struct BossHpChangedEvent
    {
        public readonly float CurrentHp;
        public readonly float MaxHp;

        public BossHpChangedEvent(float currentHp, float maxHp)
        {
            CurrentHp = currentHp;
            MaxHp = maxHp;
        }
    }

    /// <summary>
    /// 任务完成事件：替代 NPC.cs / Box.cs 里 FindObjectsByType 全场景扫任务物体。
    /// （第 2 课配置表化后，这里会进一步升级为整型 QuestId）
    /// </summary>
    public readonly struct MissionCompletedEvent
    {
        public readonly string MissionName;

        public MissionCompletedEvent(string missionName)
        {
            MissionName = missionName;
        }
    }

    /// <summary>
    /// 背包物品数量或当前装备发生变化时广播，通知背包 UI / 属性面板刷新。
    /// 批量重置或清空时 ItemId 为空字符串。
    /// </summary>
    public readonly struct InventoryChangedEvent
    {
        public readonly string ItemId;
        public readonly int NewCount;
        public readonly int Delta; // 本次数量变化值（> 0 表示新增入包，< 0 表示消耗/穿戴）

        public InventoryChangedEvent(string itemId, int newCount, int delta = 0)
        {
            ItemId = itemId;
            NewCount = newCount;
            Delta = delta;
        }
    }

    /// <summary>
    /// 战斗命中反馈事件（顿帧 Hitstop + 相机震屏 Camera Shake）。
    /// 战斗脚本只管发布强度与时长，由 CombatFeelController 统一执行，彻底解耦战斗逻辑与镜头/时间控制。
    /// </summary>
    public readonly struct HitFeedbackEvent
    {
        public readonly float HitstopDuration; // 顿帧时长（真实世界秒，如普攻 0.045f、弹反 0.09f）
        public readonly float ShakeIntensity;  // 相机震动幅度（世界单位，如普攻 0.18f、弹反 0.4f）
        public readonly float ShakeDuration;   // 相机震动持续时间（秒，如 0.12f）

        public HitFeedbackEvent(float hitstopDuration, float shakeIntensity, float shakeDuration = 0.12f)
        {
            HitstopDuration = hitstopDuration;
            ShakeIntensity = shakeIntensity;
            ShakeDuration = shakeDuration;
        }
    }
}
