using System;
using System.Collections.Generic;

namespace Game.Core // Game.Core 核心命名空间
{
    /// <summary>
    /// 事件总线（Event bus） - 简单的同步事件发布/订阅实现
    /// </summary>
    public static class EventBus // EventBus 事件总线
    {
        private static readonly Dictionary<Type, List<Delegate>> _subscribers = new Dictionary<Type, List<Delegate>>();

        public static void Subscribe<T>(Action<T> handler) // Subscribe 订阅事件
        {
            var t = typeof(T);
            if (!_subscribers.TryGetValue(t, out var list))
            {
                list = new List<Delegate>();
                _subscribers[t] = list;
            }
            list.Add(handler);
        }

        public static void Unsubscribe<T>(Action<T> handler) // Unsubscribe 取消订阅
        {
            var t = typeof(T);
            if (_subscribers.TryGetValue(t, out var list))
            {
                list.Remove(handler);
            }
        }

        public static void Publish<T>(T evt) // Publish 发布事件
        {
            var t = typeof(T);
            if (_subscribers.TryGetValue(t, out var list))
            {
                foreach (var d in list)
                {
                    if (d is Action<T> a)
                    {
                        try
                        {
                            a(evt);
                        }
                        catch (Exception ex)
                        {
                            // 忽略订阅者异常，或者可以通过日志记录
                        }
                    }
                }
            }
        }
    }
}
