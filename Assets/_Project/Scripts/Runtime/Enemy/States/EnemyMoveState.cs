using Demo.Core;
namespace Demo
{
    public class EnemyMoveState : EnemyStateBase
    {
        public EnemyMoveState(EnemyController enemy, StateMachine machine) : base(enemy, machine) { }
        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.Move;
            Enemy.CanMove = true;
            Enemy.animator.SetBool("Isrun", true);
        }
        public override void OnUpdate()
        {
            if (Enemy.HasReachedPatrolPoint()) Enemy.ChangeState(EnemyState.Idle);
        }
    }
}
