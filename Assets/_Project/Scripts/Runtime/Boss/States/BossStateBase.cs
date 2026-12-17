using Demo.Core;
namespace Demo
{
    public abstract class BossStateBase : IState
    {
        protected readonly BossController Boss;
        protected readonly StateMachine Machine;
        protected BossStateBase(BossController boss, StateMachine machine)
        {
            Boss = boss;
            Machine = machine;
        }
        public virtual void OnEnter() { }
        public virtual void OnUpdate() { }
        public virtual void OnFixedUpdate() { }
        public virtual void OnExit() { }
    }
}
