namespace Demo.Core
{
    // 池化对象生命周期契约：替代复用时不会二次触发的 Start()，负责状态重置与回收清理
    public interface IPoolable
    {
        void OnSpawnFromPool();
        void OnReturnToPool();
    }
}
