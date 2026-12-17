using Demo.Core;
namespace Demo
{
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
