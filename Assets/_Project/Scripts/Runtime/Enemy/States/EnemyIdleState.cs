using Demo.Core;
namespace Demo
{
    // 巡逻转身前停顿 2 秒
    public class EnemyIdleState : EnemyStateBase
    {
        public EnemyIdleState(EnemyController enemy, StateMachine machine) : base(enemy, machine) { }
        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.Idle;
            Enemy.CanMove = false;
            Enemy.animator.SetBool("Isrun", false);
            Enemy.Invoke(nameof(Enemy.ChangeIdleToMove), 2f);
        }
        public override void OnExit() => Enemy.CancelInvoke(nameof(Enemy.ChangeIdleToMove));
    }
}
