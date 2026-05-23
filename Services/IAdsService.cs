using System.Threading.Tasks;

namespace Game.Services // Game.Services 服务命名空间
{
    /// <summary>
    /// 广告服务接口（Ads service interface）
    /// </summary>
    public interface IAdsService // IAdsService 广告服务接口
    {
        Task<bool> ShowRewardedAsync(); // ShowRewardedAsync 展示激励广告，返回是否成功
        Task ShowInterstitialAsync(); // ShowInterstitialAsync 展示插屏广告
    }
}
