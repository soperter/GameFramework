namespace Game.Services // Game.Services 服务命名空间
{
    /// <summary>
    /// 通用分析服务接口（Analytics service interface）
    /// </summary>
    public interface IAnalyticsService // IAnalyticsService 分析服务接口
    {
        void LogEvent(string name, System.Collections.Generic.IDictionary<string, object> parameters = null); // LogEvent 记录事件
    }
}
