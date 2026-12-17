namespace Demo.Core
{
    public class StateMachine
    {
        public IState CurrentState { get; private set; }
        public IState PreviousState { get; private set; }

        public void Initialize(IState startingState)
        {
            if (startingState == null) return;
            CurrentState = startingState;
            CurrentState.OnEnter();
        }

        public void ChangeState(IState newState, bool allowReenter = false)
        {
            if (newState == null || (!allowReenter && newState == CurrentState)) return;
            CurrentState?.OnExit();
            PreviousState = CurrentState;
            CurrentState = newState;
            CurrentState.OnEnter();
        }

        public void Update() => CurrentState?.OnUpdate();
        public void FixedUpdate() => CurrentState?.OnFixedUpdate();
    }
}
