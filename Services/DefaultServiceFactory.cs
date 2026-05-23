using Game.Core;

namespace Game.Services // Game.Services 服务命名空间
{
    /// <summary>
    /// 默认服务工厂（Default service factory） - 注册存根实现到 ServiceLocator
    /// </summary>
    public class DefaultServiceFactory : IServiceFactory // DefaultServiceFactory 默认服务工厂
    {
        public void CreateAndRegister() // CreateAndRegister 创建并注册服务
        {
            var analytics = new AnalyticsServiceStub();
            ServiceLocator.Register<IAnalyticsService>(analytics);

            var ads = new AdsServiceStub();
            ServiceLocator.Register<IAdsService>(ads);

            var playfab = new PlayFabServiceStub();
            ServiceLocator.Register<IPlayFabService>(playfab);
        }
    }
}
