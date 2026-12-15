using Demo.Core;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 追击状态：追踪玩家、朝向玩家；目标丢失回 Move，进入攻击距离切 Attack。
    /// </summary>
    public class EnemyPursuitState : EnemyStateBase
    {
        public EnemyPursuitState(EnemyController enemy, StateMachine machine) : base(enemy, machine)
        {
        }

        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.Pursuit;
            Enemy.CanMove = true;
            Enemy.animator.SetBool("Isrun", true);
        }

        public override void OnUpdate()
        {
            if (Enemy.TargetLost())        // 目标丢失，或玩家已经死亡 → 不追尸体，回去巡逻
            {
                Enemy.PlayerTarget = null;
                Enemy.ChangeState(EnemyState.Move);
                return;
            }

            Transform target = Enemy.PlayerTarget;
            if (target == null)
            {
                Enemy.ChangeState(EnemyState.Move);
                return;
            }

            Enemy.SetDir(target.position.x >= Enemy.transform.position.x);

            if (Mathf.Abs(target.position.x - Enemy.transform.position.x) <= Enemy.Attacklength)
            {
                Enemy.ChangeState(EnemyState.Attack);
                return;
            }
        }
    }
}
