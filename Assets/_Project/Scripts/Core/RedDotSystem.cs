using System;
using System.Collections.Generic;

namespace Demo.Core
{
    // 零 UI 耦合树形红点系统：叶子节点存计数，父路径按前缀自动冒泡汇总通知
    public static class RedDotSystem
    {
        private static readonly Dictionary<string, int> _leafCounts = new();
        private static readonly Dictionary<string, Action<int>> _listeners = new();
        private static readonly List<string> _tempKeys = new(16);

        public static void Subscribe(string path, Action<int> callback)
        {
            if (string.IsNullOrEmpty(path) || callback == null) return;
            _listeners[path] = _listeners.TryGetValue(path, out var existing) ? existing + callback : callback;
            callback.Invoke(GetCount(path));
        }

        public static void Unsubscribe(string path, Action<int> callback)
        {
            if (string.IsNullOrEmpty(path) || callback == null || !_listeners.TryGetValue(path, out var existing)) return;
            existing -= callback;
            if (existing == null) _listeners.Remove(path);
            else _listeners[path] = existing;
        }

        public static int GetCount(string path)
        {
            if (string.IsNullOrEmpty(path)) return 0;
            int total = 0;
            string prefix = path + "/";
            foreach (var kv in _leafCounts)
            {
                if (kv.Value > 0 && (kv.Key == path || kv.Key.StartsWith(prefix, StringComparison.Ordinal)))
                    total += kv.Value;
            }
            return total;
        }

        public static void SetCount(string leafPath, int count)
        {
            if (string.IsNullOrEmpty(leafPath)) return;
            int clamped = Math.Max(0, count);
            int oldVal = _leafCounts.TryGetValue(leafPath, out int v) ? v : 0;
            if (oldVal == clamped) return;

            if (clamped == 0) _leafCounts.Remove(leafPath);
            else _leafCounts[leafPath] = clamped;
            NotifyPathAndAncestors(leafPath);
        }

        public static void AddCount(string leafPath, int delta = 1)
        {
            if (string.IsNullOrEmpty(leafPath) || delta == 0) return;
            SetCount(leafPath, (_leafCounts.TryGetValue(leafPath, out int v) ? v : 0) + delta);
        }

        public static void Clear(string pathPrefix)
        {
            if (string.IsNullOrEmpty(pathPrefix)) return;
            _tempKeys.Clear();
            string subPrefix = pathPrefix + "/";
            foreach (string key in _leafCounts.Keys)
            {
                if (key == pathPrefix || key.StartsWith(subPrefix, StringComparison.Ordinal))
                    _tempKeys.Add(key);
            }
            for (int i = 0; i < _tempKeys.Count; i++)
            {
                _leafCounts.Remove(_tempKeys[i]);
                NotifyPathAndAncestors(_tempKeys[i]);
            }
            _tempKeys.Clear();
        }

        public static void ResetAllCounts()
        {
            _tempKeys.Clear();
            foreach (string key in _leafCounts.Keys) _tempKeys.Add(key);
            _leafCounts.Clear();
            for (int i = 0; i < _tempKeys.Count; i++) NotifyPathAndAncestors(_tempKeys[i]);
            _tempKeys.Clear();
        }

        private static void NotifyPathAndAncestors(string path)
        {
            for (string cur = path; !string.IsNullOrEmpty(cur);)
            {
                if (_listeners.TryGetValue(cur, out var cb)) cb?.Invoke(GetCount(cur));
                int slash = cur.LastIndexOf('/');
                cur = slash > 0 ? cur.Substring(0, slash) : null;
            }
        }
    }
}
