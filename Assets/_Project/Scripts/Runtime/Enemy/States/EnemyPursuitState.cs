using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class EnemyPursuitState : EnemyStateBase
    {
        public EnemyPursuitState(EnemyController enemy, StateMachine machine) : base(enemy, machine) { }
        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.Pursuit;
            Enemy.CanMove = true;
            Enemy.animator.SetBool("Isrun", true);
        }
        public override void OnUpdate()
        {
            if (Enemy.TargetLost())
            {
                Enemy.PlayerTarget = null;
                Enemy.ChangeState(EnemyState.Move);
                return;
            }
            Transform target = Enemy.PlayerTarget;
            if (target == null) { Enemy.ChangeState(EnemyState.Move); return; }
            Enemy.SetDir(target.position.x >= Enemy.transform.position.x);
            if (Enemy.IsInAttackRange(target)) Enemy.ChangeState(EnemyState.Attack);
        }
    }
}
