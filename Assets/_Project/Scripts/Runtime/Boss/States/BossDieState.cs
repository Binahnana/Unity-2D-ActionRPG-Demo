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
                Boss.animator.SetTrigger("IsDie");
                Boss.animator.SetBool("Isrun", false);
            }
            Boss.CanMove = false;
            Boss.CancelInvoke();
            Object.Destroy(Boss.gameObject, Boss.dieTime);
            EventCenter.Publish(new BossDefeatedEvent());
        }
    }
}
