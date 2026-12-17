using Demo.Core;
namespace Demo
{
    public class EnemyAttackState : EnemyStateBase
    {
        public EnemyAttackState(EnemyController enemy, StateMachine machine) : base(enemy, machine) { }
        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.Attack;
            Enemy.CanMove = false;
            Enemy.animator.SetBool("Isrun", false);
            Enemy.animator.SetTrigger("IsAttack");
            float soundDelay = Enemy.attackSoundDelay >= 0f ? Enemy.attackSoundDelay : Enemy.attackDelay;
            if (soundDelay <= 0f) Enemy.PlayAttackSound();
            else Enemy.Invoke(nameof(Enemy.PlayAttackSound), soundDelay);
            Enemy.Invoke(nameof(Enemy.ChangeAttackToPursuit), Enemy.attackTime);
            Enemy.Invoke(nameof(Enemy.AttackBox), Enemy.attackDelay);
        }
        public override void OnUpdate()
        {
            if (!Enemy.IsInvoking(nameof(Enemy.ChangeAttackToPursuit))) Enemy.ChangeAttackToPursuit();
        }
        public override void OnExit()
        {
            Enemy.CancelInvoke(nameof(Enemy.ChangeAttackToPursuit));
            Enemy.CancelInvoke(nameof(Enemy.AttackBox));
            Enemy.CancelInvoke(nameof(Enemy.PlayAttackSound));
        }
    }
}
