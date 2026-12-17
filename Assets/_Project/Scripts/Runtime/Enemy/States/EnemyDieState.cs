using Demo.Core;
using UnityEngine;
namespace Demo
{
    public class EnemyDieState : EnemyStateBase
    {
        public EnemyDieState(EnemyController enemy, StateMachine machine) : base(enemy, machine) { }
        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.Die;
            Enemy.CanMove = false;
            Enemy.animator.SetBool("Isrun", false);
            Enemy.animator.SetTrigger("IsDie");
            Enemy.CancelInvoke();
            Object.Destroy(Enemy.gameObject, Enemy.dieTime);
            Enemy.Invoke(nameof(Enemy.DeadDrop), 1f);
        }
    }
}
