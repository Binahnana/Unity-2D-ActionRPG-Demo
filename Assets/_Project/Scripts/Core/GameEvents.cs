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
}
