using Demo.Core;
namespace Demo
{
    // 原地守关，等待玩家进入区域或被攻击唤醒
    public class BossIdleState : BossStateBase
    {
        public BossIdleState(BossController boss, StateMachine machine) : base(boss, machine) { }
        public override void OnEnter()
        {
            Boss.currentState = BossState.Idle;
            Boss.CanMove = false;
            if (Boss.animator != null) Boss.animator.SetBool("Isrun", false);
        }
    }
}
