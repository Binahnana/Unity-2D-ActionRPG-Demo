using Demo.Core;

namespace Demo
{
    /// <summary>
    /// Boss 专属状态基类：保存宿主 BossController 与驱动的 StateMachine 引用。
    /// </summary>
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
