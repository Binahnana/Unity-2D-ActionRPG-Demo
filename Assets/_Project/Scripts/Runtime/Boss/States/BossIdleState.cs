using Demo.Core;

namespace Demo
{
    /// <summary>
    /// Boss 待机守关状态：原地站立、不左右巡逻，等待玩家进入 BossTriggerZone 或攻击 Boss 唤醒。
    /// </summary>
    public class BossIdleState : BossStateBase
    {
        public BossIdleState(BossController boss, StateMachine machine) : base(boss, machine)
        {
        }

        public override void OnEnter()
        {
            Boss.currentState = BossState.Idle;
            Boss.CanMove = false;
            if (Boss.animator != null) Boss.animator.SetBool("Isrun", false);
        }
    }
}
