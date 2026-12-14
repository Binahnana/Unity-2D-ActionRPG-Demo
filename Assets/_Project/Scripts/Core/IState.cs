namespace Demo.Core
{
    /// <summary>
    /// 通用状态接口（面向对象有限状态机 FSM 的核心契约）。
    /// 任何状态（玩家待机/跑步/跳跃、怪物巡逻/追击/攻击）只要实现这 4 个方法，就能交给 StateMachine 驱动。
    /// </summary>
    public interface IState
    {
        /// <summary>进入该状态时执行一次（如播放动画、重置计时器）。</summary>
        void OnEnter();

        /// <summary>处于该状态期间，每帧 Update 执行（如读取输入、判断状态切换条件）。</summary>
        void OnUpdate();

        /// <summary>处于该状态期间，每物理帧 FixedUpdate 执行（如修改 Rigidbody2D 速度）。</summary>
        void OnFixedUpdate();

        /// <summary>离开该状态时执行一次（如关闭动画标记、清理临时状态）。</summary>
        void OnExit();
    }
}
