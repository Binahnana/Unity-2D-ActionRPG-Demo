using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Demo.Core
{
    /// <summary>
    /// 通用预制体对象池（按 Prefab InstanceID 分桶管理，支持任意预制体零配置即插即用）。
    /// 核心设计亮点（面试高频考点）：
    /// 1. 字典 + 栈（Dictionary&lt;int, Stack&lt;GameObject&gt;&gt;）：O(1) 存取不同预制体的闲置实例；
    /// 2. 防重复回收（HashSet&lt;int&gt;）：避免同一个物体被 Release 两次导致两个调用方拿到同一个实例；
    /// 3. 统一收纳根节点（[GameObjectPool]）：回收时脱离原父节点（如怪物的 HPcanvas），防止怪物销毁时连带销毁池中飘字；
    /// 4. 复用 List&lt;IPoolable&gt; 缓冲调 GetComponents：彻底消除每次借还时的数组 GC Alloc；
    /// 5. 监听场景卸载自动清空池引用：防止跨场景重启后拿到已销毁的空壳引用。
    /// </summary>
    public static class GameObjectPool
    {
        // Key: Prefab 的 InstanceID -> Value: 该预制体当前闲置可用的实例栈
        private static readonly Dictionary<int, Stack<GameObject>> _pools = new Dictionary<int, Stack<GameObject>>();

        // Key: 克隆体实例的 InstanceID -> Value: 它所属源 Prefab 的 InstanceID（用于 Release 时自动归位）
        private static readonly Dictionary<int, int> _instanceToPrefabId = new Dictionary<int, int>();

        // 记录当前正躺在池子里的实例 ID，防止同一个对象被重复 Release 进栈两次
        private static readonly HashSet<int> _inPoolIds = new HashSet<int>();

        // 零 GC 组件查询缓冲列表（避免 GetComponents<IPoolable>() 每次 new 数组）
        private static readonly List<IPoolable> _poolableBuffer = new List<IPoolable>(4);

        private static Transform _poolRoot;
        private static bool _hookedSceneUnload;

        /// <summary>
        /// 预热指定预制体：在开局提前生成 count 个闲置实例放进池中，消除首次战斗的 Instantiate 尖峰。
        /// </summary>
        public static void Prewarm(GameObject prefab, int count)
        {
            if (prefab == null || count <= 0) return;
            EnsureSceneHook();

            int prefabId = prefab.GetInstanceID();
            if (!_pools.TryGetValue(prefabId, out Stack<GameObject> stack))
            {
                stack = new Stack<GameObject>(count);
                _pools[prefabId] = stack;
            }

            Transform root = GetOrCreatePoolRoot();
            for (int i = 0; i < count; i++)
            {
                GameObject inst = Object.Instantiate(prefab, root);
                inst.SetActive(false);
                int instId = inst.GetInstanceID();
                _instanceToPrefabId[instId] = prefabId;
                _inPoolIds.Add(instId);
                stack.Push(inst);
            }
        }

        /// <summary>
        /// 从对象池借出一个实例（池空时自动 Instantiate 扩容），设置好坐标/朝向/父节点并激活。
        /// </summary>
        public static GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (prefab == null) return null;
            EnsureSceneHook();

            int prefabId = prefab.GetInstanceID();
            GameObject instance = null;

            if (_pools.TryGetValue(prefabId, out Stack<GameObject> stack))
            {
                // 跳过可能因外部父节点销毁而变成 null 的失效引用
                while (stack.Count > 0 && instance == null)
                {
                    GameObject candidate = stack.Pop();
                    if (candidate != null)
                    {
                        _inPoolIds.Remove(candidate.GetInstanceID());
                        instance = candidate;
                    }
                }
            }

            if (instance == null)
            {
                instance = parent != null
                    ? Object.Instantiate(prefab, position, rotation, parent)
                    : Object.Instantiate(prefab, position, rotation);
                _instanceToPrefabId[instance.GetInstanceID()] = prefabId;
            }
            else
            {
                Transform t = instance.transform;
                t.SetParent(parent, false);
                t.SetPositionAndRotation(position, rotation);
            }

            if (!instance.activeSelf)
            {
                instance.SetActive(true);
            }

            NotifySpawn(instance);
            return instance;
        }

        /// <summary>
        /// 将实例归还回对象池（若该物体并非由对象池生成，则安全回退为 Object.Destroy）。
        /// </summary>
        public static void Release(GameObject instance)
        {
            if (instance == null) return;

            int instId = instance.GetInstanceID();

            // 防重复回收：已经在池里躺着就直接忽略
            if (_inPoolIds.Contains(instId)) return;

            // 如果不是池子生出来的物体，安全回退为普通销毁
            if (!_instanceToPrefabId.TryGetValue(instId, out int prefabId))
            {
                Object.Destroy(instance);
                return;
            }

            NotifyReturn(instance);
            instance.SetActive(false);

            // 收纳回统一隐藏根节点，脱离怪物血条 Canvas 等临时父物体，避免父物体销毁时连坐
            Transform root = GetOrCreatePoolRoot();
            if (root != null)
            {
                instance.transform.SetParent(root, false);
            }

            if (!_pools.TryGetValue(prefabId, out Stack<GameObject> stack))
            {
                stack = new Stack<GameObject>();
                _pools[prefabId] = stack;
            }

            _inPoolIds.Add(instId);
            stack.Push(instance);
        }

        /// <summary>
        /// 清空所有池记录（切场景/重开游戏时自动触发）。
        /// </summary>
        public static void ClearAll()
        {
            _pools.Clear();
            _instanceToPrefabId.Clear();
            _inPoolIds.Clear();
            _poolableBuffer.Clear();
            _poolRoot = null;
        }

        private static void NotifySpawn(GameObject instance)
        {
            _poolableBuffer.Clear();
            instance.GetComponents(_poolableBuffer);
            for (int i = 0; i < _poolableBuffer.Count; i++)
            {
                _poolableBuffer[i].OnSpawnFromPool();
            }
            _poolableBuffer.Clear();
        }

        private static void NotifyReturn(GameObject instance)
        {
            _poolableBuffer.Clear();
            instance.GetComponents(_poolableBuffer);
            for (int i = 0; i < _poolableBuffer.Count; i++)
            {
                _poolableBuffer[i].OnReturnToPool();
            }
            _poolableBuffer.Clear();
        }

        private static Transform GetOrCreatePoolRoot()
        {
            if (_poolRoot == null)
            {
                var go = new GameObject("[GameObjectPool]");
                _poolRoot = go.transform;
            }
            return _poolRoot;
        }

        private static void EnsureSceneHook()
        {
            if (_hookedSceneUnload) return;
            SceneManager.sceneUnloaded += OnSceneUnloaded;
            _hookedSceneUnload = true;
        }

        private static void OnSceneUnloaded(Scene _)
        {
            ClearAll();
        }
    }
}
