using Demo.Core;

namespace Demo
{
    /// <summary>
    /// 巡逻移动状态：沿当前朝向行走，碰到左右巡逻边界后进入 IdleState 停顿转身。
    /// </summary>
    public class EnemyMoveState : EnemyStateBase
    {
        public EnemyMoveState(EnemyController enemy, StateMachine machine) : base(enemy, machine)
        {
        }

        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.Move;
            Enemy.CanMove = true;
            Enemy.animator.SetBool("Isrun", true);
        }

        public override void OnUpdate()
        {
            if (Enemy.transform.position.x > Enemy.right.position.x && Enemy.IsRight)
            {
                Enemy.ChangeState(EnemyState.Idle);
            }
            else if (Enemy.transform.position.x < Enemy.left.position.x && !Enemy.IsRight)
            {
                Enemy.ChangeState(EnemyState.Idle);
            }
        }
    }
}
