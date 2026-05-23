using System;
using System.Threading.Tasks;
using Game.Data.Models;

namespace Game.Data // Game.Data 数据命名空间
{
    /// <summary>
    /// 存档管理（Save manager） - 负责本地保存与加载，以及与服务端的同步
    /// </summary>
    public class SaveManager // SaveManager 存档管理
    {
        private readonly string _savePath;

        public SaveManager(string savePath) // 构造函数，传入保存路径
        {
            _savePath = savePath;
        }

        public Task SaveLocalAsync(PlayerData data) // SaveLocalAsync 本地保存
        {
            var json = System.Text.Json.JsonSerializer.Serialize(data);
            LocalStorage.Write(_savePath, json);
            return Task.CompletedTask;
        }

        public PlayerData LoadLocal()
        {
            var json = LocalStorage.Read(_savePath);
            if (string.IsNullOrEmpty(json)) return new PlayerData();
            try
            {
                return System.Text.Json.JsonSerializer.Deserialize<PlayerData>(json);
            }
            catch
            {
                return new PlayerData();
            }
        }

        public Task SyncToServerAsync() // SyncToServerAsync 与服务端同步（占位）
        {
            // 由 PlayFabService 或其它服务实现具体同步逻辑
            return Task.CompletedTask;
        }
    }
}
