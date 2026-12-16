using System;
using System.Collections.Generic;

namespace Demo.Core
{
    /// <summary>
    /// 轻量级树形路径红点系统（纯 C# 核心模块，零 UI 耦合）。
    /// 路径示例："Main/Backpack"、"Main/Backpack/Weapon"、"Main/Mission"。
    /// 核心原理：
    /// 1. 只在叶子路径记录真实数量，父路径（如 "Main" 或 "Main/Backpack"）的点数由所有子路径自动向上冒泡汇总；
    /// 2. 任意叶子点数变化时，从叶子一路向上通知所有祖先路径的 UI 订阅者，业务代码完全不需要引用任何 UI 按钮。
    /// </summary>
    public static class RedDotSystem
    {
        // 记录每个具体叶子路径自身的未读计数
        private static readonly Dictionary<string, int> _leafCounts = new Dictionary<string, int>();

        // 每个路径（含父路径与叶子路径）对应的 UI 刷新回调
        private static readonly Dictionary<string, Action<int>> _listeners = new Dictionary<string, Action<int>>();

        // 临时列表复用，避免 Clear 前缀遍历字典时修改集合报错
        private static readonly List<string> _tempKeys = new List<string>(16);

        /// <summary>
        /// 订阅某个红点路径的计数变化；订阅瞬间会立即推送一次当前值，确保 UI 初始状态正确。
        /// </summary>
        public static void Subscribe(string path, Action<int> callback)
        {
            if (string.IsNullOrEmpty(path) || callback == null) return;

            if (_listeners.TryGetValue(path, out Action<int> existing))
                _listeners[path] = existing + callback;
            else
                _listeners[path] = callback;

            callback.Invoke(GetCount(path));
        }

        /// <summary>
        /// 取消订阅红点路径（UI 销毁或 OnDisable 时必须调用，防止内存泄漏）。
        /// </summary>
        public static void Unsubscribe(string path, Action<int> callback)
        {
            if (string.IsNullOrEmpty(path) || callback == null) return;
            if (!_listeners.TryGetValue(path, out Action<int> existing)) return;

            existing -= callback;
            if (existing == null) _listeners.Remove(path);
            else _listeners[path] = existing;
        }

        /// <summary>
        /// 查询指定路径的总红点数（自动汇总自身 + 所有以 "path/" 开头的子节点计数）。
        /// </summary>
        public static int GetCount(string path)
        {
            if (string.IsNullOrEmpty(path)) return 0;

            int total = 0;
            string prefix = path + "/";
            foreach (KeyValuePair<string, int> kv in _leafCounts)
            {
                if (kv.Value <= 0) continue;
                if (kv.Key == path || kv.Key.StartsWith(prefix, StringComparison.Ordinal))
                {
                    total += kv.Value;
                }
            }
            return total;
        }

        /// <summary>
        /// 直接设置某个叶子节点的红点数量（小于等于 0 时自动移除记录）。
        /// </summary>
        public static void SetCount(string leafPath, int count)
        {
            if (string.IsNullOrEmpty(leafPath)) return;

            int clamped = count > 0 ? count : 0;
            int oldVal = _leafCounts.TryGetValue(leafPath, out int v) ? v : 0;
            if (oldVal == clamped) return;

            if (clamped == 0) _leafCounts.Remove(leafPath);
            else _leafCounts[leafPath] = clamped;

            NotifyPathAndAncestors(leafPath);
        }

        /// <summary>
        /// 给指定叶子节点增减红点数量（如捡到新道具 AddCount("Main/Backpack", 1)）。
        /// </summary>
        public static void AddCount(string leafPath, int delta = 1)
        {
            if (string.IsNullOrEmpty(leafPath) || delta == 0) return;
            int current = _leafCounts.TryGetValue(leafPath, out int v) ? v : 0;
            SetCount(leafPath, current + delta);
        }

        /// <summary>
        /// 清空指定路径及其所有子节点的红点（如打开背包时 Clear("Main/Backpack")）。
        /// </summary>
        public static void Clear(string pathPrefix)
        {
            if (string.IsNullOrEmpty(pathPrefix)) return;

            _tempKeys.Clear();
            string subPrefix = pathPrefix + "/";
            foreach (string key in _leafCounts.Keys)
            {
                if (key == pathPrefix || key.StartsWith(subPrefix, StringComparison.Ordinal))
                {
                    _tempKeys.Add(key);
                }
            }

            for (int i = 0; i < _tempKeys.Count; i++)
            {
                string key = _tempKeys[i];
                _leafCounts.Remove(key);
                NotifyPathAndAncestors(key);
            }
            _tempKeys.Clear();
        }

        /// <summary>
        /// 重开游戏或切回主菜单时清空全部红点计数。
        /// </summary>
        public static void ResetAllCounts()
        {
            _tempKeys.Clear();
            foreach (string key in _leafCounts.Keys) _tempKeys.Add(key);
            _leafCounts.Clear();

            for (int i = 0; i < _tempKeys.Count; i++)
            {
                NotifyPathAndAncestors(_tempKeys[i]);
            }
            _tempKeys.Clear();
        }

        private static void NotifyPathAndAncestors(string path)
        {
            string current = path;
            while (!string.IsNullOrEmpty(current))
            {
                if (_listeners.TryGetValue(current, out Action<int> cb))
                {
                    cb?.Invoke(GetCount(current));
                }

                int slashIdx = current.LastIndexOf('/');
                current = slashIdx > 0 ? current.Substring(0, slashIdx) : null;
            }
        }
    }
}
