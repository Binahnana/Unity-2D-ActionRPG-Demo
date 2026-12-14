namespace Demo.Core
{
    /// <summary>
    /// 通用有限状态机（纯 C# 类，不继承 MonoBehaviour）。
    /// 玩家、小怪、Boss 都可以各自 new 一台 StateMachine 来驱动自己的状态切换。
    /// </summary>
    public class StateMachine
    {
        /// <summary>当前正在运行的状态。</summary>
        public IState CurrentState { get; private set; }

        /// <summary>上一个状态（比如攻击结束后想回到攻击前的状态时很有用）。</summary>
        public IState PreviousState { get; private set; }

        /// <summary>
        /// 启动状态机并进入初始状态（通常在 Start 里调用一次）。
        /// </summary>
        public void Initialize(IState startingState)
        {
            if (startingState == null) return;

            CurrentState = startingState;
            CurrentState.OnEnter();
        }

        /// <summary>
        /// 切换到新状态：自动执行“旧状态退出 → 切换指针 → 新状态进入”。
        /// </summary>
        /// <param name="newState">目标状态</param>
        /// <param name="allowReenter">是否允许重复切回当前自己（默认 false，受击打断等特殊情况可传 true）</param>
        public void ChangeState(IState newState, bool allowReenter = false)
        {
            if (newState == null) return;
            if (!allowReenter && newState == CurrentState) return;

            CurrentState?.OnExit();
            PreviousState = CurrentState;
            CurrentState = newState;
            CurrentState.OnEnter();
        }

        /// <summary>由宿主 MonoBehaviour 的 Update() 每帧转发调用。</summary>
        public void Update()
        {
            CurrentState?.OnUpdate();
        }

        /// <summary>由宿主 MonoBehaviour 的 FixedUpdate() 每物理帧转发调用。</summary>
        public void FixedUpdate()
        {
            CurrentState?.OnFixedUpdate();
        }
    }
}
