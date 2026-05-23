namespace Game.Core // Game.Core 核心命名空间
{
    /// <summary>
    /// 服务接口（Service interface） - 所有运行时服务实现此接口
    /// </summary>
    public interface IService // IService 服务接口
    {
        void Init(); // Init 初始化
        void Shutdown(); // Shutdown 关闭
    }
}
