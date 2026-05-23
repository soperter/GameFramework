using System.Threading.Tasks;
using Game.Data.Models;

namespace Game.Services // Game.Services 服务命名空间
{
    /// <summary>
    /// PlayFab 服务存根实现（PlayFab service stub） - 用于本地测试与占位
    /// </summary>
    public class PlayFabServiceStub : IPlayFabService // PlayFabServiceStub PlayFab 服务存根
    {
        private PlayerData _data = new PlayerData();

        public Task LoginAnonymouslyAsync() // LoginAnonymouslyAsync 匿名登录
        {
            // 简单模拟登录
            return Task.CompletedTask;
        }

        public Task<PlayerData> GetPlayerDataAsync() // GetPlayerDataAsync 获取玩家数据
        {
            return Task.FromResult(_data);
        }

        public Task SavePlayerDataAsync(PlayerData data) // SavePlayerDataAsync 保存玩家数据
        {
            _data = data;
            return Task.CompletedTask;
        }
    }
}
