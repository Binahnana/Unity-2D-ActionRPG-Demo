namespace Demo.Core
{
    public readonly struct PlayerHpChangedEvent
    {
        public readonly float CurrentHp, MaxHp;
        public PlayerHpChangedEvent(float currentHp, float maxHp) => (CurrentHp, MaxHp) = (currentHp, maxHp);
    }

    public readonly struct PlayerDeadEvent { }

    public readonly struct BossDefeatedEvent { }

    public readonly struct BossBattleStartedEvent
    {
        public readonly string BossName;
        public readonly float CurrentHp, MaxHp;
        public BossBattleStartedEvent(string bossName, float currentHp, float maxHp) =>
            (BossName, CurrentHp, MaxHp) = (bossName, currentHp, maxHp);
    }

    public readonly struct BossHpChangedEvent
    {
        public readonly float CurrentHp, MaxHp;
        public BossHpChangedEvent(float currentHp, float maxHp) => (CurrentHp, MaxHp) = (currentHp, maxHp);
    }

    public readonly struct MissionCompletedEvent
    {
        public readonly string MissionName;
        public MissionCompletedEvent(string missionName) => MissionName = missionName;
    }

    public readonly struct InventoryChangedEvent
    {
        public readonly string ItemId;
        public readonly int NewCount, Delta;
        public InventoryChangedEvent(string itemId, int newCount, int delta = 0) =>
            (ItemId, NewCount, Delta) = (itemId, newCount, delta);
    }

    public readonly struct HitFeedbackEvent
    {
        public readonly float HitstopDuration, ShakeIntensity, ShakeDuration;
        public HitFeedbackEvent(float hitstopDuration, float shakeIntensity, float shakeDuration = 0.12f) =>
            (HitstopDuration, ShakeIntensity, ShakeDuration) = (hitstopDuration, shakeIntensity, shakeDuration);
    }
}
