using Demo.Core;
namespace Demo
{
    public class BossTakeDamageState : BossStateBase
    {
        public BossTakeDamageState(BossController boss, StateMachine machine) : base(boss, machine) { }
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
        public override void OnExit() => Boss.CancelInvoke(nameof(Boss.ChangeTakeDamageToPursuit));
    }
}
