namespace Game.Services // Game.Services 服务命名空间
{
    /// <summary>
    /// 服务工厂接口（Service factory interface） - 用于创建并注册服务
    /// </summary>
    public interface IServiceFactory // IServiceFactory 服务工厂接口
    {
        void CreateAndRegister(); // CreateAndRegister 创建并注册服务
    }
}
