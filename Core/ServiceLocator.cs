using System;
using System.Collections.Generic;

namespace Game.Core // Game.Core 核心命名空间
{
    /// <summary>
    /// 简单服务定位器（Service locator） - 用于注册与获取服务实例
    /// </summary>
    public static class ServiceLocator // ServiceLocator 服务定位器
    {
        private static readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();

        public static void Register<T>(T instance) where T : class // Register 注册服务
        {
            _services[typeof(T)] = instance;
        }

        public static T Get<T>() where T : class // Get 获取服务
        {
            if (_services.TryGetValue(typeof(T), out var svc))
            {
                return svc as T;
            }
            return null;
        }

        public static bool Unregister<T>() where T : class // Unregister 注销服务
        {
            return _services.Remove(typeof(T));
        }
    }
}
