namespace Demo.Core
{
    /// <summary>
    /// 可池化组件生命周期接口。
    /// 解决对象池经典面试坑：被复用的物体第二次激活时不会再跑 Start()，
    /// 必须在 OnSpawnFromPool 里做初始化/脏数据清零，在 OnReturnToPool 里做清理。
    /// </summary>
    public interface IPoolable
    {
        /// <summary>
        /// 每次从对象池取出并激活后立即调用（替代一次性 Start）。
        /// </summary>
        void OnSpawnFromPool();

        /// <summary>
        /// 每次归还进对象池并隐藏前调用（用于停止定时器、清空物理速度或命中集合等）。
        /// </summary>
        void OnReturnToPool();
    }
}
