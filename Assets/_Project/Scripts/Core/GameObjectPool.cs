using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Demo.Core
{
    // 通用预制体对象池：按 Prefab InstanceID 分桶、HashSet 防重复回收、独立根节点防父级连带销毁
    public static class GameObjectPool
    {
        private static readonly Dictionary<int, Stack<GameObject>> _pools = new();
        private static readonly Dictionary<int, int> _instanceToPrefabId = new();
        private static readonly HashSet<int> _inPoolIds = new();
        private static readonly List<IPoolable> _poolableBuffer = new(4);

        private static Transform _poolRoot;
        private static bool _hookedSceneUnload;

        public static void Prewarm(GameObject prefab, int count)
        {
            if (prefab == null || count <= 0) return;
            EnsureSceneHook();

            int prefabId = prefab.GetInstanceID();
            if (!_pools.TryGetValue(prefabId, out var stack))
                _pools[prefabId] = stack = new Stack<GameObject>(count);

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

        public static GameObject Get(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent = null)
        {
            if (prefab == null) return null;
            EnsureSceneHook();

            int prefabId = prefab.GetInstanceID();
            GameObject instance = null;

            if (_pools.TryGetValue(prefabId, out var stack))
            {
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

            if (!instance.activeSelf) instance.SetActive(true);
            NotifyPoolables(instance, true);
            return instance;
        }

        public static void Release(GameObject instance)
        {
            if (instance == null) return;
            int instId = instance.GetInstanceID();
            if (_inPoolIds.Contains(instId)) return;

            if (!_instanceToPrefabId.TryGetValue(instId, out int prefabId))
            {
                Object.Destroy(instance);
                return;
            }

            NotifyPoolables(instance, false);
            instance.SetActive(false);

            Transform root = GetOrCreatePoolRoot();
            if (root != null) instance.transform.SetParent(root, false);

            if (!_pools.TryGetValue(prefabId, out var stack))
                _pools[prefabId] = stack = new Stack<GameObject>();

            _inPoolIds.Add(instId);
            stack.Push(instance);
        }

        public static void ClearAll()
        {
            _pools.Clear();
            _instanceToPrefabId.Clear();
            _inPoolIds.Clear();
            _poolableBuffer.Clear();
            _poolRoot = null;
        }

        private static void NotifyPoolables(GameObject instance, bool isSpawn)
        {
            _poolableBuffer.Clear();
            instance.GetComponents(_poolableBuffer);
            for (int i = 0; i < _poolableBuffer.Count; i++)
            {
                if (isSpawn) _poolableBuffer[i].OnSpawnFromPool();
                else _poolableBuffer[i].OnReturnToPool();
            }
            _poolableBuffer.Clear();
        }

        private static Transform GetOrCreatePoolRoot()
        {
            if (_poolRoot == null) _poolRoot = new GameObject("[GameObjectPool]").transform;
            return _poolRoot;
        }

        private static void EnsureSceneHook()
        {
            if (_hookedSceneUnload) return;
            SceneManager.sceneUnloaded += _ => ClearAll();
            _hookedSceneUnload = true;
        }
    }
}
