using Demo.Core;
namespace Demo
{
    public class EnemyTakeDamageState : EnemyStateBase
    {
        public EnemyTakeDamageState(EnemyController enemy, StateMachine machine) : base(enemy, machine) { }
        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.TakeDamage;
            Enemy.CanMove = false;
            Enemy.animator.SetBool("Isrun", false);
            Enemy.animator.SetTrigger("IsTakeDmg");
            Enemy.Invoke(nameof(Enemy.ChangeTakeDamageToPursuit), Enemy.hurtTime);
        }
        public override void OnExit() => Enemy.CancelInvoke(nameof(Enemy.ChangeTakeDamageToPursuit));
    }
}
