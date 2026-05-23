using System;
using System.Collections.Generic;

namespace Game.Services // Game.Services 服务命名空间
{
    /// <summary>
    /// 分析服务存根实现（Analytics service stub）
    /// </summary>
    public class AnalyticsServiceStub : IAnalyticsService // AnalyticsServiceStub 分析服务存根
    {
        public void LogEvent(string name, IDictionary<string, object> parameters = null) // LogEvent 记录事件
        {
            // 简单打印到控制台以便调试
            Console.WriteLine($"[Analytics] {name} - {parameters?.Count ?? 0} params");
        }
    }
}
