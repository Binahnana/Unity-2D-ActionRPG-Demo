using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class BossDieState : BossStateBase
    {
        public BossDieState(BossController boss, StateMachine machine) : base(boss, machine) { }
        public override void OnEnter()
        {
            Boss.currentState = BossState.Die;
            if (Boss.animator != null)
            {
                Boss.ResetActionTriggers();
                Boss.animator.SetBool(BossController.HashIsRun, false);
                Boss.animator.Play(BossController.HashDeadState, 0, 0f);
            }
            Boss.CanMove = false;
            Boss.CancelInvoke();
            Object.Destroy(Boss.gameObject, Boss.dieTime);
            EventCenter.Publish(new BossDefeatedEvent());
        }
    }
}
