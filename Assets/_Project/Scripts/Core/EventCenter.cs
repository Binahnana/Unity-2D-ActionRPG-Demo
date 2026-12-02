using System;
using System.Collections.Generic;
using UnityEngine;

namespace Demo.Core
{
    /// <summary>
    /// 类型安全、零装箱的全局事件中心（观察者模式）。
    /// 所有事件约定使用 struct，避免值类型装箱 GC，并在编译期检查事件名与参数类型。
    /// </summary>
    public static class EventCenter
    {
        private static readonly Dictionary<Type, Delegate> _listeners = new Dictionary<Type, Delegate>();

        /// <summary>
        /// 防止关闭 Domain Reload 后，编辑器多次进出 Play Mode 残留上一次的静态监听引用。
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            _listeners.Clear();
        }

        /// <summary>
        /// 订阅指定类型的事件。通常在 MonoBehaviour.OnEnable 中调用。
        /// </summary>
        public static void Subscribe<T>(Action<T> listener) where T : struct
        {
            if (listener == null) return;

            Type key = typeof(T);
            if (_listeners.TryGetValue(key, out Delegate existing))
            {
                _listeners[key] = Delegate.Combine(existing, listener);
            }
            else
            {
                _listeners[key] = listener;
            }
        }

        /// <summary>
        /// 取消订阅。必须与 Subscribe 成对出现（通常在 OnDisable / OnDestroy 中调用），否则会导致内存泄漏。
        /// </summary>
        public static void Unsubscribe<T>(Action<T> listener) where T : struct
        {
            if (listener == null) return;

            Type key = typeof(T);
            if (!_listeners.TryGetValue(key, out Delegate existing)) return;

            Delegate updated = Delegate.Remove(existing, listener);
            if (updated == null)
            {
                _listeners.Remove(key);
            }
            else
            {
                _listeners[key] = updated;
            }
        }

        /// <summary>
        /// 发布事件。C# 委托是不可变对象，先取出局部引用再 Invoke，
        /// 即使回调过程中有人取消订阅，也不会破坏本次派发。
        /// </summary>
        public static void Publish<T>(T eventData) where T : struct
        {
            if (_listeners.TryGetValue(typeof(T), out Delegate existing) && existing is Action<T> callback)
            {
                callback.Invoke(eventData);
            }
        }

        /// <summary>
        /// 清空全部事件监听（慎用，通常仅用于彻底切换大流程或单元测试）。
        /// </summary>
        public static void Clear()
        {
            _listeners.Clear();
        }
    }
}
