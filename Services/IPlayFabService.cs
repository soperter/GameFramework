using System.Threading.Tasks;
using Game.Data.Models; // Game.Data.Models 数据模型命名空间

namespace Game.Services // Game.Services 服务命名空间
{
    /// <summary>
    /// PlayFab 服务封装接口（PlayFab service wrapper interface）
    /// </summary>
    public interface IPlayFabService // IPlayFabService PlayFab 服务接口
    {
        Task LoginAnonymouslyAsync(); // LoginAnonymouslyAsync 匿名登录
        Task<PlayerData> GetPlayerDataAsync(); // GetPlayerDataAsync 获取玩家数据
        Task SavePlayerDataAsync(PlayerData data); // SavePlayerDataAsync 保存玩家数据
    }
}
