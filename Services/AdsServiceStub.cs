using System;
using System.Threading.Tasks;

namespace Game.Services // Game.Services 服务命名空间
{
    /// <summary>
    /// 广告服务存根实现（Ads service stub）
    /// </summary>
    public class AdsServiceStub : IAdsService // AdsServiceStub 广告服务存根
    {
        public Task<bool> ShowRewardedAsync() // ShowRewardedAsync 展示激励广告
        {
            Console.WriteLine("[Ads] Show rewarded (stub)");
            return Task.FromResult(true);
        }

        public Task ShowInterstitialAsync() // ShowInterstitialAsync 展示插屏广告
        {
            Console.WriteLine("[Ads] Show interstitial (stub)");
            return Task.CompletedTask;
        }
    }
}
