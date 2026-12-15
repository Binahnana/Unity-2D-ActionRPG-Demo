using Demo.Core;

namespace Demo
{
    /// <summary>
    /// 怪物状态基类：保存宿主 EnemyController 与驱动的 StateMachine 引用，
    /// 所有怪物状态（Idle/Move/Pursuit/Attack/TakeDamage/Die 以及 BossSkill）都继承它。
    /// </summary>
    public abstract class EnemyStateBase : IState
    {
        protected readonly EnemyController Enemy;
        protected readonly StateMachine Machine;

        protected EnemyStateBase(EnemyController enemy, StateMachine machine)
        {
            Enemy = enemy;
            Machine = machine;
        }

        public virtual void OnEnter() { }
        public virtual void OnUpdate() { }
        public virtual void OnFixedUpdate() { }
        public virtual void OnExit() { }
    }
}
