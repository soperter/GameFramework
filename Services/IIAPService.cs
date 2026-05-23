using System.Threading.Tasks;

namespace Game.Services // Game.Services 服务命名空间
{
    /// <summary>
    /// IAP（内购）服务接口（In-app purchase service interface）
    /// </summary>
    public interface IIAPService // IIAPService 内购服务接口
    {
        Task InitializeAsync(); // InitializeAsync 初始化
        Task<bool> PurchaseAsync(string productId); // PurchaseAsync 购买商品
        Task RestorePurchasesAsync(); // RestorePurchasesAsync 恢复购买
    }
}
