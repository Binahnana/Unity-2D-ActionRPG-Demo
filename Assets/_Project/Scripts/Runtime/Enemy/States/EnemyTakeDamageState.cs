using Demo.Core;

namespace Demo
{
    /// <summary>
    /// 受击硬直状态：播受击动画并站住，硬直时长 hurtTime 结束后回到 Pursuit。
    /// </summary>
    public class EnemyTakeDamageState : EnemyStateBase
    {
        public EnemyTakeDamageState(EnemyController enemy, StateMachine machine) : base(enemy, machine)
        {
        }

        public override void OnEnter()
        {
            Enemy.currentState = EnemyState.TakeDamage;
            Enemy.CanMove = false;                       // 受击硬直：先站住
            Enemy.animator.SetBool("Isrun", false);
            Enemy.animator.SetTrigger("IsTakeDmg");
            Enemy.Invoke(nameof(Enemy.ChangeTakeDamageToPursuit), Enemy.hurtTime);   // 受击硬直时长 = 受击动画长度
        }

        public override void OnExit()
        {
            Enemy.CancelInvoke(nameof(Enemy.ChangeTakeDamageToPursuit));
        }
    }
}
