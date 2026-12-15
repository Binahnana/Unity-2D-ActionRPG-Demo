using Demo.Core;

namespace Demo
{
    /// <summary>
    /// 巡逻转身前的停顿状态：停 2 秒后翻转朝向并切换到 MoveState。
    /// </summary>
    public class EnemyIdleState : EnemyStateBase
    {
        public EnemyIdleState(EnemyController enemy, StateMachine machine) : base(enemy, machine)
        {
        }

        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.Idle;
            Enemy.CanMove = false;
            Enemy.animator.SetBool("Isrun", false);
            Enemy.Invoke(nameof(Enemy.ChangeIdleToMove), 2f);
        }

        public override void OnExit()
        {
            Enemy.CancelInvoke(nameof(Enemy.ChangeIdleToMove));
        }
    }
}
