using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Game.UI // Game.UI 界面命名空间
{
    /// <summary>
    /// UI 管理（UI manager） - 简单的窗口管理器
    /// </summary>
    public class UIManager // UIManager UI 管理
    {
        private readonly Dictionary<Type, UIWindow> _openWindows = new Dictionary<Type, UIWindow>();

        public async Task<T> OpenWindowAsync<T>(params object[] args) where T : UIWindow, new() // OpenWindowAsync 打开窗口
        {
            var type = typeof(T);
            if (!_openWindows.TryGetValue(type, out var wnd))
            {
                wnd = new T();
                _openWindows[type] = wnd;
            }
            await wnd.OnOpen(args);
            return (T)wnd;
        }

        public async Task CloseWindowAsync<T>() where T : UIWindow // CloseWindowAsync 关闭窗口
        {
            var type = typeof(T);
            if (_openWindows.TryGetValue(type, out var wnd))
            {
                await wnd.OnClose();
                _openWindows.Remove(type);
            }
        }
    }
}
