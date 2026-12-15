using Demo.Core;

namespace Demo
{
   
    public abstract class PlayerStateBase : IState
    {
      
        protected readonly PlayerController Player;
        protected readonly StateMachine Machine;

        protected PlayerStateBase(PlayerController player, StateMachine machine)
        {
            Player = player;
            Machine = machine;
        }

        public virtual void OnEnter() { }
        public virtual void OnUpdate() { }

        public virtual void OnFixedUpdate()
        {
            Player.ApplyHorizontalMovement();
        }

        public virtual void OnExit() { }
    }
}
