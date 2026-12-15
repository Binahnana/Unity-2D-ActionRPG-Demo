using Demo.Core;

namespace Demo
{
    /// <summary>
    /// Boss 受击硬直状态：短硬直 hurtTime，结束后回 Pursuit；Boss 免疫击退。
    /// </summary>
    public class BossTakeDamageState : BossStateBase
    {
        public BossTakeDamageState(BossController boss, StateMachine machine) : base(boss, machine)
        {
        }

        public override void OnEnter()
        {
            Boss.currentState = BossState.TakeDamage;
            Boss.CanMove = false;
            if (Boss.animator != null)
            {
                Boss.animator.SetBool("Isrun", false);
                Boss.animator.SetTrigger("IsTakeDmg");
            }
            Boss.Invoke(nameof(Boss.ChangeTakeDamageToPursuit), Boss.hurtTime);
        }

        public override void OnExit()
        {
            Boss.CancelInvoke(nameof(Boss.ChangeTakeDamageToPursuit));
        }
    }
}
