using System.Threading.Tasks;

namespace Game.Core // Game.Core 核心命名空间
{
    /// <summary>
    /// 异步服务接口（Asynchronous service interface）
    /// </summary>
    public interface IAsyncService // IAsyncService 异步服务接口
    {
        System.Threading.Tasks.Task InitAsync(); // InitAsync 异步初始化
        System.Threading.Tasks.Task ShutdownAsync(); // ShutdownAsync 异步关闭
    }
}
