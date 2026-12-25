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

    public enum CombatAbilityType : byte { Dash = 0, Defend = 1, Parry = 2 }

    public readonly struct AbilityCooldownEvent
    {
        public readonly CombatAbilityType Ability;
        public readonly float Duration, Remaining;
        public AbilityCooldownEvent(CombatAbilityType ability, float duration, float remaining) =>
            (Ability, Duration, Remaining) = (ability, duration, remaining);
    }

    public readonly struct ComboStateChangedEvent
    {
        public readonly int ComboStep;
        public readonly bool IsHeavy, IsAirAttack;
        public ComboStateChangedEvent(int comboStep, bool isHeavy, bool isAirAttack) =>
            (ComboStep, IsHeavy, IsAirAttack) = (comboStep, isHeavy, isAirAttack);
    }

    public readonly struct BossPhaseChangedEvent
    {
        public readonly int Phase;
        public readonly string PhaseTitle;
        public BossPhaseChangedEvent(int phase, string phaseTitle) =>
            (Phase, PhaseTitle) = (phase, phaseTitle);
    }

    public readonly struct SceneLoadStartedEvent
    {
        public readonly int TargetBuildIndex;
        public readonly string TargetSceneName;
        public SceneLoadStartedEvent(int targetBuildIndex, string targetSceneName) =>
            (TargetBuildIndex, TargetSceneName) = (targetBuildIndex, targetSceneName);
    }

    public readonly struct SceneLoadProgressEvent
    {
        public readonly float Progress;
        public SceneLoadProgressEvent(float progress) => Progress = progress;
    }

    public readonly struct SceneLoadCompletedEvent
    {
        public readonly int BuildIndex;
        public readonly string SceneName;
        public SceneLoadCompletedEvent(int buildIndex, string sceneName) =>
            (BuildIndex, SceneName) = (buildIndex, sceneName);
    }

    public readonly struct DisplaySettingsChangedEvent
    {
        public readonly int Width, Height;
        public readonly UnityEngine.FullScreenMode Mode;
        public DisplaySettingsChangedEvent(int width, int height, UnityEngine.FullScreenMode mode) =>
            (Width, Height, Mode) = (width, height, mode);
    }
}
