using Demo.Core;
using UnityEngine;

namespace Demo
{
    /// <summary>
    /// 死亡状态：播死亡动画、清掉所有预约、延时销毁并预约掉落。
    /// </summary>
    public class EnemyDieState : EnemyStateBase
    {
        public EnemyDieState(EnemyController enemy, StateMachine machine) : base(enemy, machine)
        {
        }

        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.Die;
            Enemy.animator.SetTrigger("IsDie");
            Enemy.CanMove = false;
            Enemy.animator.SetBool("Isrun", false);
            Enemy.CancelInvoke();            // 尸体不该再有前摇盒子/状态定时器冒出来
            UnityEngine.Object.Destroy(Enemy.gameObject, Enemy.dieTime);
            Enemy.Invoke(nameof(Enemy.DeadDrop), 1f);
        }
    }
}
