using System;
using System.Collections.Generic;
using UnityEngine;

namespace Demo.Core
{
    // 零装箱强类型全局事件中心（struct 事件 + Type 字典分发）
    public static class EventCenter
    {
        private static readonly Dictionary<Type, Delegate> _listeners = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay() => _listeners.Clear();

        public static void Subscribe<T>(Action<T> listener) where T : struct
        {
            if (listener == null) return;
            Type key = typeof(T);
            _listeners[key] = _listeners.TryGetValue(key, out Delegate existing)
                ? Delegate.Combine(existing, listener)
                : listener;
        }

        public static void Unsubscribe<T>(Action<T> listener) where T : struct
        {
            if (listener == null || !_listeners.TryGetValue(typeof(T), out Delegate existing)) return;
            Delegate updated = Delegate.Remove(existing, listener);
            if (updated == null) _listeners.Remove(typeof(T));
            else _listeners[typeof(T)] = updated;
        }

        public static void Publish<T>(T eventData) where T : struct
        {
            if (_listeners.TryGetValue(typeof(T), out Delegate existing) && existing is Action<T> callback)
                callback.Invoke(eventData);
        }

        public static void Clear() => _listeners.Clear();
    }
}
