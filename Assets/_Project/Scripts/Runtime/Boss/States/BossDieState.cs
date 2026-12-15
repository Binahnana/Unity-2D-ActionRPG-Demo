using Demo.Core;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// Boss 死亡状态：播死亡动画、取消所有预约、延时销毁并广播 BossDefeatedEvent。
    /// </summary>
    public class BossDieState : BossStateBase
    {
        public BossDieState(BossController boss, StateMachine machine) : base(boss, machine)
        {
        }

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
            UnityEngine.Object.Destroy(Boss.gameObject, Boss.dieTime);
            EventCenter.Publish(new BossDefeatedEvent());
        }
    }
}
